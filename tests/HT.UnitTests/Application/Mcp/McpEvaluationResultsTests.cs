using HT.Application.Mcp;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Time;
using HT.UnitTests.Application.Goals;
using HT.UnitTests.Application.Reports;
using HT.UnitTests.Domain.Goals;

namespace HT.UnitTests.Application.Mcp;

public sealed class McpEvaluationResultsTests
{
    private static readonly DateOnly Start = new(2026, 1, 5);
    private static readonly DateTimeOffset Now = new(2026, 1, 7, 13, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Unsupported_state_returns_validation_failure_from_application()
    {
        var world = new ReportWorld();
        var goal = await world.CreateGoalAsync(GoalSamples.YesNoDays(HT.Domain.Habits.BuildOrReduce.Build, GoalSamples.Weekdays), Start, world.Clock.GetUtcNow());
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);
        var result = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            Start, Start, (EvaluationState)99, Now, CancellationToken.None);

        Assert.Equal(McpReadOutcome.Invalid, result.Outcome);
        Assert.Equal("Choose a valid evaluation state.", result.Message);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task Grace_end_disappears_when_a_pending_commitment_becomes_missed()
    {
        var world = new ReportWorld();
        var goal = await world.CreateGoalAsync(GoalSamples.YesNoDays(HT.Domain.Habits.BuildOrReduce.Build, GoalSamples.Weekdays), Start, world.Clock.GetUtcNow());
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);
        var scope = new McpEvaluationScope(McpScopeKind.Goal, goal, null);
        var cutoff = new DateTimeOffset(2026, 1, 8, 0, 0, 0, TimeSpan.Zero);

        var before = await reads.ListAsync(world.User, scope, Start, Start, null, cutoff.AddTicks(-1), CancellationToken.None);
        var after = await reads.ListAsync(world.User, scope, Start, Start, null, cutoff, CancellationToken.None);

