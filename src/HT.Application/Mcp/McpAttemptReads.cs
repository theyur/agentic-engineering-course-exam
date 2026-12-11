using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.Application.Mcp;

public sealed class McpAttemptReads(IGoalStore goals, IRecordStore records, IAccountStore accounts)
{
    public async Task<McpReadResult<IReadOnlyList<McpEndedAttempt>>> ListHistoryAsync(
        ActingUser actingUser, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var (owner, failure, message) = await McpReadAccess.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (failure != McpReadOutcome.Found)
        {
            return new(failure, message, null);
        }

        var owned = await goals.ListAsync(owner, cancellationToken).ConfigureAwait(false);
        var history = new List<McpEndedAttempt>();
        foreach (var stored in owned)
        {
            var goal = stored.Goal;
            foreach (var item in goal.Attempts)
            {
                var attempt = item.Attempt;
                if (attempt.Ending is not { } ending)
                {
                    continue;
                }

                var evaluation = await GoalEvaluation.OfAsync(records, owner, stored, attempt.Number, now, cancellationToken)
                    .ConfigureAwait(false);
                history.Add(new McpEndedAttempt(goal.Id, goal.OwnName?.Value, stored.Habit.Name, attempt.Number,
                    evaluation.Name, attempt.StartDate, GoalTimeline.LastDate(goal, attempt.Number)!.Value,
                    ending.Date, ending.Outcome, evaluation.IsLatestAttempt, evaluation.LatestTarget.CountUnit,
                    McpProjection.Figures(evaluation)));
            }
        }

        var ordered = history.OrderByDescending(item => item.EndingDate)
            .ThenBy(item => HabitName.KeyOf(item.AttemptName), StringComparer.Ordinal)
            .ThenBy(item => item.AttemptNumber).ToArray();
        return new(McpReadOutcome.Found, null, ordered);
    }

    public async Task<McpReadResult<IReadOnlyList<McpGoalAttempt>>> ListAttemptsAsync(
        ActingUser actingUser, GoalId goalId, DateTimeOffset now, CancellationToken cancellationToken)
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
        var attempts = new List<McpGoalAttempt>(goal.Attempts.Count);
        foreach (var item in goal.Attempts.Reverse())
        {
            var attempt = item.Attempt;
            var evaluation = await GoalEvaluation.OfAsync(records, owner, stored, attempt.Number, now, cancellationToken)
                .ConfigureAwait(false);
            attempts.Add(new McpGoalAttempt(goal.Id, goal.OwnName?.Value, stored.Habit.Name, attempt.Number,
                evaluation.Name, attempt.StartDate, evaluation.IsLatestAttempt, GoalTimeline.LastDate(goal, attempt.Number),
                attempt.Ending?.Date, attempt.Ending?.Outcome, McpProjection.Schedule(evaluation.LatestTarget),
                McpProjection.Target(evaluation.LatestTarget), McpProjection.Figures(evaluation)));
        }

        return new(McpReadOutcome.Found, null, attempts);
    }
}
