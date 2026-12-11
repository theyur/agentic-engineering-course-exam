using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using HT.Application.Accounts;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Time;
using HT.Ui.Mcp;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using static HT.UiTests.Host.McpAuthenticationHostTests;

namespace HT.UiTests.Host;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class McpErrorHostCollection : ICollectionFixture<McpErrorHost>
{
    public const string Name = "MCP error host";
}

public sealed class McpErrorHost : IAsyncLifetime
{
    internal const string Origin = "https://mcp-errors.example.com";
    private const string Database = "HT-UI-MCP-ERROR";
    private readonly DerivedDatabaseHost _database = new(Database, new Dictionary<string, string?>
    {
        ["Mcp:PublicOrigin"] = Origin,
        ["Operator:AdministratorEmail"] = "mcp-error-test-admin@example.com",
        ["Operator:AdministratorPassword"] = "test-only-admin-password-7",
        ["Operator:DemoPassword"] = "",
    });

    internal WebApplicationFactory<Program> Server { get; private set; } = null!;
    internal string Token { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await DerivedDatabaseHost.ResetAsync(Database);
        Server = _database.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        await using var scope = Server.Services.CreateAsyncScope();
        Assert.True(Email.TryParse("mcp-errors@example.com", out var email));
        var now = scope.ServiceProvider.GetRequiredService<TimeProvider>().GetUtcNow();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>().CreateAsync(email, Role.RegisteredUser,
            "test-only-password-7", new NewAccountProfile(null, NamedTimeZone.Utc, now), CancellationToken.None);
        var user = ActingUser.ForAccount(created.Account!.Id, Role.RegisteredUser);
        Token = Assert.IsType<string>((await scope.ServiceProvider.GetRequiredService<McpCredentialService>()
            .IssueAsync(user, now, CancellationToken.None)).Secret);
    }

    public async Task DisposeAsync()
    {
        await _database.DisposeAsync();
    }

    internal IEnumerable<string?> LogValues() => _database.Logs.Entries
        .SelectMany(entry => new[] { entry.Message, entry.Exception?.ToString() });
}

[Collection(McpErrorHostCollection.Name)]
public sealed class McpErrorBoundaryHostTests(McpErrorHost host)
{
    private const string Sentinel = "mcp-private-exception-or-input-sentinel";
    private const string UnsupportedType = "The content type is not supported.";
    private const string Failure = "The MCP request failed.";
    private const string List = """{"jsonrpc":"2.0","id":9,"method":"tools/list"}""";

    [Theory]
    [InlineData("application/json", "unsupported-charset")]
    [InlineData("application/json", "utf-16")]
    [InlineData("text/plain", "utf-8")]
    public async Task Unsupported_content_returns_fixed_415_in_development(string mediaType, string charset)
    {
        using var client = CreateClient(host.Server);
        using var request = CreateRequest(List, host.Token);
        request.Content!.Headers.ContentType = new MediaTypeHeaderValue(mediaType) { CharSet = charset };
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
        Assert.Equal(UnsupportedType, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Invalid_version_preserves_the_safe_id_and_negotiation_metadata()
    {
        using var client = CreateClient(host.Server);
        using var request = CreateRequest(List, host.Token, version: Sentinel);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        AssertSafe(body);
        using var json = JsonDocument.Parse(body);
        Assert.Equal(9, json.RootElement.GetProperty("id").GetInt32());
        var supported = json.RootElement.GetProperty("error").GetProperty("data").GetProperty("supported");
        Assert.Contains(supported.EnumerateArray(), value => value.GetString() == "2026-07-28");
    }

    [Fact]
    public async Task Initialize_handshake_preserves_the_negotiated_version_for_legacy_clients()
    {
        var payload = JsonSerializer.Serialize(new
        {
            jsonrpc = "2.0", id = 10, method = "initialize",
            @params = new { protocolVersion = "2025-11-25", capabilities = new { }, clientInfo = new { name = "phase6-test", version = "1" } },
        });
        using var client = CreateClient(host.Server);
        using var request = CreateRequest(payload, host.Token);
        using var response = await client.SendAsync(request);
        using var hello = await McpToolDiscoveryTests.ReadAsync(response);
        Assert.Equal(10, hello.RootElement.GetProperty("id").GetInt32());
        var result = hello.RootElement.GetProperty("result");
        Assert.Equal("2025-11-25", result.GetProperty("protocolVersion").GetString());
        Assert.True(result.GetProperty("capabilities").TryGetProperty("tools", out _));
    }

    [Fact]
    public async Task Mismatched_initialize_metadata_keeps_the_error_code_and_redacts_values()
    {
        var payload = JsonSerializer.Serialize(new
        {
            jsonrpc = "2.0", id = 11, method = "initialize",
            @params = new { protocolVersion = Sentinel, capabilities = new { }, clientInfo = new { name = "phase6-test", version = "1" } },
        });
        using var client = CreateClient(host.Server);
        using var request = CreateRequest(payload, host.Token);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        AssertSafe(body);
        using var error = JsonDocument.Parse(body);
        Assert.Equal(11, error.RootElement.GetProperty("id").GetInt32());
        Assert.Equal((int)McpErrorCode.HeaderMismatch, error.RootElement.GetProperty("error").GetProperty("code").GetInt32());
    }

    [Fact]
    public async Task Dispatch_setup_fault_returns_fixed_500_in_development()
    {
        using var server = host.Server.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.Configure<McpServerOptions>(_ => throw new InvalidOperationException(Sentinel))));
        using var client = CreateClient(server);
        using var request = CreateRequest(List, host.Token);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(Failure, await response.Content.ReadAsStringAsync());
        Assert.All(host.LogValues(), AssertSafe);
    }

