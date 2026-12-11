using System.Buffers.Text;
using System.Security.Cryptography;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.IntegrationTests.Habits;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HT.IntegrationTests.Accounts;

[Collection(DatabaseCollection.Name)]
public sealed class McpCredentialStoreTests(DatabaseFixture database)
{
    private static readonly DateTimeOffset Issued = new(2026, 11, 13, 12, 0, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset Expires = Issued.AddDays(30);
    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task The_slot_stores_only_the_verifier_and_preserves_exact_lifetime()
    {
        const string email = "it-mcp-slot@example.com";
        var user = await RegisterAsync(email);
        Assert.False((await StatusAsync(user, Issued)).HasValidToken);

        var issued = await IssueAsync(user, Issued);
        Assert.NotNull(issued.Secret);
        var row = (await Sql.ReadUserAsync(database.ConnectionString, email))!;
        var expected = SHA256.HashData(Base64Url.DecodeFromChars(issued.Secret));
        Assert.True(expected.SequenceEqual(Assert.IsType<byte[]>(row["McpTokenVerifier"])));
        Assert.Equal(Issued.ToUniversalTime(), row["McpTokenIssuedAt"]);
        Assert.Equal(Expires.ToUniversalTime(), row["McpTokenExpiresAt"]);
        Assert.Equal(TimeSpan.Zero, ((DateTimeOffset)row["McpTokenIssuedAt"]!).Offset);
        Assert.Equal(TimeSpan.Zero, ((DateTimeOffset)row["McpTokenExpiresAt"]!).Offset);
        Assert.Null(await ValidateAsync(issued.Secret, Issued.AddTicks(-1)));
        Assert.Equal(user.AccountId, (await ValidateAsync(issued.Secret, Issued))?.AccountId);
        Assert.Equal(user.AccountId, (await ValidateAsync(issued.Secret, Expires.AddTicks(-1)))?.AccountId);
        Assert.True((await StatusAsync(user, Expires.AddTicks(-1))).HasValidToken);
        Assert.Null(await ValidateAsync(issued.Secret, Expires));
        var expired = await StatusAsync(user, Expires);
        Assert.False(expired.HasValidToken);
        Assert.Null(expired.IssuedAt);
        Assert.Null(expired.ExpiresAt);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Concurrent_issue_or_replacement_leaves_exactly_one_valid_token(bool replace)
    {
        var email = replace ? "it-mcp-concurrent-replace@example.com" : "it-mcp-concurrent-issue@example.com";
        var user = await RegisterAsync(email);
        var old = replace ? await IssueAsync(user, Issued) : null;
        var now = Issued.AddMinutes(1);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<McpTokenIssueResult> IssueAtSignalAsync()
        {
            await ready.Task;
            return await IssueAsync(user, now);
        }

        var first = IssueAtSignalAsync();
        var second = IssueAtSignalAsync();
        ready.SetResult();
        var issues = await Task.WhenAll(first, second);

        Assert.All(issues, result => Assert.Equal(McpCredentialOutcome.Issued, result.Outcome));
        var identities = await Task.WhenAll(issues.Select(result => ValidateAsync(result.Secret, now)));
        Assert.Equal(user.AccountId, Assert.Single(identities.OfType<ActingUser>()).AccountId);
        if (old is not null)
        {
            Assert.Null(await ValidateAsync(old.Secret, now));
        }
    }

    [Fact]
    public async Task Failed_password_change_keeps_the_token_and_success_revokes_it_before_reissue()
    {
        var user = await RegisterAsync("it-mcp-password@example.com");
        var issued = await IssueAsync(user, Issued);

        var failed = await CallAsync<AccountService, PasswordChangeResult>(
            accounts => accounts.ChangePasswordAsync(user, "wrong4242", "running42", None));
        Assert.Equal(PasswordChangeOutcome.CurrentPasswordWrong, failed.Outcome);
        Assert.Equal(user.AccountId, (await ValidateAsync(issued.Secret, Issued))?.AccountId);

        var changed = await CallAsync<AccountService, PasswordChangeResult>(
            accounts => accounts.ChangePasswordAsync(user, HabitAccounts.Password, "running42", None));
        Assert.Equal(PasswordChangeOutcome.Changed, changed.Outcome);
        Assert.Null(await ValidateAsync(issued.Secret, Issued));
        Assert.False((await StatusAsync(user, Issued)).HasValidToken);

        var renewed = await IssueAsync(user, Issued.AddMinutes(1));
        Assert.Equal(user.AccountId, (await ValidateAsync(renewed.Secret, Issued.AddMinutes(1)))?.AccountId);
        Assert.Equal(McpCredentialOutcome.Revoked, (await CallAsync<McpCredentialService, McpTokenRevokeResult>(
            tokens => tokens.RevokeAsync(user, Issued.AddMinutes(2), None))).Outcome);
        Assert.Null(await ValidateAsync(renewed.Secret, Issued.AddMinutes(2)));
    }

    [Fact]
    public async Task An_issuance_racing_password_change_agrees_with_the_committed_slot()
    {
        const string email = "it-mcp-password-race@example.com";
        var user = await RegisterAsync(email);
        var old = await IssueAsync(user, Issued);
        var now = Issued.AddMinutes(1);

        var issuance = IssueAsync(user, now);
        var change = CallAsync<AccountService, PasswordChangeResult>(
            accounts => accounts.ChangePasswordAsync(user, HabitAccounts.Password, "running42", None));
        await Task.WhenAll(issuance, change);

        Assert.Equal(PasswordChangeOutcome.Changed, (await change).Outcome);
        Assert.Null(await ValidateAsync(old.Secret, now));
        var afterRace = await issuance;
        Assert.Equal(McpCredentialOutcome.Issued, afterRace.Outcome);
        var slot = await StatusAsync(user, now);
        Assert.Equal(slot.HasValidToken, (await ValidateAsync(afterRace.Secret, now)) is not null);
    }

    [Fact]
    public async Task A_deactivation_clears_any_racing_issuance_and_reactivation_cannot_restore_it()
    {
        var user = await RegisterAsync("it-mcp-deactivation@example.com");
        var administrator = await CreateAdministratorAsync("it-mcp-deactivation-admin@example.com");
        var original = await IssueAsync(user, Issued);
        var now = Issued.AddMinutes(1);

        var issuance = IssueAsync(user, now);
        var deactivation = CallAsync<AccountAdministrationService, AccountDeactivateResult>(
            accounts => accounts.DeactivateAsync(administrator, user.AccountId!.Value, "Test deactivation", None));
        await Task.WhenAll(issuance, deactivation);

        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, (await deactivation).Outcome);
        Assert.Equal(McpCredentialOutcome.Deactivated, (await IssueAsync(user, now)).Outcome);
        Assert.Null(await ValidateAsync(original.Secret, now));
        Assert.Null(await ValidateAsync((await issuance).Secret, now));

        var reactivation = await CallAsync<AccountAdministrationService, AccountReactivateResult>(
            accounts => accounts.ReactivateAsync(administrator, user.AccountId!.Value, None));
        Assert.Equal(AccountReactivateOutcome.Reactivated, reactivation.Outcome);
        Assert.False((await StatusAsync(user, now)).HasValidToken);
        Assert.Null(await ValidateAsync(original.Secret, now));
        Assert.Null(await ValidateAsync((await issuance).Secret, now));
        var newIssue = await IssueAsync(user, now);
        Assert.Equal(user.AccountId, (await ValidateAsync(newIssue.Secret, now))?.AccountId);
    }

    [Fact]
    public async Task Tracked_identity_updates_and_transparent_rehashes_preserve_the_current_slot()
    {
        const string email = "it-mcp-stale-identity@example.com";
        var owner = await RegisterAsync(email);
        await using var stale = database.CreateScope();
        var users = stale.ServiceProvider.GetRequiredService<UserManager<HtUser>>();
        var tracked = await users.FindByIdAsync(owner.AccountId!.Value.Value.ToString()) ?? throw new InvalidOperationException();
        var issued = await IssueAsync(owner, Issued);

        Assert.True((await users.SetPhoneNumberAsync(tracked, "5550100")).Succeeded);
        Assert.Equal(owner.AccountId, (await ValidateAsync(issued.Secret, Issued))?.AccountId);

        var v2 = new PasswordHasher<HtUser>(Options.Create(new PasswordHasherOptions
        {
            CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2,
        }));
        var obsoleteHash = v2.HashPassword(tracked, HabitAccounts.Password);
        await Sql.ExecuteAsync(database.ConnectionString, "UPDATE [AspNetUsers] SET [PasswordHash] = @hash WHERE [UserName] = @email",
            ("@hash", obsoleteHash), ("@email", email));

        var signIn = await CallAsync<AccountService, HT.Application.Accounts.SignInResult>(accounts => accounts.SignInAsync(email, HabitAccounts.Password, None));

        Assert.Equal(SignInOutcome.SignedIn, signIn.Outcome);
        Assert.True(!string.Equals(obsoleteHash, (await Sql.ReadUserAsync(database.ConnectionString, email))!["PasswordHash"] as string, StringComparison.Ordinal));
        Assert.Equal(owner.AccountId, (await ValidateAsync(issued.Secret, Issued))?.AccountId);
    }

    [Fact]
    public async Task The_database_rejects_partial_slots_and_duplicate_verifiers()
    {
        var first = await RegisterAsync("it-mcp-constraint-first@example.com");
        var second = await RegisterAsync("it-mcp-constraint-second@example.com");
        await IssueAsync(first, Issued);
        var secondId = second.AccountId!.Value.Value;

        var partial = await Assert.ThrowsAsync<SqlException>(() => Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [AspNetUsers] SET [McpTokenIssuedAt] = @issued WHERE [Id] = @id",
            ("@issued", Issued), ("@id", secondId)));
        Assert.Equal(547, partial.Number);

        var duplicate = await Assert.ThrowsAsync<SqlException>(() => Sql.ExecuteAsync(database.ConnectionString, """
            UPDATE second
            SET second.[McpTokenVerifier] = first.[McpTokenVerifier],
                second.[McpTokenIssuedAt] = first.[McpTokenIssuedAt],
                second.[McpTokenExpiresAt] = first.[McpTokenExpiresAt]
            FROM [AspNetUsers] AS second CROSS JOIN [AspNetUsers] AS first
            WHERE first.[Id] = @first AND second.[Id] = @second
            """,
            ("@first", first.AccountId!.Value.Value), ("@second", secondId)));
        Assert.Equal(2601, duplicate.Number);
    }

