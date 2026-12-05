using HT.Application.Accounts;
using HT.Application.Administration;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Administration;

/// <summary>
/// HP-010 and research R-14 on SQL Server: deactivating with a reason, every refusal that takes one, listing and
/// reactivating run with every log entry captured at Trace (<see cref="LogCapture"/>), and no captured message or
/// exception text holds the reason. The test builds its own provider over the fixture's connection string with the
/// capture as its only logger. <c>HT-IT</c> is shared, so emails start with "it-al-".
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class AdministrationLogTests(DatabaseFixture database)
{
    private const string Reason = "Spam display name x7";

    private static CancellationToken None => CancellationToken.None;

    private static async Task<T> WithAsync<T>(IServiceProvider services, Func<AccountAdministrationService, Task<T>> call)
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<AccountAdministrationService>());
    }

    [Fact]
    public async Task HP_010_no_log_line_of_deactivating_or_reactivating_holds_the_reason()
    {
        var capture = new LogCapture();
        await using var services = capture.BuildServices(database.ConnectionString);
        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, "it-al-admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, "it-al-user@example.com");
        var id = user.AccountId!.Value;

        var refusedByUser = await WithAsync(services, s => s.DeactivateAsync(user, id, Reason, None));
        var deactivated = await WithAsync(services, s => s.DeactivateAsync(admin, id, Reason, None));
        var again = await WithAsync(services, s => s.DeactivateAsync(admin, id, Reason, None));
        var listed = await WithAsync(services, s => s.ListAsync(admin, AccountStateFilter.Deactivated, "it-al-user@", None));
        var reactivated = await WithAsync(services, s => s.ReactivateAsync(admin, id, None));

        Assert.Equal(AccountDeactivateOutcome.NotAdministrator, refusedByUser.Outcome);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        Assert.Equal(AccountDeactivateOutcome.AlreadyDeactivated, again.Outcome);
        Assert.Equal(Reason, Assert.Single(listed.Accounts).DeactivationReason);
        Assert.Equal(AccountReactivateOutcome.Reactivated, reactivated.Outcome);
        Assert.All(new[] { refusedByUser.Message, deactivated.Message, again.Message, reactivated.Message },
            text => Assert.DoesNotContain(Reason, text, StringComparison.OrdinalIgnoreCase));
        Assert.NotEmpty(capture.Entries);
        capture.AssertContainsNone(Reason);
    }
}
