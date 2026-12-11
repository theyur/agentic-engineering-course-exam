using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Reports;
using HT.UnitTests.Application.Goals;
using HT.UnitTests.Application.Reports;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Mcp;

public sealed class McpAttemptReadsTests
{
    [Fact]
    public async Task Ended_history_and_attempt_list_use_the_same_earlier_attempt_figures()
    {
        var world = new AttemptWorld();
        var arranged = await EndedGoalsArrangement.MakeAsync(world);
        var reads = new McpAttemptReads(world.Goals, world.Records, world.Accounts);
        world.SeedAmount(arranged.Sugar, EndedGoalsArrangement.Mon16, 1);
        world.SeedAmount(arranged.Sugar, EndedGoalsArrangement.Mon16.AddDays(1), 3);
        var now = EndedGoalsArrangement.Mon16At12.AddDays(4);

        var history = await reads.ListHistoryAsync(world.User, now, CancellationToken.None);
        var attempts = await reads.ListAttemptsAsync(world.User, arranged.Sugar, now, CancellationToken.None);

        var ended = Assert.Single(history.Value!, item => item.GoalId == arranged.Sugar);
        Assert.False(ended.IsLatest);
        Assert.Equal("sweet", ended.CountUnit);
        Assert.Equal(new McpConsistency(12, 12, 100), ended.Figures.Consistency);
        Assert.Equal(new McpStreaks(12, 12, StreakUnit.Days), ended.Figures.Streaks);
        Assert.Equal((EndedGoalsArrangement.Mon2, EndedGoalsArrangement.Fri13, EndedGoalsArrangement.Sat14),
            (ended.StartDate, ended.LastDate, ended.EndingDate));
        Assert.Equal(EndedGoalsArrangement.SugarName, ended.AttemptName);
        Assert.Equal(new[] { arranged.Meditation, arranged.Sugar }, history.Value!.Select(item => item.GoalId));
        Assert.True(Assert.Single(history.Value!, item => item.GoalId == arranged.Meditation).IsLatest);
        Assert.Collection(attempts.Value!,
            latest =>
            {
                Assert.True(latest.IsLatest);
                Assert.Null(latest.EndingDate);
                Assert.Equal(new McpConsistency(1, 2, 50), latest.Figures.Consistency);
                Assert.Equal(new McpStreaks(0, 1, StreakUnit.Days), latest.Figures.Streaks);
            },
            earlier =>
            {
                Assert.False(earlier.IsLatest);
                Assert.Equal(ended.AttemptName, earlier.AttemptName);
                Assert.Equal(ended.Figures, earlier.Figures);
            });
        Assert.DoesNotContain(EndedGoalsArrangement.SugarNote, System.Text.Json.JsonSerializer.Serialize(history));
    }

    [Fact]
    public async Task An_ended_goal_that_never_began_uses_its_first_version_unit_and_has_no_final_results()
    {
        var world = new AttemptWorld();
        var start = new DateOnly(2026, 11, 9);
        var created = new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
        var goal = await world.CreateNamedGoalAsync("Reading goal", HT.UnitTests.Domain.Goals.GoalSamples.CountDays(
            10, "pages", HT.Domain.Habits.BuildOrReduce.Build, DayOfWeek.Monday), start, created);
        world.At(created.AddDays(2));
        await world.EndAsync(goal);
        var reads = new McpAttemptReads(world.Goals, world.Records, world.Accounts);

        var history = await reads.ListHistoryAsync(world.User, created.AddDays(3), CancellationToken.None);

        var ended = Assert.Single(history.Value!);
        Assert.True(ended.IsLatest);
        Assert.Equal("Reading goal", ended.AttemptName);
        Assert.Equal("pages", ended.CountUnit);
        Assert.Equal(new McpConsistency(0, 0, null), ended.Figures.Consistency);
        Assert.Equal(new McpStreaks(0, 0, StreakUnit.Commitments), ended.Figures.Streaks);
        var attempt = Assert.Single((await reads.ListAttemptsAsync(world.User, goal, created.AddDays(3), CancellationToken.None)).Value!);
        Assert.Equal(ended.Figures, attempt.Figures);
    }

    [Fact]
    public async Task Both_lists_use_the_retained_target_for_each_attempts_display_name()
    {
        var world = new AttemptWorld();
        var start = EndedGoalsArrangement.Mon2;
        var at = EndedGoalsArrangement.Created;
        var goal = await world.CreateGoalAsync(CountDays(10, "pages", BuildOrReduce.Build, AllDays), start, at);
        await world.ChangeSettingsAsync(goal, CountDays(2, "chapters", BuildOrReduce.Build, AllDays));
        world.At(at.AddDays(2));
        await world.EndAsync(goal);
        await world.StartAttemptAsync(goal, CountDays(5, "stories", BuildOrReduce.Build, AllDays), start.AddDays(3));
        var reads = new McpAttemptReads(world.Goals, world.Records, world.Accounts);
        var now = at.AddDays(4);

        var ended = Assert.Single((await reads.ListHistoryAsync(world.User, now, CancellationToken.None)).Value!);
        Assert.Equal("chapters", ended.CountUnit);
        Assert.Null(ended.OwnGoalName);
        Assert.Equal("Reading", ended.HabitName);
        Assert.Contains("2 chapters", ended.AttemptName, StringComparison.Ordinal);
        Assert.Collection((await reads.ListAttemptsAsync(world.User, goal, now, CancellationToken.None)).Value!,
            latest => Assert.Contains("5 stories", latest.AttemptName, StringComparison.Ordinal),
            earlier => Assert.Equal(ended.AttemptName, earlier.AttemptName));
    }

    [Fact]
    public async Task History_never_exposes_a_foreign_goal_and_both_reads_refuse_ineligible_accounts()
    {
        var world = new AttemptWorld();
        var arranged = await EndedGoalsArrangement.MakeAsync(world);
        var reads = new McpAttemptReads(world.Goals, world.Records, world.Accounts);
        var now = EndedGoalsArrangement.Mon16At12;
        var none = CancellationToken.None;

        Assert.Empty((await reads.ListHistoryAsync(world.OtherUser, now, none)).Value!);
        var foreign = await reads.ListAttemptsAsync(world.OtherUser, arranged.Sugar, now, none);
        var absent = await reads.ListAttemptsAsync(world.OtherUser, new GoalId(Guid.NewGuid()), now, none);
        Assert.Equal(McpReadOutcome.NotFound, foreign.Outcome);
        Assert.Equal("This goal does not exist.", foreign.Message);
        Assert.Equal(absent, foreign);

        world.Accounts.Deactivate(world.User.AccountId!.Value, now, "Test deactivation");
        foreach (var (actor, outcome) in new[]
        {
            (ActingUser.Anonymous, McpReadOutcome.NotSignedIn),
            (world.Administrator, McpReadOutcome.NotForAdministrators),
            (world.User, McpReadOutcome.Deactivated),
        })
        {
            var history = await reads.ListHistoryAsync(actor, now, none);
            var attempts = await reads.ListAttemptsAsync(actor, arranged.Sugar, now, none);
            Assert.Equal(outcome, history.Outcome);
            Assert.Equal(outcome, attempts.Outcome);
            Assert.Null(history.Value);
            Assert.Null(attempts.Value);
        }
    }
}
