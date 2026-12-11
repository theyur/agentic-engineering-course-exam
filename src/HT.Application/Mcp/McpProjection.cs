using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Reports;

namespace HT.Application.Mcp;

internal static class McpProjection
{
    internal static McpSchedule Schedule(GoalTarget target) => new(
        target.Schedule.Kind, [.. target.Schedule.Days.OrderBy(day => ((int)day + 6) % 7)],
        target.Schedule.Times, target.PeriodLength);

    internal static McpTarget Target(GoalTarget target) => new(
        target.BuildOrReduce, target.Measurement, target.Amount, target.CountUnit, target.DurationUnit);

    internal static string Unit(GoalTarget target, ProgressKind kind)
    {
        if (kind is ProgressKind.RecordsReachingAmount or ProgressKind.YesRecords)
        {
            return "records";
        }

        return target.Measurement switch
        {
            Measurement.Count => target.CountUnit!,
            Measurement.Duration => "minutes",
            _ => "yes/no",
        };
    }

    internal static McpProgress Progress(GoalTarget target, Progress progress) =>
        new(progress.Kind, progress.Value, progress.Of, Unit(target, progress.Kind));

    internal static McpConsistency Consistency(Consistency figure) =>
        new(figure.Successful, figure.Counted, figure.Percentage);

    internal static McpFigures Figures(GoalEvaluation evaluation) =>
        new(Consistency(evaluation.Consistency), new(evaluation.Streaks.Current, evaluation.Streaks.Longest, evaluation.Unit));

    internal static McpEvaluationResult Entry(StoredGoal stored, HistoryEntry entry)
    {
        var target = GoalTimeline.VersionOf(stored.Goal, entry.FirstDate).Settings.Target;
        return Entry(stored, entry.AttemptNumber, new CalendarEntry(entry.FirstDate, entry.LastDate, entry.Starts, entry.Ends),
            target, entry.State, entry.Progress, entry.GraceEnds);
    }

    internal static McpEvaluationResult Entry(
        StoredGoal stored, int number, CalendarEntry entry, GoalTarget target, EvaluationState state, Progress progress,
        DateTimeOffset? graceEndsAt) => new(
        stored.Goal.Id, stored.Goal.OwnName?.Value, stored.Habit.Name, number,
        target.ScheduleKindOf == GoalScheduleKind.CommitmentBased ? McpEvaluationKind.Commitment : McpEvaluationKind.EvaluationPeriod,
        entry.FirstDate, entry.LastDate, entry.Starts, entry.Ends, graceEndsAt, Target(target), Progress(target, progress), state);
}
