using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// HP-004, HP-005 (design/pages/PageAdminSuggestions.md, "Slice 10 state"): the Suggestions page over the real
/// SuggestionReviewService and the fake stores: the Tabs, the queue oldest first with the current entry, the review's
/// heading, sender line and quote, the Decided table, and both EmptyStates; and (US3, T059) the review form's starting
/// values, the independence statement, the three actions, the refusals, the Notices and SC-002's action counts. The
/// clock reads 4 Dec 12:00 UTC, so a decision made here is the latest. The administrator signs in with
/// <see cref="PageServices.SignInStored"/> (slice 11, T069), and one Open feedback item gives the Feedback tab its count.
/// </summary>
public sealed class AdminSuggestionsPageTests : BunitContext
{
    private static readonly DateTimeOffset Nov28 = new(2026, 11, 28, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec1 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec1Later = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec2 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec4 = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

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
        this.AddFeedback().Seed("anna.k@example.com", FeedbackTopic.Other, "One open", Dec1);
        _suggestions.SetSender(_hana, "Hana");
        _suggestions.SetSender(_ana, "ana@example.com");
        Services.GetRequiredService<BunitNavigationManager>().OnNotFound += (_, _) => _notFound++;
        ((FakeTimeProvider)Services.GetRequiredService<TimeProvider>()).SetUtcNow(Dec4);
    }

    private IRenderedComponent<AdminSuggestions> RenderPage(string address = "/admin/suggestions", string role = "Administrator")
    {
        this.SignInStored(_authorization, role, "admin@example.com");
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
        Assert.Equal([("Catalog3", null, "3"), ("Suggestions0", "page", "0"), ("Feedback1", null, "1"), ("Accounts", null, null)], Tabs(cut));
    }

