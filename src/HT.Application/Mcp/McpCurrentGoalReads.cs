using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;

namespace HT.Application.Mcp;

/// <summary>Current, owner-scoped goals with allowlisted evaluation and report figures.</summary>
public sealed class McpCurrentGoalReads(IGoalStore goals, IRecordStore records, IAccountStore accounts)
{
    public async Task<McpReadResult<IReadOnlyList<McpCurrentGoal>>> ListAsync(
        ActingUser actingUser, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var (owner, failure, message) = await McpReadAccess.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (failure != McpReadOutcome.Found)
        {
            return new(failure, message, null);
        }

        var storedGoals = await goals.ListAsync(owner, cancellationToken).ConfigureAwait(false);
        var evaluated = new List<(StoredGoal Stored, GoalEvaluation Evaluation)>();
        foreach (var stored in storedGoals.Where(stored => !stored.Goal.IsEnded))
        {
            var evaluation = await GoalEvaluation.OfAsync(records, owner, stored, now, cancellationToken).ConfigureAwait(false);
            evaluated.Add((stored, evaluation));
        }

        var ordered = GoalOrder.Of(evaluated, item => item.Evaluation);
        var result = new List<McpCurrentGoal>(ordered.Count);
        foreach (var (stored, evaluation) in ordered)
        {
            var current = evaluation.CurrentDate is { } date
                ? evaluation.Entries.FirstOrDefault(entry =>
                    entry.FirstDate <= date && date <= entry.LastDate && entry.Starts <= now && now < entry.Ends)
                : null;
            result.Add(new McpCurrentGoal(
                stored.Goal.Id, stored.Goal.OwnName?.Value, stored.Habit.Name, evaluation.AttemptNumber,
                McpProjection.Schedule(evaluation.LatestTarget), McpProjection.Target(evaluation.LatestTarget),
                current is null ? null : McpProjection.Entry(stored, current), McpProjection.Figures(evaluation)));
        }

        return new(McpReadOutcome.Found, null, result);
    }
}
