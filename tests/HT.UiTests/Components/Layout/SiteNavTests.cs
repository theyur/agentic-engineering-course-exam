using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Feedback;
using HT.Domain.Feedback;
using HT.Ui.Components.Feedback;
using HT.Ui.Components.Layout;
using HT.Ui.Components.Shared;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Layout;

/// <summary>
/// Slice 1 US5-AS1 to AS5, HP-010, HP-014, amended by slice 2 HP-011 (US5-AS1), slice 4 HP-009 (US8-AS1, US8-AS2) and
/// slice 11 HP-001 (the mobile menu's "Send feedback" for registered users only, research R-13): the items of each
/// audience and the behaviour of both menus.
/// </summary>
public sealed class SiteNavTests : BunitContext
{
    private const string Email = "ana@example.com";

    // Slice 11 (HP-001, D-1): "Send feedback" is in the registered user's mobile menu only; never in the bar, the
    // account menu, or the menus of a visitor or an administrator.
    private static readonly string[] FeedbackLinks = [FeedbackTexts.SendFeedback];

    // The slice 4 links, for registered users only (HP-009, FR-021).
    private static readonly string[] GoalLinks = ["Goals", "New goal"];

    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeFeedbackStore _feedback;

    public SiteNavTests()
    {
        _authorization = AddAuthorization();
        Services.AddSingleton<AntiforgeryStateProvider>(new FixedAntiforgery());
        _feedback = this.AddFeedback();
    }

    [Fact]
    public void US5_AS1_a_visitor_sees_the_product_name_catalog_community_sign_in_and_register_only()
    {
        var cut = Render<SiteNav>();

        var brand = cut.Find("a.ht-nav__brand");
        Assert.Equal("Habit Tracker", brand.TextContent);
        Assert.Equal("/", brand.GetAttribute("href"));
        Assert.Equal(["Sign in", "Register"], Texts(cut.FindAll(".ht-nav__end > a")));
        Assert.Equal("/sign-in", cut.Find(".ht-nav__end > a.ht-btn--ghost").GetAttribute("href"));
        Assert.Equal("/register", cut.Find(".ht-nav__end > a.ht-btn--primary").GetAttribute("href"));
        Assert.Equal(["Catalog", "Community"], Texts(cut.FindAll(".ht-nav__links a")));
        Assert.Equal(["/catalog", "/community"], cut.FindAll(".ht-nav__links a").Select(a => a.GetAttribute("href")));
        Assert.Equal("Main", cut.Find("nav.ht-nav__links").GetAttribute("aria-label"));
        Assert.Empty(cut.FindAll(".ht-avatar"));
        AssertAbsent(cut, [.. FeedbackLinks, .. GoalLinks, "Admin", "Today", "Profile", "Sign out"]);
    }

    [Theory]
    [InlineData("RegisteredUser", new[] { "Today", "Goals", "Catalog", "Community" }, new[] { "/", "/goals", "/catalog", "/community" })]
    [InlineData("Administrator", new[] { "Today", "Catalog", "Community", "Admin" }, new[] { "/", "/catalog", "/community", "/admin" })]
    public void US5_AS2_AS3_a_signed_in_user_sees_the_links_of_the_role_and_the_avatar_menu_with_profile_and_sign_out(
        string role, string[] links, string[] hrefs)
    {
        SignIn(role);
        var cut = Render<SiteNav>();

        Assert.Equal("Habit Tracker", cut.Find("a.ht-nav__brand").TextContent);
        Assert.Equal(links, Texts(cut.FindAll(".ht-nav__links a")));
        Assert.Equal(hrefs, cut.FindAll(".ht-nav__links a").Select(a => a.GetAttribute("href")));

        cut.Find(AccountButton).Click();

        Assert.Equal(["Profile", "Sign out"], Texts(cut.FindAll(".ht-popover a, .ht-popover button")));
        Assert.Equal("/profile", cut.Find(".ht-popover a").GetAttribute("href"));
        AssertAbsent(cut, [.. FeedbackLinks, "Sign in", "Register"]);
    }

