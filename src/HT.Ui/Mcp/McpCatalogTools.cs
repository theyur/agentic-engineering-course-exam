using HT.Application.Habits;
using HT.Domain.Habits;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HT.Ui.Mcp;

internal static class McpCatalogTools
{
    public static IEnumerable<McpServerTool> All()
    {
        yield return new McpTool("browse_catalog", "Browse Published catalog habits by name, category or intent.",
            [
                McpArguments.Text("search", false, "Filter by habit name."),
                McpArguments.Text("category", false, "Filter by category.", Enum.GetNames<Category>()),
                McpArguments.Text("intent", false, "Filter by Build or Reduce intent.", Enum.GetNames<Intent>()),
            ], BrowseAsync);
        yield return new McpTool("get_catalog_habit", "Read a Published catalog habit and its suggested starting goals.",
            [McpArguments.Text("habitId", true, "Published catalog habit identifier.")], GetAsync);
    }

    private static async ValueTask<CallToolResult> BrowseAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var filter = new CatalogFilter
        {
            Search = arguments.String("search"),
            Category = Enum.TryParse<Category>(arguments.String("category"), out var category) ? category : null,
            Intent = Enum.TryParse<Intent>(arguments.String("intent"), out var intent) ? intent : null,
        };
        var result = await services.GetRequiredService<CatalogService>().BrowseAsync(filter, ct);
        return McpToolResult.Data(new
        {
            habits = result.Habits.Select(habit => new
            {
                habitId = habit.Id.ToString(), habit.Name, habit.Category, habit.Intent, habit.Icon, habit.Description,
                markedSuggestedStartingGoal = SuggestionOf(habit.MarkedSuggestedStartingGoal),
            }),
        });
    }

    private static async ValueTask<CallToolResult> GetAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        if (!arguments.TryHabit(out var id))
        {
            return McpToolResult.InvalidArguments();
        }

        var result = await services.GetRequiredService<CatalogService>().GetDetailsAsync(id, ct);
        if (result.Details is not { } habit)
        {
            return McpToolResult.Error(CatalogTexts.NotInCatalog);
        }

        return McpToolResult.Data(new
        {
            habitId = habit.Id.ToString(), habit.Name, habit.Category, habit.Intent, habit.Icon, habit.Description,
            markedSuggestedStartingGoal = SuggestionOf(habit.MarkedSuggestedStartingGoal),
            suggestedStartingGoals = habit.SuggestedStartingGoals.Select(SuggestionOf),
        });
    }

    private static object? SuggestionOf(SuggestedStartingGoalView? suggestion) => suggestion is null ? null : new
    {
        suggestion.Position,
        suggestion.IsMarked,
        target = new
        {
            direction = suggestion.BuildOrReduce, suggestion.Measurement, suggestion.Amount,
            suggestion.CountUnit, suggestion.DurationUnit,
        },
        schedule = new
        {
            kind = suggestion.ScheduleKind, days = suggestion.Days.OrderBy(day => ((int)day + 6) % 7),
            suggestion.Times, suggestion.Period,
        },
        suggestion.Text,
        suggestion.Kind,
    };
}
