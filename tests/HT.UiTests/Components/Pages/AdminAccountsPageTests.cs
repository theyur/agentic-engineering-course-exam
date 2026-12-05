using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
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
/// HP-004, HP-005, HP-009 (design/pages/PageAdminAccounts.md, "Slice 11 state"): the Accounts tab over the real
/// AccountAdministrationService and the page services' fakes. The administrator signs in with
/// <see cref="PageServices.SignInStored"/>, so the stored role the service checks is Administrator. Four registered
/// users: Anna (taking part as "Anna K.", joined July 2026), Bohdan (deactivated on 2 December 2026, keeping "Bohdan"),
/// Chen (not taking part, no creation time) and Spam bot (deactivated on 4 December 2026).
/// </summary>
public sealed class AdminAccountsPageTests : BunitContext
{
    private static readonly DateTimeOffset Dec2 = new(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec4 = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    private readonly BunitAuthorizationContext _authorization;
    private FakeAccountAdministrationStore _administration = null!;
    private FakeAccountStore _accounts = null!;
    private Guid _administrator;
    private int _notFound;

    public AdminAccountsPageTests()
    {
        _authorization = AddAuthorization();
    }

    private void Arrange(string role = "Administrator")
    {
        _administrator = this.SignInStored(_authorization, role, "admin@example.com");
        var catalog = this.AddCatalog();
        catalog.Add(Catalog("Reading"));
        catalog.Add(Catalog("Sugar", CatalogHabitState.Draft, Category.Health));
        _administration = this.AddAccountAdministration();
        _accounts = _administration.Accounts;
        this.AddFeedback().Seed("anna.k@example.com", FeedbackTopic.Other, "One open", Dec2);

        var anna = _accounts.Add("anna.k@example.com", "walking42", createdAt: new DateTimeOffset(2026, 7, 10, 9, 0, 0, TimeSpan.Zero));
        _administration.SetParticipation(anna.Id, true, "Anna K.");
        var bohdan = _accounts.Add("bohdan@example.com", "walking42", createdAt: new DateTimeOffset(2026, 8, 3, 9, 0, 0, TimeSpan.Zero));
        _administration.SetParticipation(bohdan.Id, true, "Bohdan");
        _accounts.Deactivate(bohdan.Id, Dec2, "Offensive community display name.");
        _accounts.Add("chen.w@example.com", "walking42");
        var spam = _accounts.Add("spam.bot@example.com", "walking42", createdAt: new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero));
        _accounts.Deactivate(spam.Id, Dec4, "Spam in the community display name.");
        Services.GetRequiredService<BunitNavigationManager>().OnNotFound += (_, _) => _notFound++;
    }

    private IRenderedComponent<AdminAccounts> RenderPage(string address = "/admin/accounts", string role = "Administrator")
    {
        Arrange(role);
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo(address);
        return Render<AdminAccounts>();
    }

    private static List<string> Emails(IRenderedComponent<AdminAccounts> cut) =>
        cut.FindAll("tbody tr td:first-child b").Select(b => b.TextContent).ToList();

    private static IElement Row(IRenderedComponent<AdminAccounts> cut, string email) =>
        cut.FindAll("tbody tr").Single(r => r.QuerySelector("td b")!.TextContent == email);

    private static List<string> Cells(IElement row) => row.QuerySelectorAll("td").Select(td => td.TextContent.Trim()).ToList();

    private static List<string> Pressed(IRenderedComponent<AdminAccounts> cut) =>
        cut.FindAll(".ht-seg button").Where(b => b.GetAttribute("aria-pressed") == "true").Select(b => b.TextContent).ToList();