        var pending = Assert.Single(before.Value!);
        Assert.Equal(EvaluationState.Pending, pending.State);
        Assert.Equal(cutoff, pending.GraceEndsAt);
        var missed = Assert.Single(after.Value!);
        Assert.Equal(EvaluationState.Missed, missed.State);
        Assert.Null(missed.GraceEndsAt);
    }

    [Theory]
    [InlineData(3, McpReadOutcome.Found)]
    [InlineData(2, McpReadOutcome.Invalid)]
    [InlineData(0, McpReadOutcome.Invalid)]
    public async Task Daily_results_require_representable_end_and_grace_instants(int daysBeforeMaximum, McpReadOutcome outcome)
    {
        var world = new ReportWorld();
        var date = DateOnly.MaxValue.AddDays(-daysBeforeMaximum);
        var goal = world.AddGoal(world.User, GoalSamples.OnDays(date.DayOfWeek), (date, NamedTimeZone.Utc));
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            date, date, null, Now, CancellationToken.None);

        Assert.Equal(outcome, result.Outcome);
        if (outcome == McpReadOutcome.Found)
        {
            Assert.Equal(date, Assert.Single(result.Value!).FirstDate);
        }
        else
        {
            Assert.Equal("Choose a range of 1 to 366 days.", result.Message);
            Assert.Null(result.Value);
        }
    }

    [Fact]
    public async Task Weekly_overlap_at_the_maximum_date_fails_if_the_whole_week_cannot_be_represented()
    {
        var world = new ReportWorld();
        var last = DateOnly.MaxValue;
        var monday = last.AddDays(-((int)last.DayOfWeek + 6) % 7);
        var goal = world.AddGoal(world.User, GoalSamples.PerWeek(), (monday, NamedTimeZone.Utc));
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            last, last, null, Now, CancellationToken.None);

        Assert.Equal(McpReadOutcome.Invalid, result.Outcome);
        Assert.Equal("Choose a range of 1 to 366 days.", result.Message);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task An_unscheduled_date_at_the_calendar_limit_returns_an_empty_success()
    {
        var world = new ReportWorld();
        var last = DateOnly.MaxValue;
        var prior = last.AddDays(-1);
        var goal = world.AddGoal(world.User, GoalSamples.OnDays(prior.DayOfWeek), (prior, NamedTimeZone.Utc));
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            last, last, null, Now, CancellationToken.None);

        Assert.Equal(McpReadOutcome.Found, result.Outcome);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task Scope_selects_attempts_before_filtering_and_leaves_gaps_empty()
    {
        var created = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero);
        var world = new AttemptWorld(created);
        var target = GoalSamples.YesNoDays(BuildOrReduce.Build, GoalSamples.AllDays);
        var restart = Start.AddDays(3);
        var earlier = await world.CreateNamedGoalAsync("Reading", target, Start, created);
        world.At(created.AddDays(1));
        await world.EndAsync(earlier);
        await world.StartAttemptAsync(earlier, target, restart);
        var zeta = await world.CreateNamedGoalAsync("Zeta", target, restart, world.Clock.GetUtcNow());
        var alpha = await world.CreateNamedGoalAsync("Alpha", target, restart, world.Clock.GetUtcNow());
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);

        Task<McpReadResult<IReadOnlyList<McpEvaluationResult>>> ListAsync(McpEvaluationScope scope, EvaluationState? state = null) =>
            reads.ListAsync(world.User, scope, Start, restart, state, Now, CancellationToken.None);

        var own = new McpEvaluationScope(McpScopeKind.OwnGoals, null, null);
        var all = await ListAsync(own);
        Assert.Equal(new[] { (earlier, 1, Start), (alpha, 1, restart), (earlier, 2, restart), (zeta, 1, restart) },
            all.Value!.Select(entry => (entry.GoalId, entry.AttemptNumber, entry.FirstDate)));
        var pending = Assert.Single((await ListAsync(own, EvaluationState.Pending)).Value!);
        Assert.Equal((earlier, 1, Start), (pending.GoalId, pending.AttemptNumber, pending.FirstDate));

        var latest = Assert.Single((await ListAsync(new(McpScopeKind.Goal, earlier, null))).Value!);
        Assert.Equal((2, restart), (latest.AttemptNumber, latest.FirstDate));
        var selected = Assert.Single((await ListAsync(new(McpScopeKind.Attempt, earlier, 1))).Value!);
        Assert.Equal(pending, selected);
        var absent = await ListAsync(new(McpScopeKind.Attempt, earlier, 3));
        Assert.Equal(McpReadOutcome.AttemptNotFound, absent.Outcome);
        Assert.Equal("This attempt does not exist.", absent.Message);
    }

    [Fact]
    public async Task Weekly_window_reuses_the_historical_zone_and_includes_a_whole_overlapping_week()
    {
        var world = new ReportWorld();
        var target = GoalSamples.PerWeek();
        var secondWeek = Start.AddDays(7);
        var goal = world.AddGoal(world.User, target, (Start, NamedTimeZone.Utc), (secondWeek, GoalSamples.Zone("Asia/Tokyo")));
        foreach (var day in new[] { Start, Start.AddDays(2), Start.AddDays(6) })
        {
            world.SeedAnswer(goal, day, HT.Domain.Records.YesNoAnswer.Yes);
        }

        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);
        var window = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            Start.AddDays(6), secondWeek, null, Now.AddDays(15), CancellationToken.None);

        Assert.Collection(window.Value!,
            first =>
            {
                Assert.Equal((Start, Start.AddDays(6)), (first.FirstDate, first.LastDate));
                Assert.Equal(EvaluationState.Met, first.State);
                Assert.Equal(3, first.Progress.Value);
            },
            second =>
            {
                Assert.Equal((secondWeek, secondWeek.AddDays(6)), (second.FirstDate, second.LastDate));
                Assert.Equal(new DateTimeOffset(2026, 1, 11, 15, 0, 0, TimeSpan.Zero), second.StartsAt);
            });
    }

    [Fact]
    public async Task Zone_offset_underflow_returns_validation_failure()
    {
        var world = new ReportWorld();
        var first = DateOnly.MinValue;
        var goal = world.AddGoal(world.User, GoalSamples.OnDays(first.DayOfWeek), (first, GoalSamples.Zone("Asia/Tokyo")));
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.ListAsync(world.User, new McpEvaluationScope(McpScopeKind.Goal, goal, null),
            first, first, null, Now, CancellationToken.None);

        Assert.Equal(McpReadOutcome.Invalid, result.Outcome);
        Assert.Equal("Choose a range of 1 to 366 days.", result.Message);
    }

    [Fact]
    public async Task Valid_window_of_366_dates_succeeds_and_larger_or_reversed_windows_fail()
    {
        var world = new ReportWorld();
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);
        var own = new McpEvaluationScope(McpScopeKind.OwnGoals, null, null);

        Assert.Empty((await reads.ListAsync(world.User, own, Start, Start.AddDays(365), null, Now, CancellationToken.None)).Value!);
        Assert.Equal(McpReadOutcome.Invalid,
            (await reads.ListAsync(world.User, own, Start, Start.AddDays(366), null, Now, CancellationToken.None)).Outcome);
        Assert.Equal(McpReadOutcome.Invalid,
            (await reads.ListAsync(world.User, own, Start.AddDays(1), Start, null, Now, CancellationToken.None)).Outcome);
    }

    [Fact]
    public async Task Each_defined_state_filter_returns_only_matching_entries()
    {
        var world = new ReportWorld();
        var goal = await world.CreateGoalAsync(GoalSamples.CountDays(10, "pages", HT.Domain.Habits.BuildOrReduce.Build, GoalSamples.AllDays),
            Start, world.Clock.GetUtcNow());
        world.SeedAmount(goal, Start, 10);
        world.SeedAmount(goal, Start.AddDays(1), 5);
        world.Records.SeedExcusal(goal, Start.AddDays(2));
        world.Records.SeedPause(goal, Start.AddDays(3), Start.AddDays(3));
        var reads = new McpEvaluationReads(world.Goals, world.Records, world.Accounts);
        var scope = new McpEvaluationScope(McpScopeKind.Goal, goal, null);
        var now = new DateTimeOffset(2026, 1, 12, 12, 0, 0, TimeSpan.Zero);

        var unfiltered = await reads.ListAsync(world.User, scope, Start, Start.AddDays(8), null, now, CancellationToken.None);
        Assert.Equal(Enum.GetValues<EvaluationState>(), unfiltered.Value!.Select(item => item.State).Distinct().Order());

        foreach (var state in Enum.GetValues<EvaluationState>())
        {
            var filtered = await reads.ListAsync(world.User, scope, Start, Start.AddDays(8), state, now, CancellationToken.None);
            Assert.Equal(unfiltered.Value!.Where(item => item.State == state), filtered.Value!);
        }
    }
}
