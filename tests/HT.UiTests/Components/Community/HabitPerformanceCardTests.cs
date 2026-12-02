using Bunit;
using HT.Application.Community;
using HT.Domain.Community;
using HT.Domain.Habits;
using HT.Ui.Components.Community;

namespace HT.UiTests.Components.Community;

/// <summary>
/// Slice 9 T056 (HP-005, HP-007, US3-AS12; design/pages/PageHabitDetail, "Slice 9 state"): the catalog habit page's card
/// given its <see cref="CatalogHabitPerformanceView"/>. The views are built by hand here, so the card is shown to take
/// the band and the count as given and to compute no minimum. The texts are the spec's literals, so a typo in a
/// <see cref="CommunityTexts"/> constant fails a test.
/// </summary>
public sealed class HabitPerformanceCardTests : BunitContext
{
    private const string Sentence =
        "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors.";

    private static readonly HabitId Yoga = new(Guid.NewGuid());

    private IRenderedComponent<HabitPerformanceCard> RenderCard(CatalogHabitPerformanceView view) =>
        Render<HabitPerformanceCard>(p => p.Add(x => x.Performance, view));

    private static CatalogHabitPerformanceView Sufficient(ConsistencyBand band, int contributors) =>
        new(Yoga, "Yoga", true, band, contributors, CommunityTexts.BandLabel(band), CommunityTexts.Contributors(contributors));

    private static CatalogHabitPerformanceView Insufficient() =>
        new(Yoga, "Yoga", false, null, null, CommunityTexts.InsufficientCommunityData, CommunityTexts.FewerThanFive);

    private static void AssertFrame(IRenderedComponent<HabitPerformanceCard> cut)
    {
        var card = cut.Find("aside.ht-card");
        Assert.Equal("Community · last 30 days", card.QuerySelector(".ht-eyebrow")!.TextContent);
        Assert.Equal("Catalog habit performance", card.QuerySelector("h2.ht-card__title")!.TextContent);
        Assert.Equal(Sentence, card.QuerySelector("p.ht-card__sub")!.TextContent);
    }

    [Fact]
    public void From_5_contributors_the_card_shows_the_band_and_the_count_as_one_text_in_a_num()
    {
        var cut = RenderCard(Sufficient(ConsistencyBand.NinetyPlus, 5));

        AssertFrame(cut);
        Assert.Equal("90%+ band · 5 contributors", cut.Find(".ht-inline > .ht-num").TextContent);
        Assert.Empty(cut.FindAll(".ht-inline > .ht-muted"));
        Assert.DoesNotContain("Insufficient community data", cut.Markup, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ConsistencyBand.SeventyPlus, 12, "70%+ band · 12 contributors")]
    [InlineData(ConsistencyBand.FiftyPlus, 7, "50%+ band · 7 contributors")]
    [InlineData(ConsistencyBand.BelowFifty, 1234, "Below 50% band · 1234 contributors")]
    public void Each_band_is_named_in_words_with_the_given_count(ConsistencyBand band, int contributors, string line)
    {
        var cut = RenderCard(Sufficient(band, contributors));

        Assert.Equal(line, cut.Find(".ht-inline > .ht-num").TextContent);
    }

    [Fact]
    public void Below_5_contributors_the_card_shows_Insufficient_community_data_in_muted_text_with_no_band_and_no_count()
    {
        var cut = RenderCard(Insufficient());

        AssertFrame(cut);
        Assert.Equal("Insufficient community data", cut.Find(".ht-inline > .ht-muted").TextContent);
        Assert.Empty(cut.FindAll(".ht-num"));
        foreach (var absent in new[] { "band ·", "%", "fewer than 5", " contributors ·" })
        {
            Assert.DoesNotContain(absent, cut.Markup, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void The_card_title_is_a_level_2_heading_after_its_eyebrow()
    {
        var cut = RenderCard(Insufficient());

        var children = cut.Find("aside.ht-card").Children;
        Assert.Equal(["DIV", "H2", "DIV", "P"], children.Select(child => child.TagName));
        Assert.Contains("ht-eyebrow", children[0].ClassList);
    }
}
