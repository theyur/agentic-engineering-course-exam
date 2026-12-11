using System.Text.Json;
using HT.Application.Administration;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Goals.GoalSamples;

namespace HT.IntegrationTests.Mcp;

[Collection(DatabaseCollection.Name)]
public sealed class McpPersonalReadPrivacyTests(DatabaseFixture database)
{
    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task Personal_reads_keep_names_and_amounts_and_omit_notes_and_reasons()
    {
        const string note = "mcp private record note";
        const string excusal = "mcp private excusal reason";
        const string pause = "mcp private pause reason";
        var at = database.Clock.GetUtcNow();
        var today = DateOnly.FromDateTime(at.UtcDateTime);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var habitName = $"It-Mcpp walking {suffix}";
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, $"it-mcpp-{suffix}@example.com");
        var other = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, $"it-mcpp-peer-{suffix}@example.com");
        var administrator = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, $"it-mcpp-admin-{suffix}@example.com");
        var habit = await CustomHabitAsync(database.Services, user.AccountId!.Value, habitName);
        await using var scope = database.CreateScope();
        var provider = scope.ServiceProvider;
        var created = await provider.GetRequiredService<GoalService>().CreateAsync(user, new GoalInput
        {
            Habit = new GoalHabit(habit, HabitKind.Custom), StartDate = today, Name = "My walk",
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Duration, Amount = 10,
                DurationUnit = DurationUnit.Minutes, ScheduleKind = ScheduleKind.FixedDays,
                Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
            },
        }, None);
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        var goal = created.GoalId!.Value;
        var recording = provider.GetRequiredService<RecordingService>();
        var excusals = provider.GetRequiredService<ExcusalService>();
        var pauses = provider.GetRequiredService<PauseService>();
        await using var extra = database.CreateScope();
        var position = extra.ServiceProvider.GetRequiredService<McpEvaluationReads>();
        var current = provider.GetRequiredService<McpCurrentGoalReads>();
        Assert.Equal(RecordWriteOutcome.Recorded, (await recording.RecordAsync(user, goal, today, new RecordInput { Amount = 11, Note = note }, None)).Outcome);
        Assert.Equal(PauseOutcome.Paused, (await pauses.PauseAsync(user, goal, today.AddDays(2), today.AddDays(2), pause, None)).Outcome);
        var range = new McpEvaluationScope(McpScopeKind.Goal, goal, null);
        var row = new McpEvaluationScope(McpScopeKind.Goal, new GoalId(Guid.NewGuid()), null);
        var results = await position.ListAsync(user, range, today, today.AddDays(2), null, at, None);
        var payload = JsonSerializer.Serialize(results);
        Assert.Contains(habitName, payload);
        Assert.Contains("My walk", payload);
        Assert.DoesNotContain(note, payload);
        Assert.DoesNotContain(pause, payload);
        Assert.Equal(11, results.Value![0].Progress.Value);
        Assert.Equal(EvaluationState.Paused, results.Value![^1].State);
        var currentResult = Assert.Single((await current.ListAsync(user, at, None)).Value!);
        Assert.Equal(("My walk", habitName), (currentResult.OwnGoalName, currentResult.HabitName));
        Assert.Equal(11, currentResult.CurrentResult!.Progress.Value);
        Assert.DoesNotContain(note, JsonSerializer.Serialize(currentResult));

        var nonexistent = await position.ListAsync(other, row, today, today, null, at, None);
        var foreign = await position.ListAsync(other, range, today, today, null, at, None);
        Assert.Equal(McpReadOutcome.NotFound, foreign.Outcome);
        Assert.Equal("This goal does not exist.", foreign.Message);
        Assert.Equal(nonexistent, foreign);
        Assert.Empty((await current.ListAsync(other, at, None)).Value!);
        await AssertRefusedAsync(ActingUser.Anonymous, McpReadOutcome.NotSignedIn);
        await AssertRefusedAsync(administrator, McpReadOutcome.NotForAdministrators);

        Assert.Contains(note, JsonSerializer.Serialize(await recording.GetHistoryAsync(user, goal, today, today, None)));
        Assert.Contains(pause, JsonSerializer.Serialize(await pauses.GetPausesAsync(user, goal, None)));
        var secondGoal = await provider.GetRequiredService<GoalService>().CreateAsync(user, new GoalInput
        {
            Habit = new GoalHabit(habit, HabitKind.Custom), StartDate = today, Name = "Excused walk",
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                Days = new HashSet<DayOfWeek> { today.DayOfWeek },
            },
        }, None);
        var excusedGoal = secondGoal.GoalId!.Value;
        Assert.Equal(ExcuseOutcome.Excused, (await excusals.ExcuseAsync(user, excusedGoal, today, excusal, None)).Outcome);
        var exempt = await position.ListAsync(user, new McpEvaluationScope(McpScopeKind.Goal, excusedGoal, null), today, today, null, at, None);
        Assert.Equal(EvaluationState.Excused, Assert.Single(exempt.Value!).State);
        Assert.DoesNotContain(excusal, JsonSerializer.Serialize(exempt));
        Assert.Contains(excusal, JsonSerializer.Serialize(await recording.GetHistoryAsync(user, excusedGoal, today, today, None)));

        var currentResults = JsonSerializer.Serialize(await current.ListAsync(user, at, None));
        Assert.DoesNotContain(note, currentResults);
        Assert.DoesNotContain(excusal, currentResults);
        Assert.DoesNotContain(pause, currentResults);

        var deactivated = await extra.ServiceProvider.GetRequiredService<AccountAdministrationService>()
            .DeactivateAsync(administrator, user.AccountId.Value, "Test deactivation", None);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        await AssertRefusedAsync(user, McpReadOutcome.Deactivated);

        async Task AssertRefusedAsync(ActingUser actor, McpReadOutcome outcome)
        {
            var goals = await current.ListAsync(actor, at, None);
            Assert.Equal(outcome, goals.Outcome);
            Assert.Null(goals.Value);
            var evaluation = await position.ListAsync(actor, range, today, today, null, at, None);
            Assert.Equal(outcome, evaluation.Outcome);
            Assert.Null(evaluation.Value);
        }
    }
}
