using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using HT.Application.Accounts;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpToolDiscoveryTests(HostFixture host)
{
    [Fact]
    public async Task DiscoveryRequiresABearerAndExposesOnlyTheApprovedTools()
    {
        using var client = host.CreateBrowser();
        using var denied = await SendAsync(client, "tools/list");
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        Assert.Contains(denied.Headers.WwwAuthenticate, value => value.Scheme == "Bearer");
        Assert.Empty(await denied.Content.ReadAsStringAsync());

        var bearer = await IssueAsync(host);
        using var allowed = await SendAsync(client, "tools/list", bearer);
        using var document = await ReadAsync(allowed);
        var tools = document.RootElement.GetProperty("result").GetProperty("tools").EnumerateArray().ToArray();
        Assert.Equal(
            new[] { "browse_catalog", "get_catalog_habit", "get_catalog_habit_performance", "get_consistency_bands",
                "get_personal_report", "get_range_consistency", "list_current_goals", "list_evaluation_results",
                "list_goal_attempts", "list_goal_history" },
            tools.Select(tool => tool.GetProperty("name").GetString()).Order(StringComparer.Ordinal));
        Assert.All(tools, tool =>
        {
            Assert.False(string.IsNullOrWhiteSpace(tool.GetProperty("description").GetString()));
            Assert.True(tool.GetProperty("annotations").GetProperty("readOnlyHint").GetBoolean());
            var schema = tool.GetProperty("inputSchema");
            Assert.Equal("object", schema.GetProperty("type").GetString());
            Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
        });
    }

    [Theory]
    [InlineData("get_consistency_bands", "{\"accountId\":\"ignored\"}")]
    [InlineData("browse_catalog", "{\"category\":\"invalid\"}")]
    [InlineData("get_catalog_habit", "{\"habitId\":null}")]
    [InlineData("get_catalog_habit_performance", "{\"habitId\":17}")]
    public async Task PublicToolsRejectInvalidArguments(string name, string arguments)
    {
        using var client = host.CreateBrowser();
        var bearer = await IssueAsync(host);
        using var response = await SendAsync(client, "tools/call", bearer, $$"""{"name":"{{name}}","arguments":{{arguments}}}""");
        using var document = await ReadAsync(response);
        Assert.True(document.RootElement.GetProperty("result").GetProperty("isError").GetBoolean());
    }

    internal static async Task<string> IssueAsync(HostFixture host)
    {
        const string password = "test-password-123";
        var address = $"mcp-{Guid.NewGuid():N}@example.com";
        await host.CreateAccountAsync(address, password);
        Assert.True(Email.TryParse(address, out var email));
        await using var scope = host.Services.CreateAsyncScope();
        var account = await scope.ServiceProvider.GetRequiredService<IAccountStore>().FindByEmailAsync(email, CancellationToken.None);
        var user = ActingUser.ForAccount(account!.Id, Role.RegisteredUser);
        var result = await scope.ServiceProvider.GetRequiredService<McpCredentialService>()
            .IssueAsync(user, host.Clock.GetUtcNow(), CancellationToken.None);
        return Assert.IsType<string>(result.Secret);
    }

    internal static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string? bearer = null,
        string? parameters = null)
    {
        var body = $$"""{"jsonrpc":"2.0","id":1,"method":"{{method}}","params":{{parameters ?? "{}"}}}""";
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri("/mcp", UriKind.Relative));
        request.Headers.Accept.ParseAdd("application/json, text/event-stream");
        request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", "2025-11-25");
        request.Headers.Authorization = bearer is null ? null : new AuthenticationHeaderValue("Bearer", bearer);
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        return await client.SendAsync(request);
    }

    internal static async Task<JsonDocument> ReadAsync(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        var text = await response.Content.ReadAsStringAsync();
        if (response.Content.Headers.ContentType?.MediaType == "text/event-stream")
        {
            text = text.Split('\n').First(line => line.StartsWith("data:", StringComparison.Ordinal))[5..].Trim();
        }

        return JsonDocument.Parse(text);
    }
}
