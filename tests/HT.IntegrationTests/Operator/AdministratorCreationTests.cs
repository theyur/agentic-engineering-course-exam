using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Operator;

[Collection(DatabaseCollection.Name)]
public sealed class AdministratorCreationTests(DatabaseFixture database)
{
    [Fact]
    public async Task A_created_administrator_signs_in_with_the_administrator_role()
    {
        var created = await CreateAdministratorAsync("it.first.admin@example.com", "curator2026");

        Assert.Equal(AdministratorCreationOutcome.Created, created.Outcome);
        var signIn = await SignInAsync("it.first.admin@example.com", "curator2026");
        Assert.Equal(SignInOutcome.SignedIn, signIn.Outcome);
        Assert.Equal(Role.Administrator, signIn.ActingUser!.Role);
    }

    [Fact]
    public async Task A_second_run_changes_nothing_and_the_first_password_still_signs_in()
    {
        await CreateAdministratorAsync("it.second.admin@example.com", "curator2026");

        var second = await CreateAdministratorAsync("it.second.admin@example.com", "other2026");

        Assert.Equal(AdministratorCreationOutcome.AlreadyExists, second.Outcome);
        Assert.Equal(OperatorTexts.AdministratorAlreadyExists, second.Message);
        Assert.Equal(SignInOutcome.SignedIn, (await SignInAsync("it.second.admin@example.com", "curator2026")).Outcome);
        Assert.Equal(SignInOutcome.Failed, (await SignInAsync("it.second.admin@example.com", "other2026")).Outcome);
        Assert.Equal(1, await Sql.CountUsersAsync(database.ConnectionString, "it.second.admin@example.com"));
    }

    [Fact]
    public async Task A_new_email_adds_a_second_administrator_and_both_keep_the_role()
    {
        await CreateAdministratorAsync("it.ninth.admin@example.com", "curator2026");

        var tenth = await CreateAdministratorAsync("it.tenth.admin@example.com", "curator2026");

        Assert.Equal(AdministratorCreationOutcome.Created, tenth.Outcome);
        Assert.Equal("Administrator", (await Sql.ReadUserAsync(database.ConnectionString, "it.ninth.admin@example.com"))!["Role"]);
        Assert.Equal("Administrator", (await Sql.ReadUserAsync(database.ConnectionString, "it.tenth.admin@example.com"))!["Role"]);
    }

    [Fact]
    public async Task A_deactivated_registered_users_email_belongs_to_a_registered_user_and_nothing_changes()
    {
        // Slice 11 (specs/012 plan "Spec discrepancies" 6): a deactivated account is still a registered user.
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it.deact.admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it.deact.user@example.com");
        await using (var scope = database.CreateScope())
        {
            var deactivated = await scope.ServiceProvider.GetRequiredService<AccountAdministrationService>()
                .DeactivateAsync(admin, user.AccountId!.Value, "Spam display name x7", CancellationToken.None);
            Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        }

        var before = await Sql.ReadUserAsync(database.ConnectionString, "it.deact.user@example.com");

        var created = await CreateAdministratorAsync("it.deact.user@example.com", "curator2026");

        Assert.Equal(AdministratorCreationOutcome.BelongsToRegisteredUser, created.Outcome);
        Assert.Equal("email belongs to a registered user", created.Message);
        var after = await Sql.ReadUserAsync(database.ConnectionString, "it.deact.user@example.com");
        Assert.Equal(before!.OrderBy(c => c.Key, StringComparer.Ordinal), after!.OrderBy(c => c.Key, StringComparer.Ordinal));
        Assert.Equal(1, await Sql.CountUsersAsync(database.ConnectionString, "it.deact.user@example.com"));
    }

    private async Task<AdministratorCreationResult> CreateAdministratorAsync(string email, string password)
    {
        await using var scope = database.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<OperatorService>()
            .CreateAdministratorAsync(email, password, CancellationToken.None);
    }

    private async Task<SignInResult> SignInAsync(string email, string password)
    {
        await using var scope = database.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AccountService>()
            .SignInAsync(email, password, CancellationToken.None);
    }
}