    [Fact]
    public void HP_004_the_page_has_the_heading_Notice_Tabs_with_Accounts_current_search_and_filter()
    {
        var cut = RenderPage();

        Assert.Equal("Administration", cut.Find("h1").TextContent);
        Assert.Equal("Privacy: admins manage public content and accounts. Private goals, records, notes and personal reports are not available here.",
            cut.Find(".ht-notice--neutral span").TextContent);
        Assert.Equal(
            [("Catalog2", null, "2"), ("Suggestions0", null, "0"), ("Feedback1", null, "1"), ("Accounts", "page", null)],
            cut.FindAll("nav.ht-tabs a.ht-tab").Select(a => (a.TextContent, a.GetAttribute("aria-current"), a.QuerySelector(".ht-count")?.TextContent)));
        Assert.Equal("Search by email or public name", cut.Find("input[type=search]").GetAttribute("aria-label"));
        Assert.Equal("Show", cut.Find(".ht-seg").GetAttribute("aria-label"));
        Assert.Equal(["All", "Active", "Deactivated"], cut.FindAll(".ht-seg button").Select(b => b.TextContent));
        Assert.Equal(["All"], Pressed(cut));
    }

    [Fact]
    public void HP_004_the_table_lists_the_registered_users_in_email_order_with_dashes_for_missing_values()
    {
        var cut = RenderPage();

        var table = cut.Find("table.ht-table");
        Assert.Equal("Registered accounts", table.GetAttribute("aria-label"));
        Assert.Equal(["Account", "Public name", "Joined", "Community", "Status", ""], table.QuerySelectorAll("th").Select(th => th.TextContent));
        Assert.All(table.QuerySelectorAll("th"), th => Assert.Equal("col", th.GetAttribute("scope")));
        Assert.Equal(["anna.k@example.com", "bohdan@example.com", "chen.w@example.com", "spam.bot@example.com"], Emails(cut));
        Assert.DoesNotContain("admin@example.com", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(["anna.k@example.com", "Anna K.", "Jul 2026", "Taking part", "Active", "Deactivate"], Cells(Row(cut, "anna.k@example.com")));
        Assert.Equal(["chen.w@example.com", "—", "—", "Not taking part", "Active", "Deactivate"], Cells(Row(cut, "chen.w@example.com")));
        Assert.Contains("ht-muted", Row(cut, "anna.k@example.com").QuerySelectorAll("td")[3].ClassList);
    }

    [Fact]
    public void HP_004_a_deactivated_row_keeps_its_public_name_shows_no_community_state_and_the_date_and_reason_under_its_Tag()
    {
        var cut = RenderPage();

        var bohdan = Row(cut, "bohdan@example.com");
        var cells = bohdan.QuerySelectorAll("td");
        Assert.Equal("Bohdan", cells[1].TextContent);
        Assert.Equal("Aug 2026", cells[2].TextContent);
        Assert.Equal("—", cells[3].TextContent);
        var tag = cells[4].QuerySelector(".ht-chip")!;
        Assert.Equal("Deactivated", tag.TextContent);
        Assert.Contains("ht-chip--strong", tag.ClassList);
        var line = cells[4].QuerySelector("div.ht-muted")!;
        Assert.Equal("2 Dec 2026 · Offensive community display name.", line.TextContent);
        Assert.DoesNotContain("ht-chip--strong", Row(cut, "anna.k@example.com").QuerySelector(".ht-chip")!.ClassList);
        Assert.Null(Row(cut, "anna.k@example.com").QuerySelector("div.ht-muted"));
        Assert.Equal("—", Row(cut, "spam.bot@example.com").QuerySelectorAll("td")[1].TextContent);
    }

    [Fact]
    public void HP_004_each_row_action_has_its_variant_and_an_accessible_name_with_the_email()
    {
        var cut = RenderPage();

        var deactivate = Row(cut, "anna.k@example.com").QuerySelector(".ht-actions button")!;
        Assert.Equal("Deactivate", deactivate.TextContent);
        Assert.Equal("Deactivate anna.k@example.com", deactivate.GetAttribute("aria-label"));
        Assert.Equal("dialog", deactivate.GetAttribute("aria-haspopup"));
        Assert.Contains("ht-btn--danger", deactivate.ClassList);
        var reactivate = Row(cut, "spam.bot@example.com").QuerySelector(".ht-actions button")!;
        Assert.Equal("Reactivate", reactivate.TextContent);
        Assert.Equal("Reactivate spam.bot@example.com", reactivate.GetAttribute("aria-label"));
        Assert.Contains("ht-btn--secondary", reactivate.ClassList);
    }

    [Fact]
    public void HP_004_the_closing_line_is_under_the_table()
    {
        var cut = RenderPage();

        var line = cut.Find("p.ht-footnote");
        Assert.Equal(
            "Accounts show only sign-in and community data. Goals, records, notes and reports of a person are never shown here.",
            line.TextContent);
        Assert.Contains("ht-table-wrap", line.PreviousElementSibling!.ClassList);
    }

    [Fact]
    public async Task HP_004_the_filter_calls_the_use_case_and_writes_the_query_parameter()
    {
        var cut = RenderPage();
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        var before = _administration.ListCalls;

        await cut.FindAll(".ht-seg button")[2].ClickAsync(new MouseEventArgs());

        Assert.Equal(["bohdan@example.com", "spam.bot@example.com"], Emails(cut));
        Assert.Equal(["Deactivated"], Pressed(cut));
        Assert.EndsWith("/admin/accounts?filter=deactivated", navigation.Uri, StringComparison.Ordinal);
        Assert.Equal(before + 1, _administration.ListCalls);

        await cut.FindAll(".ht-seg button")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["anna.k@example.com", "chen.w@example.com"], Emails(cut));
        Assert.EndsWith("/admin/accounts?filter=active", navigation.Uri, StringComparison.Ordinal);

        await cut.FindAll(".ht-seg button")[0].ClickAsync(new MouseEventArgs());

        Assert.Equal(4, Emails(cut).Count);
        Assert.EndsWith("/admin/accounts", navigation.Uri, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/admin/accounts?filter=deactivated", "Deactivated")]
    [InlineData("/admin/accounts?filter=active", "Active")]
    [InlineData("/admin/accounts?filter=other", "All")]
    public void HP_004_the_query_parameter_preselects_the_filter(string address, string pressed)
    {
        var cut = RenderPage(address);

        Assert.Equal([pressed], Pressed(cut));
        if (pressed == "Deactivated")
        {
            Assert.Equal(["bohdan@example.com", "spam.bot@example.com"], Emails(cut));
        }
    }

    [Fact]
    public void HP_004_the_search_calls_the_use_case_with_the_text()
    {
        var cut = RenderPage();

        cut.Find("input[type=search]").Input("anna k");

        cut.WaitForAssertion(() => Assert.Equal(["anna.k@example.com"], Emails(cut)), TimeSpan.FromSeconds(3));
    }

    [Fact]
    public void HP_004_nothing_in_the_filter_and_search_shows_the_EmptyState()
    {
        var cut = RenderPage("/admin/accounts?filter=deactivated");

        cut.Find("input[type=search]").Input("anna");

        cut.WaitForAssertion(() => Assert.Equal("No accounts", cut.Find(".ht-empty h3").TextContent), TimeSpan.FromSeconds(3));
        Assert.Equal("No registered account matches this filter and search.", cut.Find(".ht-empty p").TextContent);
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public async Task HP_005_a_deactivation_through_the_dialog_takes_3_actions_and_shows_the_result_as_a_Notice()
    {
        var cut = RenderPage();
        var anna = _accounts.Find("anna.k@example.com")!;

        // 1: the row's "Deactivate"; 2: the reason; 3: the dialog's "Deactivate".
        await Row(cut, "anna.k@example.com").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());
        Assert.Equal("anna.k@example.com · Anna K.", cut.Find(".ht-dialog__sub").TextContent);
        await cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = "Spam in the community display name." });
        await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(1, _administration.DeactivateCalls);
        Assert.NotNull(_accounts.FindById(anna.Id)!.Deactivation);
        var notice = cut.Find(".ht-notice[role=status]");
        Assert.Equal("Account deactivated.", notice.TextContent);
        Assert.Equal(["anna.k@example.com", "Anna K.", "Jul 2026", "—"], Cells(Row(cut, "anna.k@example.com")).Take(4));
        Assert.Equal("Deactivated", Row(cut, "anna.k@example.com").QuerySelector(".ht-chip")!.TextContent);
        Assert.Equal("Reactivate", Row(cut, "anna.k@example.com").QuerySelector(".ht-actions button")!.TextContent);
    }

