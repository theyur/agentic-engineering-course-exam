using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Habits;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// HP-002, HP-003, HP-009, US2-AS9, SC-006 (design/pages/PageAdminFeedback.md, "Slice 11 state"): the Feedback tab over the
/// real FeedbackReviewService and the page services' <see cref="FakeFeedbackStore"/>. The administrator signs in with
/// <see cref="PageServices.SignInStored"/>, so the stored role the service checks is Administrator; with no stored zone,
/// the page services' UTC default gives the dates. Three items: Anna's "Something does not work" (30 Oct 2026, 18:42,
/// Open), Dmytro's "Idea for the app" (29 Oct, Open) and Ivan's "Other" (21 Oct, Resolved, with the note "No action
/// needed.").
/// </summary>
public sealed class AdminFeedbackPageTests : BunitContext
{
    private const string AnnaMessage = "The Record button on Today does nothing on my phone. Android, Chrome.";
    private const string DmytroMessage = "Could the week start on Sunday for me?";
    private const string IvanMessage = "Thanks, nice and calm app.";

    private static readonly DateTimeOffset Oct30 = new(2026, 10, 30, 18, 42, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Oct29 = new(2026, 10, 29, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Oct21 = new(2026, 10, 21, 10, 0, 0, TimeSpan.Zero);

    private readonly BunitAuthorizationContext _authorization;
    private FakeFeedbackStore _feedback = null!;
    private Guid _administrator;
    private readonly FeedbackId _anna = new(Guid.NewGuid());
    private readonly FeedbackId _dmytro = new(Guid.NewGuid());
    private readonly FeedbackId _ivan = new(Guid.NewGuid());
    private int _notFound;

    public AdminFeedbackPageTests()
    {
        _authorization = AddAuthorization();
    }

    private FakeAccountStore Accounts => (FakeAccountStore)Services.GetRequiredService<IAccountStore>();

    private BunitNavigationManager Navigation => Services.GetRequiredService<BunitNavigationManager>();

    private void Arrange(string role = "Administrator")
    {
        _administrator = this.SignInStored(_authorization, role, "admin@example.com");
        var catalog = this.AddCatalog();
        catalog.Add(Catalog("Reading"));
        catalog.Add(Catalog("Sugar", CatalogHabitState.Draft, Category.Health));
        _feedback = this.AddFeedback();
        _feedback.Seed("anna.k@example.com", FeedbackTopic.SomethingDoesNotWork, AnnaMessage, Oct30, id: _anna);
        _feedback.Seed("dmytro@example.com", FeedbackTopic.IdeaForTheApp, DmytroMessage, Oct29, id: _dmytro);
        _feedback.Seed("ivan.p@example.com", FeedbackTopic.Other, IvanMessage, Oct21, FeedbackState.Resolved, "No action needed.", _ivan);
        Navigation.OnNotFound += (_, _) => _notFound++;
    }

    private IRenderedComponent<AdminFeedback> RenderPage(string address = "/admin/feedback", string role = "Administrator")
    {
        Arrange(role);
        Navigation.NavigateTo(address);
        return Render<AdminFeedback>();
    }

    private static string Anchor(string filter, FeedbackId id) => $"/admin/feedback?filter={filter}&feedback={id.Value}";

    private static List<string> Topics(IRenderedComponent<AdminFeedback> cut) =>
        cut.FindAll("tbody tr a.ht-row-link").Select(a => a.TextContent).ToList();

    private static IElement Row(IRenderedComponent<AdminFeedback> cut, string topic) =>
        cut.FindAll("tbody tr").Single(r => r.QuerySelector("a.ht-row-link")!.TextContent == topic);

    private static List<string> Cells(IElement row) => row.QuerySelectorAll("td").Select(td => td.TextContent.Trim()).ToList();

    private static List<string> Pressed(IRenderedComponent<AdminFeedback> cut) =>
        cut.FindAll(".ht-seg button").Where(b => b.GetAttribute("aria-pressed") == "true").Select(b => b.TextContent).ToList();

    private static List<(string Text, string? Current, string? Count)> Tabs(IRenderedComponent<AdminFeedback> cut) =>
        cut.FindAll("nav.ht-tabs a.ht-tab")
            .Select(a => (a.TextContent, a.GetAttribute("aria-current"), a.QuerySelector("span.ht-count")?.TextContent))
            .ToList();

    [Fact]
    public void HP_003_the_page_has_the_heading_Notice_Tabs_with_Feedback_current_filter_search_and_columns()
    {
        var cut = RenderPage();

        Assert.Equal("Administration", cut.Find("h1").TextContent);
        Assert.Equal("Privacy: admins manage public content and accounts. Private goals, records, notes and personal reports are not available here.",
            cut.Find(".ht-notice--neutral span").TextContent);
        Assert.Equal(
            [("Catalog2", null, "2"), ("Suggestions0", null, "0"), ("Feedback2", "page", "2"), ("Accounts", null, null)],
            Tabs(cut));
        Assert.Equal("Show", cut.Find(".ht-seg").GetAttribute("aria-label"));
        Assert.Equal(["Open", "Resolved", "All"], cut.FindAll(".ht-seg button").Select(b => b.TextContent));
        Assert.Equal("Search feedback", cut.Find("input[type=search]").GetAttribute("aria-label"));
        Assert.Equal("Feedback", cut.Find("table").GetAttribute("aria-label"));
        Assert.Equal(["Date", "Topic", "From", "Message", "Status", ""], cut.FindAll("th").Select(th => th.TextContent));
        Assert.All(cut.FindAll("th"), th => Assert.Equal("col", th.GetAttribute("scope")));
    }

    [Fact]
    public void FR_010_the_Open_filter_is_the_default_and_lists_the_Open_items_newest_first()
    {
        var cut = RenderPage();

        Assert.Equal(["Open"], Pressed(cut));
        Assert.Equal(["Something does not work", "Idea for the app"], Topics(cut));
        var anna = Row(cut, "Something does not work");
        Assert.Equal(["30 Oct", "Something does not work", "anna.k@example.com", AnnaMessage, "Open", "Mark resolved"], Cells(anna));
        Assert.Equal("30 Oct", anna.QuerySelector("td b")!.TextContent);
        Assert.Equal("ht-muted", anna.QuerySelectorAll("td")[2].ClassName);
        Assert.Equal("ht-cell--clip", anna.QuerySelectorAll("td")[3].ClassName);
        Assert.Equal("ht-chip ht-chip--strong", anna.QuerySelector(".ht-chip")!.ClassName);
        Assert.Equal(Anchor("open", _anna), anna.QuerySelector("a.ht-row-link")!.GetAttribute("href"));
        Assert.Null(anna.QuerySelector("a.ht-row-link")!.GetAttribute("aria-current"));
        Assert.Empty(cut.FindAll("tr.ht-row--selected"));
        Assert.Empty(cut.FindAll("section.ht-card"));
    }

    [Fact]
    public void HP_003_each_row_action_has_its_variant_and_an_accessible_name_with_the_topic_and_the_date()
    {
        var cut = RenderPage("/admin/feedback?filter=all");

        var resolve = Row(cut, "Something does not work").QuerySelector(".ht-actions button")!;
        var reopen = Row(cut, "Other").QuerySelector(".ht-actions button")!;

        Assert.Equal(("Mark resolved", "Mark resolved: Something does not work, 30 Oct"), (resolve.TextContent, resolve.GetAttribute("aria-label")));
        Assert.Contains("ht-btn--secondary", resolve.ClassName, StringComparison.Ordinal);
        Assert.Equal(("Reopen", "Reopen: Other, 21 Oct"), (reopen.TextContent, reopen.GetAttribute("aria-label")));
        Assert.Contains("ht-btn--ghost", reopen.ClassName, StringComparison.Ordinal);
        Assert.Equal("Resolved", Row(cut, "Other").QuerySelector(".ht-chip")!.TextContent);
        Assert.Equal("ht-chip", Row(cut, "Other").QuerySelector(".ht-chip")!.ClassName);
    }

    [Theory]
    [InlineData("/admin/feedback?filter=all", "All", 3)]
    [InlineData("/admin/feedback?filter=resolved", "Resolved", 1)]
    [InlineData("/admin/feedback?filter=other", "Open", 2)]
    public void HP_003_the_query_parameter_preselects_the_filter(string address, string pressed, int rows)
    {
        var cut = RenderPage(address);

        Assert.Equal([pressed], Pressed(cut));
        Assert.Equal(rows, Topics(cut).Count);
    }

    [Fact]
    public void US2_AS9_the_feedback_parameter_selects_the_row_and_shows_its_detail_card()
    {
        var cut = RenderPage(Anchor("all", _ivan));

        var selected = Assert.Single(cut.FindAll("tr.ht-row--selected"));
        Assert.Equal("Other", selected.QuerySelector("a.ht-row-link")!.TextContent);
        Assert.Equal("true", selected.QuerySelector("a.ht-row-link")!.GetAttribute("aria-current"));
        Assert.Single(cut.FindAll("a.ht-row-link[aria-current]"));
        var card = cut.Find("section.ht-card");
        Assert.Equal("Selected feedback", card.GetAttribute("aria-label"));
        Assert.Equal("Other", card.QuerySelector("h2.ht-card__title")!.TextContent);
        Assert.Equal("ivan.p@example.com · 21 Oct, 10:00", card.QuerySelector(".ht-card__head .ht-muted")!.TextContent);
        Assert.Equal(IvanMessage, card.QuerySelector("blockquote.ht-quote")!.TextContent);
        Assert.Equal("Internal note (admins only)", card.QuerySelector(".ht-field__label")!.TextContent);
        Assert.Equal("(admins only)", card.QuerySelector(".ht-field__label .ht-muted")!.TextContent);
        var note = card.QuerySelector("textarea")!;
        Assert.Equal("What was done", note.GetAttribute("placeholder"));
        Assert.Equal("No action needed.", note.GetAttribute("value"));
        Assert.Null(note.GetAttribute("maxlength"));
        Assert.Equal(["Reopen", "Save note"], card.QuerySelectorAll(".ht-form-actions button").Select(b => b.TextContent));
        Assert.Contains("ht-btn--primary", card.QuerySelector(".ht-form-actions button")!.ClassName, StringComparison.Ordinal);
    }

    [Fact]
    public void An_item_not_in_the_list_shows_no_detail_card()
    {
        var cut = RenderPage(Anchor("open", _ivan));

        Assert.Empty(cut.FindAll("tr.ht-row--selected"));
        Assert.Empty(cut.FindAll("section.ht-card"));
    }

    [Fact]
    public async Task HP_003_the_filter_calls_the_use_case_and_writes_the_query_parameter()
    {
        var cut = RenderPage();
        var before = _feedback.ListCalls;

        await cut.FindAll(".ht-seg button")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["Other"], Topics(cut));
        Assert.Equal(["Resolved"], Pressed(cut));
        Assert.EndsWith("/admin/feedback?filter=resolved", Navigation.Uri, StringComparison.Ordinal);
        Assert.Equal(before + 1, _feedback.ListCalls);

        await cut.FindAll(".ht-seg button")[2].ClickAsync(new MouseEventArgs());

        Assert.Equal(["Something does not work", "Idea for the app", "Other"], Topics(cut));
        Assert.EndsWith("/admin/feedback?filter=all", Navigation.Uri, StringComparison.Ordinal);
        Assert.Equal(Anchor("all", _dmytro), Row(cut, "Idea for the app").QuerySelector("a.ht-row-link")!.GetAttribute("href"));
    }

    [Fact]
    public void HP_003_the_search_calls_the_use_case_with_the_text()
    {
        var cut = RenderPage("/admin/feedback?filter=all");

        cut.Find("input[type=search]").Input("DMYTRO");

        cut.WaitForAssertion(() => Assert.Equal(["Idea for the app"], Topics(cut)), TimeSpan.FromSeconds(3));
    }

    [Fact]
    public void HP_003_an_empty_list_shows_the_EmptyState()
    {
        var cut = RenderPage("/admin/feedback?filter=resolved");

        cut.Find("input[type=search]").Input("anna");

        cut.WaitForAssertion(() => Assert.Equal("No feedback here", cut.Find(".ht-empty h3").TextContent), TimeSpan.FromSeconds(3));
        Assert.Equal("Feedback that registered users send appears here, newest first.", cut.Find(".ht-empty p").TextContent);
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public async Task SC_006_four_actions_from_the_page_to_a_resolved_item_with_a_note()
    {
        var cut = RenderPage();

        // 1: select the row; 2: type the note; 3: "Save note"; 4: "Mark resolved".
        await Row(cut, "Something does not work").QuerySelector("a.ht-row-link")!.ClickAsync(new MouseEventArgs());
        Assert.Equal("Something does not work", cut.Find("section.ht-card h2").TextContent);
        Assert.EndsWith(Anchor("open", _anna), Navigation.Uri, StringComparison.Ordinal);
        await cut.Find("section.ht-card textarea").InputAsync(new ChangeEventArgs { Value = "Asked on the forum, Android only" });
        await cut.FindAll("section.ht-card .ht-form-actions button")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal("Note saved.", cut.Find(".ht-notice[role=status]").TextContent);
        Assert.Equal("Asked on the forum, Android only", cut.Find("section.ht-card textarea").GetAttribute("value"));

        await cut.FindAll("section.ht-card .ht-form-actions button")[0].ClickAsync(new MouseEventArgs());

        Assert.Equal("Feedback resolved.", cut.Find(".ht-notice[role=status]").TextContent);
        var stored = Assert.Single(_feedback.Items, i => i.Id == _anna);
        Assert.Equal((FeedbackState.Resolved, "Asked on the forum, Android only"), (stored.State, stored.InternalNote));
        Assert.Equal(("Feedback1", "page", "1"), Tabs(cut)[2]);
        Assert.Equal(["Idea for the app"], Topics(cut));
        Assert.Empty(cut.FindAll("section.ht-card"));
    }

    [Fact]
    public async Task US2_AS9_reopening_from_the_detail_card_reads_the_list_the_item_and_the_Open_count_again()
    {
        var cut = RenderPage(Anchor("all", _ivan));
        var countsBefore = _feedback.CountOpenCalls;

        await cut.FindAll("section.ht-card .ht-form-actions button")[0].ClickAsync(new MouseEventArgs());

        Assert.Equal("Feedback reopened.", cut.Find(".ht-notice[role=status]").TextContent);
        Assert.Equal(("Feedback3", "page", "3"), Tabs(cut)[2]);
        Assert.Equal(countsBefore + 1, _feedback.CountOpenCalls);
        Assert.Equal("Open", Row(cut, "Other").QuerySelector(".ht-chip")!.TextContent);
        Assert.Equal(["Mark resolved", "Save note"], cut.FindAll("section.ht-card .ht-form-actions button").Select(b => b.TextContent));
    }

    [Fact]
    public async Task HP_003_a_row_action_resolves_its_item_and_shows_the_result_as_a_Notice()
    {
        var cut = RenderPage();

        await Row(cut, "Idea for the app").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());

        Assert.Equal("Feedback resolved.", cut.Find(".ht-notice[role=status]").TextContent);
        Assert.Equal(["Something does not work"], Topics(cut));
        Assert.Equal(("Feedback1", "page", "1"), Tabs(cut)[2]);
        Assert.Equal(1, _feedback.ResolveCalls);
    }

    [Fact]
    public async Task HP_003_a_refused_resolve_is_an_alert_Notice()
    {
        var cut = RenderPage();
        _feedback.BeforeNextWrite = () => _feedback.SetState(_dmytro, FeedbackState.Resolved);

        await Row(cut, "Idea for the app").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());

        Assert.Equal("This feedback is already resolved.", cut.Find(".ht-notice[role=alert]").TextContent);
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
        Assert.Equal(["Something does not work"], Topics(cut));
    }

