using Bunit;
using Bunit.TestDoubles;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// HP-004, HP-005 (design/pages/PageAdminSuggestions.md, "Slice 10 state"): the Suggestions page over the real
/// SuggestionReviewService and the fake stores: the Tabs, the queue oldest first with the current entry, the review's
/// heading, sender line and quote, the Decided table, and both EmptyStates. The review form is US3's.
/// </summary>
public sealed class AdminSuggestionsPageTests : BunitContext
{
    private static readonly DateTimeOffset Nov28 = new(2026, 11, 28, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec1 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec1Later = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly AccountId _hana = new(Guid.NewGuid());
    private readonly AccountId _ana = new(Guid.NewGuid());
    private int _notFound;

    public AdminSuggestionsPageTests()
    {
        _authorization = AddAuthorization();
        var catalog = this.AddCatalog();
        catalog.Add(Catalog("Reading"));
        catalog.Add(Catalog("Yoga", CatalogHabitState.Draft, Category.Body));
        catalog.Add(Catalog("Sugar", CatalogHabitState.Unpublished, Category.Health, Intent.Reduce, "candy"));
        _suggestions = this.AddSuggestions();
        _suggestions.SetSender(_hana, "Hana");
        _suggestions.SetSender(_ana, "ana@example.com");
        Services.GetRequiredService<BunitNavigationManager>().OnNotFound += (_, _) => _notFound++;
    }

    private IRenderedComponent<AdminSuggestions> RenderPage(string address = "/admin/suggestions", string role = "Administrator")
    {
        _authorization.SignIn(role, "admin@example.com");
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo(address);
        return Render<AdminSuggestions>();
    }

    private static string Address(HabitSuggestionId id) => $"/admin/suggestions?suggestion={id.Value}";

    /// <summary>Three waiting suggestions, seeded newest first: Cold shower (1 Dec 10:00, with a message), Journaling (1 Dec 09:00) and No phone in bed (28 Nov, with a message).</summary>
    private (HabitSuggestionId Shower, HabitSuggestionId Journaling, HabitSuggestionId Phone) SeedQueue()
    {
        var shower = _suggestions.SeedWaiting(_hana, null, Definition("Cold shower", Category.Body, icon: "droplet"), Dec1Later,
            "Many of my friends try this; it would be good to have it ready.");
        var journaling = _suggestions.SeedWaiting(_ana, null, Definition("Journaling"), Dec1);
        var phone = _suggestions.SeedWaiting(_hana, null, Definition("No phone in bed", Category.Health, Intent.Reduce, "smartphone"), Nov28,
            "Sleep is better without it.");
        return (shower, journaling, phone);
    }

    private static List<(string Name, string Meta, string? Href, string? Current)> Rows(IRenderedComponent<AdminSuggestions> cut) =>
        cut.FindAll("a.ht-select-row")
            .Select(a => (a.QuerySelector(".ht-row__name")!.TextContent, a.QuerySelector(".ht-row__meta")!.TextContent, a.GetAttribute("href"),
                a.GetAttribute("aria-current")))
            .ToList();

    private static List<(string Text, string? Current, string? Count)> Tabs(IRenderedComponent<AdminSuggestions> cut) =>
        cut.FindAll("nav.ht-tabs a.ht-tab")
            .Select(a => (a.TextContent, a.GetAttribute("aria-current"), a.QuerySelector(".ht-count")?.TextContent))
            .ToList();

    [Fact]
    public void HP_005_the_queue_lists_the_waiting_suggestions_oldest_first_and_the_oldest_is_current_without_the_parameter()
    {
        var (shower, journaling, phone) = SeedQueue();

        var cut = RenderPage();

        Assert.Equal("Administration", cut.Find("h1").TextContent);
        Assert.Equal("Privacy: admins manage public content and accounts. Private goals, records, notes and personal reports are not available here.",
            cut.Find(".ht-notice--neutral span").TextContent);
        Assert.Equal("Waiting for review · oldest first", cut.Find("h2.ht-eyebrow").TextContent);
        Assert.Equal(
            [
                ("No phone in bed", "Health · Reduce · suggested 28 Nov", Address(phone), "true"),
                ("Journaling", "Mind · Build · suggested 1 Dec", Address(journaling), null),
                ("Cold shower", "Body · Build · suggested 1 Dec", Address(shower), null),
            ],
            Rows(cut));
        Assert.All(cut.FindAll("a.ht-select-row"), a => Assert.Equal("true", a.QuerySelector("svg.ht-icon.ht-icon--sm")!.GetAttribute("aria-hidden")));
        Assert.Equal("m9 18 6-6-6-6", cut.Find("a.ht-select-row svg path").GetAttribute("d"));

        Assert.Equal("Review suggestion", cut.Find(".ht-card__head h2.ht-card__title").TextContent);
        Assert.Equal("from Hana · 28 Nov", cut.Find(".ht-card__head .ht-muted").TextContent);
        Assert.Equal("Sleep is better without it.", cut.Find("blockquote.ht-quote").TextContent);
        Assert.Equal(0, _notFound);
    }

    [Fact]
    public void HP_005_the_parameter_picks_the_current_entry_and_a_suggestion_without_a_message_has_no_quote()
    {
        var (_, journaling, _) = SeedQueue();

        var cut = RenderPage(Address(journaling));

        Assert.Equal([null, "true", null], Rows(cut).Select(r => r.Current));
        Assert.Equal("from ana@example.com · 1 Dec", cut.Find(".ht-card__head .ht-muted").TextContent);
        Assert.Empty(cut.FindAll("blockquote.ht-quote"));
    }

    [Fact]
    public void HP_005_a_queue_link_on_the_open_page_makes_its_suggestion_current()
    {
        var (shower, _, _) = SeedQueue();
        var cut = RenderPage();

        Services.GetRequiredService<BunitNavigationManager>().NavigateTo(Address(shower));

        cut.WaitForAssertion(() => Assert.Equal([null, null, "true"], Rows(cut).Select(r => r.Current)));
        Assert.Equal("from Hana · 1 Dec", cut.Find(".ht-card__head .ht-muted").TextContent);
        Assert.Equal("Many of my friends try this; it would be good to have it ready.", cut.Find("blockquote.ht-quote").TextContent);
    }

    [Theory]
    [InlineData("decided")]
    [InlineData("unknown")]
    [InlineData("not-an-id")]
    public void HP_005_a_parameter_naming_no_waiting_suggestion_makes_the_oldest_current(string kind)
    {
        SeedQueue();
        var decided = _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), Nov28, HabitSuggestionDecision.SavedAsDraft, Dec1);
        var address = kind switch
        {
            "decided" => Address(decided),
            "unknown" => Address(new HabitSuggestionId(Guid.NewGuid())),
            _ => "/admin/suggestions?suggestion=not-an-id",
        };

