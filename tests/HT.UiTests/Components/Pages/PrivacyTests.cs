using Bunit;
using HT.Ui.Components.Pages;

namespace HT.UiTests.Components.Pages;

/// <summary>US5-AS7, HP-012: the Privacy page states the three promises.</summary>
public sealed class PrivacyTests : BunitContext
{
    [Fact]
    public void HP_012_the_page_states_what_stays_private_opt_in_and_what_administrators_cannot_see()
    {
        var cut = Render<Privacy>();

        Assert.Equal("Privacy", cut.Find("h1").TextContent);
        var cards = cut.FindAll("section.ht-card").ToDictionary(
            c => c.QuerySelector("h2")!.TextContent,
            c => c.QuerySelectorAll("p.ht-card__text").Select(p => p.TextContent).ToList());
        Assert.Equal(["What stays private", "Community comparison is opt-in", "What administrators can see"], cards.Keys);

        Assert.Contains("Your goals, records, notes and custom habits are private.", Assert.Single(cards["What stays private"]), StringComparison.Ordinal);
        var optIn = Assert.Single(cards["Community comparison is opt-in"]);
        Assert.Contains("Community comparison is off by default.", optIn, StringComparison.Ordinal);
        Assert.Contains("you can turn it off at any time", optIn, StringComparison.Ordinal);
        Assert.Contains("Custom habits never appear in community statistics.", optIn, StringComparison.Ordinal);
        Assert.Contains("They cannot see your goals, records, notes or personal reports.", cards["What administrators can see"][0], StringComparison.Ordinal);
    }

    [Fact]
    public void HP_012_slice_10_the_cards_say_what_administrators_see_of_a_suggestion()
    {
        var cut = Render<Privacy>();

        var cards = cut.FindAll("section.ht-card").ToDictionary(
            c => c.QuerySelector("h2")!.TextContent,
            c => c.QuerySelectorAll("p.ht-card__text").Select(p => p.TextContent).ToList());

        Assert.Equal(
            ["Your goals, records, notes and custom habits are private. Only you can see them, unless you suggest a custom habit for the catalog."],
            cards["What stays private"]);
        Assert.Equal(
            [
                "Administrators manage the public catalog and accounts. They cannot see your goals, records, notes or personal reports.",
                "The habits you suggest for the catalog, with your message and your account name (or email).",
            ],
            cards["What administrators can see"]);
    }

    [Fact]
    public void HP_012_the_page_allows_anonymous_access()
    {
        Assert.NotNull(Attribute.GetCustomAttribute(typeof(Privacy), typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute)));
        Assert.Null(Attribute.GetCustomAttribute(typeof(Privacy), typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute)));
    }
}
