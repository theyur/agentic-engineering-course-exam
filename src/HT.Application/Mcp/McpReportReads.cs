using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Reports;

namespace HT.Application.Mcp;

public sealed class McpReportReads(IGoalStore goals, IRecordStore records, IAccountStore accounts)
{
    public async Task<McpReadResult<McpPersonalReport>> GetAsync(
        ActingUser actingUser, GoalId goalId, int? attemptNumber, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var (owner, failure, message) = await McpReadAccess.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (failure != McpReadOutcome.Found)
        {
            return new(failure, message, null);
        }

        var stored = await goals.FindAsync(owner, goalId, cancellationToken).ConfigureAwait(false);
        if (stored is null)
        {
            return new(McpReadOutcome.NotFound, GoalTexts.NotFound, null);
        }

        var goal = stored.Goal;
        var number = attemptNumber ?? goal.Attempt.Number;
        if (!goal.Attempts.Any(item => item.Attempt.Number == number))
        {
            return new(McpReadOutcome.AttemptNotFound, GoalChangeTexts.AttemptNotFound, null);
        }

        var evaluation = await GoalEvaluation.OfAsync(records, owner, stored, number, now, cancellationToken).ConfigureAwait(false);
        var target = evaluation.LatestTarget;
        var recent = ReportService.RecentOf(evaluation, ReportService.GoalReportRecentCount);
        var results = recent.Results.Select(entry =>
        {
            var entryTarget = GoalTimeline.VersionOf(goal, entry.FirstDate).Settings.Target;
            return new McpRecentResult(entry.FirstDate, entry.LastDate, entry.State, McpProjection.Progress(entryTarget, entry.Progress));
        }).ToArray();
        var report = new McpPersonalReport(goal.Id, goal.OwnName?.Value, stored.Habit.Name, number,
            McpProjection.Schedule(target), McpProjection.Target(target), McpProjection.Figures(evaluation),
            new McpRecentResults(results, recent.Counts), TrendOf(evaluation));
        return new(McpReadOutcome.Found, null, report);
    }

    private static McpTrend TrendOf(GoalEvaluation evaluation)
    {
        var trend = evaluation.Trend;
        var grouped = evaluation.LatestTarget.ScheduleKindOf == GoalScheduleKind.CommitmentBased
            && evaluation.LatestTarget.Measurement == Measurement.YesNo;
        var entries = evaluation.Entries.ToDictionary(entry => entry.FirstDate);
        string UnitOf(TrendBar bar) => grouped
            ? "records"
            : McpProjection.Unit(GoalTimeline.VersionOf(evaluation.Goal, bar.FirstDate).Settings.Target,
                entries[bar.FirstDate].Progress.Kind);

        var bars = trend.Bars.Select(bar => new McpTrendBar(bar.FirstDate, bar.LastDate,
            bar.Value, bar.Target, UnitOf(bar), bar.Mark)).ToArray();
        var targetUnit = evaluation.TrendReference is { } reference ? UnitOf(reference) : null;
        return new McpTrend(trend.Kind, trend.Span, trend.Target, targetUnit, trend.MaxBars, bars);
    }
}
