using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Reports;
using HT.UnitTests.Application.Goals;
using HT.UnitTests.Application.Reports;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Mcp;

public sealed class McpReportReadsTests
{
    [Fact]
    public async Task An_empty_report_has_the_required_recent_count_keys_and_no_reference_unit()
    {
        var world = new ReportWorld();
        var now = world.Clock.GetUtcNow();
        var start = new DateOnly(2026, 1, 5);
        var goal = await world.CreateGoalAsync(CountDays(10, "pages", BuildOrReduce.Build, AllDays), start, now);
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.GetAsync(world.User, goal, null, now, CancellationToken.None);

        Assert.Equal(McpReadOutcome.Found, result.Outcome);
        var report = result.Value!;
        Assert.Null(report.Trend.TargetUnit);
        Assert.Empty(report.Trend.Bars);
        Assert.Equal(new McpConsistency(0, 0, null), report.Figures.Consistency);
        Assert.Equal(
            [EvaluationState.Pending, EvaluationState.Met, EvaluationState.Failed, EvaluationState.Missed],
            report.RecentResults.Counts.Keys.Order());
        Assert.All(report.RecentResults.Counts.Values, value => Assert.Equal(0, value));
    }

    [Fact]
    public async Task A_count_unit_change_preserves_both_bars_and_uses_the_reference_bars_unit()
    {
        var world = new AttemptWorld();
        var monday = new DateOnly(2026, 11, 2);
        var created = new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
        var goal = await world.CreateGoalAsync(CountDays(10, "pages", BuildOrReduce.Build, AllDays), monday, created);
        world.SeedAmount(goal, monday, 12);
        Assert.Equal(monday.AddDays(1),
            await world.ChangeSettingsAsync(goal, CountDays(2, "chapters", BuildOrReduce.Build, AllDays)));
        world.SeedAmount(goal, monday.AddDays(1), 3);
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.GetAsync(world.User, goal, null, created.AddDays(1), CancellationToken.None);

        var trend = result.Value!.Trend;
        Assert.Equal((2, "chapters"), (trend.Target, trend.TargetUnit));
        Assert.Collection(trend.Bars,
            pages => Assert.Equal((12, 10, "pages"), (pages.Value!.Value, pages.Target, pages.Unit)),
            chapters => Assert.Equal((3, 2, "chapters"), (chapters.Value!.Value, chapters.Target, chapters.Unit)));

        world.Records.SeedPause(goal, monday.AddDays(1), monday.AddDays(1));
        var paused = (await reads.GetAsync(world.User, goal, null, created.AddDays(1), CancellationToken.None)).Value!.Trend;
        Assert.Equal((10, "pages"), (paused.Target, paused.TargetUnit));
        Assert.Equal("chapters", paused.Bars[^1].Unit);
        Assert.Equal(TrendMark.Paused, paused.Bars[^1].Mark);
    }

    [Fact]
    public async Task Recent_counts_include_exemptions_only_when_they_appear_in_the_same_slice()
    {
        var world = new ReportWorld();
        var now = world.Clock.GetUtcNow();
        var start = new DateOnly(2026, 1, 5);
        var goal = await world.CreateGoalAsync(CountDays(10, "pages", BuildOrReduce.Build, AllDays), start, now);
        world.Records.SeedExcusal(goal, start);
        world.Records.SeedPause(goal, start.AddDays(1), start.AddDays(1));
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);

        var result = await reads.GetAsync(world.User, goal, null, now.AddDays(7), CancellationToken.None);

