using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace HT.Ui.Mcp;

internal sealed class McpBearerHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    McpCredentialService credentials,
    TimeProvider clock) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    internal const string SchemeName = "McpBearer";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization;
        if (header.Count != 1 || !AuthenticationHeaderValue.TryParse(header[0], out var authorization)
            || !authorization.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase)
            || authorization.Parameter is not { } secret)
        {
            return AuthenticateResult.NoResult();
        }

        var now = clock.GetUtcNow();
        var user = await credentials.ValidateAsync(secret, now, Context.RequestAborted);
        if (user?.AccountId is not { } id)
        {
            return AuthenticateResult.NoResult();
        }

        Context.Features.Set(new McpAuthenticatedRequest(user, now));
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id.ToString())], SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = "Bearer";
        return Task.CompletedTask;
    }
}

internal sealed record McpAuthenticatedRequest(ActingUser User, DateTimeOffset Now);
