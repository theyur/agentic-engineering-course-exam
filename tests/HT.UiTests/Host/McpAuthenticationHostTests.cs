using System.Net;
using System.Net.Http.Headers;
using System.Text;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Ui.Mcp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using ModelContextProtocol.Server;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpAuthenticationHostTests(HostFixture host)
{
    private const string Probe = "phase6_dispatch_probe";

    [Fact]
    public async Task Origin_and_quota_checks_run_before_dispatch_and_quota_renews()
    {
        var dispatched = 0;
        var tool = new McpTool(Probe, "Test-only read.", [], (_, _, _) =>
        {
            Interlocked.Increment(ref dispatched);
            return ValueTask.FromResult(McpToolResult.Data(new { ok = true }));
        });
        using var server = host.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddMcpServer().WithTools([tool])));
        using var client = CreateClient(server);
        var first = await McpToolDiscoveryTests.IssueAsync(host);
        var second = await McpToolDiscoveryTests.IssueAsync(host);

        using var badOrigin = ProbeRequest(first, "https://untrusted.example.com");
        using var forbidden = await client.SendAsync(badOrigin);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(0, Volatile.Read(ref dispatched));

        for (var call = 0; call < 60; call++)
        {
            using var request = ProbeRequest(first, call == 0 ? "https://localhost" : null);
            using var allowed = await client.SendAsync(request);
            using var json = await McpToolDiscoveryTests.ReadAsync(allowed);
            Assert.True(json.RootElement.GetProperty("result").GetProperty("structuredContent").GetProperty("ok").GetBoolean());
        }

        using var rejectedRequest = ProbeRequest(first);
        using var rejected = await client.SendAsync(rejectedRequest);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.Equal(60, Volatile.Read(ref dispatched));
        var retry = Assert.IsType<TimeSpan>(rejected.Headers.RetryAfter?.Delta);
        Assert.InRange(retry, TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(1));

        using var otherRequest = ProbeRequest(second);
        using var other = await client.SendAsync(otherRequest);
        Assert.Equal(HttpStatusCode.OK, other.StatusCode);
        Assert.Equal(61, Volatile.Read(ref dispatched));

        await Task.Delay(retry + TimeSpan.FromSeconds(1));
        using var renewedRequest = ProbeRequest(first);
        using var renewed = await client.SendAsync(renewedRequest);
        Assert.Equal(HttpStatusCode.OK, renewed.StatusCode);
        Assert.Equal(62, Volatile.Read(ref dispatched));
    }

    [Fact]
    public async Task Only_https_and_the_single_bearer_header_authorize_the_mapped_transport()
    {
        using var client = host.CreateBrowser();
        var token = await McpToolDiscoveryTests.IssueAsync(host);
        using var insecure = CreateRequest("{}", token, "http://localhost/mcp");
        using var refused = await client.SendAsync(insecure);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);

        var methods = host.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.RoutePattern.RawText?.TrimEnd('/') == "/mcp")
            .SelectMany(endpoint => endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods)
            .Distinct(StringComparer.Ordinal).ToArray();
        Assert.Contains("POST", methods);
        foreach (var method in methods)
        {
            using var missing = new HttpRequestMessage(new HttpMethod(method), "/mcp");
            using var response = await client.SendAsync(missing);
            AssertBearerChallenge(response);
        }

        using var duplicate = CreateRequest("{}", null);
        duplicate.Headers.TryAddWithoutValidation("Authorization", new[] { "Bearer " + token, "Bearer " + token });
        using var duplicateResponse = await client.SendAsync(duplicate);
        AssertBearerChallenge(duplicateResponse);

        using var query = CreateRequest("{}", null, "/mcp?token=" + token);
        using var queryResponse = await client.SendAsync(query);
        AssertBearerChallenge(queryResponse);

        using var profile = new HttpRequestMessage(HttpMethod.Get, "/profile");
        profile.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var profileResponse = await client.SendAsync(profile);
        Assert.Equal(HttpStatusCode.Redirect, profileResponse.StatusCode);

        var email = $"mcp-cookie-{Guid.NewGuid():N}@example.com";
        await host.CreateAccountAsync(email, McpProfileHostTests.Password);
        await McpProfileHostTests.SignInAsync(client, email);
        using var cookieOnly = CreateRequest("{}");
        using var denied = await client.SendAsync(cookieOnly);
        AssertBearerChallenge(denied);
    }

    [Fact]
    public async Task The_same_client_reauthenticates_after_every_token_cutoff()
    {
        var clock = new FakeTimeProvider(host.Clock.GetUtcNow());
        using var server = host.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<TimeProvider>(clock)));
        using var client = CreateClient(server);
        var address = $"mcp-life-{Guid.NewGuid():N}@example.com";
        var account = await host.CreateAccountAsync(address, McpProfileHostTests.Password);
        var admin = await host.CreateAccountAsync($"mcp-admin-{Guid.NewGuid():N}@example.com", McpProfileHostTests.Password, Role.Administrator);
        var user = ActingUser.ForAccount(account.Id, Role.RegisteredUser);
        var administrator = ActingUser.ForAccount(admin.Id, Role.Administrator);
        await using var scope = server.Services.CreateAsyncScope();
        var credentials = scope.ServiceProvider.GetRequiredService<McpCredentialService>();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
        var administration = scope.ServiceProvider.GetRequiredService<AccountAdministrationService>();

        var expired = await IssueAsync();
        clock.Advance(TimeSpan.FromDays(30) - TimeSpan.FromTicks(1));
        await CheckAsync(expired, true);
        clock.Advance(TimeSpan.FromTicks(1));
        await CheckAsync(expired, false);

        var original = await IssueAsync();
        await CheckAsync(original, true);
        var replacement = await IssueAsync();
        await CheckAsync(original, false);
        await CheckAsync(replacement, true);
        Assert.Equal(McpCredentialOutcome.Revoked, (await credentials.RevokeAsync(user, clock.GetUtcNow(), CancellationToken.None)).Outcome);
        await CheckAsync(replacement, false);

        var beforePassword = await IssueAsync();
        Assert.Equal(PasswordChangeOutcome.Changed, (await accounts.ChangePasswordAsync(user,
            McpProfileHostTests.Password, "mcp-new-password-123", CancellationToken.None)).Outcome);
        await CheckAsync(beforePassword, false);

        var beforeDeactivation = await IssueAsync();
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, (await administration.DeactivateAsync(administrator,
            account.Id, "Test cutoff", CancellationToken.None)).Outcome);
        await CheckAsync(beforeDeactivation, false);
        Assert.Equal(AccountReactivateOutcome.Reactivated, (await administration.ReactivateAsync(administrator,
            account.Id, CancellationToken.None)).Outcome);
        await CheckAsync(beforeDeactivation, false);
        await CheckAsync(await IssueAsync(), true);

        async Task<string> IssueAsync() =>
            Assert.IsType<string>((await credentials.IssueAsync(user, clock.GetUtcNow(), CancellationToken.None)).Secret);

        async Task CheckAsync(string token, bool valid)
        {
            using var response = await McpToolDiscoveryTests.SendAsync(client, "tools/list", token);
            if (valid)
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
            else
            {
                AssertBearerChallenge(response);
            }
        }
    }

    private static void AssertBearerChallenge(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", Assert.Single(response.Headers.WwwAuthenticate).Scheme);
    }

    private static HttpRequestMessage ProbeRequest(string token, string? origin = null)
    {
        var body = System.Text.Json.JsonSerializer.Serialize(new { jsonrpc = "2.0", id = 1, method = "tools/call", @params = new { name = Probe, arguments = new { } } });
        var request = CreateRequest(body, token);
        if (origin is not null)
        {
            request.Headers.Add("Origin", origin);
        }

        return request;
    }

    internal static HttpClient CreateClient(WebApplicationFactory<Program> host)
    {
        var client = host.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false,
        });
        client.Timeout = TimeSpan.FromSeconds(8);
        return client;
    }

    internal static HttpRequestMessage CreateRequest(string body, string? token = null, string path = "/mcp", string version = "2025-11-25")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path);
        request.Headers.Authorization = token is null ? null : new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.ParseAdd("application/json, text/event-stream");
        request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", version);
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        return request;
    }
}
