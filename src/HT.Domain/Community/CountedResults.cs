using HT.Domain.Evaluation;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Records;

namespace HT.Domain.Community;

/// <summary>
/// The counted results of one goal at a read time (FR-006, FR-013, D-2, D-3; research R-02). A pure function of the
/// goal, its records, its exemptions and the supplied instant: no clock, no culture and no machine time zone. Each entry
/// is evaluated exactly as the goal's History evaluates it, so a result counts here exactly when it is final and not
/// exempt in the goal's own report.
/// </summary>
public static class CountedResults
{
    /// <summary>The days before a week's Sunday that its Monday can lie, so a week whose Sunday is in the window is read whole.</summary>
    private const int WeekLeadDays = 6;

    /// <summary>
    /// The goal's counted results at <paramref name="now"/>:
    /// <list type="number">
    ///   <item>none for a goal not on a catalog habit;</item>
    ///   <item>none when nothing has begun (<see cref="GoalTimeline.CurrentDate"/> is null);</item>
    ///   <item>the window is <see cref="Rolling30DayWindow.Of"/> the goal's current date;</item>
    ///   <item>every attempt's entries from <c>current − 36</c> to <c>current − 1</c>, with no date outside an attempt (ADR 0027);</item>
    ///   <item>an entry whose last date (a week: its Sunday) is in the window;</item>
    ///   <item>evaluated with the target of the version of its first date, its records dated in it and its exemption;</item>
    ///   <item>kept when Met, Failed or Missed, with <see cref="CountedResult.IsMet"/> for Met.</item>
    /// </list>
    /// Each result carries the goal's catalog habit. <paramref name="records"/> may hold records of other dates; only
    /// those dated in an entry are used.
    /// </summary>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    public static IReadOnlyList<CountedResult> Of(Goal goal, IReadOnlyList<GoalRecord> records, GoalExemptions exemptions, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(goal);
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(exemptions);
        if (goal.Habit.Kind != HabitKind.Catalog || GoalTimeline.CurrentDate(goal, now) is not { } current)
        {
            return [];
        }

        var window = Rolling30DayWindow.Of(current);
        if (!GoalTimeline.TryEntries(goal, window.First.AddDays(-WeekLeadDays), window.Last, out var entries))
        {
            return [];
        }

        var results = new List<CountedResult>();
        foreach (var entry in entries.Where(entry => window.Contains(entry.LastDate)))
        {
            var target = GoalTimeline.VersionOf(goal, entry.FirstDate).Settings.Target;
            var exemption = exemptions.ExemptionOf(entry, target.ScheduleKindOf);
            var values = records
                .Where(record => record.Date >= entry.FirstDate && record.Date <= entry.LastDate)
                .Select(record => record.Value)
                .ToList();
            var state = Evaluator.Evaluate(target, entry.Starts, entry.Ends, values, now, exemption).State;
            if (state is EvaluationState.Met or EvaluationState.Failed or EvaluationState.Missed)
            {
                results.Add(new CountedResult(goal.Habit.Id, state == EvaluationState.Met));
            }
        }

        return results;
    }
}
