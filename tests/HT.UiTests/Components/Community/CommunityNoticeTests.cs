using Bunit;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Ui.Components.Community;

namespace HT.UiTests.Components.Community;

/// <summary>
/// Slice 9 T061 (HP-002, HP-007, US4-AS5; design/pages/PageCommunity, "Slice 9 state"): the Community page's Notice for
/// each audience, given the role and the participation view. The views are built by hand, so the Notice is shown to take
/// the band from the view and to compute none. The texts are the spec's literals, so a typo in a
/// <see cref="CommunityTexts"/> constant fails a test.
/// </summary>
public sealed class CommunityNoticeTests : BunitContext
{
    private IRenderedComponent<CommunityNotice> RenderNotice(Role? audience, ParticipationView? participation = null) =>
        Render<CommunityNotice>(p => p.Add(x => x.Audience, audience).Add(x => x.Participation, participation));

    private static void AssertNotice(IRenderedComponent<CommunityNotice> cut, string text, string action, string href, string variant)
    {
        var notice = cut.Find("div.ht-notice");
        Assert.DoesNotContain("ht-notice--neutral", notice.ClassList);
        Assert.Equal(text, notice.QuerySelector("span")!.TextContent);
        var link = Assert.Single(notice.QuerySelectorAll("a"));
        Assert.Equal(action, link.TextContent);
        Assert.Equal(href, link.GetAttribute("href"));
        Assert.Equal(["ht-btn", variant, "ht-btn--sm"], link.ClassList);
        Assert.Empty(notice.QuerySelectorAll("b, strong"));
    }

    [Theory]
    [InlineData(ConsistencyBand.NinetyPlus, "You take part as Anna K. · your band now: 90%+")]
    [InlineData(ConsistencyBand.SeventyPlus, "You take part as Anna K. · your band now: 70%+")]
    [InlineData(ConsistencyBand.FiftyPlus, "You take part as Anna K. · your band now: 50%+")]
    [InlineData(ConsistencyBand.BelowFifty, "You take part as Anna K. · your band now: Below 50%")]
    public void US4_AS5_a_participant_in_a_band_sees_their_name_and_band_with_change_in_profile(ConsistencyBand band, string text)
    {
        var cut = RenderNotice(Role.RegisteredUser, new ParticipationView(true, "Anna K.", band, CommunityTexts.BandLabel(band)));

        AssertNotice(cut, text, "Change in Profile", "/profile?tab=community", "ht-btn--secondary");
    }

    [Fact]
    public void US4_AS5_a_participant_in_no_band_sees_their_name_and_the_minimum_with_change_in_profile()
    {
        var cut = RenderNotice(Role.RegisteredUser, new ParticipationView(true, "Bohdan", null, CommunityTexts.NotInABandYet));

        AssertNotice(
            cut,
            "You take part as Bohdan · not in a band yet: you need at least 10 finalized results in the last 30 days.",
            "Change in Profile",
            "/profile?tab=community",
            "ht-btn--secondary");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Anna K.")]
    public void US4_AS5_a_registered_user_who_does_not_take_part_sees_take_part_also_with_a_kept_name(string? keptName)
    {
        var cut = RenderNotice(Role.RegisteredUser, new ParticipationView(false, keptName, null, null));

        AssertNotice(cut, "You do not take part.", "Take part", "/profile?tab=community", "ht-btn--primary");
        Assert.DoesNotContain("Anna K.", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void US4_AS5_an_anonymous_visitor_sees_register_and_opt_in()
    {
        var cut = RenderNotice(null);

        AssertNotice(cut, "Register and opt in to appear here.", "Register", "/register", "ht-btn--primary");
    }

    [Fact]
    public void US4_AS5_an_administrator_gets_no_Notice()
    {
        var cut = RenderNotice(Role.Administrator);

        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal(string.Empty, cut.Markup.Trim());
    }

    [Fact]
    public void A_registered_user_with_no_participation_view_gets_no_Notice()
    {
        var cut = RenderNotice(Role.RegisteredUser);

        Assert.Empty(cut.FindAll(".ht-notice"));
    }
}