    [Fact]
    public void US8_AS1_a_registered_users_bar_has_goals_and_new_goal_hidden_on_phones_before_the_avatar()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        var goals = cut.Find(".ht-nav__links a[href='/goals']");
        Assert.Equal("Goals", goals.TextContent);
        var end = cut.Find(".ht-nav__end").Children;
        Assert.Equal(["A", "DIV", "BUTTON"], end.Select(c => c.TagName));
        var newGoal = end[0];
        Assert.Equal("+ New goal", newGoal.TextContent);
        Assert.Equal("/goals/new", newGoal.GetAttribute("href"));
        Assert.Equal(["ht-btn", "ht-btn--primary", "ht-btn--sm", "ht-hide-sm"], newGoal.ClassList);
        Assert.Contains("ht-account", end[1].ClassList);
    }

    [Fact]
    public void US8_AS1_a_registered_users_narrow_menu_lists_goals_and_puts_new_goal_after_the_divider_before_profile()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        cut.Find(MobileButton).Click();

        var menu = cut.Find("#" + SiteNav.MobileMenuId);
        Assert.Equal(
            ["Today", "Goals", "Catalog", "Community", "hr", "New goal", "Profile", "Send feedback", "Sign out"],
            menu.Children.Select(c => c.TagName == "HR" ? "hr" : c.TextContent.Trim()));
        Assert.Single(menu.QuerySelectorAll("a[href='/goals'] svg.ht-icon"));
        var newGoal = Assert.Single(menu.QuerySelectorAll("a[href='/goals/new']"));
        Assert.Equal("New goal", newGoal.TextContent.Trim());
        Assert.Single(newGoal.QuerySelectorAll("svg.ht-icon"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Administrator")]
    public void US8_AS2_a_visitor_or_an_administrator_gets_neither_goals_nor_new_goal_in_either_menu(string? role)
    {
        if (role is not null)
        {
            SignIn(role);
        }

        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();

        AssertAbsent(cut, GoalLinks);
        Assert.Empty(cut.FindAll("a[href^='/goals']"));
    }

    [Fact]
    public void HP_014_the_avatar_shows_the_first_letter_of_the_email_in_upper_case()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        var avatar = cut.Find(AccountButton);
        Assert.Equal("A", avatar.TextContent);
        Assert.Equal("Account menu for ana@example.com", avatar.GetAttribute("aria-label"));
        Assert.Equal("true", avatar.GetAttribute("aria-haspopup"));
        Assert.Equal(SiteNav.AccountMenuId, avatar.GetAttribute("aria-controls"));
    }

    [Theory]
    [InlineData("RegisteredUser", "yuri", "Y")]
    [InlineData("Administrator", "élodie", "É")]
    [InlineData("RegisteredUser", "Bohdan", "B")]
    public void HP_017_the_avatar_shows_the_first_letter_of_the_account_name_in_upper_case(string role, string name, string letter)
    {
        SignIn(role);
        _authorization.SetClaims(new System.Security.Claims.Claim("ht:name", name));
        var cut = Render<SiteNav>();

        var avatar = cut.Find(AccountButton);
        Assert.Equal(letter, avatar.TextContent);
        Assert.Equal("Account menu for ana@example.com", avatar.GetAttribute("aria-label"));
        Assert.DoesNotContain(name, cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void HP_017_without_a_name_claim_the_avatar_shows_the_first_letter_of_the_email()
    {
        SignIn("RegisteredUser");
        _authorization.SetClaims(new System.Security.Claims.Claim("ht:name", string.Empty));
        var cut = Render<SiteNav>();

        Assert.Equal("A", cut.Find(AccountButton).TextContent);
    }

    [Fact]
    public void US5_AS4_the_narrow_menu_of_a_visitor_lists_catalog_community_sign_in_and_register()
    {
        var cut = Render<SiteNav>();
        var wide = Texts(cut.FindAll(".ht-nav__links a, .ht-nav__end > a"));

        cut.Find(MobileButton).Click();

        Assert.Equal(["Catalog", "Community", "Sign in", "Register"], wide);
        Assert.Equal(wide, Texts(cut.FindAll(MobileItems)));
        Assert.Equal(["/catalog", "/community", "/sign-in", "/register"], cut.FindAll($"#{SiteNav.MobileMenuId} a").Select(a => a.GetAttribute("href")));
        Assert.Single(cut.FindAll($"#{SiteNav.MobileMenuId} a[href='/catalog'] svg.ht-icon"));
    }

    [Theory]
    [InlineData("RegisteredUser", new[] { "Today", "Goals", "Catalog", "Community", "New goal", "Profile", "Sign out" },
        new[] { "Today", "Goals", "Catalog", "Community", "New goal", "Profile", "Send feedback", "Sign out" })]
    [InlineData("Administrator", new[] { "Today", "Catalog", "Community", "Admin", "Profile", "Sign out" },
        new[] { "Today", "Catalog", "Community", "Admin", "Profile", "Sign out" })]
    public void US5_AS4_the_narrow_menu_of_a_signed_in_user_lists_the_same_items_as_the_wide_navigation(string role, string[] items, string[] mobileItems)
    {
        SignIn(role);
        var cut = Render<SiteNav>();
        cut.Find(AccountButton).Click();
        // The bar's "+ New goal" is the menu's "New goal" (design/components/MobileNav, slice 4).
        var wide = Texts(cut.FindAll(".ht-nav__links a"))
            .Concat(Texts(cut.FindAll(".ht-nav__end > a")).Select(t => t.TrimStart('+', ' ')))
            .Concat(Texts(cut.FindAll(".ht-popover a, .ht-popover button")))
            .ToList();
        AssertAbsent(cut, [.. FeedbackLinks, "Sign in", "Register"]);

        cut.Find(MobileButton).Click();

        Assert.Equal(items, wide);
        // Slice 11 (HP-001): the mobile menu's one item more, "Send feedback", for a registered user only.
        Assert.Equal(mobileItems, Texts(cut.FindAll(MobileItems)));
        Assert.Equal(wide, Texts(cut.FindAll(MobileItems)).Where(item => item != FeedbackTexts.SendFeedback));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Administrator")]
    public void HP_001_a_visitor_or_an_administrator_has_no_Send_feedback_in_the_mobile_menu_and_no_dialog(string? role)
    {
        if (role is not null)
        {
            SignIn(role);
        }

        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();

        AssertAbsent(cut, FeedbackLinks);
        Assert.Empty(cut.FindComponents<FeedbackDialog>());
    }

    [Fact]
    public void HP_001_Send_feedback_is_a_dialog_button_with_its_icon_after_Profile()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();

        var button = FeedbackButton(cut);

        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("dialog", button.GetAttribute("aria-haspopup"));
        Assert.Single(button.QuerySelectorAll("svg.ht-icon"));
        Assert.Equal("/profile", button.PreviousElementSibling?.GetAttribute("href"));
    }

    [Fact]
    public void HP_001_choosing_Send_feedback_closes_the_menu_without_moving_focus_and_the_dialog_stays_open()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();
        var focusBefore = JSInterop.Invocations.Count(i => i.Identifier == "Blazor._internal.domWrapper.focus");

        FeedbackButton(cut).Click();

        Assert.Empty(cut.FindAll("#" + SiteNav.MobileMenuId));
        Assert.Equal("false", cut.Find(MobileButton).GetAttribute("aria-expanded"));
        var dialog = cut.Find(".ht-dialog");
        Assert.Equal(FeedbackTexts.SendFeedback, dialog.QuerySelector("h2")?.TextContent);
        // The only focus call is the dialog's own move to Topic, never the menu button's.
        var focusCalls = JSInterop.Invocations.Where(i => i.Identifier == "Blazor._internal.domWrapper.focus").Skip(focusBefore).ToList();
        Assert.Single(focusCalls);
    }

    [Fact]
    public void HP_001_Esc_closes_only_the_dialog_and_focus_returns_to_the_mobile_menu_button()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        // bUnit writes the element reference into the markup of the first render only.
        var buttonReference = cut.Find(MobileButton).GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(buttonReference));
        cut.Find(MobileButton).Click();
        FeedbackButton(cut).Click();
        var focusBefore = JSInterop.Invocations.Count(i => i.Identifier == "Blazor._internal.domWrapper.focus");

        cut.Find(".ht-dialog").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.Empty(cut.FindAll(".ht-dialog"));
        Assert.Empty(cut.FindAll("#" + SiteNav.MobileMenuId));
        var focusCalls = JSInterop.Invocations.Where(i => i.Identifier == "Blazor._internal.domWrapper.focus").Skip(focusBefore).ToList();
        Assert.Single(focusCalls);
        Assert.Equal(buttonReference, ElementReferenceIdOf(focusCalls[0]));
    }

    [Fact]
    public void HP_001_the_dialog_stops_Esc_so_SiteNavs_own_Esc_handler_does_not_run()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();
        FeedbackButton(cut).Click();
        // The menu opened again behind the dialog: SiteNav's Esc handler would close it if the key reached it.
        cut.Find(MobileButton).Click();
        Assert.Single(cut.FindAll("#" + SiteNav.MobileMenuId));

        cut.Find(".ht-dialog").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.Empty(cut.FindAll(".ht-dialog"));
        Assert.Single(cut.FindAll("#" + SiteNav.MobileMenuId));
    }

    [Fact]
    public void HP_001_the_dialog_from_the_mobile_menu_sends_with_the_signed_in_user()
    {
        _authorization.SignIn("RegisteredUser", Email);
        var cut = Render<SiteNav>();
        cut.Find(MobileButton).Click();
        FeedbackButton(cut).Click();

        cut.Find("select").Change(nameof(FeedbackTopic.IdeaForTheApp));
        cut.Find("textarea").Input("Could the week start on Sunday?");
        cut.FindAll(".ht-dialog__foot button")[0].Click();

        Assert.Equal(FeedbackTexts.Sent, cut.Find(".ht-notice[role=status]").TextContent.Trim());
        var added = Assert.Single(_feedback.Added);
        Assert.Equal((FeedbackTopic.IdeaForTheApp, "Could the week start on Sunday?"), (added.Topic, added.Message));
    }

    private static IElement FeedbackButton(IRenderedComponent<SiteNav> cut) =>
        Assert.Single(cut.FindAll($"#{SiteNav.MobileMenuId} button"), b => b.TextContent.Trim() == FeedbackTexts.SendFeedback);

    private static string? ElementReferenceIdOf(JSRuntimeInvocation invocation) =>
        invocation.Arguments is [ElementReference reference, ..] ? reference.Id : null;

    [Theory]
    [InlineData("RegisteredUser")]
    [InlineData("Administrator")]
    public void HP_011_the_narrow_menu_puts_the_main_links_with_their_icons_before_the_divider(string role)
    {
        SignIn(role);
        var cut = Render<SiteNav>();

        cut.Find(MobileButton).Click();

        string[] links = role == "Administrator" ? ["Today", "Catalog", "Community", "Admin"] : ["Today", "Goals", "Catalog", "Community"];
        string[] hrefs = role == "Administrator" ? ["/", "/catalog", "/community", "/admin"] : ["/", "/goals", "/catalog", "/community"];
        var children = cut.Find("#" + SiteNav.MobileMenuId).Children.Select(c => c.TagName == "HR" ? "hr" : c.TextContent.Trim()).ToList();
        Assert.Equal(links, children.TakeWhile(c => c != "hr"));
        foreach (var href in hrefs)
        {
            Assert.Single(cut.FindAll($"#{SiteNav.MobileMenuId} a[href='{href}'] svg.ht-icon"));
        }
    }

    [Theory]
    [InlineData("/catalog", "Catalog")]
    [InlineData("/catalog?category=mind", "Catalog")]
    [InlineData("/catalog/2b1f9c3e-0000-4000-8000-000000000001", "Catalog")]
    [InlineData("/custom-habits", "Catalog")]
    [InlineData("/custom-habits/new", "Catalog")]
    [InlineData("/admin", "Admin")]
    [InlineData("/admin/catalog/new", "Admin")]
    [InlineData("/", "Today")]
    [InlineData("/profile", null)]
    [InlineData("/catalogue", null)]
    public void HP_011_the_current_page_link_is_marked_in_both_menus(string path, string? current)
    {
        SignIn("Administrator");
        Services.GetRequiredService<NavigationManager>().NavigateTo(path);
        var cut = Render<SiteNav>();
        string[] expected = current is null ? [] : [current];

        Assert.Equal(expected, Texts(cut.FindAll(".ht-nav__links a[aria-current=page]")));
        cut.Find(MobileButton).Click();
        Assert.Equal(expected, Texts(cut.FindAll($"#{SiteNav.MobileMenuId} a[aria-current=page]")));
    }

    [Theory]
    [InlineData("/goals", "Goals")]
    [InlineData("/goals/new", "Goals")]
    [InlineData("/goals/new?habit=2b1f9c3e-0000-4000-8000-000000000001", "Goals")]
    [InlineData("/goals/2b1f9c3e-0000-4000-8000-000000000001", "Goals")]
    [InlineData("/goalsx", null)]
    [InlineData("/catalog", "Catalog")]
    [InlineData("/", "Today")]
    public void HP_009_goals_is_marked_current_on_the_goal_pages_in_both_menus(string path, string? current)
    {
        SignIn("RegisteredUser");
        Services.GetRequiredService<NavigationManager>().NavigateTo(path);
        var cut = Render<SiteNav>();
        string[] expected = current is null ? [] : [current];

        Assert.Equal(expected, Texts(cut.FindAll(".ht-nav__links a[aria-current=page]")));
        Assert.Empty(cut.FindAll(".ht-nav__end a[aria-current]"));
        cut.Find(MobileButton).Click();
        Assert.Equal(expected, Texts(cut.FindAll($"#{SiteNav.MobileMenuId} a[aria-current=page]")));
    }

    [Fact]
    public void HP_011_the_visitor_catalog_link_is_marked_on_the_catalog_pages()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/catalog");
        var cut = Render<SiteNav>();

        Assert.Equal("page", cut.Find(".ht-nav__links a").GetAttribute("aria-current"));
    }

    // Slice 9 HP-001 (contracts/host.md "Navigation"): "Community" after "Catalog" for every audience, before "Admin".
    [Theory]
    [InlineData(null, "/community", "Community")]
    [InlineData(null, "/community/bands", "Community")]
    [InlineData(null, "/communityx", null)]
    [InlineData(null, "/catalog", "Catalog")]
    [InlineData("RegisteredUser", "/community", "Community")]
    [InlineData("RegisteredUser", "/community?tab=bands", "Community")]
    [InlineData("RegisteredUser", "/community/bands", "Community")]
    [InlineData("RegisteredUser", "/communityx", null)]
    [InlineData("RegisteredUser", "/profile", null)]
    [InlineData("Administrator", "/community", "Community")]
    [InlineData("Administrator", "/community/bands", "Community")]
    [InlineData("Administrator", "/communityx", null)]
    [InlineData("Administrator", "/admin", "Admin")]
    public void HP_001_community_is_marked_current_on_the_community_page_and_its_sub_paths_in_both_menus(
        string? role, string path, string? current)
    {
        if (role is not null)
        {
            SignIn(role);
        }

        Services.GetRequiredService<NavigationManager>().NavigateTo(path);
        var cut = Render<SiteNav>();
        string[] expected = current is null ? [] : [current];

        Assert.Equal(expected, Texts(cut.FindAll(".ht-nav__links a[aria-current=page]")));
        cut.Find(MobileButton).Click();
        Assert.Equal(expected, Texts(cut.FindAll($"#{SiteNav.MobileMenuId} a[aria-current=page]")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("RegisteredUser")]
    [InlineData("Administrator")]
    public void HP_001_every_audience_has_one_community_link_in_each_menu_the_narrow_one_with_the_users_icon(string? role)
    {
        if (role is not null)
        {
            SignIn(role);
        }

        var cut = Render<SiteNav>();

        var wide = Assert.Single(cut.FindAll(".ht-nav__links a[href='/community']"));
        Assert.Equal("Community", wide.TextContent);
        Assert.Null(wide.GetAttribute("aria-current"));
        Assert.Equal("Community", Texts(cut.FindAll(".ht-nav__links a")).SkipWhile(t => t != "Catalog").Skip(1).First());

        cut.Find(MobileButton).Click();

        var narrow = Assert.Single(cut.FindAll($"#{SiteNav.MobileMenuId} a[href='/community']"));
        Assert.Equal("Community", narrow.TextContent.Trim());
        var icon = Assert.Single(narrow.QuerySelectorAll("svg.ht-icon"));
        Assert.Equal(Render<HtIcon>(p => p.Add(x => x.Name, "users")).Find("svg").InnerHtml, icon.InnerHtml);
    }

    [Theory]
    [InlineData(AccountButton, "Escape")]
    [InlineData(AccountButton, "Outside")]
    [InlineData(AccountButton, "Item")]
    [InlineData(MobileButton, "Escape")]
    [InlineData(MobileButton, "Outside")]
    [InlineData(MobileButton, "Item")]
    public void US5_AS5_a_menu_closes_on_esc_an_outside_click_or_an_item_and_focus_returns_to_its_button(
        string button, string way)
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        var menu = button == AccountButton ? "#" + SiteNav.AccountMenuId : "#" + SiteNav.MobileMenuId;
        // bUnit writes the element reference into the markup of the first render only.
        var buttonReference = cut.Find(button).GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(buttonReference));
        cut.Find(button).Click();
        Assert.Single(cut.FindAll(menu));

        switch (way)
        {
            case "Escape":
                cut.Find(menu).KeyDown(new KeyboardEventArgs { Key = "Escape" });
                break;
            case "Outside":
                cut.Find(".ht-clickaway").Click();
                break;
            default:
                cut.Find($"{menu} a").Click();
                break;
        }

        Assert.Empty(cut.FindAll(menu));
        Assert.Empty(cut.FindAll(".ht-clickaway"));
        Assert.Equal("false", cut.Find(button).GetAttribute("aria-expanded"));
        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(buttonReference, focused.Id);
    }

    [Fact]
    public void Another_key_leaves_the_menu_open()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();
        cut.Find(AccountButton).Click();

        cut.Find("#" + SiteNav.AccountMenuId).KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Single(cut.FindAll("#" + SiteNav.AccountMenuId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Aria_expanded_follows_the_menu_state(bool signedIn)
    {
        if (signedIn)
        {
            SignIn("RegisteredUser");
        }

        var cut = Render<SiteNav>();
        var button = cut.Find(MobileButton);
        Assert.Equal("false", button.GetAttribute("aria-expanded"));
        Assert.Equal("Menu", button.GetAttribute("aria-label"));
        Assert.Equal(SiteNav.MobileMenuId, button.GetAttribute("aria-controls"));

        cut.Find(MobileButton).Click();
        Assert.Equal("true", cut.Find(MobileButton).GetAttribute("aria-expanded"));
        Assert.Equal("Close menu", cut.Find(MobileButton).GetAttribute("aria-label"));

        cut.Find(MobileButton).Click();
        Assert.Equal("false", cut.Find(MobileButton).GetAttribute("aria-expanded"));
        Assert.Empty(cut.FindAll("#" + SiteNav.MobileMenuId));
    }

    [Fact]
    public void Opening_one_menu_closes_the_other()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        cut.Find(AccountButton).Click();
        cut.Find(MobileButton).Click();

        Assert.Empty(cut.FindAll("#" + SiteNav.AccountMenuId));
        Assert.Equal("false", cut.Find(AccountButton).GetAttribute("aria-expanded"));
        Assert.Single(cut.FindAll("#" + SiteNav.MobileMenuId));
    }

    [Theory]
    [InlineData(AccountButton, SiteNav.AccountMenuId)]
    [InlineData(MobileButton, SiteNav.MobileMenuId)]
    public void HP_010_sign_out_is_a_form_posting_to_the_sign_out_endpoint_with_an_antiforgery_field(
        string button, string menuId)
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        cut.Find(button).Click();

        var form = cut.Find($"#{menuId} form");
        Assert.Equal("post", form.GetAttribute("method"));
        Assert.Equal("/account/sign-out", form.GetAttribute("action"));
        Assert.Single(form.QuerySelectorAll("input[type=hidden][name=__RequestVerificationToken]"));
        var submit = form.QuerySelector("button[type=submit]");
        Assert.Equal("Sign out", submit!.TextContent);
        Assert.DoesNotContain(cut.FindAll("a"), a => a.TextContent.Trim() == "Sign out");
    }

    [Fact]
    public void Today_is_marked_current_on_home_only_and_navigating_closes_the_menu()
    {
        SignIn("RegisteredUser");
        var navigation = Services.GetRequiredService<NavigationManager>();
        var cut = Render<SiteNav>();
        Assert.Equal("page", cut.Find(".ht-nav__links a").GetAttribute("aria-current"));
        cut.Find(MobileButton).Click();

        navigation.NavigateTo("/privacy");

        cut.WaitForAssertion(() =>
        {
            Assert.Null(cut.Find(".ht-nav__links a").GetAttribute("aria-current"));
            Assert.Empty(cut.FindAll("#" + SiteNav.MobileMenuId));
        });
    }

    [Fact]
    public void The_mobile_menu_layer_is_marked_to_hide_with_the_menu_and_its_button_stays_above_it()
    {
        SignIn("RegisteredUser");
        var cut = Render<SiteNav>();

        cut.Find(MobileButton).Click();
        Assert.Contains("ht-clickaway--mobile", cut.Find(".ht-clickaway").ClassList);
        Assert.Contains("ht-layer-top", cut.Find(MobileButton).ClassList);

        cut.Find(AccountButton).Click();
        Assert.DoesNotContain("ht-clickaway--mobile", cut.Find(".ht-clickaway").ClassList);
    }

    [Fact]
    public void The_wide_breakpoint_hides_the_mobile_menu_layer_with_the_menu()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "HabitTracker.slnx")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        var css = File.ReadAllText(Path.Combine(root.FullName, "src", "HT.Ui", "wwwroot", "css", "ht-components.css"));

        Assert.Contains("@media (min-width:861px) { .ht-mobile-menu, .ht-clickaway--mobile { display:none; } }", css, StringComparison.Ordinal);
    }

    [Fact]
    public void HP_007_a_session_that_ends_while_the_page_is_open_reloads_the_page()
    {
        SignIn("RegisteredUser");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        navigation.NavigateTo("/profile");
        var cut = Render<SiteNav>();
        Assert.DoesNotContain(navigation.History, entry => entry.Options.ForceLoad);

        _authorization.SetNotAuthorized();

        cut.WaitForAssertion(() =>
        {
            var reload = navigation.History.First();
            Assert.True(reload.Options.ForceLoad);
            Assert.Equal(navigation.BaseUri + "profile", reload.Uri);
        });
    }

    [Fact]
    public void A_signed_in_page_is_not_reloaded_while_the_session_stays_valid()
    {
        SignIn("RegisteredUser");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        var cut = Render<SiteNav>();

        cut.Render();
        cut.Find(AccountButton).Click();

        Assert.DoesNotContain(navigation.History, entry => entry.Options.ForceLoad);
    }

    private const string AccountButton = "#" + SiteNav.AccountButtonId;
    private const string MobileButton = "#" + SiteNav.MobileButtonId;
    private const string MobileItems = "#" + SiteNav.MobileMenuId + " a, #" + SiteNav.MobileMenuId + " button";

    private void SignIn(string role)
    {
        _authorization.SetAuthorized(Email);
        _authorization.SetRoles(role);
    }

    private static List<string> Texts(IEnumerable<IElement> elements) =>
        elements.Select(e => e.TextContent.Trim()).ToList();

    private static void AssertAbsent(IRenderedComponent<SiteNav> cut, IEnumerable<string> labels)
    {
        var items = Texts(cut.FindAll("a, button"));
        foreach (var label in labels)
        {
            Assert.DoesNotContain(items, item => item.Contains(label, StringComparison.Ordinal));
        }
    }

    /// <summary>bUnit's provider gives no token; this one gives a fixed token, so the token field renders.</summary>
    private sealed class FixedAntiforgery : AntiforgeryStateProvider
    {
        public override AntiforgeryRequestToken GetAntiforgeryToken() => new("test-token", "__RequestVerificationToken");
    }
}
