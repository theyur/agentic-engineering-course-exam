using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.RateLimiting;
using ModelContextProtocol.AspNetCore;

namespace HT.Ui.Mcp;

internal static class McpEndpoint
{
    private const string Posts = "McpPosts";

    public static void AddMcpEndpoint(this IServiceCollection services)
    {
        services.AddSingleton(provider => new McpEndpointOptions(
            provider.GetRequiredService<IConfiguration>()[McpEndpointOptions.SectionKey]));
        services.AddHttpContextAccessor();
        services.AddAuthentication().AddScheme<AuthenticationSchemeOptions, McpBearerHandler>(
            McpBearerHandler.SchemeName, _ => { });
        services.AddAuthorizationBuilder().AddPolicy(McpBearerHandler.SchemeName, policy => policy
            .AddAuthenticationSchemes(McpBearerHandler.SchemeName)
            .RequireAuthenticatedUser());
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (rejected, _) =>
            {
                if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                {
                    rejected.HttpContext.Response.Headers.RetryAfter =
                        Math.Max(1, (int)Math.Ceiling(retry.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };
            options.AddPolicy(Posts, context =>
            {
                if (HttpMethods.IsPost(context.Request.Method)
                    && context.Features.Get<McpAuthenticatedRequest>()?.User.AccountId is { } account)
                {
                    return RateLimitPartition.GetFixedWindowLimiter(account, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        QueueLimit = 0,
                        Window = TimeSpan.FromMinutes(1),
                        AutoReplenishment = true,
                    });
                }

                return RateLimitPartition.GetNoLimiter(default(HT.Domain.Accounts.AccountId));
            });
        });
        services.AddMcpServer()
            .WithHttpTransport(options => options.SessionMode = HttpServerSessionMode.Stateless)
            .WithMessageFilters(filters => filters.AddOutgoingFilter(McpProtocolErrors.SanitizeMessages))
            .WithTools(McpPersonalTools.All().Concat(McpCatalogTools.All()).Concat(McpCommunityTools.All()));

        // The pinned HTTP SDK also registers a worker to expire idle stateful sessions.
        // This transport is stateless, so omit that registration and keep the host free of background work.
        var idleSessionWorker = services.SingleOrDefault(descriptor => descriptor.ServiceType == typeof(IHostedService)
            && descriptor.ImplementationType?.FullName == "ModelContextProtocol.AspNetCore.IdleTrackingBackgroundService");
        if (idleSessionWorker is not null)
        {
            services.Remove(idleSessionWorker);
        }
    }

    public static bool IsMcp(HttpContext context) =>
        context.Request.Path.Equals(McpEndpointOptions.Path, StringComparison.OrdinalIgnoreCase)
        || context.Request.Path.Equals(McpEndpointOptions.Path + "/", StringComparison.OrdinalIgnoreCase);

    public static void UseMcpBoundary(this WebApplication app)
    {
        app.UseWhen(IsMcp, branch =>
        {
            branch.UseMiddleware<McpExceptionBoundary>();
            branch.Use(async (context, next) =>
            {
                if (context.Features.Get<IStatusCodePagesFeature>() is { } statusPages)
                {
                    statusPages.Enabled = false;
                }

                var origin = context.Request.Headers.Origin;
                if (!context.Request.IsHttps)
                {
                    await McpExceptionBoundary.WriteFixedStatusAsync(context, 400, "MCP requires HTTPS.");
                    return;
                }

                if (origin.Count > 1 || (origin.Count == 1
                    && !context.RequestServices.GetRequiredService<McpEndpointOptions>().AllowsOrigin(origin[0])))
                {
                    await McpExceptionBoundary.WriteFixedStatusAsync(context, 403, "The origin is not allowed.");
                    return;
                }

                await McpProtocolErrors.SanitizeTransportAsync(context, next);
            });
        });
    }

    public static void UseMcpDispatchChecks(this WebApplication app) =>
        app.UseWhen(context => IsMcp(context) && HttpMethods.IsPost(context.Request.Method)
            && context.Features.Get<McpAuthenticatedRequest>() is not null, branch => branch.Use(async (context, next) =>
        {
            if (!McpExceptionBoundary.SupportsContentType(context.Request.ContentType))
            {
                await McpExceptionBoundary.WriteFixedStatusAsync(context,
                    StatusCodes.Status415UnsupportedMediaType, "The content type is not supported.");
                return;
            }

            if (!await McpProtocolErrors.RejectCredentialInRequestIdAsync(context))
            {
                await next(context);
            }
        }));

    public static void MapMcpEndpoint(this WebApplication app) =>
        app.MapMcp(McpEndpointOptions.Path)
            .RequireAuthorization(McpBearerHandler.SchemeName)
            .RequireRateLimiting(Posts)
            .Finally(endpoint =>
            {
                // Content validation belongs behind bearer authorization and the account quota.
                // Remove the SDK's media-type matcher so it cannot return a bare 415 before that pipeline.
                for (var index = endpoint.Metadata.Count - 1; index >= 0; index--)
                {
                    if (endpoint.Metadata[index] is IAcceptsMetadata)
                    {
                        endpoint.Metadata.RemoveAt(index);
                    }
                }
            });
}
