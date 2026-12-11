using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Reports;

namespace HT.Application.Mcp;

public enum McpReadOutcome
{
    Found, NotSignedIn, NotForAdministrators, Deactivated, NotFound, AttemptNotFound, Invalid,
}

public enum McpScopeKind
{
    OwnGoals, Goal, Attempt,
}

public enum McpEvaluationKind
{
    Commitment, EvaluationPeriod,
}

public sealed record McpReadResult<T>(McpReadOutcome Outcome, string? Message, T? Value) where T : class;

public sealed record McpEvaluationScope(McpScopeKind Kind, GoalId? GoalId, int? AttemptNumber);

public abstract record McpGoalView(GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber);

public sealed record McpTarget(
    BuildOrReduce Direction, Measurement Measurement, int? Amount, string? CountUnit, DurationUnit? DurationUnit);

public sealed record McpSchedule(
    ScheduleKind Kind, IReadOnlyList<DayOfWeek> Days, int? Times, SchedulePeriod? Period);

public sealed record McpProgress(ProgressKind Kind, int? Value, int Of, string Unit);

public sealed record McpConsistency(int MetCount, int FinalCount, int? Percent);

public sealed record McpStreaks(int Current, int Longest, StreakUnit Unit);

public sealed record McpFigures(McpConsistency Consistency, McpStreaks Streaks);

public sealed record McpEvaluationResult(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber,
    McpEvaluationKind Kind, DateOnly FirstDate, DateOnly LastDate, DateTimeOffset StartsAt, DateTimeOffset EndsAt,
    DateTimeOffset? GraceEndsAt, McpTarget Target, McpProgress Progress, EvaluationState State)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);

public sealed record McpCurrentGoal(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber,
    McpSchedule Schedule, McpTarget Target, McpEvaluationResult? CurrentResult, McpFigures Figures)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);

public sealed record McpEndedAttempt(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber, string AttemptName,
    DateOnly StartDate, DateOnly LastDate, DateOnly EndingDate, Outcome Outcome, bool IsLatest,
    string? CountUnit, McpFigures Figures)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);

public sealed record McpGoalAttempt(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber, string AttemptName,
    DateOnly StartDate, bool IsLatest, DateOnly? LastDate, DateOnly? EndingDate, Outcome? Outcome,
    McpSchedule Schedule, McpTarget Target, McpFigures Figures)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);

public sealed record McpPersonalReport(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber, McpSchedule Schedule, McpTarget Target,
    McpFigures Figures, McpRecentResults RecentResults, McpTrend Trend)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);

public sealed record McpRecentResults(IReadOnlyList<McpRecentResult> Results, IReadOnlyDictionary<EvaluationState, int> Counts);

public sealed record McpRecentResult(DateOnly FirstDate, DateOnly LastDate, EvaluationState State, McpProgress Progress);

public sealed record McpTrend(TrendKind Kind, TrendSpan Span, int Target, string? TargetUnit, int MaxBars, IReadOnlyList<McpTrendBar> Bars);

public sealed record McpTrendBar(DateOnly FirstDate, DateOnly LastDate, int? Value, int Target, string Unit, TrendMark? Mark);

public sealed record McpRangeConsistency(
    GoalId GoalId, string? OwnGoalName, string HabitName, int AttemptNumber, DateOnly From, DateOnly Through,
    string? CountUnit, McpConsistency Consistency)
    : McpGoalView(GoalId, OwnGoalName, HabitName, AttemptNumber);
