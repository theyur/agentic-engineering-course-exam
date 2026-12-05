using Bunit;
using Bunit.TestDoubles;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>US4-AS12, US4-AS15, HP-002: "My custom habits" over the real use cases and the fake stores.</summary>
public sealed class CustomHabitsPageTests : BunitContext
{
    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeCustomHabitStore _store;
    private readonly FakeHabitSuggestionStore _suggestions;
    private int _notFound;

    public CustomHabitsPageTests()
    {
        _authorization = AddAuthorization();
        var catalog = this.AddCatalog();
        catalog.Add(Catalog("Reading"));
        catalog.Add(Catalog("Yoga", category: Category.Body));
        catalog.Add(Catalog("Draft habit", CatalogHabitState.Draft));
        _store = this.AddCustomHabits();
        _suggestions = this.AddSuggestions();
        Services.GetRequiredService<BunitNavigationManager>().OnNotFound += (_, _) => _notFound++;
    }

    private IRenderedComponent<CustomHabits> RenderPage()
    {
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo("/custom-habits");
        return Render<CustomHabits>();
    }

    private static List<(string Text, string? Href, string? Current)> Tabs(IRenderedComponent<CustomHabits> cut) =>
        cut.FindAll("nav.ht-tabs a.ht-tab").Select(a => (a.TextContent, a.GetAttribute("href"), a.GetAttribute("aria-current"))).ToList();

    [Fact]
    public void US4_AS12_the_users_custom_habits_are_cards_with_the_Private_Tag_and_Edit_in_name_order()
    {
        var owner = new AccountId(_authorization.SignIn("RegisteredUser"));
        var phone = _store.Add(owner, Definition("No phone in bed", Category.Home, Intent.Reduce, "smartphone", "Phone stays outside the bedroom."));
        var shower = _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet"));
        _store.Add(new AccountId(Guid.NewGuid()), Definition("Someone else's habit"));

        var cut = RenderPage();

        Assert.Equal("Habit catalog", cut.Find("h1").TextContent);
        Assert.Empty(cut.FindAll("input[type=search]"));
        var create = cut.Find(".ht-page-head a.ht-btn");
        Assert.Equal("+ Create custom habit", create.TextContent);
        Assert.Equal("/custom-habits/new", create.GetAttribute("href"));
        Assert.Contains("ht-btn--secondary", create.ClassList);
        Assert.Equal("Catalog views", cut.Find("nav.ht-tabs").GetAttribute("aria-label"));
        Assert.Equal([("Public catalog2", "/catalog", null), ("My custom habits2", "/custom-habits", "page")], Tabs(cut));
        Assert.Equal(["2", "2"], cut.FindAll(".ht-tab .ht-count").Select(c => c.TextContent));

        var cards = cut.FindAll("article.ht-habit");
        Assert.Equal(["Cold shower", "No phone in bed"], cards.Select(c => c.QuerySelector(".ht-habit__name")!.TextContent));
        Assert.All(cards, c => Assert.Equal("Private", c.QuerySelector(".ht-chip--strong")!.TextContent));
        Assert.Equal(["Home", "Reduce", "Private"], cards[1].QuerySelectorAll(".ht-chip").Select(t => t.TextContent));
        Assert.Equal("Phone stays outside the bedroom.", cards[1].QuerySelector(".ht-habit__desc")!.TextContent);
        Assert.Empty(cut.FindAll(".ht-habit__start"));
        var edit = cards[0].QuerySelector(".ht-habit__actions a")!;
        Assert.Equal("Edit", edit.TextContent);
        Assert.Equal("Edit Cold shower", edit.GetAttribute("aria-label"));
        Assert.Equal($"/custom-habits/{shower.Id.Value}", edit.GetAttribute("href"));
        Assert.Equal($"/custom-habits/{phone.Id.Value}", cards[1].QuerySelector(".ht-habit__actions a")!.GetAttribute("href"));
        Assert.DoesNotContain("Someone else", cut.Markup, StringComparison.Ordinal);
        // Slice 10 (HP-001), a change on purpose: a never-suggested habit's card offers "Suggest for catalog" after
        // "Edit", with no suggestion Tag.
        Assert.All(cards, c => Assert.Equal(["Edit", "Suggest for catalog"], c.QuerySelectorAll(".ht-habit__actions .ht-btn").Select(b => b.TextContent)));
        Assert.Equal(["Suggest Cold shower for catalog", "Suggest No phone in bed for catalog"],
            cards.Select(c => c.QuerySelector(".ht-habit__actions button")!.GetAttribute("aria-label")));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(0, _notFound);
    }

