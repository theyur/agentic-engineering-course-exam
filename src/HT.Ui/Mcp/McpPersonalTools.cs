using HT.Application.Mcp;
using HT.Domain.Evaluation;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HT.Ui.Mcp;

internal static class McpPersonalTools
{
    private static readonly McpArgument Goal = McpArguments.Text("goalId", true, "An owned goal identifier.");
    private static readonly McpArgument Attempt = McpArguments.Number("attemptNumber", false, "An attempt number for this goal. Omit for the latest.");
    private static readonly McpArgument From = McpArguments.Text("from", true, "First date, inclusive, in YYYY-MM-DD format.");
    private static readonly McpArgument Through = McpArguments.Text("through", true, "Last date, inclusive, at most 366 dates from the first.");

    public static IEnumerable<McpServerTool> All()
    {
        yield return new McpTool("list_current_goals", "List your goals that have not ended, with current progress and report figures.", [], CurrentAsync);
        yield return new McpTool("list_goal_history", "List your ended attempts with dates, outcomes and figures.", [], HistoryAsync);
        yield return new McpTool("list_goal_attempts", "List the attempts of one owned goal, with separate attempt figures.", [Goal], AttemptsAsync);
        yield return new McpTool("list_evaluation_results",
            "List your commitments and whole overlapping evaluation periods over 1 to 366 inclusive dates.",
            [
                McpArguments.Text("scope", true,
                    "Use ownGoals with neither ID, goal with goalId, or attempt with both IDs.", ["ownGoals", "goal", "attempt"]),
                Goal with { Required = false }, Attempt, From, Through,
                McpArguments.Text("state", false, "Filter to one evaluation state.", Enum.GetNames<EvaluationState>()),
            ], EvaluationAsync);
        yield return new McpTool("get_personal_report", "Read the full report for your selected or latest attempt, including streaks.", [Goal, Attempt], ReportAsync);
        yield return new McpTool("get_range_consistency",
            "Read consistency for your latest or selected attempt over 1 to 366 inclusive dates.", [Goal, Attempt, From, Through], ConsistencyAsync);
    }

    private static async ValueTask<CallToolResult> CurrentAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpCurrentGoalReads>().ListAsync(request.User, request.Now, ct);
        return Map(outcome, goals => new { goals });
    }

    private static async ValueTask<CallToolResult> HistoryAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpAttemptReads>().ListHistoryAsync(request.User, request.Now, ct);
        return Map(outcome, attempts => new { attempts });
    }

    private static async ValueTask<CallToolResult> AttemptsAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        if (!arguments.TryGoal(out var goal))
        {
            return McpToolResult.InvalidArguments();
        }

        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpAttemptReads>().ListAttemptsAsync(request.User, goal, request.Now, ct);
        return Map(outcome, attempts => new { attempts });
    }

    private static async ValueTask<CallToolResult> EvaluationAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var hasGoal = arguments.TryGoal(out var goal);
        var attempt = arguments.Integer("attemptNumber");
        McpEvaluationScope? scope = arguments.String("scope") switch
        {
            "ownGoals" when arguments.String("goalId") is null && attempt is null => new(McpScopeKind.OwnGoals, null, null),
            "goal" when hasGoal && attempt is null => new(McpScopeKind.Goal, goal, null),
            "attempt" when hasGoal && attempt is not null => new(McpScopeKind.Attempt, goal, attempt),
            _ => null,
        };
        if (scope is null || !arguments.TryDate("from", out var from) || !arguments.TryDate("through", out var through))
        {
            return McpToolResult.InvalidArguments();
        }

        var state = Enum.TryParse<EvaluationState>(arguments.String("state"), out var parsed) ? parsed : (EvaluationState?)null;
        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpEvaluationReads>()
            .ListAsync(request.User, scope, from, through, state, request.Now, ct);
        return Map(outcome, results => new { results });
    }

    private static async ValueTask<CallToolResult> ReportAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        if (!arguments.TryGoal(out var goal))
        {
            return McpToolResult.InvalidArguments();
        }

        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpReportReads>()
            .GetAsync(request.User, goal, arguments.Integer("attemptNumber"), request.Now, ct);
        return Map(outcome, report => report);
    }

    private static async ValueTask<CallToolResult> ConsistencyAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        if (!arguments.TryGoal(out var goal) || !arguments.TryDate("from", out var from) || !arguments.TryDate("through", out var through))
        {
            return McpToolResult.InvalidArguments();
        }

        var request = McpArguments.Authenticated(services);
        var outcome = await services.GetRequiredService<McpRangeConsistencyReads>()
            .GetAsync(request.User, goal, arguments.Integer("attemptNumber"), from, through, request.Now, ct);
        return Map(outcome, consistency => consistency);
    }

    private static CallToolResult Map<T>(McpReadResult<T> outcome, Func<T, object> shape) where T : class =>
        outcome.Outcome == McpReadOutcome.Found && outcome.Value is { } data
            ? McpToolResult.Data(shape(data))
            : McpToolResult.Error(outcome.Message ?? "The read could not be completed.");
}
