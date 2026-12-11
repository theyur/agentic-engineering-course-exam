using HT.Application.Community;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HT.Ui.Mcp;

internal static class McpCommunityTools
{
    public static IEnumerable<McpServerTool> All()
    {
        yield return new McpTool("get_consistency_bands",
            "Read public Consistency Bands and eligible participants' public display names.", [], BandsAsync);
        yield return new McpTool("get_catalog_habit_performance",
            "Read public performance for a Published catalog habit or browse all. Bands and counts require five contributors.",
            [McpArguments.Text("habitId", false, "Published catalog habit identifier. Omit to browse.")], PerformanceAsync);
    }

    private static async ValueTask<CallToolResult> BandsAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var result = await services.GetRequiredService<CommunityService>().GetBandsAsync(ct);
        return McpToolResult.Data(new
        {
            bands = result.Bands.Bands.Select(band => new { band.Band, band.Label, band.Count, band.Names }),
            result.Bands.Participants,
        });
    }

    private static async ValueTask<CallToolResult> PerformanceAsync(McpArguments arguments, IServiceProvider services, CancellationToken ct)
    {
        var community = services.GetRequiredService<CommunityService>();
        if (arguments.String("habitId") is null)
        {
            var list = await community.GetCatalogHabitPerformanceListAsync(ct);
            return McpToolResult.Data(new { habits = list.Performance.Select(ViewOf) });
        }

        if (!arguments.TryHabit(out var habit))
        {
            return McpToolResult.InvalidArguments();
        }

        var result = await community.GetCatalogHabitPerformanceAsync(habit, ct);
        return result.Performance is { } view
            ? McpToolResult.Data(ViewOf(view))
            : McpToolResult.Error(CommunityTexts.CatalogHabitNotFound);
    }

    private static Dictionary<string, object> ViewOf(CatalogHabitPerformanceView view)
    {
        var fields = new Dictionary<string, object>
        {
            ["habitId"] = view.Habit.ToString(),
            ["habitName"] = view.HabitName,
            ["isSufficient"] = view.IsSufficient,
            ["bandText"] = view.BandText,
            ["contributorsText"] = view.ContributorsText,
        };
        if (view.IsSufficient && view.Band is { } band && view.Contributors is { } count)
        {
            fields.Add("band", band);
            fields.Add("contributors", count);
        }

        return fields;
    }
}