    [Fact]
    public void Slice_10_HP_001_each_card_shows_its_suggestion_Tag_the_reason_under_Not_accepted_and_the_action_except_while_Suggested()
    {
        var owner = new AccountId(_authorization.SignIn("RegisteredUser"));
        var sent = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        var decided = new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
        var shower = _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet"));
        var jogging = _store.Add(owner, Definition("Night jogging", Category.Body, description: "A short run after dark."));
        var phone = _store.Add(owner, Definition("No phone in bed", Category.Health, Intent.Reduce));
        var plant = _store.Add(owner, Definition("Plant care", Category.Home));
        var stretch = _store.Add(owner, Definition("Stretch breaks", Category.Body));
        _store.Add(owner, Definition("Tea", Category.Health));
        _suggestions.SeedWaiting(owner, shower.Id, shower.Definition, sent);
        _suggestions.SeedDecided(owner, jogging.Id, jogging.Definition, sent, HabitSuggestionDecision.Rejected, decided, "Too close to Walking.");
        _suggestions.SeedDecided(owner, phone.Id, phone.Definition, sent, HabitSuggestionDecision.Rejected, decided);
        _suggestions.SeedDecided(owner, plant.Id, plant.Definition, sent, HabitSuggestionDecision.SavedAsDraft, decided);
        _suggestions.SeedDecided(owner, stretch.Id, stretch.Definition, sent, HabitSuggestionDecision.Published, decided);

        var cut = RenderPage();

        var cards = cut.FindAll("article.ht-habit");
        Assert.Equal(["Cold shower", "Night jogging", "No phone in bed", "Plant care", "Stretch breaks", "Tea"],
            cards.Select(c => c.QuerySelector(".ht-habit__name")!.TextContent));
        Assert.Equal(["Suggested", "Not accepted", "Not accepted", "Accepted", "Published in catalog", null],
            cards.Select(c => c.QuerySelectorAll(".ht-habit__tags .ht-chip").Skip(3).SingleOrDefault()?.TextContent));
        Assert.All(cards, c => Assert.Equal("Private", c.QuerySelectorAll(".ht-habit__tags .ht-chip")[2].TextContent));
        Assert.All(cut.FindAll(".ht-habit__tags .ht-chip:nth-child(4)"), t => Assert.Equal(["ht-chip"], t.ClassList.ToArray()));
        Assert.Equal(["Too close to Walking."], cut.FindAll("p.ht-muted.ht-card__sub").Select(p => p.TextContent));
        Assert.NotNull(cards[1].QuerySelector("p.ht-card__sub"));
        Assert.Equal([false, true, true, true, true, true], cards.Select(c => c.QuerySelector(".ht-habit__actions button") is not null));
        Assert.Equal("Suggest Night jogging for catalog", cards[1].QuerySelector(".ht-habit__actions button")!.GetAttribute("aria-label"));
    }

