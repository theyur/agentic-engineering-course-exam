using System.Net;
using HT.Application.Administration;
using HT.Domain.Accounts;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Host;

/// <summary>
/// HP-004, HP-009: who reaches /admin/accounts, and the administrator's prerendered page with the Tabs and its rows,
/// through the real host by GET. The shared HT-UI database holds other classes' accounts, so these tests find their own
/// by their prefixed emails and assert no count or absolute position (the bUnit tests check the rest).
/// </summary>
[Collection(HostCollection.Name)]
public sealed class AdminAccountsHostTests(HostFixture host)
{
    private const string Address = "/admin/accounts";
    private const string TabsStart = "<nav class=\"ht-tabs\" aria-label=\"Administration sections\">";

    private static string Email(string who) => $"ui-aa-{who}-{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task HP_009_an_anonymous_visitor_is_sent_to_sign_in()
    {
        using var browser = host.CreateBrowser();

        using var response = await browser.GetAsync(new Uri(Address, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://localhost/sign-in?returnUrl=" + Uri.EscapeDataString(Address), response.RedirectTarget(browser));
    }

    [Fact]
    public async Task HP_009_a_registered_user_gets_the_Not_found_page()
    {
        var other = Email("listed");
        await host.CreateAccountAsync(other, "walking42");
        using var browser = await host.SignedInBrowserAsync(Email("user"), Role.RegisteredUser);

        var (status, html) = await browser.GetPageAsync(Address);

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Administration", html, StringComparison.Ordinal);
        Assert.DoesNotContain(other, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Only administrators", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_004_the_administrators_page_has_the_Tabs_with_Accounts_current_and_its_account_rows()
    {
        var active = Email("active");
        var deactivated = Email("deactivated");
        await host.CreateAccountAsync(active, "walking42");
        var gone = await host.CreateAccountAsync(deactivated, "walking42");
        var administratorEmail = Email("admin");
        var (browser, administrator) = await host.SignedInAccountAsync(administratorEmail, Role.Administrator);
        using var _ = browser;
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var result = await scope.ServiceProvider.GetRequiredService<AccountAdministrationService>().DeactivateAsync(
                ActingUser.ForAccount(administrator, Role.Administrator), gone.Id, "Ui-Aa spam reason", CancellationToken.None);
            Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, result.Outcome);
        }

        var (status, html) = await browser.GetPageAsync(Address);
        var (filteredStatus, filtered) = await browser.GetPageAsync(Address + "?filter=deactivated");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (status, filteredStatus));
        Assert.Contains("<h1>Administration</h1>", html, StringComparison.Ordinal);
        Assert.Contains(TabsStart + "<a class=\"ht-tab\" href=\"/admin\">Catalog<span class=\"ht-count\">", html, StringComparison.Ordinal);
        Assert.Matches("<a class=\"ht-tab\" href=\"/admin/feedback\">Feedback<span class=\"ht-count\">[0-9]+</span></a><a class=\"ht-tab\" href=\"/admin/accounts\" aria-current=\"page\">Accounts</a></nav>",
            html);
        Assert.Contains($"<td><b>{active}</b></td>", html, StringComparison.Ordinal);
        Assert.Contains($"<td><b>{deactivated}</b></td>", html, StringComparison.Ordinal);
        Assert.Contains("Ui-Aa spam reason", html, StringComparison.Ordinal);
        Assert.Contains($"aria-label=\"Deactivate {active}\"", html, StringComparison.Ordinal);
        Assert.Contains($"aria-label=\"Reactivate {deactivated}\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain($"<td><b>{administratorEmail}</b></td>", html, StringComparison.Ordinal);
        Assert.Contains("Accounts show only sign-in and community data.", html, StringComparison.Ordinal);
        Assert.True(
            html.IndexOf(active, StringComparison.Ordinal) < html.IndexOf(deactivated, StringComparison.Ordinal),
            "The accounts are in email order.");

        Assert.Contains($"<td><b>{deactivated}</b></td>", filtered, StringComparison.Ordinal);
        Assert.DoesNotContain(active, filtered, StringComparison.Ordinal);
        Assert.Contains("<button type=\"button\" aria-pressed=\"true\">Deactivated</button>", filtered, StringComparison.Ordinal);
    }
}
