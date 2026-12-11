using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Reports;

namespace HT.Application.Mcp;

public sealed class McpRangeConsistencyReads(IGoalStore goals, IRecordStore records, IAccountStore accounts)
{
    public async Task<McpReadResult<McpRangeConsistency>> GetAsync(
        ActingUser actingUser, GoalId goal, int? attemptNumber, DateOnly from, DateOnly through, DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var (owner, failure, message) = await McpReadAccess.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (failure != McpReadOutcome.Found)
        {
            return new(failure, message, null);
        }

        if (!McpEvaluationRange.IsValid(from, through))
        {
            return new(McpReadOutcome.Invalid, GoalTexts.RangeOutOfBounds, null);
        }

        var stored = await goals.FindAsync(owner, goal, cancellationToken).ConfigureAwait(false);
        if (stored is null)
        {
            return new(McpReadOutcome.NotFound, GoalTexts.NotFound, null);
        }

        var number = attemptNumber ?? stored.Goal.Attempt.Number;
        var attempt = stored.Goal.Attempts.FirstOrDefault(item => item.Attempt.Number == number)?.Attempt;
        if (attempt is null)
        {
            return new(McpReadOutcome.AttemptNotFound, GoalChangeTexts.AttemptNotFound, null);
        }

        var entries = await McpEvaluationRange.EvaluateAsync(records, owner, stored, [attempt], from, through,
            now, false, cancellationToken).ConfigureAwait(false);
        if (entries is null)
        {
            return new(McpReadOutcome.Invalid, GoalTexts.RangeOutOfBounds, null);
        }

        var units = entries.Select(entry => entry.Target.CountUnit).Distinct(StringComparer.Ordinal).Take(2).ToArray();
        var result = new McpRangeConsistency(goal, stored.Goal.OwnName?.Value, stored.Habit.Name, number, from, through,
            units.Length == 1 ? units[0] : null, McpProjection.Consistency(Consistency.Of(entries.Select(entry => entry.State))));
        return new(McpReadOutcome.Found, null, result);
    }
}