    [Fact]
    public async Task Slice_10_SC_001_Suggest_for_catalog_and_Send_suggestion_show_Suggested_without_the_action_and_the_focus_goes_to_the_Tag()
    {
        var owner = new AccountId(_authorization.SignIn("RegisteredUser"));
        var shower = _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet"));
        var cut = RenderPage();

        // The two actions of SC-001: "Suggest for catalog" on the card, then "Send suggestion"; the message is optional.
        await cut.Find("article.ht-habit .ht-habit__actions button").ClickAsync(new MouseEventArgs());
        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("Suggest for catalog", dialog.QuerySelector("h2")!.TextContent);
        Assert.Equal("Custom habit · Cold shower", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        await cut.Find(".ht-dialog__foot .ht-btn--primary").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll("[role=dialog]"));
        var stored = Assert.Single(_suggestions.Suggestions);
        Assert.Equal((owner, shower.Id, HabitSuggestionState.Waiting, (string?)null), (stored.Owner, stored.CustomHabit!.Value, stored.State, stored.Message));
        var card = cut.Find("article.ht-habit");
        var tag = card.QuerySelectorAll(".ht-habit__tags .ht-chip")[3];
        Assert.Equal("Suggested", tag.TextContent);
        Assert.Equal(["Edit"], card.QuerySelectorAll(".ht-habit__actions .ht-btn").Select(b => b.TextContent));
        // Focus: into the dialog's field on open, then to the new Tag after the re-read (the action is gone).
        Assert.Equal(tag.GetAttribute("blazor:elementReference"), FocusedIds(2)[^1]);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public async Task Slice_10_Esc_the_close_button_and_Cancel_close_the_dialog_without_sending_and_give_the_focus_back_to_the_action(string way)
    {
        var owner = new AccountId(_authorization.SignIn("RegisteredUser"));
        _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet"));
        var cut = RenderPage();
        var actionId = cut.Find(".ht-habit__actions button").GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(actionId));

        await cut.Find(".ht-habit__actions button").ClickAsync(new MouseEventArgs());
        switch (way)
        {
            case "Escape":
                await cut.Find("[role=dialog]").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });
                break;
            case "Close":
                await cut.Find(".ht-dialog__close").ClickAsync(new MouseEventArgs());
                break;
            default:
                await cut.FindAll(".ht-dialog__foot .ht-btn")[1].ClickAsync(new MouseEventArgs());
                break;
        }

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Empty(_suggestions.Suggestions);
        Assert.Equal(actionId, FocusedIds(2)[^1]);
    }

    private List<string> FocusedIds(int count) =>
        JSInterop.VerifyFocusAsyncInvoke(count).Select(i => Assert.IsType<Microsoft.AspNetCore.Components.ElementReference>(i.Arguments[0]).Id).ToList();

    [Fact]
    public void Without_custom_habits_the_EmptyState_offers_to_create_one()
    {
        _authorization.SignIn("RegisteredUser");

        var cut = RenderPage();

        Assert.Empty(cut.FindAll("article.ht-habit"));
        Assert.Equal("No custom habits yet", cut.Find(".ht-empty h3").TextContent);
        Assert.Equal("Create a habit of your own when the catalog has nothing that fits. Only you can see it.", cut.Find(".ht-empty p").TextContent);
        var create = cut.Find(".ht-empty a.ht-btn");
        Assert.Equal("+ Create custom habit", create.TextContent);
        Assert.Equal("/custom-habits/new", create.GetAttribute("href"));
        Assert.Contains("ht-btn--primary", create.ClassList);
        Assert.Equal(["2", "0"], cut.FindAll(".ht-tab .ht-count").Select(c => c.TextContent));
    }

    [Fact]
    public void US4_AS15_an_administrator_gets_the_Not_found_page()
    {
        _store.Add(new AccountId(Guid.NewGuid()), Definition("Cold shower"));
        _authorization.SignIn("Administrator", "admin@example.com");

        var cut = RenderPage();

        Assert.Equal(1, _notFound);
        Assert.Empty(cut.FindAll(".ht-tabs"));
        Assert.DoesNotContain("Cold shower", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void R_17_a_Deactivated_owner_gets_the_forced_navigation()
    {
        var owner = new AccountId(_authorization.SignIn("RegisteredUser"));
        _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet"));
        this.DeactivateAccount(owner.Value);

        var cut = RenderPage();

        this.AssertSessionEnded("http://localhost/custom-habits");
        Assert.Equal(0, _notFound);
        Assert.DoesNotContain("Cold shower", cut.Markup, StringComparison.Ordinal);
    }
}
