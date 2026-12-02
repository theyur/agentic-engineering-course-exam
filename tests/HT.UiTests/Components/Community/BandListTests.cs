using System.Text.Json;
using Bunit;
using HT.Application.Community;
using HT.Domain.Community;
using HT.Ui.Components.Community;

namespace HT.UiTests.Components.Community;

/// <summary>
/// Slice 9 T051 (HP-002, HP-007, research R-09; design/components/BandList, "Slice 9 state"): the BandList island given
/// its four <see cref="BandView"/>s as parameters. Each band is a <c>.ht-bandlist__row</c> with its label in words; it
/// shows its first 6 names, and the rest are in the markup from the first render inside the <c>hidden</c> element that
/// the "+ N more" button's <c>aria-controls</c> names, until the button is pressed; an empty band reads "No one in this
/// band yet.". The views are built by hand here, so the component is shown to take its names and texts as given.
/// </summary>
public sealed class BandListTests : BunitContext
{
    private static readonly string[] Nine = ["Ana R.", "Chen W.", "Dmytro", "Ewa", "Marco R.", "Olga", "Petra", "Sven", "Tomás"];

    private static BandView Band(ConsistencyBand band, params string[] names) =>
        new(band, CommunityTexts.BandLabel(band), names, names.Length, CommunityTexts.Participants(names.Length));

    private static List<BandView> Bands(string[] ninetyPlus, string[] seventyPlus, string[] fiftyPlus, string[] belowFifty) =>
    [
        Band(ConsistencyBand.NinetyPlus, ninetyPlus),
        Band(ConsistencyBand.SeventyPlus, seventyPlus),
        Band(ConsistencyBand.FiftyPlus, fiftyPlus),
        Band(ConsistencyBand.BelowFifty, belowFifty),
    ];

    private IRenderedComponent<BandList> RenderBands(IReadOnlyList<BandView> bands) => Render<BandList>(p => p.Add(x => x.Bands, bands));

    [Fact]
    public void Each_band_is_a_row_in_the_given_order_named_by_its_label_in_words()
    {
        var cut = RenderBands(Bands(["Anna K."], [], [], []));

        var rows = cut.FindAll("div.ht-bandlist__row");
        Assert.Equal(["90%+", "70%+", "50%+", "Below 50%"], rows.Select(row => row.QuerySelector("b")!.TextContent));
    }

    [Fact]
    public void An_empty_band_reads_No_one_in_this_band_yet_in_muted_text()
    {
        var cut = RenderBands(Bands([], [], [], []));

        var empty = cut.FindAll("div.ht-bandlist__row > div");
        Assert.All(empty, text =>
        {
            Assert.Equal("No one in this band yet.", text.TextContent);
            Assert.Contains("ht-muted", text.ClassList);
        });
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void A_band_of_6_shows_every_name_in_the_given_order_and_has_no_button()
    {
        var cut = RenderBands(Bands(["anna K.", "Bohdan", "Chen W.", "Dmytro", "Ewa", "Farid"], [], [], []));

        var names = cut.FindAll("div.ht-bandlist__row")[0].QuerySelector("div")!;
        Assert.Equal("anna K., Bohdan, Chen W., Dmytro, Ewa, Farid", names.TextContent);
        Assert.Empty(cut.FindAll("button"));
        Assert.Empty(cut.FindAll("[hidden]"));
    }

    [Fact]
    public void A_band_of_9_shows_6_names_and_holds_the_other_3_in_the_hidden_element_its_button_controls()
    {
        var cut = RenderBands(Bands([], Nine, [], []));

        var row = cut.FindAll("div.ht-bandlist__row")[1];
        var button = row.QuerySelector("button")!;
        Assert.Equal("+ 3 more", button.TextContent);
        Assert.Equal("false", button.GetAttribute("aria-expanded"));
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Contains("ht-btn--ghost", button.ClassList);
        Assert.Contains("ht-btn--sm", button.ClassList);
        var rest = row.QuerySelector("#" + button.GetAttribute("aria-controls"))!;
        Assert.True(rest.HasAttribute("hidden"));
        Assert.Equal(", Petra, Sven, Tomás", rest.TextContent);
        var names = row.QuerySelector("div")!;
        Assert.Equal("Ana R., Chen W., Dmytro, Ewa, Marco R., Olga, Petra, Sven, Tomás + 3 more", names.TextContent);
        Assert.StartsWith("Ana R., Chen W., Dmytro, Ewa, Marco R., Olga<span", names.InnerHtml, StringComparison.Ordinal);
    }

    [Fact]
    public void Pressing_more_shows_all_9_names_and_sets_aria_expanded_and_a_second_press_hides_them_again()
    {
        var cut = RenderBands(Bands([], Nine, [], []));

        cut.Find("button").Click();

        var button = cut.Find("button");
        Assert.Equal("true", button.GetAttribute("aria-expanded"));
        Assert.Equal("+ 3 more", button.TextContent);
        var rest = cut.Find("#" + button.GetAttribute("aria-controls"));
        Assert.False(rest.HasAttribute("hidden"));
        Assert.Equal(", Petra, Sven, Tomás", rest.TextContent);

        cut.Find("button").Click();

        Assert.Equal("false", cut.Find("button").GetAttribute("aria-expanded"));
        Assert.True(cut.Find("#" + cut.Find("button").GetAttribute("aria-controls")).HasAttribute("hidden"));
    }

    [Fact]
    public void Each_long_band_has_its_own_button_and_hidden_element_and_opens_alone()
    {
        var cut = RenderBands(Bands(Nine, [], Nine, []));

        var controls = cut.FindAll("button").Select(button => button.GetAttribute("aria-controls")).ToList();
        Assert.Equal(2, controls.Distinct().Count());
        Assert.All(controls, id => Assert.Single(cut.FindAll("#" + id)));

        cut.FindAll("button")[1].Click();

        Assert.Equal(["false", "true"], cut.FindAll("button").Select(button => button.GetAttribute("aria-expanded")));
        Assert.True(cut.Find("#" + controls[0]).HasAttribute("hidden"));
        Assert.False(cut.Find("#" + controls[1]).HasAttribute("hidden"));
    }

    [Fact]
    public void Names_are_shown_in_the_given_order_never_sorted_again()
    {
        var cut = RenderBands(Bands([], [], [], ["Zoe", "Anna"]));

        Assert.Equal("Zoe, Anna", cut.FindAll("div.ht-bandlist__row")[3].QuerySelector("div")!.TextContent);
    }

    [Fact]
    public void The_markup_holds_only_labels_names_and_the_button_text()
    {
        var cut = RenderBands(Bands(["Anna K."], Nine, [], []));

        Assert.DoesNotContain("participant", cut.Markup, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("@", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void BandView_round_trips_through_System_Text_Json_with_the_web_defaults()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        IReadOnlyList<BandView> bands = Bands(["anna K.", "Bohdan"], Nine, [], ["Kai"]);

        var json = JsonSerializer.Serialize(bands, options);
        var back = JsonSerializer.Deserialize<IReadOnlyList<BandView>>(json, options);

        Assert.NotNull(back);
        Assert.Equal(bands, back);
    }
}