    [Theory]
    [InlineData("{\"jsonrpc\":\"2.0\",\"id\":9,\"method\":")]
    [InlineData("{\"jsonrpc\":\"2.0\",\"id\":9,\"method\":{}}")]
    public async Task Malformed_messages_have_a_fixed_protocol_error(string payload)
    {
        using var client = CreateClient(host.Server);
        using var request = CreateRequest(payload, host.Token);
        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        AssertSafe(body);
        Assert.Contains("\"error\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unknown_tool_does_not_reflect_its_name_or_the_credential_in_its_id()
    {
        using var client = CreateClient(host.Server);
        var payload = JsonSerializer.Serialize(new { jsonrpc = "2.0", id = host.Token, method = "tools/call", @params = new { name = Sentinel } });
        using var request = CreateRequest(payload, host.Token);
        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        AssertSafe(body);
        Assert.Contains("\"error\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Authentication_fault_returns_fixed_500_without_unsafe_diagnostics_in_development()
    {
        var (listener, activities) = CaptureActivities();
        using var trace = listener;
        using var server = host.Server.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.AddScoped<IMcpCredentialStore, FailingCredentialStore>()));
        using var client = CreateClient(server);
        using var request = CreateRequest(List, host.Token, "/mcp?detail=" + Sentinel);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(Failure, await response.Content.ReadAsStringAsync());
        Assert.NotEmpty(activities);
        Assert.All(activities.SelectMany(activity => activity.TagObjects.Select(tag => tag.Value?.ToString())
            .Concat(activity.Events.SelectMany(entry => entry.Tags.Select(tag => tag.Value?.ToString())))), AssertSafe);
        Assert.All(host.LogValues(), AssertSafe);
    }

    [Theory]
    [InlineData("{\"scope\":\"ownGoals\",\"from\":17,\"through\":\"2026-11-02\"}")]
    [InlineData("{\"scope\":\"ownGoals\",\"from\":\"mcp-private-exception-or-input-sentinel\",\"through\":\"2026-11-02\"}")]
    public async Task A_known_tool_with_wrong_binding_returns_a_safe_tool_error(string arguments)
    {
        using var client = CreateClient(host.Server);
        using var response = await McpToolDiscoveryTests.SendAsync(client, "tools/call", host.Token,
            """{"name":"list_evaluation_results","arguments":""" + arguments + "}");
        using var json = await McpToolDiscoveryTests.ReadAsync(response);
        Assert.True(json.RootElement.GetProperty("result").GetProperty("isError").GetBoolean());
        AssertSafe(json.RootElement.GetRawText());
        Assert.All(host.LogValues(), AssertSafe);
    }

    [Fact]
    public async Task Tool_exception_and_unsafe_tool_error_content_are_sanitized()
    {
        using var server = host.Server.WithWebHostBuilder(builder => builder.ConfigureServices(services => services.AddMcpServer().WithTools(
        [
            new McpTool("phase6_throw", "Test-only fault.", [], (_, _, _) => throw new McpException(Sentinel)),
            new McpTool("phase6_error", "Test-only error.", [], (_, _, _) => ValueTask.FromResult(McpToolResult.Error(Sentinel))),
        ])));
        using var client = CreateClient(server);
        foreach (var name in new[] { "phase6_throw", "phase6_error" })
        {
            using var response = await McpToolDiscoveryTests.SendAsync(client, "tools/call", host.Token,
                JsonSerializer.Serialize(new { name, arguments = new { } }));
            var body = await response.Content.ReadAsStringAsync();
            AssertSafe(body);
            Assert.Contains("error", body, StringComparison.OrdinalIgnoreCase);
        }

        Assert.All(host.LogValues(), AssertSafe);
    }

    [Fact]
    public async Task Exception_boundary_aborts_a_started_response_and_treats_cancellation_as_cancellation()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
        builder.WebHost.UseTestServer();
        await using var server = builder.Build();
        server.UseMiddleware<McpExceptionBoundary>();
        server.Run(async context =>
        {
            if (context.Request.Path == "/cancel")
            {
                context.RequestAborted = new CancellationToken(true);
                throw new OperationCanceledException(context.RequestAborted);
            }

            context.Response.ContentType = "text/event-stream";
            await context.Response.WriteAsync("data: ready\n\n");
            throw new InvalidOperationException(Sentinel);
        });
        await server.StartAsync();
        using var client = server.GetTestClient();
        client.Timeout = TimeSpan.FromSeconds(8);
        using var response = await client.GetAsync("/started", HttpCompletionOption.ResponseHeadersRead);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var aborted = await Record.ExceptionAsync(() => response.Content.ReadAsStringAsync());
        Assert.NotNull(aborted);
        AssertSafe(aborted.Message);
        var cancelled = await Record.ExceptionAsync(() => client.GetAsync("/cancel"));
        Assert.NotNull(cancelled);
        AssertSafe(cancelled.Message);
    }

    private static (ActivityListener Listener, ConcurrentQueue<Activity> Activities) CaptureActivities()
    {
        var activities = new ConcurrentQueue<Activity>();
        var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal),
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activities.Enqueue,
        };
        ActivitySource.AddActivityListener(listener);
        return (listener, activities);
    }

    private void AssertSafe(string? value)
    {
        Assert.False(value?.Contains(Sentinel, StringComparison.Ordinal) is true, "A private request or error detail escaped.");
        Assert.False(value?.Contains(host.Token, StringComparison.Ordinal) is true, "The bearer credential escaped.");
    }

    private sealed class FailingCredentialStore : IMcpCredentialStore
    {
        public Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(Sentinel);

        public Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<bool> ReplaceAsync(AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt,
            CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
