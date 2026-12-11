using HT.Application.Goals;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;

namespace HT.Application.Mcp;

/// <summary>Evaluates a bounded window of whole entries from one owner's stored facts.</summary>
internal static class McpEvaluationRange
{
    internal static bool IsValid(DateOnly from, DateOnly through) =>
        from <= through && through.DayNumber - from.DayNumber + 1 <= GoalTimeline.MaxCalendarDays;

    internal static async Task<IReadOnlyList<McpEvaluationResult>?> EvaluateAsync(
        IRecordStore records, AccountId owner, StoredGoal stored, IReadOnlyList<GoalAttempt> attempts,
        DateOnly from, DateOnly through, DateTimeOffset now, bool pendingOnlyForEnded, CancellationToken cancellationToken)
    {
        var calendar = new List<(int Number, CalendarEntry Entry, bool IsEnded)>();
        foreach (var attempt in attempts)
        {
            if (!AttemptEntries.TryOverlapping(stored.Goal, attempt.Number, from, through, out var entries))
            {
                return null;
            }

            foreach (var entry in entries)
            {
                if (!pendingOnlyForEnded || attempt.Ending is null || entry.Ends <= now && now < GracePeriod.EndOf(entry.Ends))
                {
                    calendar.Add((attempt.Number, entry, attempt.Ending is not null));
                }
            }
        }

        if (calendar.Count == 0)
        {
            return [];
        }

        var goal = stored.Goal;
        var limits = (First: calendar[0].Entry.FirstDate, Last: calendar[^1].Entry.LastDate);
        var read = await records.ReadAsync(owner, goal.Id, limits.First, limits.Last, cancellationToken).ConfigureAwait(false);
        var exemptions = await records.ReadExemptionsAsync(owner, goal.Id, cancellationToken).ConfigureAwait(false);
        var results = new List<McpEvaluationResult>(calendar.Count);
        var next = 0;
        foreach (var (number, entry, ended) in calendar)
        {
            var target = EntryViews.TargetOf(goal, entry);
            var evaluation = EntryViews.Evaluate(target, entry, EntryViews.RecordsIn(read.Records, entry, ref next), exemptions, now);
            if (pendingOnlyForEnded && ended && evaluation.State != EvaluationState.Pending)
            {
                continue;
            }

            results.Add(McpProjection.Entry(stored, number, entry, target, evaluation.State, evaluation.Progress,
                EntryViews.VisibleGraceEnd(evaluation)));
        }

        return results;
    }
}