        var recent = result.Value!.RecentResults;
        Assert.Equal(1, recent.Counts[EvaluationState.Excused]);
        Assert.Equal(1, recent.Counts[EvaluationState.Paused]);
        Assert.DoesNotContain(EvaluationState.Upcoming, recent.Counts.Keys);
        Assert.DoesNotContain(EvaluationState.Due, recent.Counts.Keys);
        Assert.All(recent.Results, item => Assert.Equal("pages", item.Progress.Unit));
    }

    [Fact]
    public async Task The_selected_attempt_and_latest_attempt_keep_separate_report_figures()
    {
        var world = new AttemptWorld();
        var arranged = await EndedGoalsArrangement.MakeAsync(world);
        var restart = EndedGoalsArrangement.Mon16;
        world.SeedAmount(arranged.Sugar, restart, 1);
        world.SeedAmount(arranged.Sugar, restart.AddDays(1), 3);
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);
        var now = EndedGoalsArrangement.Mon16At12.AddDays(4);

        var earlier = (await reads.GetAsync(world.User, arranged.Sugar, 1, now, CancellationToken.None)).Value!;
        var latest = (await reads.GetAsync(world.User, arranged.Sugar, null, now, CancellationToken.None)).Value!;

        Assert.Equal((1, new McpConsistency(12, 12, 100), new McpStreaks(12, 12, StreakUnit.Days)),
            (earlier.AttemptNumber, earlier.Figures.Consistency, earlier.Figures.Streaks));
        Assert.Equal((2, new McpConsistency(1, 2, 50), new McpStreaks(0, 1, StreakUnit.Days)),
            (latest.AttemptNumber, latest.Figures.Consistency, latest.Figures.Streaks));
        Assert.All(earlier.Trend.Bars, bar => Assert.True(bar.LastDate <= EndedGoalsArrangement.Fri13));
        Assert.All(latest.Trend.Bars, bar => Assert.True(bar.FirstDate >= restart));
    }

    [Fact]
    public async Task Report_refuses_ineligible_accounts_and_hides_a_foreign_goal()
    {
        var world = new ReportWorld();
        var now = world.Clock.GetUtcNow();
        var start = new DateOnly(2026, 1, 5);
        var goal = await world.CreateGoalAsync(YesNoDays(BuildOrReduce.Build, AllDays), start, now);
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);
        var none = CancellationToken.None;

        var absent = await reads.GetAsync(world.OtherUser, new GoalId(Guid.NewGuid()), null, now, none);
        Assert.Equal(McpReadOutcome.NotFound, absent.Outcome);
        Assert.Equal("This goal does not exist.", absent.Message);
        Assert.Equal(absent, await reads.GetAsync(world.OtherUser, goal, null, now, none));
        var unknownAttempt = await reads.GetAsync(world.User, goal, 2, now, none);
        Assert.Equal(McpReadOutcome.AttemptNotFound, unknownAttempt.Outcome);
        Assert.Equal("This attempt does not exist.", unknownAttempt.Message);

        world.Accounts.Deactivate(world.User.AccountId!.Value, now, "Test deactivation");
        foreach (var (actor, outcome) in new[]
        {
            (ActingUser.Anonymous, McpReadOutcome.NotSignedIn),
            (world.Administrator, McpReadOutcome.NotForAdministrators),
            (world.User, McpReadOutcome.Deactivated),
        })
        {
            var result = await reads.GetAsync(actor, goal, null, now, none);
            Assert.Equal(outcome, result.Outcome);
            Assert.Null(result.Value);
        }
    }

    [Fact]
    public async Task A_grouped_yes_no_trend_labels_weekly_values_and_the_reference_in_records()
    {
        var monday = new DateOnly(2026, 11, 2);
        var created = new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
        var world = new ReportWorld(created);
        var goal = await world.CreateGoalAsync(YesNoDays(BuildOrReduce.Build, Weekdays), monday, created);
        world.SeedAnswer(goal, monday, YesNoAnswer.Yes);
        world.SeedAnswer(goal, monday.AddDays(1), YesNoAnswer.No);
        var reads = new McpReportReads(world.Goals, world.Records, world.Accounts);

        var report = (await reads.GetAsync(world.User, goal, null, created.AddDays(1), CancellationToken.None)).Value!;

        Assert.Equal((5, "records"), (report.Trend.Target, report.Trend.TargetUnit));
        var bar = Assert.Single(report.Trend.Bars);
        Assert.Equal((monday, monday.AddDays(6), 1, 5, "records"),
            (bar.FirstDate, bar.LastDate, bar.Value!.Value, bar.Target, bar.Unit));
    }
}
