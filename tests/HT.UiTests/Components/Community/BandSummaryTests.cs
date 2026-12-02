using Bunit;
using HT.Application.Community;
using HT.Domain.Community;
using HT.Ui.Components.Community;

namespace HT.UiTests.Components.Community;

/// <summary>
/// Slice 9 T061 (HP-004, HP-006, HP-007, FR-010, US4-AS6; design/components/BandSummary, "Slice 9 state"): the visitor
/// Home's band summary, given its <see cref="BandSummaryView"/>. The views are built by hand, so the component is shown
/// to take the labels and counts as given and to compute none.
/// </summary>
public sealed class BandSummaryTests : BunitContext
{
    private const string Sentence = "Last 30 days · people who opted in · names listed alphabetically, never ranked.";

    private IRenderedComponent<BandSummary> RenderSummary(params int[] counts) =>
        Render<BandSummary>(p => p.Add(x => x.Summary, new BandSummaryView(
            Enum.GetValues<ConsistencyBand>()
                .Zip(counts, (band, count) => new BandCount(band, CommunityTexts.BandLabel(band), count, CommunityTexts.Participants(count)))
                .ToList())));

    [Fact]
    public void US4_AS6_four_bands_in_band_order_named_in_words_with_their_counts_and_the_sentence()
    {
        var cut = RenderSummary(1, 2, 2, 2);

        var bands = cut.FindAll(".ht-card > .ht-bands > .ht-band");
        Assert.Equal(["90%+", "70%+", "50%+", "Below 50%"], bands.Select(b => b.QuerySelector(".ht-band__name")!.TextContent));
        Assert.Equal(
            ["1 participant", "2 participants", "2 participants", "2 participants"],
            bands.Select(b => b.QuerySelector(".ht-band__count")!.TextContent));
        Assert.Equal(Sentence, cut.Find(".ht-card > p.ht-card__sub").TextContent);
    }

    [Fact]
    public void HP_004_with_no_participant_each_band_reads_0_participants()
    {
        var cut = RenderSummary(0, 0, 0, 0);

        Assert.Equal(4, cut.FindAll(".ht-band").Count);
        Assert.All(cut.FindAll(".ht-band__count"), count => Assert.Equal("0 participants", count.TextContent));
        Assert.Equal(Sentence, cut.Find("p.ht-card__sub").TextContent);
    }

    [Fact]
    public void The_summary_shows_no_name_no_link_and_no_percentage_beyond_the_labels()
    {
        var cut = RenderSummary(12, 0, 3, 1);

        Assert.Equal(["12 participants", "0 participants", "3 participants", "1 participant"], cut.FindAll(".ht-band__count").Select(c => c.TextContent));
        Assert.Empty(cut.FindAll("a, button, li"));
        Assert.Equal(4, cut.Markup.Split('%').Length - 1);
    }
}