    [Fact]
    public async Task HP_003_a_note_of_more_than_500_characters_sits_under_the_field_and_keeps_what_was_entered()
    {
        var cut = RenderPage(Anchor("all", _ivan));
        var tooLong = new string('n', 501);

        await cut.Find("section.ht-card textarea").InputAsync(new ChangeEventArgs { Value = tooLong });
        await cut.FindAll("section.ht-card .ht-form-actions button")[1].ClickAsync(new MouseEventArgs());

        var note = cut.Find("section.ht-card textarea");
        Assert.Equal("true", note.GetAttribute("aria-invalid"));
        Assert.Equal("feedback-note-error", note.GetAttribute("aria-describedby"));
        Assert.Equal("The note can have at most 500 characters.", cut.Find("#feedback-note-error").TextContent);
        Assert.Equal("ht-field__error", cut.Find("#feedback-note-error").ClassName);
        Assert.Equal(tooLong, note.GetAttribute("value"));
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
        Assert.Equal("No action needed.", Assert.Single(_feedback.Items, i => i.Id == _ivan).InternalNote);
    }

    [Fact]
    public void HP_009_a_registered_user_gets_the_Not_found_page()
    {
        var cut = RenderPage(role: "RegisteredUser");

        Assert.Equal(1, _notFound);
        Assert.Empty(cut.FindAll("table"));
        Assert.DoesNotContain("anna.k@example.com", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(0, _feedback.Calls);
    }

    [Fact]
    public void R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation()
    {
        Arrange();
        Accounts.Deactivate(new AccountId(_administrator), Oct30, "Another administrator.");
        Navigation.NavigateTo("/admin/feedback?filter=all");

        var cut = Render<AdminFeedback>();

        this.AssertSessionEnded("http://localhost/admin/feedback?filter=all");
        Assert.Equal(0, _notFound);
        Assert.Empty(cut.FindAll("table"));
        Assert.Equal(0, _feedback.Calls);
    }

    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_resolve()
    {
        var cut = RenderPage();
        Accounts.Deactivate(new AccountId(_administrator), Oct30, "Another administrator.");

        await Row(cut, "Idea for the app").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost/admin/feedback");
        Assert.Equal(0, _feedback.ResolveCalls);
        Assert.Equal(FeedbackState.Open, Assert.Single(_feedback.Items, i => i.Id == _dmytro).State);
    }

    /// <summary>A filter or a row link whose read finds the account deactivated ends the session and changes no address after it.</summary>
    [Theory]
    [InlineData("filter")]
    [InlineData("row")]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_a_filter_or_a_row_and_no_address_update(string action)
    {
        var cut = RenderPage();
        Accounts.Deactivate(new AccountId(_administrator), Oct30, "Another administrator.");

        var control = action == "filter"
            ? cut.FindAll(".ht-seg button")[1]
            : Row(cut, "Idea for the app").QuerySelector("a.ht-row-link")!;
        await control.ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost/admin/feedback");
        Assert.Equal(0, _notFound);
    }

    /// <summary>
    /// The account is deactivated after a resolve or a note save (read 1), before the list is read again (read 2): the
    /// session ends and the page shows no result Notice.
    /// </summary>
    [Theory]
    [InlineData("resolve")]
    [InlineData("note")]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_when_the_list_is_read_after_an_action(string action)
    {
        var cut = RenderPage(Anchor("all", _ivan));
        if (action == "note")
        {
            await cut.Find("section.ht-card textarea").InputAsync(new ChangeEventArgs { Value = "Checked again." });
        }

        Accounts.DeactivateBeforeFind(new AccountId(_administrator), 2, Role.Administrator, "admin@example.com");

        var control = action == "resolve"
            ? Row(cut, "Idea for the app").QuerySelector(".ht-actions button")!
            : cut.FindAll("section.ht-card .ht-form-actions button")[1];
        await control.ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost" + Anchor("all", _ivan));
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
        Assert.Empty(cut.FindAll(".ht-notice[role=alert]"));
    }
}
