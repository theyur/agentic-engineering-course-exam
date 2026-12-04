using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// HP-010 and research R-04 on SQL Server: two suggestions of one custom habit started together leave exactly one
/// waiting suggestion and refuse the other, and a suggestion racing the habit's delete never leaves a waiting row
/// behind, with or without its habit reference. Each round uses a fresh prefixed habit; the database is shared, so the
/// checks read only this test's account's rows.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestRaceTests(DatabaseFixture database)
{
    private const int Rounds = 20;

    private async Task<T> RunAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private Task<SuggestResult> SuggestAsync(ActingUser user, HabitId habit, string message) =>
        RunAsync(s => s.GetRequiredService<HabitSuggestionService>().SuggestAsync(user, habit, message, CancellationToken.None));

    private Task<CustomHabitDeleteResult> DeleteAsync(ActingUser user, HabitId habit) =>
        RunAsync(s => s.GetRequiredService<CustomHabitService>().DeleteAsync(user, habit, CancellationToken.None));

    private async Task<HabitId> HabitAsync(ActingUser user, string name)
    {
        var input = new HabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        var created = await RunAsync(s => s.GetRequiredService<CustomHabitService>().CreateAsync(user, input, CancellationToken.None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    private async Task<int> CountAsync(string sql, params (string Name, object Value)[] parameters) =>
        Convert.ToInt32(await Sql.ScalarAsync(database.ConnectionString, sql, parameters), System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task HP010_two_suggestions_of_one_habit_started_together_leave_one_waiting_and_refuse_the_other()
    {
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-sr-twice@example.com");
        var owner = user.AccountId!.Value.Value;

        for (var i = 0; i < Rounds; i++)
        {
            var habit = await HabitAsync(user, $"It-Sr Twice {i}");

            var results = await Task.WhenAll(
                Task.Run(() => SuggestAsync(user, habit, "First.")),
                Task.Run(() => SuggestAsync(user, habit, "Second.")));

            Assert.Single(results, r => r.Outcome == SuggestOutcome.Sent);
            var refused = Assert.Single(results, r => r.Outcome == SuggestOutcome.AlreadyWaiting);
            Assert.Equal("This custom habit is already waiting for review.", refused.Message);
            Assert.Equal(1, await CountAsync(
                "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [OwnerId] = @owner AND [CustomHabitId] = @habit AND [State] = 'Waiting'",
                ("@owner", owner), ("@habit", habit.Value)));
        }
    }

    [Fact]
    public async Task R04_a_suggestion_racing_the_habits_delete_never_leaves_a_waiting_row_behind()
    {
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-sr-delete@example.com");
        var owner = user.AccountId!.Value.Value;

        for (var i = 0; i < Rounds; i++)
        {
            var habit = await HabitAsync(user, $"It-Sr Delete {i}");

            var suggested = Task.Run(() => SuggestAsync(user, habit, "Racing."));
            var deleted = Task.Run(() => DeleteAsync(user, habit));
            await Task.WhenAll(suggested, deleted);

            // Either the suggestion came first and the delete removed it, or the delete came first and the suggestion
            // found no habit; the delete always succeeds, as no goal uses the habit.
            var pair = ((await suggested).Outcome, (await deleted).Outcome);
            Assert.True(
                pair == (SuggestOutcome.Sent, CustomHabitDeleteOutcome.Deleted)
                || pair == (SuggestOutcome.NotFound, CustomHabitDeleteOutcome.Deleted),
                $"Unexpected outcomes: {pair}.");
            Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CustomHabits] WHERE [Id] = @habit", ("@habit", habit.Value)));
            Assert.Equal(0, await CountAsync(
                "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [OwnerId] = @owner AND [State] = 'Waiting'", ("@owner", owner)));
        }

        Assert.Equal(0, await CountAsync(
            "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [OwnerId] = @owner AND [State] = 'Waiting' AND [CustomHabitId] IS NULL",
            ("@owner", owner)));
    }
}
