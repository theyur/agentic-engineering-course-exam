using Bunit;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Ui.Components.Account;
using HT.Application.Accounts;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.UiTests.Components.Account;

public sealed class McpAccessTests : BunitContext
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void HP_015_a_valid_token_shows_labels_and_replacement_controls_without_revealing_a_secret()
    {
        var cut = RenderAccess(new McpCredentialSlot(Now, Now.AddDays(30)));

        Assert.Equal("MCP access", cut.Find("h2").TextContent);
        Assert.Contains("Valid token.", cut.Find("#mcp-access").TextContent, StringComparison.Ordinal);
        Assert.Equal("9 Dec 2026, 10:00 UTC", cut.Find("#mcp-issued").TextContent);
        Assert.Equal("8 Jan 2027, 10:00 UTC", cut.Find("#mcp-expires").TextContent);
        Assert.Equal(["Replace token", "Revoke token"], cut.FindAll("button[type=submit]").Select(button => button.TextContent));
        Assert.Empty(cut.FindAll("#mcp-token"));
    }

    [Fact]
    public void HP_017_the_copyable_MCP_fields_have_accessible_labels_and_copy_feedback()
    {
        var cut = RenderAccess(new McpCredentialSlot(null, null));

        Assert.Equal("Generate token", cut.Find("button[type=submit]").TextContent);
        Assert.Equal("polite", cut.Find("[data-ht-copy-status]").GetAttribute("aria-live"));
        foreach (var button in cut.FindAll("button[data-ht-copy]"))
        {
            var id = button.GetAttribute("data-ht-copy");
            Assert.NotNull(id);
            Assert.NotEmpty(cut.Find($"label[for='{id}']").TextContent.Trim());
            Assert.True(cut.Find($"#{id}").HasAttribute("readonly"));
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1)]
    public void Deactivated_accounts_end_the_browser_session_on_read_issue_or_revoke(int? formIndex)
    {
        var accounts = new FakeAccountStore();
        var account = accounts.Add("mcp-deactivated-component@example.com", "component-test-7");
        Services.AddSingleton<IAccountStore>(accounts);
        Services.AddSingleton<TimeProvider>(new FakeTimeProvider(Now));
        this.AddMcpAccess(new McpCredentialSlot(Now, Now.AddDays(30)));

        if (formIndex is null)
        {
            accounts.Deactivate(account.Id, Now, "Test deactivation");
        }

        var cut = Render<McpAccess>(parameters => parameters.Add(component => component.ActingUser,
            ActingUser.ForAccount(account.Id, Role.RegisteredUser)));

        if (formIndex is { } index)
        {
            accounts.Deactivate(account.Id, Now, "Test deactivation");
            cut.FindAll("form")[index].Submit();
        }

        this.AssertSessionEnded();
        Assert.Empty(cut.FindAll("#mcp-access"));
    }

    private IRenderedComponent<McpAccess> RenderAccess(McpCredentialSlot slot)
    {
        var store = new FakeAccountStore();
        var account = store.Add("mcp-access-component@example.com", "component-test-7");
        Services.AddSingleton<IAccountStore>(store);
        Services.AddSingleton<TimeProvider>(new FakeTimeProvider(Now));
        this.AddMcpAccess(slot);
        return Render<McpAccess>(parameters => parameters.Add(component => component.ActingUser,
            ActingUser.ForAccount(account.Id, Role.RegisteredUser)));
    }
}
