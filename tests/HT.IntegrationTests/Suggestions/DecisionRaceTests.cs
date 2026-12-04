using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// HP-010 and research R-04 on SQL Server: two decisions on one waiting suggestion started together from two scopes
/// store exactly one decision and at most one catalog habit, and refuse the other with "This suggestion is not waiting
/// for review."; a decision racing the custom habit's delete leaves a decided row without its habit reference or no row
/// and no catalog habit, never a waiting row, and neither call throws (a deadlock, SQL error 1205, would surface as the
/// store's <see cref="InvalidOperationException"/> and fail the test). Each round uses a fresh prefixed habit and
/// catalog name; the database is shared, so the checks read only this test's rows.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class DecisionRaceTests(DatabaseFixture database)
{
    private const int Rounds = 20;
    private const string NotWaitingText = "This suggestion is not waiting for review.";

    public enum Decision
    {
        Approve,
        SaveAsDraft,
        Reject,
    }

    /// <summary>One decision's outcome: decided, or refused with its text.</summary>
    private sealed record Outcome(bool Decided, string? Message);

    private async Task<T> RunAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private async Task<int> CountAsync(string sql, params (string Name, object Value)[] parameters) =>
        Convert.ToInt32(await Sql.ScalarAsync(database.ConnectionString, sql, parameters), System.Globalization.CultureInfo.InvariantCulture);

    private async Task<HabitId> HabitAsync(ActingUser user, string name)
    {
        var input = new HabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        var created = await RunAsync(s => s.GetRequiredService<CustomHabitService>().CreateAsync(user, input, CancellationToken.None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    private async Task<HabitSuggestionId> SuggestAsync(ActingUser user, HabitId habit)
    {
        var sent = await RunAsync(s => s.GetRequiredService<HabitSuggestionService>().SuggestAsync(user, habit, null, CancellationToken.None));
        Assert.Equal(SuggestOutcome.Sent, sent.Outcome);
        return Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            "SELECT [Id] FROM [HabitSuggestions] WHERE [CustomHabitId] = @habit AND [State] = 'Waiting'", ("@habit", habit.Value))) is { } row
            ? new HabitSuggestionId((Guid)row["Id"]!)
            : throw new InvalidOperationException("No waiting suggestion.");
    }

    private static CatalogHabitInput Input(string name) => new()
    {
        Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet",
    };

    private Task<Outcome> DecideAsync(ActingUser admin, HabitSuggestionId id, Decision decision, string catalogName) =>
        RunAsync(async s =>
        {
            var review = s.GetRequiredService<SuggestionReviewService>();
            switch (decision)
            {
                case Decision.Reject:
                    var rejected = await review.RejectAsync(admin, id, "Racing.", CancellationToken.None);
                    return new Outcome(rejected.Outcome == SuggestionRejectOutcome.Rejected, rejected.Message);
                case Decision.SaveAsDraft:
                    var saved = await review.SaveAsDraftAsync(admin, id, Input(catalogName), CancellationToken.None);
                    return new Outcome(saved.Outcome == SuggestionDecisionOutcome.SavedAsDraft, saved.Message);
                default:
                    var approved = await review.ApproveAsync(admin, id, Input(catalogName), CancellationToken.None);
                    return new Outcome(approved.Outcome == SuggestionDecisionOutcome.Published, approved.Message);
            }
        });

    public static TheoryData<Decision, Decision, string> Pairs => new()
    {
        { Decision.Approve, Decision.Approve, "aa" },
        { Decision.Approve, Decision.Reject, "ar" },
        { Decision.SaveAsDraft, Decision.Approve, "da" },
    };

    [Theory]
    [MemberData(nameof(Pairs))]
    public async Task HP010_two_decisions_started_together_store_one_and_refuse_the_other(Decision first, Decision second, string tag)
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, $"it-dr-{tag}-admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, $"it-dr-{tag}@example.com");

        for (var i = 0; i < Rounds; i++)
        {
            var habit = await HabitAsync(user, $"It-Dr {tag} {i}");
            var id = await SuggestAsync(user, habit);
            var catalogName = $"It-Dr {tag} catalog {i}";

            var results = await Task.WhenAll(
                Task.Run(() => DecideAsync(admin, id, first, catalogName)),
                Task.Run(() => DecideAsync(admin, id, second, catalogName)));

            Assert.Single(results, r => r.Decided);
            Assert.Equal(NotWaitingText, Assert.Single(results, r => !r.Decided).Message);
            Assert.Equal(1, await CountAsync(
                "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Id] = @id AND [State] <> 'Waiting' AND [DecidedAt] IS NOT NULL", ("@id", id.Value)));
            Assert.True(await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] = @key", ("@key", HabitName.KeyOf(catalogName))) <= 1);
        }
    }

    [Fact]
    public async Task R04_a_decision_racing_the_custom_habits_delete_never_leaves_a_waiting_row_and_never_throws()
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it-dr-delete-admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-dr-delete@example.com");

        for (var i = 0; i < Rounds; i++)
        {
            var habit = await HabitAsync(user, $"It-Dr Delete {i}");
            var id = await SuggestAsync(user, habit);
            var catalogName = $"It-Dr Delete catalog {i}";

            var decided = Task.Run(() => DecideAsync(admin, id, Decision.Approve, catalogName));
            var deleted = Task.Run(() => RunAsync(s => s.GetRequiredService<CustomHabitService>().DeleteAsync(user, habit, CancellationToken.None)));
            await Task.WhenAll(decided, deleted);

            Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await deleted).Outcome);
            var rows = await Sql.QueryAsync(database.ConnectionString,
                "SELECT [State], [CustomHabitId] FROM [HabitSuggestions] WHERE [Id] = @id", ("@id", id.Value));
            var catalog = await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] = @key", ("@key", HabitName.KeyOf(catalogName)));
            if ((await decided).Decided)
            {
                // The decision came first: the delete kept the decided row and cleared its habit reference.
                var row = Assert.Single(rows);
                Assert.Equal("Published", row["State"]);
                Assert.Null(row["CustomHabitId"]);
                Assert.Equal(1, catalog);
            }
            else
            {
                // The delete came first and removed the waiting suggestion; the decision found nothing waiting.
                Assert.Equal(NotWaitingText, (await decided).Message);
                Assert.Empty(rows);
                Assert.Equal(0, catalog);
            }
        }

        Assert.Equal(0, await CountAsync(
            "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [OwnerId] = @owner AND [State] = 'Waiting'", ("@owner", user.AccountId!.Value.Value)));
    }
}
