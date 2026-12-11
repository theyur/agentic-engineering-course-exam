using System.Text.Json;
using System.Text.Json.Serialization;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using Microsoft.Extensions.DependencyInjection;
using static HT.UiTests.Host.McpAuthenticationHostTests;
using static HT.UiTests.Host.McpToolDiscoveryTests;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpCatalogToolsHostTests(HostFixture host)
{
    private static readonly CancellationToken None = CancellationToken.None;
    private static readonly JsonSerializerOptions Wire = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [Fact]
    public async Task Browse_and_details_match_the_anonymous_catalog_reads_for_both_callers()
    {
        var key = Guid.NewGuid().ToString("N")[..8];
        var privateGoal = $"Mcp goal marker {key}";
        var privateHabit = $"Mcp custom marker {key}";
        var account = await host.CreateAccountAsync($"mcp-catalog-owner-{key}@example.com", McpProfileHostTests.Password);
        var owner = ActingUser.ForAccount(account.Id, Role.RegisteredUser);
        var habit = await host.ArrangeCatalogHabitAsync(Definition($"Mcp read {key}", Category.Mind, description: "Books and articles."),
            goals: Goals(1, Count(20, "pages", 3, SchedulePeriod.Week), DurationDays(15, DurationUnit.Minutes, DayOfWeek.Sunday, DayOfWeek.Monday)));
        var plain = await host.ArrangeCatalogHabitAsync(Definition($"Mcp write {key}", Category.Mind));
        var draft = await host.ArrangeCatalogHabitAsync(Definition($"Mcp draft {key}", Category.Mind), CatalogHabitState.Draft);
        var unpublished = await host.ArrangeCatalogHabitAsync(Definition($"Mcp retired {key}", Category.Mind), CatalogHabitState.Unpublished);
        await host.ArrangeCatalogHabitAsync(Definition($"Mcp jog {key}", Category.Body));
        await host.ArrangeCatalogHabitAsync(Definition($"Mcp skip {key}", Category.Mind, Intent.Reduce));
        var custom = await host.ArrangeCustomHabitAsync(account.Id, Definition(privateHabit, Category.Mind));

        await using var scope = host.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var created = await services.GetRequiredService<GoalService>().CreateAsync(owner, new GoalInput
        {
            Habit = new GoalHabit(habit, HabitKind.Catalog), Name = privateGoal,
            StartDate = DateOnly.FromDateTime(host.Clock.GetUtcNow().UtcDateTime),
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo,
                ScheduleKind = ScheduleKind.FixedDays, Days = new HashSet<DayOfWeek> { DayOfWeek.Monday },
            },
        }, None);
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);

        var ownToken = await IssueForAsync(host, owner);
        var otherToken = await IssueAsync(host);
        using var client = CreateClient(host);
        var catalog = services.GetRequiredService<CatalogService>();
        var filter = new CatalogFilter { Search = key.ToUpperInvariant(), Category = Category.Mind, Intent = Intent.Build };
        var expected = (await catalog.BrowseAsync(filter, None)).Habits;
        Assert.Equal(new[] { habit, plain }, expected.Select(entry => entry.Id));
        var args = new { search = filter.Search, category = "Mind", intent = "Build" };
        var own = await ReadToolAsync(client, ownToken, "browse_catalog", args);
        var other = await ReadToolAsync(client, otherToken, "browse_catalog", args);
        Assert.Equal(JsonSerializer.SerializeToElement(new { habits = expected.Select(SummaryOf) }, Wire), own, JsonComparer.Instance);
        Assert.Equal(own, other, JsonComparer.Instance);
        Assert.DoesNotContain(privateGoal, own.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain(privateHabit, own.GetRawText(), StringComparison.Ordinal);

        foreach (var id in new[] { habit, plain })
        {
            var detail = Assert.IsType<CatalogHabitDetails>((await catalog.GetDetailsAsync(id, None)).Details);
            var expectedDetail = JsonSerializer.SerializeToElement(new
            {
                habitId = detail.Id.Value, detail.Name, detail.Category, detail.Intent, detail.Icon, detail.Description,
                markedSuggestedStartingGoal = SuggestionOf(detail.MarkedSuggestedStartingGoal),
                suggestedStartingGoals = detail.SuggestedStartingGoals.Select(SuggestionOf),
            }, Wire);
            var actual = await ReadToolAsync(client, ownToken, "get_catalog_habit", new { habitId = id.Value });
            Assert.Equal(expectedDetail, actual, JsonComparer.Instance);
            Assert.Equal(actual, await ReadToolAsync(client, otherToken, "get_catalog_habit", new { habitId = id.Value }), JsonComparer.Instance);
            Assert.DoesNotContain(privateGoal, actual.GetRawText(), StringComparison.Ordinal);
            Assert.DoesNotContain(privateHabit, actual.GetRawText(), StringComparison.Ordinal);
        }

        foreach (var id in new[] { draft, unpublished, custom, new HabitId(Guid.NewGuid()) })
        {
            var result = await catalog.GetDetailsAsync(id, None);
            Assert.Null(result.Details);
            Assert.Equal("This habit is not in the catalog.", result.Message);
            await AssertToolErrorAsync(client, ownToken, "get_catalog_habit",
                JsonSerializer.Serialize(new { habitId = id.Value }), "This habit is not in the catalog.");
        }
    }

    [Theory]
    [InlineData("browse_catalog", "{\"search\":123}")]
    [InlineData("browse_catalog", "{\"category\":\"private-test-value\"}")]
    [InlineData("browse_catalog", "{\"intent\":\"private-test-value\"}")]
    [InlineData("browse_catalog", "{\"category\":null}")]
    [InlineData("browse_catalog", "{\"intent\":null}")]
    [InlineData("browse_catalog", "{\"accountId\":\"private-test-value\"}")]
    [InlineData("get_catalog_habit", "{}")]
    [InlineData("get_catalog_habit", "{\"habitId\":null}")]
    [InlineData("get_catalog_habit", "{\"habitId\":\"private-test-value\"}")]
    [InlineData("get_catalog_habit", "{\"habitId\":123}")]
    [InlineData("get_catalog_habit", "{\"habitId\":\"e6a89aa2-626a-4259-b894-e25fe4f59dd9\",\"accountId\":\"private-test-value\"}")]
    public async Task Catalog_rejects_invalid_or_undeclared_arguments_without_echoing_them(string tool, string args)
    {
        using var client = CreateClient(host);
        await AssertToolErrorAsync(client, await IssueAsync(host), tool, args);
    }

    [Fact]
    public async Task Catalog_discovery_exposes_only_the_public_inputs()
    {
        using var client = CreateClient(host);
        var tools = await DiscoverAsync(client, await IssueAsync(host));
        var browse = AssertSchema(tools, "browse_catalog", ["category", "intent", "search"], []);
        Assert.Equal(Enum.GetNames<Category>(), browse.GetProperty("category").GetProperty("enum").EnumerateArray().Select(value => value.GetString()));
        Assert.Equal(Enum.GetNames<Intent>(), browse.GetProperty("intent").GetProperty("enum").EnumerateArray().Select(value => value.GetString()));
        AssertSchema(tools, "get_catalog_habit", ["habitId"], ["habitId"]);
    }

    private static object SummaryOf(CatalogHabitSummary summary) => new
    {
        habitId = summary.Id.Value, summary.Name, summary.Category, summary.Intent, summary.Icon, summary.Description,
        markedSuggestedStartingGoal = SuggestionOf(summary.MarkedSuggestedStartingGoal),
    };

    private static object? SuggestionOf(SuggestedStartingGoalView? goal) => goal is null ? null : new
    {
        goal.Position, goal.IsMarked,
        target = new { direction = goal.BuildOrReduce, goal.Measurement, goal.Amount, goal.CountUnit, goal.DurationUnit },
        schedule = new
        {
            kind = goal.ScheduleKind,
            days = Enum.GetValues<DayOfWeek>().Skip(1).Append(DayOfWeek.Sunday).Where(goal.Days.Contains),
            goal.Times, goal.Period,
        },
        goal.Text, goal.Kind,
    };

    internal static async Task<string> IssueForAsync(HostFixture host, ActingUser user)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var issued = await scope.ServiceProvider.GetRequiredService<McpCredentialService>().IssueAsync(user, host.Clock.GetUtcNow(), None);
        return Assert.IsType<string>(issued.Secret);
    }

    internal static async Task<JsonElement> DiscoverAsync(HttpClient client, string token)
    {
        using var response = await SendAsync(client, "tools/list", token);
        using var json = await ReadAsync(response);
        return json.RootElement.GetProperty("result").GetProperty("tools").Clone();
    }

    internal static JsonElement AssertSchema(JsonElement tools, string name, string[] names, string[] required)
    {
        var tool = Assert.Single(tools.EnumerateArray(), item => item.GetProperty("name").GetString() == name);
        Assert.True(tool.GetProperty("annotations").GetProperty("readOnlyHint").GetBoolean());
        var schema = tool.GetProperty("inputSchema");
        Assert.Equal("object", schema.GetProperty("type").GetString());
        Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
        var properties = schema.GetProperty("properties");
        Assert.Equal(names, properties.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
        Assert.Equal(required, schema.GetProperty("required").EnumerateArray().Select(value => value.GetString()));
        Assert.All(properties.EnumerateObject(), property => Assert.Equal("string", property.Value.GetProperty("type").GetString()));
        return properties;
    }

    internal static async Task<JsonElement> ReadToolAsync(HttpClient client, string token, string name, object arguments)
    {
        using var response = await SendAsync(client, "tools/call", token, JsonSerializer.Serialize(new { name, arguments }));
        using var json = await ReadAsync(response);
        var result = json.RootElement.GetProperty("result");
        Assert.False(result.TryGetProperty("isError", out var error) && error.GetBoolean());
        var structured = result.GetProperty("structuredContent");
        var content = Assert.Single(result.GetProperty("content").EnumerateArray());
        Assert.Equal("text", content.GetProperty("type").GetString());
        using var text = JsonDocument.Parse(content.GetProperty("text").GetString()!);
        Assert.Equal(structured, text.RootElement, JsonComparer.Instance);
        return structured.Clone();
    }

    internal static async Task AssertToolErrorAsync(HttpClient client, string token, string name, string arguments,
        string message = "Choose valid tool arguments.")
    {
        using var response = await SendAsync(client, "tools/call", token,
            JsonSerializer.Serialize(new { name, arguments = JsonSerializer.Deserialize<JsonElement>(arguments) }));
        using var json = await ReadAsync(response);
        var result = json.RootElement.GetProperty("result");
        Assert.True(result.GetProperty("isError").GetBoolean());
        Assert.False(result.TryGetProperty("structuredContent", out _));
        var text = Assert.Single(result.GetProperty("content").EnumerateArray());
        Assert.Equal("text", text.GetProperty("type").GetString());
        Assert.Equal(message, text.GetProperty("text").GetString());
        Assert.DoesNotContain("private-test-value", json.RootElement.GetRawText(), StringComparison.Ordinal);
    }

    internal sealed class JsonComparer : IEqualityComparer<JsonElement>
    {
        internal static JsonComparer Instance { get; } = new();
        public bool Equals(JsonElement x, JsonElement y) => JsonElement.DeepEquals(x, y);
        public int GetHashCode(JsonElement obj) => 0;
    }
}