        var cut = RenderPage(address);

        Assert.Equal(["true", null, null], Rows(cut).Select(r => r.Current));
        Assert.Equal("from Hana · 28 Nov", cut.Find(".ht-card__head .ht-muted").TextContent);
    }

    [Fact]
    public void HP_005_the_Decided_table_lists_the_history_latest_decision_first_with_neutral_Tags_and_the_reasons()
    {
        SeedQueue();
        _suggestions.SeedDecided(_hana, null, Definition("Stretch breaks", Category.Body), new DateTimeOffset(2026, 11, 29, 12, 0, 0, TimeSpan.Zero),
            HabitSuggestionDecision.Published, new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero));
        _suggestions.SeedDecided(_hana, null, Definition("Cold plunge", Category.Body), Dec1,
            HabitSuggestionDecision.Rejected, new DateTimeOffset(2026, 12, 4, 12, 0, 0, TimeSpan.Zero), "Too close to Swimming.");
        _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero),
            HabitSuggestionDecision.SavedAsDraft, new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero));

        var cut = RenderPage();

        var section = cut.Find("section.ht-section");
        Assert.Equal("Decided", section.QuerySelector("h2.ht-card__title")!.TextContent);
        var table = section.QuerySelector("table.ht-table")!;
        Assert.Equal("Decided suggestions", table.GetAttribute("aria-label"));
        Assert.Equal(["Habit", "From", "Sent", "Decision", "Decided", "Reason"], table.QuerySelectorAll("th").Select(th => th.TextContent));
        Assert.All(table.QuerySelectorAll("th"), th => Assert.Equal("col", th.GetAttribute("scope")));
        var rows = table.QuerySelectorAll("tbody tr");
        Assert.Equal(
            [
                ["Cold plunge", "Hana", "1 Dec", "Not accepted", "4 Dec", "Too close to Swimming."],
                ["Plant care", "ana@example.com", "30 Nov", "Accepted", "3 Dec", "—"],
                ["Stretch breaks", "Hana", "29 Nov", "Published in catalog", "2 Dec", "—"],
            ],
            rows.Select(r => r.QuerySelectorAll("td").Select(td => td.TextContent.Trim()).ToArray()));
        Assert.All(rows, r => Assert.NotNull(r.QuerySelector("td:first-child b")));
        Assert.All(rows, r => Assert.Equal(["ht-chip"], r.QuerySelector("td:nth-child(4) span")!.ClassList.ToArray()));
        Assert.All(rows, r => Assert.Contains("ht-muted", r.QuerySelector("td:last-child")!.ClassList));
        Assert.Empty(table.QuerySelectorAll("button, a"));
    }

    [Fact]
    public void HP_005_nothing_waiting_and_nothing_decided_show_their_EmptyStates_and_the_Tabs_count_0()
    {
        var cut = RenderPage();

        var empties = cut.FindAll(".ht-empty");
        Assert.Equal(["No suggestions waiting", "No decided suggestions"], empties.Select(e => e.QuerySelector("h3")!.TextContent));
        Assert.Equal(
            ["Habits that registered users suggest for the catalog appear here, oldest first.", "Suggestions you publish, save as draft or reject are listed here."],
            empties.Select(e => e.QuerySelector("p")!.TextContent));
        Assert.Empty(cut.FindAll(".ht-grid-2"));
        Assert.Empty(cut.FindAll("table"));
        Assert.Empty(cut.FindAll(".ht-empty a, .ht-empty button"));
        Assert.Equal([("Catalog3", null, "3"), ("Suggestions0", "page", "0")], Tabs(cut));
    }

    [Fact]
    public void HP_004_the_Tabs_count_every_catalog_habit_and_the_waiting_suggestions_with_Suggestions_current()
    {
        SeedQueue();
        _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), Nov28, HabitSuggestionDecision.SavedAsDraft, Dec1);

        var cut = RenderPage();

        Assert.Equal("Administration sections", cut.Find("nav.ht-tabs").GetAttribute("aria-label"));
        Assert.Equal(["/admin", "/admin/suggestions"], cut.FindAll("nav.ht-tabs a").Select(a => a.GetAttribute("href")));
        Assert.Equal([("Catalog3", null, "3"), ("Suggestions3", "page", "3")], Tabs(cut));
        // The review form, its actions and the "+ New catalog habit" action are not on this page in US2.
        Assert.DoesNotContain("+ New catalog habit", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void HP_006_a_registered_user_gets_the_Not_found_page_and_no_suggestion()
    {
        SeedQueue();

        var cut = RenderPage(role: "RegisteredUser");

        Assert.Equal(1, _notFound);
        Assert.DoesNotContain("Cold shower", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Only administrators", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(0, _suggestions.ListWaitingCalls);
    }
}
