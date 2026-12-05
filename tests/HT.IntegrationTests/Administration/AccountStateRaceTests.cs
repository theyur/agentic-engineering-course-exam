using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Domain.Accounts;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Administration;

/// <summary>
/// The spec's edge cases and research R-02 on SQL Server: two deactivations of one account started together from two
/// scopes give one "Account deactivated." and one "This account is already deactivated."; two reactivations likewise;
/// the owner's password change started together with a deactivation never throws and never leaves the account active:
/// either the change applied (before the deactivation, or after it without undoing it) or it is refused as
/// <see cref="PasswordChangeOutcome.Deactivated"/>. Each race runs 20 times. <c>HT-IT</c> is shared, so emails start with
/// "it-ar-"; the fixture's clock is never set.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class AccountStateRaceTests(DatabaseFixture database)
{
    private const int Rounds = 20;
    private const string Reason = "Spam display name x7";

    private static CancellationToken None => CancellationToken.None;

    private async Task<T> RunAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private Task<AccountDeactivateResult> DeactivateAsync(ActingUser admin, AccountId account) =>
        RunAsync<AccountAdministrationService, AccountDeactivateResult>(s => s.DeactivateAsync(admin, account, Reason, None));

    private Task<AccountReactivateResult> ReactivateAsync(ActingUser admin, AccountId account) =>
        RunAsync<AccountAdministrationService, AccountReactivateResult>(s => s.ReactivateAsync(admin, account, None));

    private async Task<bool> IsDeactivatedAsync(string email) =>
        (await Sql.ReadUserAsync(database.ConnectionString, email))!["DeactivatedAt"] is not null;

    [Fact]
    public async Task Two_deactivations_give_one_success_and_one_already_deactivated_and_two_reactivations_likewise()
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it-ar-admin1@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-ar-twice@example.com");
        var id = user.AccountId!.Value;

        for (var i = 0; i < Rounds; i++)
        {
            var deactivations = await Task.WhenAll(
                Task.Run(() => DeactivateAsync(admin, id)),
                Task.Run(() => DeactivateAsync(admin, id)));

            Assert.Single(deactivations, r => r.Outcome == AccountDeactivateOutcome.AccountDeactivated);
            Assert.Equal("This account is already deactivated.",
                Assert.Single(deactivations, r => r.Outcome == AccountDeactivateOutcome.AlreadyDeactivated).Message);
            Assert.True(await IsDeactivatedAsync("it-ar-twice@example.com"));

            var reactivations = await Task.WhenAll(
                Task.Run(() => ReactivateAsync(admin, id)),
                Task.Run(() => ReactivateAsync(admin, id)));

            Assert.Single(reactivations, r => r.Outcome == AccountReactivateOutcome.Reactivated);
            Assert.Equal("This account is already active.",
                Assert.Single(reactivations, r => r.Outcome == AccountReactivateOutcome.AlreadyActive).Message);
            Assert.False(await IsDeactivatedAsync("it-ar-twice@example.com"));
        }
    }

    [Fact]
    public async Task A_password_change_racing_a_deactivation_never_throws_and_never_leaves_the_account_active()
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it-ar-admin2@example.com");

        for (var i = 0; i < Rounds; i++)
        {
            var email = $"it-ar-pw-{i}@example.com";
            var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);
            var id = user.AccountId!.Value;
            var newPassword = $"running{i}x";

            var changed = Task.Run(() => RunAsync<AccountService, PasswordChangeResult>(s =>
                s.ChangePasswordAsync(user, HabitAccounts.Password, newPassword, None)));
            var deactivated = Task.Run(() => DeactivateAsync(admin, id));
            await Task.WhenAll(changed, deactivated);

            Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, (await deactivated).Outcome);
            Assert.True(await IsDeactivatedAsync(email));
            var change = await changed;
            Assert.Contains(change.Outcome, new[] { PasswordChangeOutcome.Changed, PasswordChangeOutcome.Deactivated });
            var stored = await RunAsync<IAccountStore, PasswordVersion?>(s =>
                s.CheckPasswordAsync(id, change.Outcome == PasswordChangeOutcome.Changed ? newPassword : HabitAccounts.Password, None));
            Assert.NotNull(stored);
            if (change.Outcome == PasswordChangeOutcome.Deactivated)
            {
                Assert.Equal("This account is deactivated.", change.Message);
            }

            await Sql.DeleteUserAsync(database.ConnectionString, email);
        }
    }
}
