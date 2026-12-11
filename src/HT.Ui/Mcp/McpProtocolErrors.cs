using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Habits;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HT.Ui.Mcp;

internal static class McpProtocolErrors
{
    private const string SafeMessage = "The MCP request could not be processed.";

    private static readonly HashSet<string> SafeToolMessages = new(StringComparer.Ordinal)
    {
        AccountTexts.NotSignedIn,
        AccountTexts.Deactivated,
        GoalTexts.NotForAdministrators,
        GoalTexts.NotFound,
        GoalTexts.RangeOutOfBounds,
        GoalChangeTexts.AttemptNotFound,
        CatalogTexts.NotFound,
        CatalogTexts.NotInCatalog,
        "Choose valid tool arguments.",
        "Choose a valid evaluation scope.",
        "Choose a valid evaluation state.",
        "The read could not be completed.",
    };

    public static McpMessageHandler SanitizeMessages(McpMessageHandler next) => (message, ct) =>
    {
        if (message.JsonRpcMessage is JsonRpcError error)
        {
            error.Error = SafeDetails(error.Error.Code, error.Error.Data switch
            {
                JsonNode node => node,
                JsonElement json => JsonNode.Parse(json.GetRawText()),
                _ => null,
            });
        }
        else if (message.JsonRpcMessage is JsonRpcResponse { Result: JsonObject result }
            && result["isError"] is JsonValue flag && flag.TryGetValue<bool>(out var isError) && isError)
        {
            var text = result["content"] is JsonArray { Count: 1 } content
                && content[0] is JsonObject item && item["text"] is JsonValue value && value.TryGetValue<string>(out var reason)
                && SafeToolMessages.Contains(reason) ? reason : SafeMessage;
            result.Remove("structuredContent");
            result["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = text });
        }

        return next(message, ct);
    };

    public static async Task<bool> RejectCredentialInRequestIdAsync(HttpContext context)
    {
        // The SDK uses the original ID to find the response stream. Reject unsafe IDs before handing it the request.
        var request = context.Request;
        request.EnableBuffering();
        try
        {
            var json = await JsonSerializer.DeserializeAsync<JsonElement>(request.Body, cancellationToken: context.RequestAborted);
            if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty("id", out var id)
                || id.ValueKind != JsonValueKind.String || !ContainsBearer(id.GetString()!, context))
            {
                return false;
            }
        }
        catch (JsonException)
        {
            return false; // Let the SDK handle malformed JSON as a protocol error.
        }
        finally
        {
            request.Body.Position = 0;
        }

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { jsonrpc = "2.0", id = (object?)null, error = SafeDetails(-32600, null) },
            cancellationToken: context.RequestAborted);
        return true;
    }

    public static async Task SanitizeTransportAsync(HttpContext context, RequestDelegate next)
    {
        var response = context.Response;
        var body = response.Body;
        using var capture = new TransportErrorStream(response, body);
        response.Body = capture;
        try
        {
            await next(context);
        }
        finally
        {
            response.Body = body;
        }

        if (!capture.TryReadError(out var bytes))
        {
            return;
        }

        response.ContentLength = null;
        var safe = ReadSafeError(bytes, context);
        await response.WriteAsJsonAsync(safe, cancellationToken: context.RequestAborted);
    }

    private static object ReadSafeError(ReadOnlyMemory<byte> bytes, HttpContext context)
    {
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(bytes.Span);
        }
        catch (JsonException)
        {
            root = null;
        }

        var obj = root as JsonObject;
        var error = obj?["error"] as JsonObject;
        var code = error?["code"] is JsonValue codeValue && codeValue.TryGetValue<int>(out var value)
            ? value
            : -32600;
        var id = obj?["id"] as JsonValue;
        if (id?.TryGetValue<string>(out var text) == true && ContainsBearer(text, context))
        {
            id = null;
        }

        var details = SafeDetails(code, error?["data"]);
        return new { jsonrpc = "2.0", id, error = details };
    }

    private static JsonRpcErrorDetail SafeDetails(int code, JsonNode? inputData)
    {
        var result = new JsonRpcErrorDetail { Code = code, Message = SafeMessage };
        if (code == (int)McpErrorCode.UnsupportedProtocolVersion
            && inputData is JsonObject data && data["supported"] is JsonArray supported)
        {
            result.Data = new JsonObject
            {
                ["supported"] = new JsonArray(supported
                    .OfType<JsonValue>()
                    .Where(item => item.TryGetValue<string>(out var value)
                        && DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    .Select(item => item.DeepClone()).ToArray()),
            };
        }

        return result;
    }

    private static bool ContainsBearer(string value, HttpContext? context) =>
        AuthenticationHeaderValue.TryParse(context?.Request.Headers.Authorization.ToString(), out var header)
        && header.Parameter is { Length: > 0 } secret
        && value.Contains(secret, StringComparison.Ordinal);

    private sealed class TransportErrorStream(HttpResponse response, Stream destination) : Stream
    {
        private readonly MemoryStream _captured = new();

        private bool Capture =>
            response.StatusCode >= 400 && response.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) == true;

        public bool TryReadError(out ReadOnlyMemory<byte> bytes)
        {
            bytes = _captured.ToArray();
            return bytes.Length > 0;
        }

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Flush()
        {
            if (!Capture)
            {
                destination.Flush();
            }
        }

        public override Task FlushAsync(CancellationToken cancellationToken) =>
            Capture ? Task.CompletedTask : destination.FlushAsync(cancellationToken);

        public override void Write(byte[] buffer, int offset, int count) =>
            (Capture ? _captured : destination).Write(buffer, offset, count);

        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            (Capture ? _captured : destination).WriteAsync(buffer, offset, count, cancellationToken);

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) =>
            (Capture ? _captured : destination).WriteAsync(buffer, cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _captured.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
