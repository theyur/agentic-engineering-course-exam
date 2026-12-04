using System.Net;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// HP-004, HP-006: who reaches /admin/suggestions, the Admin Tabs on both administration pages, and the parameter that
/// picks the current entry, through the real host by GET. The shared HT-UI database holds other classes' suggestions,
/// so these tests find their own by their prefixed names and assert no count or absolute position (the counts are the
/// bUnit tests').
/// </summary>
[Collection(HostCollection.Name)]
public sealed class AdminSuggestionsHostTests(HostFixture host)
{
    private const string TabsStart = "<nav class=\"ht-tabs\" aria-label=\"Administration sections\">";

    public static TheoryData<string> Addresses => new("/admin/suggestions", "/admin/suggestions?suggestion={id}");

    private static string Email(string who) => $"ui-as-{who}-{Guid.NewGuid():N}@example.com";

    private static string Name(string what) => $"Ui-As {what} {Guid.NewGuid():N}"[..30];

    /// <summary>A custom habit of a new registered user, suggested for the catalog; returns its waiting suggestion's identifier.</summary>
    private async Task<HabitSuggestionId> SuggestAsync(AccountId administrator, string name, string? message = null)
    {
        var owner = await host.CreateAccountAsync(Email("owner"), "walking42");
        var habit = await host.ArrangeCustomHabitAsync(owner.Id, Definition(name, Category.Body));
        await host.SuggestCustomHabitAsync(owner.Id, habit, message);

        await using var scope = host.Services.CreateAsyncScope();
        var queue = await scope.ServiceProvider.GetRequiredService<SuggestionReviewService>()
            .ListQueueAsync(ActingUser.ForAccount(administrator, Role.Administrator), CancellationToken.None);
        Assert.Equal(SuggestionQueueOutcome.Found, queue.Outcome);
        return queue.Entries.Single(e => e.Name == name).Id;
    }

    private async Task<string> AddressAsync(string template)
    {
        if (!template.Contains("{id}", StringComparison.Ordinal))
        {
            return template;
        }

        var administrator = await host.CreateAccountAsync(Email("admin"), "walking42", Role.Administrator);
        var id = await SuggestAsync(administrator.Id, Name("Shower"));
        return template.Replace("{id}", id.Value.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Addresses))]
    public async Task HP_006_an_anonymous_visitor_is_sent_to_sign_in(string template)
    {
        var address = await AddressAsync(template);
        using var browser = host.CreateBrowser();

        using var response = await browser.GetAsync(new Uri(address, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://localhost/sign-in?returnUrl=" + Uri.EscapeDataString(address), response.RedirectTarget(browser));
    }

    [Theory]
    [MemberData(nameof(Addresses))]
    public async Task HP_006_a_registered_user_gets_the_Not_found_page_that_admin_shows(string template)
    {
        var address = await AddressAsync(template);
        using var browser = await host.SignedInBrowserAsync(Email("user"), Role.RegisteredUser);

        var (status, html) = await browser.GetPageAsync(address);
        var (adminStatus, adminHtml) = await browser.GetPageAsync("/admin");

        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (status, adminStatus));
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.Contains("Page not found", adminHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("Administration", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Ui-As", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Only administrators", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_004_the_administrators_admin_and_suggestions_pages_show_the_Tabs_Catalog_and_Suggestions()
    {
        using var browser = await host.SignedInBrowserAsync(Email("admin"), Role.Administrator);

        var (adminStatus, admin) = await browser.GetPageAsync("/admin");
        var (suggestionsStatus, suggestions) = await browser.GetPageAsync("/admin/suggestions");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (adminStatus, suggestionsStatus));
        Assert.Contains(TabsStart + "<a class=\"ht-tab\" href=\"/admin\" aria-current=\"page\">Catalog<span class=\"ht-count\">", admin, StringComparison.Ordinal);
        Assert.Contains("<a class=\"ht-tab\" href=\"/admin/suggestions\">Suggestions<span class=\"ht-count\">", admin, StringComparison.Ordinal);
        Assert.Contains(TabsStart + "<a class=\"ht-tab\" href=\"/admin\">Catalog<span class=\"ht-count\">", suggestions, StringComparison.Ordinal);
        Assert.Contains("<a class=\"ht-tab\" href=\"/admin/suggestions\" aria-current=\"page\">Suggestions<span class=\"ht-count\">", suggestions, StringComparison.Ordinal);
        Assert.Contains("<h1>Administration</h1>", suggestions, StringComparison.Ordinal);
        Assert.DoesNotContain("Feedback</a>", admin + suggestions, StringComparison.Ordinal);
        Assert.DoesNotContain("New catalog habit", suggestions, StringComparison.Ordinal);
        Assert.Contains("New catalog habit</a>", admin, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_006_the_suggestion_parameter_picks_the_current_entry()
    {
        var (browser, administrator) = await host.SignedInAccountAsync(Email("admin"), Role.Administrator);
        using var _ = browser;
        var older = await SuggestAsync(administrator, Name("Older"), "Ui-As the older message.");
        var newer = await SuggestAsync(administrator, Name("Newer"), "Ui-As the newer message.");

        var (status, html) = await browser.GetPageAsync($"/admin/suggestions?suggestion={newer.Value}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains($"href=\"/admin/suggestions?suggestion={newer.Value}\" aria-current=\"true\">", html, StringComparison.Ordinal);
        Assert.Contains($"href=\"/admin/suggestions?suggestion={older.Value}\"><span class=\"ht-row__main\">", html, StringComparison.Ordinal);
        Assert.True(
            html.IndexOf($"suggestion={older.Value}", StringComparison.Ordinal) < html.IndexOf($"suggestion={newer.Value}", StringComparison.Ordinal),
            "The older suggestion is listed before the newer one.");
        Assert.Contains("<h2 class=\"ht-card__title\">Review suggestion</h2>", html, StringComparison.Ordinal);
        Assert.Contains("<blockquote class=\"ht-quote\">Ui-As the newer message.</blockquote>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Ui-As the older message.", html, StringComparison.Ordinal);
    }
}