    [Fact]
    public async Task HP_005_a_reactivation_through_the_dialog_shows_the_result_as_a_Notice()
    {
        var cut = RenderPage();

        await Row(cut, "spam.bot@example.com").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());
        Assert.Equal("Reactivate account?", cut.Find(".ht-dialog__head h2").TextContent);
        Assert.Equal(["Deactivated 4 Dec 2026", "Spam in the community display name."], cut.FindAll(".ht-dialog__body p").Select(p => p.TextContent));
        await cut.Find(".ht-dialog__foot .ht-btn--primary").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal("Account reactivated.", cut.Find(".ht-notice[role=status]").TextContent);
        Assert.Equal("Active", Row(cut, "spam.bot@example.com").QuerySelector(".ht-chip")!.TextContent);
        Assert.Null(Row(cut, "spam.bot@example.com").QuerySelector("div.ht-muted"));
    }

    [Fact]
    public async Task HP_005_Esc_closes_the_dialog_with_no_change_and_gives_the_focus_back_to_the_rows_action()
    {
        var cut = RenderPage();
        var action = Row(cut, "chen.w@example.com").QuerySelector(".ht-actions button")!;
        var reference = action.GetAttribute("blazor:elementReference");

        await action.ClickAsync(new MouseEventArgs());
        await cut.Find("[role=dialog]").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(0, _administration.DeactivateCalls);
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
        var focused = JSInterop.VerifyFocusAsyncInvoke(2).Select(i => Assert.IsType<ElementReference>(i.Arguments[0]).Id).ToList();
        Assert.Equal(reference, focused[^1]);
    }

    [Fact]
    public void HP_009_a_registered_user_gets_the_Not_found_page()
    {
        var cut = RenderPage(role: "RegisteredUser");

        Assert.Equal(1, _notFound);
        Assert.Empty(cut.FindAll("table"));
        Assert.DoesNotContain("anna.k@example.com", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(0, _administration.ListCalls);
    }

    [Fact]
    public void R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation()
    {
        Arrange();
        _accounts.Deactivate(new AccountId(_administrator), Dec4, "Another administrator.");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        navigation.NavigateTo("/admin/accounts?filter=active");

        var cut = Render<AdminAccounts>();

        var last = navigation.History.First();
        Assert.Equal("http://localhost/admin/accounts?filter=active", last.Uri);
        Assert.True(last.Options.ForceLoad);
        Assert.Equal(0, _notFound);
        Assert.Empty(cut.FindAll("table"));
        Assert.Equal(0, _administration.ListCalls);
    }

    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_in_the_dialog_gets_the_forced_navigation()
    {
        var cut = RenderPage();
        await Row(cut, "chen.w@example.com").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());
        await cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = "Spam." });
        _accounts.Deactivate(new AccountId(_administrator), Dec4, "Another administrator.");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();

        await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());

        var last = navigation.History.First();
        Assert.Equal("http://localhost/admin/accounts", last.Uri);
        Assert.True(last.Options.ForceLoad);
        Assert.Equal(0, _administration.DeactivateCalls);
    }

    /// <summary>A filter whose read finds the account deactivated ends the session and writes no filter to the address after it.</summary>
    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_on_a_filter_and_no_address_update()
    {
        var cut = RenderPage();
        _accounts.Deactivate(new AccountId(_administrator), Dec4, "Another administrator.");

        await cut.FindAll(".ht-seg button")[2].ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost/admin/accounts");
        Assert.Equal(0, _notFound);
    }

    /// <summary>
    /// The account is deactivated after the dialog's deactivation (read 1), before the list is read again (read 2): the
    /// session ends and the page shows no success Notice.
    /// </summary>
    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_when_the_list_is_read_after_a_deactivation()
    {
        var cut = RenderPage();
        var anna = _accounts.Find("anna.k@example.com")!;
        await Row(cut, "anna.k@example.com").QuerySelector(".ht-actions button")!.ClickAsync(new MouseEventArgs());
        await cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = "Spam in the community display name." });
        _accounts.DeactivateBeforeFind(new AccountId(_administrator), 2, Role.Administrator, "admin@example.com");

        await cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());

        this.AssertSessionEnded("http://localhost/admin/accounts");
        Assert.NotNull(_accounts.FindById(anna.Id)!.Deactivation);
        Assert.Empty(cut.FindAll(".ht-notice[role=status]"));
    }
}
