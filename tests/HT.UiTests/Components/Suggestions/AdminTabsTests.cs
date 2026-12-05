using Bunit;
using HT.Ui.Components.Suggestions;
using static HT.Ui.Components.Suggestions.AdminTabs;

namespace HT.UiTests.Components.Suggestions;

/// <summary>
/// HP-002 (design/pages/PageAdmin.md, "Slice 11 state"): the administration link Tabs "Catalog", "Suggestions",
/// "Feedback" and "Accounts" with the counts the page passes, the current one with aria-current="page"; "Accounts" has
/// no count, and "Feedback" none until the page passes one.
/// </summary>
public sealed class AdminTabsTests : BunitContext
{
    private IRenderedComponent<AdminTabs> RenderTabs(AdminSection current, int catalog, int suggestions, int? feedback = null) =>
        Render<AdminTabs>(p => p.Add(x => x.Current, current).Add(x => x.CatalogCount, catalog).Add(x => x.SuggestionCount, suggestions)
            .Add(x => x.FeedbackCount, feedback));

    private static List<(string Text, string? Href, string? Current, string? Count)> Tabs(IRenderedComponent<AdminTabs> cut) =>
        cut.FindAll("nav.ht-tabs a.ht-tab")
            .Select(a => (a.TextContent, a.GetAttribute("href"), a.GetAttribute("aria-current"), a.QuerySelector("span.ht-count")?.TextContent))
            .ToList();

    [Fact]
    public void HP_002_the_Catalog_tab_is_current_on_the_admin_page_with_its_counts()
    {
        var cut = RenderTabs(AdminSection.Catalog, 22, 3, 5);

        Assert.Equal("Administration sections", cut.Find("nav.ht-tabs").GetAttribute("aria-label"));
        Assert.Equal(
            [
                ("Catalog22", "/admin", "page", "22"),
                ("Suggestions3", "/admin/suggestions", null, "3"),
                ("Feedback5", "/admin/feedback", null, "5"),
                ("Accounts", "/admin/accounts", null, null),
            ],
            Tabs(cut));
    }

    [Fact]
    public void HP_002_the_Suggestions_tab_is_current_on_the_suggestions_page_and_0_shows_when_none_waits()
    {
        var cut = RenderTabs(AdminSection.Suggestions, 22, 0, 0);

        Assert.Equal(
            [
                ("Catalog22", "/admin", null, "22"),
                ("Suggestions0", "/admin/suggestions", "page", "0"),
                ("Feedback0", "/admin/feedback", null, "0"),
                ("Accounts", "/admin/accounts", null, null),
            ],
            Tabs(cut));
    }

    [Theory]
    [InlineData(AdminSection.Feedback, 2)]
    [InlineData(AdminSection.Accounts, 3)]
    public void HP_002_the_new_tabs_can_be_current(AdminSection current, int index)
    {
        var cut = RenderTabs(current, 1, 1, 4);

        var tabs = Tabs(cut);
        Assert.Equal("page", tabs[index].Current);
        Assert.Single(tabs, t => t.Current is not null);
    }

    [Fact]
    public void HP_004_there_are_four_tabs_in_order_and_Accounts_has_no_count()
    {
        var cut = RenderTabs(AdminSection.Accounts, 1, 1, 7);

        Assert.Equal(["Catalog", "Suggestions", "Feedback", "Accounts"], cut.FindAll("a.ht-tab").Select(a => a.ChildNodes[0].TextContent));
        Assert.Null(cut.FindAll("a.ht-tab")[3].QuerySelector("span.ht-count"));
    }

    [Fact]
    public void Without_a_Feedback_count_the_Feedback_tab_shows_none()
    {
        var cut = RenderTabs(AdminSection.Catalog, 1, 1);

        Assert.Equal(("Feedback", "/admin/feedback", null, null), Tabs(cut)[2]);
    }
}
