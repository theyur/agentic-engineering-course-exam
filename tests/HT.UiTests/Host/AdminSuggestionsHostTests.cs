using System.Net;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// HP-004, HP-005, HP-006: who reaches /admin/suggestions, the Admin Tabs on both administration pages, the parameter that
/// picks the current entry, the page after a decision and the review form's starting values (T060), through the real
/// host by GET. The shared HT-UI database holds other classes' suggestions,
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
    private async Task<HabitSuggestionId> SuggestAsync(AccountId administrator, string name, string? message = null, HabitDefinition? definition = null)
    {
        var owner = await host.CreateAccountAsync(Email("owner"), "walking42");
        var habit = await host.ArrangeCustomHabitAsync(owner.Id, definition ?? Definition(name, Category.Body));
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
    public async Task HP_002_the_administrators_admin_and_suggestions_pages_show_the_four_Tabs()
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
        foreach (var page in new[] { admin, suggestions })
        {
            // The Open count covers the shared database, so only its presence is checked (T068).
            Assert.Matches("<a class=\"ht-tab\" href=\"/admin/feedback\">Feedback<span class=\"ht-count\">[0-9]+</span></a><a class=\"ht-tab\" href=\"/admin/accounts\">Accounts</a></nav>", page);
        }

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

    // US3 (T060): the page after a decision, and the review form's starting values. The host clock is fixed, so two
    // decisions here share their time and the later one is listed first by the order stored.

    private async Task<T> ReviewAsync<T>(Func<SuggestionReviewService, Task<T>> call)
    {
        await using var scope = host.Services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<SuggestionReviewService>());
    }

    [Fact]
    public async Task HP_005_a_decided_suggestion_leaves_the_queue_and_is_listed_under_Decided_ahead_of_the_earlier_decided_one()
    {
        var (browser, administrator) = await host.SignedInAccountAsync(Email("admin"), Role.Administrator);
        using var _ = browser;
        var actingUser = ActingUser.ForAccount(administrator, Role.Administrator);
        var earlierName = Name("Earlier");
        var decidedName = Name("Decided");
        var otherName = Name("Other");
        var earlier = await SuggestAsync(administrator, earlierName);
        var decided = await SuggestAsync(administrator, decidedName);
        var other = await SuggestAsync(administrator, otherName);
        var saved = await ReviewAsync(s => s.SaveAsDraftAsync(actingUser, earlier,
            new CatalogHabitInput { Name = earlierName, Category = Category.Body, Intent = Intent.Build, Icon = "book-open" }, CancellationToken.None));
        Assert.Equal(SuggestionDecisionOutcome.SavedAsDraft, saved.Outcome);
        var (beforeStatus, before) = await browser.GetPageAsync($"/admin/suggestions?suggestion={other.Value}");
        Assert.Equal(HttpStatusCode.OK, beforeStatus);
        Assert.Contains($"href=\"/admin/suggestions?suggestion={decided.Value}\"", before, StringComparison.Ordinal);

        var rejected = await ReviewAsync(s => s.RejectAsync(actingUser, decided, "Ui-As too close to Swimming.", CancellationToken.None));
        Assert.Equal(SuggestionRejectOutcome.Rejected, rejected.Outcome);
        var (status, html) = await browser.GetPageAsync($"/admin/suggestions?suggestion={other.Value}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain($"suggestion={decided.Value}", html, StringComparison.Ordinal);
        Assert.DoesNotContain($"suggestion={earlier.Value}", html, StringComparison.Ordinal);
        Assert.Contains($"href=\"/admin/suggestions?suggestion={other.Value}\" aria-current=\"true\">", html, StringComparison.Ordinal);
        var table = html.IndexOf("<table class=\"ht-table\" aria-label=\"Decided suggestions\">", StringComparison.Ordinal);
        Assert.True(table >= 0, "The Decided table is shown.");
        var decidedRow = html.IndexOf($"<td><b>{decidedName}</b></td>", table, StringComparison.Ordinal);
        var earlierRow = html.IndexOf($"<td><b>{earlierName}</b></td>", table, StringComparison.Ordinal);
        Assert.True(decidedRow > table && earlierRow > decidedRow, "The suggestion decided last is listed ahead of the earlier decided one.");
        Assert.Contains("<span class=\"ht-chip\">Not accepted</span>", html[decidedRow..earlierRow], StringComparison.Ordinal);
        Assert.Contains("<td class=\"ht-muted\">Ui-As too close to Swimming.</td>", html[decidedRow..earlierRow], StringComparison.Ordinal);
        var earlierRowEnd = html.IndexOf("</tr>", earlierRow, StringComparison.Ordinal);
        Assert.Contains("<span class=\"ht-chip\">Accepted</span>", html[earlierRow..earlierRowEnd], StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_005_the_review_form_starts_from_the_suggestions_five_fields_with_the_independence_statement()
    {
        var (browser, administrator) = await host.SignedInAccountAsync(Email("admin"), Role.Administrator);
        using var _ = browser;
        var name = Name("Shower");
        var suggestion = await SuggestAsync(administrator, name, null,
            Definition(name, Category.Health, Intent.Reduce, "droplet", "Ui-As at least 1 minute of cold water."));

        var (status, html) = await browser.GetPageAsync($"/admin/suggestions?suggestion={suggestion.Value}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains($"<input id=\"review-name\" type=\"text\" name=\"Model.Name\" class=\"ht-input valid\" value=\"{name}\" />", html, StringComparison.Ordinal);
        Assert.Contains("<textarea id=\"review-description\" class=\"ht-input ht-textarea\" placeholder=\"What counts as doing it?\">Ui-As at least 1 minute of cold water.</textarea>",
            html, StringComparison.Ordinal);
        Assert.Contains("<option value=\"Health\" selected>Health</option>", html, StringComparison.Ordinal);
        Assert.Contains("<button type=\"button\" aria-pressed=\"false\">Build</button><button type=\"button\" aria-pressed=\"true\">Reduce</button>", html, StringComparison.Ordinal);
        Assert.Contains("aria-pressed=\"true\" aria-label=\"droplet\"", html, StringComparison.Ordinal);
        Assert.Single(html.Split("class=\"ht-day ht-icon-choice\" aria-pressed=\"true\"")[1..]);
        Assert.Contains("<h3 class=\"ht-form-section__title\">Suggested starting goals</h3>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ht-editor-item", html, StringComparison.Ordinal);
        Assert.Contains("<p class=\"ht-field__help\">Publishing creates a new, independent catalog habit. The person&#x27;s custom habit and goals are not changed or linked.</p>",
            html, StringComparison.Ordinal);
        Assert.Contains(">Approve &amp; publish</button>", html, StringComparison.Ordinal);
        Assert.Contains(">Save as draft</button>", html, StringComparison.Ordinal);
        Assert.Contains("aria-haspopup=\"dialog\">Reject</button>", html, StringComparison.Ordinal);
    }
}
