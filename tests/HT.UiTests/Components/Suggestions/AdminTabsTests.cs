using Bunit;
using HT.Ui.Components.Suggestions;
using static HT.Ui.Components.Suggestions.AdminTabs;

namespace HT.UiTests.Components.Suggestions;

/// <summary>
/// HP-004 (design/pages/PageAdmin.md, "Slice 10 state"): the administration link Tabs "Catalog" and "Suggestions" with
/// the counts the page passes, the current one with aria-current="page", and no "Feedback" or "Accounts".
/// </summary>
public sealed class AdminTabsTests : BunitContext
{
    private IRenderedComponent<AdminTabs> RenderTabs(AdminSection current, int catalog, int suggestions) =>
        Render<AdminTabs>(p => p.Add(x => x.Current, current).Add(x => x.CatalogCount, catalog).Add(x => x.SuggestionCount, suggestions));

    private static List<(string Text, string? Href, string? Current, string? Count)> Tabs(IRenderedComponent<AdminTabs> cut) =>
        cut.FindAll("nav.ht-tabs a.ht-tab")
            .Select(a => (a.TextContent, a.GetAttribute("href"), a.GetAttribute("aria-current"), a.QuerySelector("span.ht-count")?.TextContent))
            .ToList();

    [Fact]
    public void HP_004_the_Catalog_tab_is_current_on_the_admin_page_with_both_counts()
    {
        var cut = RenderTabs(AdminSection.Catalog, 22, 3);

        Assert.Equal("Administration sections", cut.Find("nav.ht-tabs").GetAttribute("aria-label"));
        Assert.Equal([("Catalog22", "/admin", "page", "22"), ("Suggestions3", "/admin/suggestions", null, "3")], Tabs(cut));
    }

    [Fact]
    public void HP_004_the_Suggestions_tab_is_current_on_the_suggestions_page_and_0_shows_when_none_waits()
    {
        var cut = RenderTabs(AdminSection.Suggestions, 22, 0);

        Assert.Equal([("Catalog22", "/admin", null, "22"), ("Suggestions0", "/admin/suggestions", "page", "0")], Tabs(cut));
    }

    [Fact]
    public void HP_004_there_are_exactly_two_tabs_and_no_Feedback_or_Accounts()
    {
        var cut = RenderTabs(AdminSection.Catalog, 1, 1);

        Assert.Equal(2, cut.FindAll("a.ht-tab").Count);
        Assert.DoesNotContain("Feedback", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Accounts", cut.Markup, StringComparison.Ordinal);
    }
}
