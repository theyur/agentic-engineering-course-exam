using Microsoft.Net.Http.Headers;

namespace HT.Ui.Mcp;

internal sealed partial class McpExceptionBoundary(RequestDelegate next, ILogger<McpExceptionBoundary> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            context.Abort();
        }
        catch (Exception)
        {
            LogRequestFailed(logger, context.TraceIdentifier);
            if (context.Response.HasStarted)
            {
                context.Abort();
                return;
            }

            context.Response.Clear();
            await WriteFixedStatusAsync(context, StatusCodes.Status500InternalServerError, "The MCP request failed.");
        }
    }

    internal static bool SupportsContentType(string? value) =>
        MediaTypeHeaderValue.TryParse(value, out var mediaType)
        && mediaType.MediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase)
        && (!mediaType.Charset.HasValue || mediaType.Charset.ToString().Trim('"').Equals("utf-8", StringComparison.OrdinalIgnoreCase));

    internal static Task WriteFixedStatusAsync(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "text/plain; charset=utf-8";
        return context.Response.WriteAsync(message, context.RequestAborted);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "MCP request failed. Trace ID: {TraceId}")]
    private static partial void LogRequestFailed(ILogger logger, string traceId);
}