    private Task<ActingUser> RegisterAsync(string email) =>
        HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private async Task<ActingUser> CreateAdministratorAsync(string email)
    {
        Assert.True(Email.TryParse(email, out var parsed));
        var result = await CallAsync<IAccountStore, CreateAccountOutcome>(
            accounts => accounts.CreateAsync(parsed, Role.Administrator, HabitAccounts.Password, TestProfiles.Utc, None));
        return ActingUser.ForAccount(result.Account!.Id, Role.Administrator);
    }

    private Task<McpTokenIssueResult> IssueAsync(ActingUser user, DateTimeOffset now) =>
        CallAsync<McpCredentialService, McpTokenIssueResult>(tokens => tokens.IssueAsync(user, now, None));

    private Task<McpTokenStatusResult> StatusAsync(ActingUser user, DateTimeOffset now) =>
        CallAsync<McpCredentialService, McpTokenStatusResult>(tokens => tokens.GetStatusAsync(user, now, None));

    private Task<ActingUser?> ValidateAsync(string? secret, DateTimeOffset now) =>
        CallAsync<McpCredentialService, ActingUser?>(tokens => tokens.ValidateAsync(secret, now, None));

    private async Task<T> CallAsync<TService, T>(Func<TService, Task<T>> call) where TService : notnull
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }
}
