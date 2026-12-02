using HT.Application.Community;
using HT.Domain.Community;

namespace HT.AcceptanceTests.Support.F010;

/// <summary>The checks of the F010 Then steps, as acceptance.md's conventions define them.</summary>
public static class F010Checks
{
    // ------------------------------------------------------------ participation

    public static void Participation(ParticipationView view, F010Text.ParticipationSpec spec)
    {
        Assert.True(spec.TakesPart == view.TakesPart, $"Expected {spec.Text}; the participation takes part: {view.TakesPart}.");
        Assert.Equal(spec.Name, view.PublicDisplayName);
        if (!spec.TakesPart)
        {
            Assert.Null(view.Band);
            return;
        }

        if (spec.BandNow is not null)
        {
            Assert.True(view.Band is not null, $"Expected the band now \"{spec.BandNow}\"; the participation gives no band.");
            Assert.Equal(F010Text.BandOf(spec.BandNow), view.Band);
        }

        if (spec.BandText is not null)
        {
            Assert.Null(view.Band);
            Assert.Equal(spec.BandText, view.BandText);
        }
    }

    // ------------------------------------------------------------ bands

    public static BandView Band(CommunityBandsView view, string label) =>
        Assert.Single(view.Bands, band => band.Label == label);

    /// <summary>"N is in B": band B lists N (once) and no other band does.</summary>
    public static void InBand(CommunityBandsView view, string name, string label)
    {
        var band = Band(view, label);
        Assert.True(
            band.Names.Count(listed => listed == name) == 1,
            $"Expected \"{name}\" once in \"{label}\"; it lists {string.Join(", ", band.Names.Select(n => $"\"{n}\""))}.");
        foreach (var other in view.Bands.Where(other => other.Label != label))
        {
            Assert.DoesNotContain(name, other.Names);
        }
    }

    /// <summary>"N is in no band": no band lists N.</summary>
    public static void InNoBand(CommunityBandsView view, string name)
    {
        foreach (var band in view.Bands)
        {
            Assert.DoesNotContain(name, band.Names);
        }
    }

    /// <summary>"B lists exactly N1, N2": B lists those names in this order and no other name.</summary>
    public static void Exactly(CommunityBandsView view, IEnumerable<(string Label, List<string> Names)> bands)
    {
        foreach (var (label, names) in bands)
        {
            Assert.Equal(names, Band(view, label).Names);
        }
    }

    // ------------------------------------------------------------ band summary

    public static void Summary(BandSummaryView view, IReadOnlyList<(string Label, int Count)> expected)
    {
        Assert.Equal(expected, view.Bands.Select(band => (band.Label, band.Count)).ToList());
    }

    public static int SummaryCount(BandSummaryView view, string label) =>
        Assert.Single(view.Bands, band => band.Label == label).Count;

    // ------------------------------------------------------------ catalog habit performance

    /// <summary>"gives the band B and the contributor count N".</summary>
    public static void HasBand(CatalogHabitPerformanceView view, string label, int contributors)
    {
        Assert.True(view.IsSufficient, $"Expected `{view.HabitName}` with \"{label}\" and {contributors} contributors; it is insufficient.");
        Assert.Equal(F010Text.BandOf(label), view.Band);
        Assert.Equal(contributors, view.Contributors);
    }

    /// <summary>"gives \"Insufficient community data\" with no band and no contributor count".</summary>
    public static void IsInsufficient(CatalogHabitPerformanceView view)
    {
        Assert.False(view.IsSufficient, $"Expected `{view.HabitName}` with \"{F010Text.Insufficient}\".");
        Assert.Null(view.Band);
        Assert.Null(view.Contributors);
        Assert.Contains(F010Text.Insufficient, new[] { view.BandText, view.ContributorsText });
    }

    /// <summary>The list entry of a habit: exactly one entry names it.</summary>
    public static CatalogHabitPerformanceView Entry(IReadOnlyList<CatalogHabitPerformanceView> list, string name) =>
        Assert.Single(list, entry => entry.HabitName == name);

    /// <summary>What an entry gives apart from the catalog habit it names.</summary>
    public static (bool, ConsistencyBand?, int?, string, string) Content(CatalogHabitPerformanceView view) =>
        (view.IsSufficient, view.Band, view.Contributors, view.BandText, view.ContributorsText);

    /// <summary>Every text of an entry apart from the identifier of the catalog habit it names.</summary>
    public static string TextsOf(CatalogHabitPerformanceView view) =>
        string.Join(" | ", view.HabitName, view.IsSufficient, view.Band?.ToString() ?? string.Empty, view.Contributors?.ToString() ?? string.Empty, view.BandText, view.ContributorsText);
}
