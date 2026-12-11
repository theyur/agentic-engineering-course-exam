using HT.Application.Mcp;
using HT.Domain.Evaluation;
using HT.Domain.Habits;
using HT.Domain.Reports;
using HT.UnitTests.Application.Goals;
using HT.UnitTests.Application.Reports;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Mcp;

public sealed class McpCurrentGoalsTests
{
    [Fact]
    public async Task Future_start_and_unscheduled_date_have_no_open_current_result()
    {
        var world = new ReportWorld();
        var monday = new DateOnly(2026, 1, 5);
        var now = new DateTimeOffset(2026, 1, 6, 0, 0, 0, TimeSpan.Zero);
        var goal = await world.CreateGoalAsync(YesNoDays(BuildOrReduce.Build, DayOfWeek.Monday), monday, world.Clock.GetUtcNow());
        var future = await world.CreateGoalAsync(YesNoDays(BuildOrReduce.Build, DayOfWeek.Monday), monday.AddDays(7), world.Clock.GetUtcNow());
        var reads = new McpCurrentGoalReads(world.Goals, world.Records, world.Accounts);

        var beforeClose = await reads.ListAsync(world.User, now.AddTicks(-1), CancellationToken.None);
        var open = Assert.Single(beforeClose.Value!, item => item.GoalId == goal).CurrentResult;
        Assert.NotNull(open);
        Assert.Equal(EvaluationState.Due, open.State);
        Assert.Equal(now, open.EndsAt);

        var result = await reads.ListAsync(world.User, now, CancellationToken.None);

        Assert.Contains(result.Value!, item => item.GoalId == future && item.CurrentResult is null);
        Assert.Contains(result.Value!, item => item.GoalId == goal && item.CurrentResult is null);
    }

    [Fact]
    public async Task Open_result_has_current_progress_but_no_record_note()
    {
        var world = new ReportWorld();
        var monday = new DateOnly(2026, 1, 5);
        var now = new DateTimeOffset(2026, 1, 5, 12, 0, 0, TimeSpan.Zero);
        var goal = await world.CreateNamedGoalAsync("Read fiction", DurationDays(15, DurationUnit.Minutes, BuildOrReduce.Build, DayOfWeek.Monday),
            monday, world.Clock.GetUtcNow());
        world.SeedAmount(goal, monday, 12);
        world.SeedNote(goal, monday, "private note sentinel");
        var reads = new McpCurrentGoalReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, now, CancellationToken.None);

        var currentGoal = Assert.Single(result.Value!);
        Assert.Equal("Read fiction", currentGoal.OwnGoalName);
        Assert.Equal("Reading", currentGoal.HabitName);
        var current = Assert.IsType<McpEvaluationResult>(currentGoal.CurrentResult);
        Assert.Equal(EvaluationState.Due, current.State);
        Assert.Equal((12, 15, "minutes"), (current.Progress.Value!.Value, current.Progress.Of, current.Progress.Unit));
        Assert.DoesNotContain("private note sentinel", System.Text.Json.JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task An_exempt_open_entry_retains_its_state_and_grace_remains_absent()
    {
        var world = new ReportWorld();
        var monday = new DateOnly(2026, 1, 5);
        var now = new DateTimeOffset(2026, 1, 5, 12, 0, 0, TimeSpan.Zero);
        var first = await world.CreateGoalAsync(YesNoDays(BuildOrReduce.Build, DayOfWeek.Monday), monday, world.Clock.GetUtcNow());
        var second = await world.CreateNamedGoalAsync("Second goal", YesNoDays(BuildOrReduce.Build, DayOfWeek.Monday), monday, world.Clock.GetUtcNow());
        world.Records.SeedExcusal(first, monday);
        world.Records.SeedPause(second, monday, monday);
        var reads = new McpCurrentGoalReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, now, CancellationToken.None);

        Assert.Equal(EvaluationState.Excused, Assert.Single(result.Value!, goal => goal.GoalId == first).CurrentResult!.State);
        Assert.Equal(EvaluationState.Paused, Assert.Single(result.Value!, goal => goal.GoalId == second).CurrentResult!.State);
        Assert.All(result.Value!, goal => Assert.Null(goal.CurrentResult!.GraceEndsAt));
    }

    [Fact]
    public async Task Ended_goals_are_excluded_and_current_goals_keep_their_report_figures()
    {
        var monday = new DateOnly(2026, 1, 5);
        var created = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero);
        var world = new AttemptWorld(created);
        var schedule = CountDays(10, "pages", BuildOrReduce.Build, DayOfWeek.Monday);
        var active = await world.CreateNamedGoalAsync("Read ten pages", schedule, monday, created);
        var ended = await world.CreateNamedGoalAsync("Old reading goal", schedule, monday, created);
        world.SeedAmount(active, monday, 10);
        world.At(created.AddDays(1));
        await world.EndAsync(ended);
        var reads = new McpCurrentGoalReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, created.AddDays(3), CancellationToken.None);

        Assert.Equal(McpReadOutcome.Found, result.Outcome);
        var goal = Assert.Single(result.Value!);
        Assert.Equal(active, goal.GoalId);
        Assert.Equal("pages", goal.Target.CountUnit);
        Assert.Equal(new McpConsistency(1, 1, 100), goal.Figures.Consistency);
        Assert.Equal(new McpStreaks(1, 1, StreakUnit.Commitments), goal.Figures.Streaks);
        Assert.Null(goal.CurrentResult);
    }

    [Fact]
    public async Task A_registered_user_with_no_goals_succeeds_and_wrong_audiences_are_refused()
    {
        var world = new ReportWorld();
        var reads = new McpCurrentGoalReads(world.Goals, world.Records, world.Accounts);
        var now = world.Clock.GetUtcNow();
        var none = CancellationToken.None;

        Assert.Empty((await reads.ListAsync(world.User, now, none)).Value!);
        Assert.Equal(McpReadOutcome.NotSignedIn, (await reads.ListAsync(HT.Domain.Accounts.ActingUser.Anonymous, now, none)).Outcome);
        Assert.Equal(McpReadOutcome.NotForAdministrators, (await reads.ListAsync(world.Administrator, now, none)).Outcome);
        world.Accounts.Deactivate(world.User.AccountId!.Value, now, "Account deactivated");
        Assert.Equal(McpReadOutcome.Deactivated, (await reads.ListAsync(world.User, now, none)).Outcome);
    }
}
