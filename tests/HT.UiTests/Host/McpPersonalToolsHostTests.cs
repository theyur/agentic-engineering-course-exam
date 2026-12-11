using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using ModelContextProtocol.Client;
using TextContentBlock = ModelContextProtocol.Protocol.TextContentBlock;
using static HT.UiTests.Host.McpAuthenticationHostTests;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpPersonalToolsHostTests(HostFixture host)
{
    private static readonly DateTimeOffset Created = new(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Start = new(2026, 11, 2);
    private static readonly CancellationToken None = CancellationToken.None;
    private static readonly JsonSerializerOptions Wire = new(JsonSerializerDefaults.Web)
    {
        Converters = { new WireGoalId(), new JsonStringEnumConverter() },
    };
    private const string RecordNote = "private MCP record note sentinel";
    private const string EndingNote = "private MCP ending note sentinel";
    private const string ExcusalReason = "private MCP excusal sentinel";
    private const string PauseReason = "private MCP pause sentinel";

    [Fact]
    public async Task Native_client_matches_the_six_personal_reads_at_the_same_instant()
    {
        var clock = new FakeTimeProvider(Created);
        using var server = host.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.AddSingleton<TimeProvider>(clock)));
        var owner = await NewUserAsync();
        await using var scope = server.Services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var credentials = provider.GetRequiredService<McpCredentialService>();
        var token = Assert.IsType<string>((await credentials.IssueAsync(owner, Created, None)).Secret);
        using var http = CreateClient(server);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(35));
        await using var mcp = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(http.BaseAddress!, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp,
            EnableStandaloneGetStream = false,
        }, http), cancellationToken: deadline.Token);
        await AssertSchemasAsync(mcp, deadline.Token);

        var custom = await provider.GetRequiredService<CustomHabitService>().CreateAsync(owner, new HabitInput
        {
            Name = "MCP practice", Category = Category.Mind, Intent = Intent.Build, Icon = "book-open",
        }, None);
        Assert.Equal(CustomHabitCreateOutcome.Created, custom.Outcome);
        var goal = await CreateGoalAsync(Start, null);
        var future = await CreateGoalAsync(Start.AddDays(20), "Future practice");
        var recording = provider.GetRequiredService<RecordingService>();
        var changes = provider.GetRequiredService<GoalChangeService>();
        var history = provider.GetRequiredService<McpAttemptReads>();
        var reports = provider.GetRequiredService<McpReportReads>();
        var ranges = provider.GetRequiredService<McpRangeConsistencyReads>();
        var evaluations = provider.GetRequiredService<McpEvaluationReads>();
        var current = provider.GetRequiredService<McpCurrentGoalReads>();

        var first = await recording.RecordAsync(owner, goal, Start, new RecordInput { Answer = YesNoAnswer.No, Note = RecordNote }, None);
        Assert.Equal(RecordWriteOutcome.Recorded, first.Outcome);
        // Use an unrecorded separate goal for the Pending-to-Missed transition.
        var missed = await CreateGoalAsync(Start, "Missed practice");
        clock.SetUtcNow(Created.AddDays(1));
        Assert.Equal(GoalEndOutcome.Ended, (await changes.EndAsync(owner, goal, Outcome.Achieved, EndingNote, None)).Outcome);
        var restart = Start.AddDays(4);
        Assert.Equal(AttemptStartOutcome.Started, (await changes.StartAttemptAsync(owner, goal,
            new NewAttemptInput { StartDate = restart, Target = Target() }, None)).Outcome);

        var cutoff = new DateTimeOffset(2026, 11, 5, 0, 0, 0, TimeSpan.Zero);
        clock.SetUtcNow(cutoff.AddTicks(-1));
        var pending = await CompareEvaluationAsync(new(McpScopeKind.Goal, missed, null), Start, Start);
        var pendingEntry = pending.GetProperty("results")[0];
        Assert.Equal("Pending", pendingEntry.GetProperty("state").GetString());
        Assert.Equal(cutoff, pendingEntry.GetProperty("graceEndsAt").GetDateTimeOffset());
        clock.SetUtcNow(cutoff);
        var expired = await CompareEvaluationAsync(new(McpScopeKind.Goal, missed, null), Start, Start);
        Assert.Equal("Missed", expired.GetProperty("results")[0].GetProperty("state").GetString());
        Assert.Equal(JsonValueKind.Null, expired.GetProperty("results")[0].GetProperty("graceEndsAt").ValueKind);

        clock.SetUtcNow(Created.AddDays(4));
        Assert.Equal(RecordWriteOutcome.Recorded, (await recording.RecordAsync(owner, goal, restart,
            new RecordInput { Answer = YesNoAnswer.Yes }, None)).Outcome);
        clock.SetUtcNow(Created.AddDays(5));
        Assert.Equal(ExcuseOutcome.Excused, (await provider.GetRequiredService<ExcusalService>()
            .ExcuseAsync(owner, goal, restart.AddDays(1), ExcusalReason, None)).Outcome);
        Assert.Equal(PauseOutcome.Paused, (await provider.GetRequiredService<PauseService>()
            .PauseAsync(owner, goal, restart.AddDays(2), restart.AddDays(2), PauseReason, None)).Outcome);
        clock.SetUtcNow(Created.AddDays(8));

        var currentData = await CompareAsync("list_current_goals", new
        {
            goals = (await current.ListAsync(owner, clock.GetUtcNow(), None)).Value,
        });
        var futureData = Assert.Single(currentData.GetProperty("goals").EnumerateArray(),
            item => item.GetProperty("goalId").GetGuid() == future.Value);
        Assert.Equal(JsonValueKind.Null, futureData.GetProperty("currentResult").ValueKind);
        var ended = await CompareAsync("list_goal_history", new
        {
            attempts = (await history.ListHistoryAsync(owner, clock.GetUtcNow(), None)).Value,
        });
        Assert.Equal(0, ended.GetProperty("attempts")[0].GetProperty("figures").GetProperty("consistency").GetProperty("metCount").GetInt32());
        var attempts = await CompareAsync("list_goal_attempts", new
        {
            attempts = (await history.ListAttemptsAsync(owner, goal, clock.GetUtcNow(), None)).Value,
        }, GoalArguments(goal));
        Assert.Equal(1, attempts.GetProperty("attempts")[0].GetProperty("figures").GetProperty("consistency").GetProperty("metCount").GetInt32());
        Assert.Equal(0, attempts.GetProperty("attempts")[1].GetProperty("figures").GetProperty("consistency").GetProperty("metCount").GetInt32());

        await CompareEvaluationAsync(new(McpScopeKind.OwnGoals, null, null), Start, restart.AddDays(2));
        await CompareEvaluationAsync(new(McpScopeKind.Goal, goal, null), Start, restart.AddDays(2));
        await CompareEvaluationAsync(new(McpScopeKind.Attempt, goal, 1), Start, restart.AddDays(2));
        var before = await CompareReportAsync(1);
        Assert.Equal(0, before.GetProperty("figures").GetProperty("consistency").GetProperty("metCount").GetInt32());
        var beforeRange = await CompareRangeAsync(1);
        Assert.Equal(0, beforeRange.GetProperty("consistency").GetProperty("percent").GetInt32());
        Assert.Equal(RecordWriteOutcome.Changed, (await recording.ChangeRecordAsync(owner, goal, first.RecordId!.Value,
            new RecordInput { Answer = YesNoAnswer.Yes }, None)).Outcome);
        var after = await CompareReportAsync(1);
        Assert.Equal(1, after.GetProperty("figures").GetProperty("consistency").GetProperty("metCount").GetInt32());
        Assert.Equal(100, (await CompareRangeAsync(1)).GetProperty("consistency").GetProperty("percent").GetInt32());
        var latest = await CompareReportAsync(null);
        var counts = latest.GetProperty("recentResults").GetProperty("counts");
        Assert.Equal(1, counts.GetProperty("Excused").GetInt32());
        Assert.Equal(1, counts.GetProperty("Paused").GetInt32());
        Assert.False(after.GetProperty("recentResults").GetProperty("counts").TryGetProperty("Excused", out _));

        var other = await NewUserAsync();
        var otherToken = Assert.IsType<string>((await credentials.IssueAsync(other, clock.GetUtcNow(), None)).Secret);
        using var foreign = await McpToolDiscoveryTests.SendAsync(http, "tools/call", otherToken,
            JsonSerializer.Serialize(new { name = "get_personal_report", arguments = GoalArguments(goal) }));
        using var foreignResult = await McpToolDiscoveryTests.ReadAsync(foreign);
        Assert.True(foreignResult.RootElement.GetProperty("result").GetProperty("isError").GetBoolean());
        Assert.False(foreignResult.RootElement.GetProperty("result").TryGetProperty("structuredContent", out _));

        using var unsupported = await McpToolDiscoveryTests.SendAsync(http, "tools/call", token,
            JsonSerializer.Serialize(new { name = "record_habit", arguments = GoalArguments(goal) }));
        Assert.Contains("error", await unsupported.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.True(JsonElement.DeepEquals(after, await CompareReportAsync(1)));

        Assert.Equal(McpCredentialOutcome.Revoked, (await credentials.RevokeAsync(owner, clock.GetUtcNow(), None)).Outcome);
        Assert.NotNull(await Record.ExceptionAsync(async () => { await mcp.ListToolsAsync(cancellationToken: deadline.Token); }));
        using var revoked = await McpToolDiscoveryTests.SendAsync(http, "tools/list", token);
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);

        async Task<GoalId> CreateGoalAsync(DateOnly date, string? name)
        {
            var created = await provider.GetRequiredService<GoalService>().CreateAsync(owner, new GoalInput
            {
                Habit = new GoalHabit(custom.HabitId!.Value, HabitKind.Custom), StartDate = date, Name = name, Target = Target(),
            }, None);
            Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
            return created.GoalId!.Value;
        }

        async Task<JsonElement> CompareEvaluationAsync(McpEvaluationScope scope, DateOnly from, DateOnly through)
        {
            var args = new Dictionary<string, object?>
            {
                ["scope"] = scope.Kind switch { McpScopeKind.OwnGoals => "ownGoals", McpScopeKind.Goal => "goal", _ => "attempt" },
                ["from"] = DateText(from), ["through"] = DateText(through),
            };
            if (scope.GoalId is { } id) args["goalId"] = id.Value.ToString();
            if (scope.AttemptNumber is { } attempt) args["attemptNumber"] = attempt;
            return await CompareAsync("list_evaluation_results", new
            {
                results = (await evaluations.ListAsync(owner, scope, from, through, null, clock.GetUtcNow(), None)).Value,
            }, args);
        }

        async Task<JsonElement> CompareReportAsync(int? attempt) =>
            await CompareAsync("get_personal_report",
                (await reports.GetAsync(owner, goal, attempt, clock.GetUtcNow(), None)).Value, GoalArguments(goal, attempt));

        async Task<JsonElement> CompareRangeAsync(int attempt)
        {
            var args = GoalArguments(goal, attempt);
            args["from"] = args["through"] = DateText(Start);
            return await CompareAsync("get_range_consistency",
                (await ranges.GetAsync(owner, goal, attempt, Start, Start, clock.GetUtcNow(), None)).Value, args);
        }

        async Task<JsonElement> CompareAsync<T>(string tool, T expected, Dictionary<string, object?>? args = null)
        {
            var result = await mcp.CallToolAsync(tool, args, cancellationToken: deadline.Token);
            Assert.False(result.IsError == true);
            var wire = Assert.IsType<JsonElement>(result.StructuredContent);
            Assert.True(JsonElement.DeepEquals(JsonSerializer.SerializeToElement(expected, Wire), wire), $"Wire data differed for {tool}.");
            using var text = JsonDocument.Parse(Assert.IsType<TextContentBlock>(Assert.Single(result.Content)).Text);
            Assert.True(JsonElement.DeepEquals(wire, text.RootElement), $"Text and structured data differed for {tool}.");
            foreach (var sentinel in new[] { RecordNote, EndingNote, ExcusalReason, PauseReason })
            {
                Assert.DoesNotContain(sentinel, wire.GetRawText(), StringComparison.Ordinal);
            }
            return wire;
        }
    }

    [Theory]
    [InlineData("list_current_goals", "{\"accountId\":\"denied\"}")]
    [InlineData("get_personal_report", "{\"goalId\":null}")]
    [InlineData("get_range_consistency", "{\"goalId\":17,\"from\":\"2026-11-02\",\"through\":\"2026-11-02\"}")]
    [InlineData("list_evaluation_results", "{\"scope\":\"ownGoals\",\"attemptNumber\":1,\"from\":\"2026-11-02\",\"through\":\"2026-11-02\"}")]
    [InlineData("list_evaluation_results", "{\"scope\":\"attempt\",\"from\":\"2026-11-02\",\"through\":\"2026-11-02\"}")]
    [InlineData("list_evaluation_results", "{\"scope\":\"ownGoals\",\"state\":\"pending\",\"from\":\"2026-11-02\",\"through\":\"2026-11-02\"}")]
    public async Task Personal_tools_reject_extra_invalid_and_incompatible_arguments(string tool, string args)
    {
        using var http = CreateClient(host);
        var token = await McpToolDiscoveryTests.IssueAsync(host);
        using var response = await McpToolDiscoveryTests.SendAsync(http, "tools/call", token,
            $"{{\"name\":{JsonSerializer.Serialize(tool)},\"arguments\":{args}}}");
        using var result = await McpToolDiscoveryTests.ReadAsync(response);
        Assert.True(result.RootElement.GetProperty("result").GetProperty("isError").GetBoolean());
    }

    private static async Task AssertSchemasAsync(McpClient client, CancellationToken ct)
    {
        (string Name, string[] Properties, string[] Required)[] contracts =
        [
            ("list_current_goals", [], []), ("list_goal_history", [], []),
            ("list_goal_attempts", ["goalId"], ["goalId"]),
            ("list_evaluation_results", ["scope", "goalId", "attemptNumber", "from", "through", "state"], ["scope", "from", "through"]),
            ("get_personal_report", ["goalId", "attemptNumber"], ["goalId"]),
            ("get_range_consistency", ["goalId", "attemptNumber", "from", "through"], ["goalId", "from", "through"]),
        ];
        var tools = await client.ListToolsAsync(cancellationToken: ct);
        foreach (var contract in contracts)
        {
            var tool = Assert.Single(tools, item => item.Name == contract.Name);
            Assert.True(tool.ProtocolTool.Annotations?.ReadOnlyHint);
            var schema = tool.JsonSchema;
            Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
            Assert.Equal(contract.Properties.Order(StringComparer.Ordinal), schema.GetProperty("properties").EnumerateObject()
                .Select(item => item.Name).Order(StringComparer.Ordinal));
            Assert.Equal(contract.Required.Order(StringComparer.Ordinal), schema.GetProperty("required").EnumerateArray()
                .Select(item => item.GetString()).Order(StringComparer.Ordinal));
            foreach (var property in schema.GetProperty("properties").EnumerateObject())
            {
                Assert.Equal(property.Name == "attemptNumber" ? "integer" : "string", property.Value.GetProperty("type").GetString());
                if (property.Name == "attemptNumber")
                {
                    Assert.Equal(1, property.Value.GetProperty("minimum").GetInt32());
                    Assert.Equal(int.MaxValue, property.Value.GetProperty("maximum").GetInt32());
                }
                else if (property.Name is "from" or "through")
                {
                    Assert.Equal("date", property.Value.GetProperty("format").GetString());
                }
            }
        }
    }

    private async Task<ActingUser> NewUserAsync()
    {
        var account = await host.CreateAccountAsync($"mcp-reader-{Guid.NewGuid():N}@example.com", "mcp-only-test-7");
        return ActingUser.ForAccount(account.Id, Role.RegisteredUser);
    }

    private static Dictionary<string, object?> GoalArguments(GoalId goal, int? attempt = null)
    {
        var args = new Dictionary<string, object?> { ["goalId"] = goal.Value.ToString() };
        if (attempt is { } number) args["attemptNumber"] = number;
        return args;
    }

    private static string DateText(DateOnly date) => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    private static GoalTargetFields Target() => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    private sealed class WireGoalId : JsonConverter<GoalId>
    {
        public override GoalId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetGuid());
        public override void Write(Utf8JsonWriter writer, GoalId value, JsonSerializerOptions options) => writer.WriteStringValue(value.Value);
    }
}
