using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using HT.Domain.Goals;
using HT.Domain.Habits;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HT.Ui.Mcp;

internal sealed record McpArgument(string Name, string Type, bool Required, string Description, string[]? Values = null);

internal sealed class McpTool(
    string name,
    string description,
    McpArgument[] fields,
    Func<McpArguments, IServiceProvider, CancellationToken, ValueTask<CallToolResult>> read) : McpServerTool
{
    public override IReadOnlyList<object> Metadata => [];

    public override Tool ProtocolTool { get; } = new()
    {
        Name = name,
        Description = description,
        Annotations = new ToolAnnotations { ReadOnlyHint = true },
        InputSchema = JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = fields.ToDictionary(field => field.Name, Describe, StringComparer.Ordinal),
            required = fields.Where(field => field.Required).Select(field => field.Name).ToArray(),
            additionalProperties = false,
        }),
    };

    public override ValueTask<CallToolResult> InvokeAsync(RequestContext<CallToolRequestParams> request,
        CancellationToken cancellationToken = default)
    {
        var arguments = new McpArguments(request.Params?.Arguments);
        if (!arguments.Matches(fields) || request.Services is not { } services)
        {
            return ValueTask.FromResult(McpToolResult.InvalidArguments());
        }

        return read(arguments, services, cancellationToken);
    }

    private static Dictionary<string, object> Describe(McpArgument field)
    {
        var schema = new Dictionary<string, object> { ["type"] = field.Type, ["description"] = field.Description };
        if (field.Values is not null)
        {
            schema["enum"] = field.Values;
        }

        if (field.Type == "integer")
        {
            schema["minimum"] = 1;
            schema["maximum"] = int.MaxValue;
        }

        if (field.Name is "from" or "through")
        {
            schema["format"] = "date";
        }

        return schema;
    }
}

internal sealed class McpArguments(IDictionary<string, JsonElement>? values)
{
    public static McpArgument Text(string name, bool required, string description, string[]? values = null) =>
        new(name, "string", required, description, values);

    public static McpArgument Number(string name, bool required, string description) =>
        new(name, "integer", required, description);

    public bool Matches(McpArgument[] fields)
    {
        if (values is not null && values.Keys.Any(key => !fields.Any(field => field.Name == key)))
        {
            return false;
        }

        return fields.All(field =>
        {
            if (values is null || !values.TryGetValue(field.Name, out var value))
            {
                return !field.Required;
            }

            return field.Type == "integer"
                ? value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var integer) && integer > 0
                : value.ValueKind == JsonValueKind.String
                    && (field.Values is null || field.Values.Contains(value.GetString()!, StringComparer.Ordinal));
        });
    }

    public string? String(string key) => values?.TryGetValue(key, out var value) == true ? value.GetString() : null;

    public int? Integer(string key) => values?.TryGetValue(key, out var value) == true ? value.GetInt32() : null;

    public bool TryDate(string key, out DateOnly date) =>
        DateOnly.TryParseExact(String(key), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    public bool TryGoal(out GoalId goal)
    {
        var valid = Guid.TryParseExact(String("goalId"), "D", out var id);
        goal = new GoalId(id);
        return valid;
    }

    public bool TryHabit(out HabitId habit)
    {
        var valid = Guid.TryParseExact(String("habitId"), "D", out var id);
        habit = new HabitId(id);
        return valid;
    }

    public static McpAuthenticatedRequest Authenticated(IServiceProvider services) =>
        services.GetRequiredService<IHttpContextAccessor>().HttpContext?.Features.Get<McpAuthenticatedRequest>()
        ?? throw new InvalidOperationException("MCP requires an authenticated request.");
}

internal static class McpToolResult
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new GoalIdJsonConverter(), new JsonStringEnumConverter() },
    };

    public static CallToolResult Data<T>(T data)
    {
        var structured = JsonSerializer.SerializeToElement(data, Json);
        return new CallToolResult
        {
            StructuredContent = structured,
            Content = [new TextContentBlock { Text = structured.GetRawText() }],
        };
    }

    public static CallToolResult InvalidArguments() => Error("Choose valid tool arguments.");

    public static CallToolResult Error(string message) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = message }],
    };
}

internal sealed class GoalIdJsonConverter : JsonConverter<GoalId>
{
    public override GoalId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        new(reader.GetGuid());

    public override void Write(Utf8JsonWriter writer, GoalId value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}
