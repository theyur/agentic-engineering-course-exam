using System.Net;
using System.Text.Json;
using AngleSharp.Html.Dom;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpProfileGuidanceTests(HostFixture host)
{
    [Fact]
    public async Task HP_017_issued_token_response_contains_all_three_copyable_placeholder_examples()
    {
        const string email = "mcp-profile-guidance@example.com";
        await host.CreateAccountAsync(email, McpProfileHostTests.Password);
        using var browser = host.CreateBrowser();
        await McpProfileHostTests.SignInAsync(browser, email);
        var form = await browser.GetFormAsync("/profile", "mcp-issue");

        using var response = await browser.PostFormAsync("/profile", form, []);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = McpProfileHostTests.Parse(await response.Content.ReadAsStringAsync());
        var secret = Assert.IsAssignableFrom<IHtmlInputElement>(result.QuerySelector("#mcp-token")).Value;
        Assert.NotEmpty(secret);
        var endpoint = Assert.IsAssignableFrom<IHtmlInputElement>(result.QuerySelector("#mcp-endpoint")).Value;
        Assert.StartsWith("https://", endpoint, StringComparison.Ordinal);
        Assert.EndsWith("/mcp", endpoint, StringComparison.Ordinal);
        using var lm = JsonDocument.Parse(Example("mcp-lm-studio"));
        var lmServer = lm.RootElement.GetProperty("mcpServers").GetProperty("habit-tracker");
        Assert.Equal(endpoint, lmServer.GetProperty("url").GetString());
        Assert.Equal("Bearer <TOKEN>", lmServer.GetProperty("headers").GetProperty("Authorization").GetString());

        using var claude = JsonDocument.Parse(Example("mcp-claude"));
        var claudeServer = claude.RootElement.GetProperty("mcpServers").GetProperty("habit-tracker");
        Assert.Equal("http", claudeServer.GetProperty("type").GetString());
        Assert.Equal(endpoint, claudeServer.GetProperty("url").GetString());
        Assert.Equal("Bearer ${HABIT_TRACKER_MCP_TOKEN}", claudeServer.GetProperty("headers").GetProperty("Authorization").GetString());

        Assert.Equal(new[]
        {
            "[mcp_servers.habit_tracker]", $"url = \"{endpoint}\"", "bearer_token_env_var = \"HABIT_TRACKER_MCP_TOKEN\"",
        }, Example("mcp-codex").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
        var text = result.QuerySelector("#mcp-access")!.TextContent;
        Assert.Contains("update your client with the new token", text, StringComparison.Ordinal);
        Assert.Contains("hosted demo clears tokens on refresh", text, StringComparison.Ordinal);
        Assert.Contains("Notes and reasons stay private", text, StringComparison.Ordinal);
        Assert.Contains("expires after 30 days", text, StringComparison.Ordinal);
        Assert.Contains("Revoking it blocks the assistant on its next request.", text, StringComparison.Ordinal);
        Assert.Contains("Program → Install → Edit mcp.json", text, StringComparison.Ordinal);
        Assert.Contains("private prompt or secret store", text, StringComparison.Ordinal);

        string Example(string id)
        {
            var copy = result.QuerySelector($"button[data-ht-copy='{id}']");
            Assert.NotNull(copy);
            var textArea = Assert.IsAssignableFrom<IHtmlTextAreaElement>(
                result.GetElementById(copy.GetAttribute("data-ht-copy")!));
            Assert.True(textArea.HasAttribute("readonly"));
            Assert.Null(textArea.Closest("[data-ht-mcp-reveal]"));
            Assert.False(textArea.Value.Contains(secret, StringComparison.Ordinal), "The copied example exposed the issued secret.");
            Assert.False(copy.OuterHtml.Contains(secret, StringComparison.Ordinal), "The copy control exposed the issued secret.");
            return textArea.Value;
        }
    }
}
