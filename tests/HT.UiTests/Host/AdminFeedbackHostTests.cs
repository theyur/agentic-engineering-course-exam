using System.Net;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Host;

/// <summary>
/// HP-003, HP-009: who reaches /admin/feedback, and the administrator's prerendered page with the Tabs, the All list and an
/// item's detail card through its row anchor, through the real host by GET. The items are arranged through the host's
/// services (sent as a prefixed registered user, then noted and resolved as the host's administrator). The shared HT-UI
/// database holds other classes' feedback, so these tests find their own by their prefixed messages and assert no count
/// or absolute position (the bUnit tests check the rest).
/// </summary>
[Collection(HostCollection.Name)]
public sealed class AdminFeedbackHostTests(HostFixture host)
{
    private const string Address = "/admin/feedback";
    private const string TabsStart = "<nav class=\"ht-tabs\" aria-label=\"Administration sections\">";

    private static string Email(string who) => $"ui-af-{who}-{Guid.NewGuid():N}@example.com";

    private static CancellationToken None => CancellationToken.None;

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = host.Services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>Sends <paramref name="message"/> as a new prefixed registered user through the host's FeedbackService.</summary>
    private async Task SendAsync(string message)
    {
        var sender = await host.CreateAccountAsync(Email("sender"), "walking42");
        var sent = await WithAsync<FeedbackService, FeedbackSendResult>(
            s => s.SendAsync(ActingUser.ForAccount(sender.Id, Role.RegisteredUser), FeedbackTopic.IdeaForTheApp, message, None));
        Assert.Equal(FeedbackSendOutcome.Sent, sent.Outcome);
    }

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
        var message = $"Ui-Af hidden {Guid.NewGuid():N}";
        await SendAsync(message);
        using var browser = await host.SignedInBrowserAsync(Email("user"), Role.RegisteredUser);

        var (status, html) = await browser.GetPageAsync(Address + "?filter=all");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Administration", html, StringComparison.Ordinal);
        Assert.DoesNotContain(message, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Only administrators", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_003_the_administrators_page_has_the_Tabs_and_an_open_item_sent_through_the_hosts_services()
    {
        var message = $"Ui-Af open {Guid.NewGuid():N}";
        await SendAsync(message);
        var (browser, _) = await host.SignedInAccountAsync(Email("admin"), Role.Administrator);
        using var signedIn = browser;

        var (status, html) = await browser.GetPageAsync(Address);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("<h1>Administration</h1>", html, StringComparison.Ordinal);
        Assert.Contains(TabsStart + "<a class=\"ht-tab\" href=\"/admin\">Catalog<span class=\"ht-count\">", html, StringComparison.Ordinal);
        Assert.Matches("<a class=\"ht-tab\" href=\"/admin/feedback\" aria-current=\"page\">Feedback<span class=\"ht-count\">[0-9]+</span></a>", html);
        Assert.Contains("<button type=\"button\" aria-pressed=\"true\">Open</button>", html, StringComparison.Ordinal);
        Assert.Contains($"<td class=\"ht-cell--clip\">{message}</td>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_003_the_All_list_and_the_row_anchor_show_a_resolved_item_with_its_note()
    {
        var suffix = Guid.NewGuid().ToString("N");
        var message = $"Ui-Af resolved {suffix}";
        var note = $"Ui-Af note {suffix}";
        await SendAsync(message);
        var (browser, administrator) = await host.SignedInAccountAsync(Email("admin"), Role.Administrator);
        using var signedIn = browser;
        var admin = ActingUser.ForAccount(administrator, Role.Administrator);
        var id = Assert.Single((await WithAsync<FeedbackReviewService, FeedbackListResult>(s => s.ListAsync(admin, FeedbackFilter.All, suffix, None))).Items).Id;
        Assert.Equal(FeedbackNoteOutcome.Saved, (await WithAsync<FeedbackReviewService, FeedbackNoteResult>(s => s.SaveNoteAsync(admin, id, note, None))).Outcome);
        Assert.Equal(FeedbackStateOutcome.Resolved, (await WithAsync<FeedbackReviewService, FeedbackStateResult>(s => s.ResolveAsync(admin, id, None))).Outcome);
        var anchor = $"{Address}?filter=all&feedback={id.Value}";

        var (allStatus, all) = await browser.GetPageAsync(Address + "?filter=all");
        var (openStatus, open) = await browser.GetPageAsync(Address);
        var (detailStatus, detail) = await browser.GetPageAsync(anchor);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (allStatus, openStatus, detailStatus));
        Assert.Contains("<button type=\"button\" aria-pressed=\"true\">All</button>", all, StringComparison.Ordinal);
        var start = all.IndexOf($"feedback={id.Value}", StringComparison.Ordinal);
        Assert.True(start >= 0, "The All list has the item's row anchor.");
        var row = all[start..all.IndexOf("</tr>", start, StringComparison.Ordinal)];
        Assert.Contains($"<td class=\"ht-cell--clip\">{message}</td>", row, StringComparison.Ordinal);
        Assert.Contains("<span class=\"ht-chip\">Resolved</span>", row, StringComparison.Ordinal);
        Assert.Contains("Reopen", row, StringComparison.Ordinal);
        Assert.Contains($"href=\"/admin/feedback?filter=all&amp;feedback={id.Value}\"", all, StringComparison.Ordinal);
        Assert.DoesNotContain(note, all, StringComparison.Ordinal);
        Assert.DoesNotContain(message, open, StringComparison.Ordinal);

        Assert.Contains("<tr class=\"ht-row--selected\">", detail, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Selected feedback\"", detail, StringComparison.Ordinal);
        Assert.Contains($"<blockquote class=\"ht-quote\">{message}</blockquote>", detail, StringComparison.Ordinal);
        Assert.Contains(note, detail, StringComparison.Ordinal);
    }
}
