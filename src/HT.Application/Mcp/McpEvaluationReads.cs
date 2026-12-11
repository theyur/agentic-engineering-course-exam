using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.Application.Mcp;

public sealed class McpEvaluationReads(IGoalStore goals, IRecordStore records, IAccountStore accounts)
{
    public async Task<McpReadResult<IReadOnlyList<McpEvaluationResult>>> ListAsync(
        ActingUser actingUser, McpEvaluationScope scope, DateOnly from, DateOnly through, EvaluationState? state,
        DateTimeOffset now, CancellationToken cancellationToken)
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

        if (state is { } filter && !Enum.IsDefined(filter))
        {
            return new(McpReadOutcome.Invalid, "Choose a valid evaluation state.", null);
        }

        ArgumentNullException.ThrowIfNull(scope);
        if (scope is { Kind: McpScopeKind.OwnGoals, GoalId: null, AttemptNumber: null })
        {
            return await OwnGoalsAsync(owner, from, through, state, now, cancellationToken).ConfigureAwait(false);
        }

        if (scope.GoalId is not { } id
            || scope is not ({ Kind: McpScopeKind.Goal, AttemptNumber: null } or { Kind: McpScopeKind.Attempt, AttemptNumber: > 0 }))
        {
            return new(McpReadOutcome.Invalid, "Choose a valid evaluation scope.", null);
        }

        var stored = await goals.FindAsync(owner, id, cancellationToken).ConfigureAwait(false);
        if (stored is null)
        {
            return new(McpReadOutcome.NotFound, GoalTexts.NotFound, null);
        }

        var number = scope.AttemptNumber ?? stored.Goal.Attempt.Number;
        var attempt = stored.Goal.Attempts.FirstOrDefault(item => item.Attempt.Number == number)?.Attempt;
        if (attempt is null)
        {
            return new(McpReadOutcome.AttemptNotFound, GoalChangeTexts.AttemptNotFound, null);
        }

        var results = await McpEvaluationRange.EvaluateAsync(records, owner, stored, [attempt], from, through,
            now, false, cancellationToken).ConfigureAwait(false);
        return results is null
            ? new(McpReadOutcome.Invalid, GoalTexts.RangeOutOfBounds, null)
            : new(McpReadOutcome.Found, null, [.. results.Where(result => state is null || result.State == state)]);
    }

    private async Task<McpReadResult<IReadOnlyList<McpEvaluationResult>>> OwnGoalsAsync(
        AccountId owner, DateOnly from, DateOnly through, EvaluationState? state, DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var owned = await goals.ListAsync(owner, cancellationToken).ConfigureAwait(false);
        var ranked = new List<(McpEvaluationResult Result, string GoalName, int CreationOrder)>();
        for (var creation = 0; creation < owned.Count; creation++)
        {
            var stored = owned[creation];
            var attempts = stored.Goal.Attempts.Select(item => item.Attempt).ToArray();
            var results = await McpEvaluationRange.EvaluateAsync(records, owner, stored, attempts, from, through,
                now, true, cancellationToken).ConfigureAwait(false);
            if (results is null)
            {
                return new(McpReadOutcome.Invalid, GoalTexts.RangeOutOfBounds, null);
            }

            if (results.Count != 0)
            {
                var name = HabitName.KeyOf(GoalText.Name(stored.Goal, stored.Habit.Name, now));
                ranked.AddRange(results.Where(result => state is null || result.State == state).Select(result => (result, name, creation)));
            }
        }

        var sorted = ranked.OrderBy(item => item.Result.FirstDate).ThenBy(item => item.Result.LastDate)
            .ThenBy(item => item.GoalName, StringComparer.Ordinal).ThenBy(item => item.CreationOrder)
            .ThenBy(item => item.Result.GoalId.Value).ThenBy(item => item.Result.AttemptNumber)
            .Select(item => item.Result).ToArray();
        return new(McpReadOutcome.Found, null, sorted);
    }
}