    [Fact]
    public void HP_004_the_Tabs_count_every_catalog_habit_and_the_waiting_suggestions_with_Suggestions_current()
    {
        SeedQueue();
        _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), Nov28, HabitSuggestionDecision.SavedAsDraft, Dec1);

        var cut = RenderPage();

        Assert.Equal("Administration sections", cut.Find("nav.ht-tabs").GetAttribute("aria-label"));
        Assert.Equal(["/admin", "/admin/suggestions", "/admin/feedback", "/admin/accounts"], cut.FindAll("nav.ht-tabs a").Select(a => a.GetAttribute("href")));
        Assert.Equal([("Catalog3", null, "3"), ("Suggestions3", "page", "3"), ("Feedback1", null, "1"), ("Accounts", null, null)], Tabs(cut));
        // "+ New catalog habit" stays on the Catalog tab only.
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

    // US3 (T059): the review form, its refusals, the Notices and SC-002.

    private static IElement Action(IRenderedComponent<AdminSuggestions> cut, string text) =>
        cut.FindAll(".ht-form-actions button").Single(b => b.TextContent == text);

    private static List<string> DecidedNames(IRenderedComponent<AdminSuggestions> cut) =>
        cut.FindAll("table.ht-table tbody tr td:first-child").Select(td => td.TextContent).ToList();

    private static List<string> DecidedTags(IRenderedComponent<AdminSuggestions> cut) =>
        cut.FindAll("table.ht-table tbody tr td:nth-child(4)").Select(td => td.TextContent.Trim()).ToList();

    [Fact]
    public void HP_005_the_review_form_starts_from_the_suggestions_five_fields_and_no_suggested_starting_goal()
    {
        _suggestions.SeedWaiting(_hana, null,
            Definition("Cold shower", Category.Body, icon: "droplet", description: "At least 1 minute of cold water at the end of a shower."), Dec1);

        var cut = RenderPage();

        var form = cut.Find(".ht-card form");
        Assert.Equal(["Name", "Description (optional)", "Category", "Usually you want to", "Icon"],
            form.QuerySelectorAll(".ht-field__label").Take(5).Select(l => string.Join(" ", l.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))));
        Assert.Equal("Cold shower", cut.Find("#review-name").GetAttribute("value"));
        Assert.Equal("At least 1 minute of cold water at the end of a shower.", cut.Find("#review-description").GetAttribute("value"));
        Assert.Equal("Body", cut.Find("#review-category option[selected]").TextContent);
        Assert.Equal(["Build"], form.QuerySelectorAll(".ht-field-pair .ht-seg button[aria-pressed=true]").Select(b => b.TextContent));
        Assert.Equal(HabitIcon.All.Select(i => i.Name), form.QuerySelectorAll("button.ht-icon-choice").Select(b => b.GetAttribute("aria-label")));
        Assert.Equal(["droplet"], form.QuerySelectorAll("button.ht-icon-choice[aria-pressed=true]").Select(b => b.GetAttribute("aria-label")));
        Assert.Equal("Suggested starting goals", form.QuerySelector("h3.ht-form-section__title")!.TextContent);
        Assert.Empty(form.QuerySelectorAll(".ht-editor-item"));
        Assert.Contains(form.QuerySelectorAll("button"), b => b.TextContent == "+ Add suggested starting goal");
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Empty(cut.FindAll(".ht-notice[role=status], .ht-notice[role=alert]"));
    }

    [Fact]
    public void HP_005_the_review_states_its_independence_and_has_the_three_actions()
    {
        SeedQueue();

        var cut = RenderPage();

        var statement = cut.Find(".ht-card form > p.ht-field__help");
        Assert.Equal("Publishing creates a new, independent catalog habit. The person's custom habit and goals are not changed or linked.",
            statement.TextContent);
        var actions = cut.Find(".ht-card form .ht-form-actions");
        Assert.Equal(statement.TextContent, actions.PreviousElementSibling!.TextContent);
        var buttons = actions.QuerySelectorAll("button");
        Assert.Equal(["Approve & publish", "Save as draft", "Reject"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--primary", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
        Assert.Contains("ht-btn--danger", buttons[2].ClassList);
        Assert.All(buttons, b => Assert.Equal("button", b.GetAttribute("type")));
        Assert.Equal("dialog", buttons[2].GetAttribute("aria-haspopup"));
        Assert.Contains("ht-spacer", buttons[2].PreviousElementSibling!.ClassList);
        Assert.Empty(cut.FindAll("[role=dialog]"));
    }

    [Fact]
    public async Task HP_005_a_suggested_starting_goals_refusal_sits_under_its_field_with_its_position_and_nothing_is_decided()
    {
        SeedQueue();
        var cut = RenderPage();
        var add = () => cut.FindAll(".ht-card form button").Single(b => b.TextContent == "+ Add suggested starting goal");
        await add().ClickAsync(new MouseEventArgs());
        await add().ClickAsync(new MouseEventArgs());
        var first = () => cut.FindAll(".ht-editor-item")[0];
        foreach (var label in new[] { "Build", "Yes/no", "A number of times", "per day" })
        {
            await first().QuerySelectorAll("button").First(b => b.TextContent == label).ClickAsync(new MouseEventArgs());
        }

        await first().QuerySelector("button[aria-label=More]")!.ClickAsync(new MouseEventArgs());

        await Action(cut, "Approve & publish").ClickAsync(new MouseEventArgs());

        var items = cut.FindAll(".ht-editor-item");
        Assert.Empty(items[0].QuerySelectorAll(".ht-field__error"));
        Assert.Equal(["Choose Build or Reduce."], items[1].QuerySelectorAll(".ht-field__error").Select(e => e.TextContent));
        Assert.Equal("Suggested starting goal 2", items[1].QuerySelector("h3")!.TextContent);
        Assert.Empty(_suggestions.Decisions);
        Assert.Equal(["true", null, null], Rows(cut).Select(r => r.Current));
        Assert.Equal("No phone in bed", cut.Find("#review-name").GetAttribute("value"));
        Assert.Empty(cut.FindAll(".ht-notice[role=status], .ht-notice[role=alert]"));
    }

    [Fact]
    public async Task HP_005_a_taken_name_ignoring_case_is_refused_under_Name_and_the_suggestion_stays_waiting()
    {
        SeedQueue();
        var cut = RenderPage();

        await cut.Find("#review-name").ChangeAsync(new ChangeEventArgs { Value = "reading" });
        await Action(cut, "Approve & publish").ClickAsync(new MouseEventArgs());

        var name = cut.Find("#review-name");
        Assert.Equal(["A catalog habit with this name already exists."],
            name.ParentElement!.QuerySelectorAll(".ht-field__error").Select(e => e.TextContent));
        Assert.Single(cut.FindAll(".ht-field__error"));
        Assert.Equal("reading", name.GetAttribute("value"));
        Assert.Empty(_suggestions.Decisions);
        Assert.Equal(3, Rows(cut).Count);
    }

    [Theory]
    [InlineData("Approve & publish")]
    [InlineData("Save as draft")]
    [InlineData("Reject")]
    public async Task HP_005_a_suggestion_decided_in_the_meantime_shows_NotWaiting_and_the_queue_is_read_again(string action)
    {
        var (_, journaling, phone) = SeedQueue();
        var cut = RenderPage();
        await _suggestions.TryDecideAsync(phone, SuggestionDecisionCommand.Reject(null), Dec2, CancellationToken.None);

        await Action(cut, action).ClickAsync(new MouseEventArgs());
        if (action == "Reject")
        {
            await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());
        }

        var notice = cut.Find(".ht-notice[role=alert]");
        Assert.Equal("This suggestion is not waiting for review.", notice.TextContent.Trim());
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal([("Journaling", "true"), ("Cold shower", null)], Rows(cut).Select(r => (r.Name, r.Current)));
        Assert.Equal(Address(journaling), Rows(cut)[0].Href);
        Assert.Equal("Journaling", cut.Find("#review-name").GetAttribute("value"));
        Assert.Equal(["No phone in bed"], DecidedNames(cut));
        Assert.Single(_suggestions.Decisions);
    }

    [Fact]
    public void HP_005_a_current_entry_decided_between_the_queue_and_its_read_shows_NotWaiting_and_everything_is_read_again()
    {
        var (_, journaling, phone) = SeedQueue();
        _suggestions.BeforeNextFindWaiting = () =>
            _suggestions.TryDecideAsync(phone, SuggestionDecisionCommand.Reject(null), Dec2, CancellationToken.None).GetAwaiter().GetResult();

        var cut = RenderPage();

        Assert.Equal("This suggestion is not waiting for review.", cut.Find(".ht-notice[role=alert]").TextContent.Trim());
        Assert.Equal([("Journaling", "true"), ("Cold shower", null)], Rows(cut).Select(r => (r.Name, r.Current)));
        Assert.Equal(Address(journaling), Rows(cut)[0].Href);
        Assert.Equal("Journaling", cut.Find("#review-name").GetAttribute("value"));
        Assert.Equal(["No phone in bed"], DecidedNames(cut));
        Assert.Equal(0, _notFound);
    }

    [Theory]
    [InlineData("Approve & publish", "Published in catalog:", "Published in catalog")]
    [InlineData("Save as draft", "Saved as a draft:", "Accepted")]
    public async Task HP_005_a_decision_shows_its_Notice_with_a_link_to_the_new_catalog_habit_and_everything_is_read_again(
        string action, string lead, string tag)
    {
        SeedQueue();
        var cut = RenderPage();

        await Action(cut, action).ClickAsync(new MouseEventArgs());

        var decision = Assert.Single(_suggestions.Decisions);
        var catalogHabit = decision.CatalogHabit!.Value;
        var notice = cut.Find(".ht-notice[role=status]");
        Assert.Equal($"{lead} No phone in bed.", notice.TextContent.Trim());
        var link = notice.QuerySelector("a")!;
        Assert.Equal(("No phone in bed", $"/admin/catalog/{catalogHabit.Value}"), (link.TextContent, link.GetAttribute("href")));
        Assert.Equal("nav", notice.PreviousElementSibling!.LocalName);
        Assert.Contains("ht-tabs", notice.PreviousElementSibling.ClassList);
        var definition = decision.Command.Definition!;
        Assert.Equal(("No phone in bed", Category.Health, Intent.Reduce, "smartphone", 0),
            (definition.Name.Value, definition.Category, definition.Intent, definition.Icon.Name, decision.Command.SuggestedStartingGoals!.Count));
        Assert.Equal(Dec4, decision.DecidedAt);
        Assert.Equal([("Journaling", "true"), ("Cold shower", null)], Rows(cut).Select(r => (r.Name, r.Current)));
        Assert.Equal("Journaling", cut.Find("#review-name").GetAttribute("value"));
        Assert.Equal([("Catalog3", null, "3"), ("Suggestions2", "page", "2"), ("Feedback1", null, "1"), ("Accounts", null, null)], Tabs(cut));
        Assert.Equal(["No phone in bed"], DecidedNames(cut));
        Assert.Equal([tag], DecidedTags(cut));
        Assert.Empty(cut.FindAll(".ht-notice[role=alert]"));
    }

    [Fact]
    public async Task HP_005_a_queue_link_after_a_decision_clears_the_Notice_and_starts_the_form_from_that_suggestion()
    {
        var (shower, _, _) = SeedQueue();
        var cut = RenderPage();
        await Action(cut, "Approve & publish").ClickAsync(new MouseEventArgs());
        Assert.Single(cut.FindAll(".ht-notice[role=status]"));

        Services.GetRequiredService<BunitNavigationManager>().NavigateTo(Address(shower));

        cut.WaitForAssertion(() => Assert.Equal("Cold shower", cut.Find("#review-name").GetAttribute("value")));
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
    }

    [Fact]
    public async Task HP_005_Reject_opens_the_dialog_for_the_current_suggestion_and_Esc_gives_the_focus_back_to_Reject()
    {
        SeedQueue();
        var cut = RenderPage();
        var reject = Action(cut, "Reject").GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(reject));

        await Action(cut, "Reject").ClickAsync(new MouseEventArgs());

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("Reject this suggestion?", dialog.QuerySelector("h2")!.TextContent);
        Assert.Equal("No phone in bed · from Hana · 28 Nov", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        var textarea = dialog.QuerySelector("textarea")!.GetAttribute("blazor:elementReference");

        await dialog.KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal([textarea, reject], JSInterop.VerifyFocusAsyncInvoke(2).Select(i => Assert.IsType<ElementReference>(i.Arguments[0]).Id));
        Assert.Empty(_suggestions.Decisions);
        Assert.Equal(3, Rows(cut).Count);
    }

    [Fact]
    public async Task SC_002_opening_the_tab_and_Approve_and_publish_decide_the_oldest_suggestion_in_2_actions()
    {
        var (_, _, phone) = SeedQueue();
        _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), Nov28, HabitSuggestionDecision.SavedAsDraft, Dec2);
        var actions = 0;

        var cut = RenderPage();
        actions++;
        Assert.Equal(("No phone in bed", "true"), (Rows(cut)[0].Name, Rows(cut)[0].Current));
        await Action(cut, "Approve & publish").ClickAsync(new MouseEventArgs());
        actions++;

        Assert.Equal(2, actions);
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal((phone, HabitSuggestionDecision.Published), (decision.Suggestion, decision.Command.Decision));
        Assert.DoesNotContain(Rows(cut), r => r.Name == "No phone in bed");
        Assert.Equal(["No phone in bed", "Plant care"], DecidedNames(cut));
        Assert.Equal("Published in catalog", DecidedTags(cut)[0]);
    }

    [Fact]
    public async Task SC_002_opening_the_tab_Reject_and_the_dialogs_Reject_decide_the_oldest_suggestion_in_3_actions()
    {
        var (_, _, phone) = SeedQueue();
        _suggestions.SeedDecided(_ana, null, Definition("Plant care", Category.Home), Nov28, HabitSuggestionDecision.SavedAsDraft, Dec2);
        var actions = 0;

        var cut = RenderPage();
        actions++;
        await Action(cut, "Reject").ClickAsync(new MouseEventArgs());
        actions++;
        await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());
        actions++;

        Assert.Equal(3, actions);
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal((phone, HabitSuggestionDecision.Rejected, (string?)null), (decision.Suggestion, decision.Command.Decision, decision.Command.Reason?.Value));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Empty(cut.FindAll(".ht-notice[role=status], .ht-notice[role=alert]"));
        Assert.DoesNotContain(Rows(cut), r => r.Name == "No phone in bed");
        Assert.Equal(["No phone in bed", "Plant care"], DecidedNames(cut));
        Assert.Equal("Not accepted", DecidedTags(cut)[0]);
    }

    [Fact]
    public async Task HP_005_rejecting_the_last_waiting_suggestion_with_a_reason_shows_the_EmptyState_and_the_reason()
    {
        _suggestions.SeedWaiting(_hana, null, Definition("Cold shower", Category.Body, icon: "droplet"), Dec1);
        var cut = RenderPage();

        await Action(cut, "Reject").ClickAsync(new MouseEventArgs());
        await cut.Find(".ht-dialog textarea").InputAsync(new ChangeEventArgs { Value = "Too close to Swimming." });
        await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());

        Assert.Equal("No suggestions waiting", cut.Find(".ht-empty h3").TextContent);
        Assert.Empty(cut.FindAll(".ht-grid-2"));
        Assert.Equal(["Too close to Swimming."], cut.FindAll("table.ht-table tbody tr td:last-child").Select(td => td.TextContent));
    }

    [Fact]
    public void R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_open()
    {
        SeedQueue();
        var id = _authorization.SignIn("Administrator", "admin@example.com");
        this.DeactivateAccount(id, Role.Administrator, "admin@example.com");
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo("/admin/suggestions");

        var cut = Render<AdminSuggestions>();

        this.AssertSessionEnded("http://localhost/admin/suggestions");
        Assert.Equal(0, _notFound);
        Assert.Empty(cut.FindAll(".ht-select-row"));
    }

    /// <summary>
    /// The account is deactivated after the queue read, before the catalog count (2), the history (3), the open feedback
    /// count (4) or the current suggestion (5) is read: each of those reads ends the session too.
    /// </summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_a_later_read(int find)
    {
        SeedQueue();
        var id = this.SignInStored(_authorization, "Administrator", "admin@example.com");
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo("/admin/suggestions");
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateBeforeFind(new AccountId(id), find, Role.Administrator, "admin@example.com");

        var cut = Render<AdminSuggestions>();

        this.AssertSessionEnded("http://localhost/admin/suggestions");
        Assert.Equal(0, _notFound);
        Assert.Empty(cut.FindAll(".ht-select-row"));
    }

    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_Approve_and_publish()
    {
        SeedQueue();
        var id = _authorization.SignIn("Administrator", "admin@example.com");
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo("/admin/suggestions");
        var cut = Render<AdminSuggestions>();
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateStored(new AccountId(id), Role.Administrator, "admin@example.com");

        await Action(cut, "Approve & publish").ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost/admin/suggestions");
        Assert.Empty(_suggestions.Decisions);
    }
}
