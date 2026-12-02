using HT.Application.Community;
using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// The value equality of the community views (AC-052, data-model.md "Equality"): views built from equal but distinct
/// lists are equal and have equal hash codes, and a changed element, order or length makes them unequal. The entry of
/// an insufficient habit is the same with 0 and with 4 contributors (D-7).
/// </summary>
public sealed class CommunityViewEqualityTests
{
    private static readonly HabitId Yoga = new(Guid.Parse("5c0a1d2e-0000-4000-8000-000000000901"));
    private static readonly HabitId Reading = new(Guid.Parse("5c0a1d2e-0000-4000-8000-000000000902"));

    private static BandView Band(ConsistencyBand band, params string[] names) =>
        new(band, CommunityTexts.BandLabel(band), [.. names], names.Length, CommunityTexts.Participants(names.Length));

    private static List<BandView> FourBands(string firstName = "Anna K.") =>
    [
        Band(ConsistencyBand.NinetyPlus, firstName, "Bohdan"),
        Band(ConsistencyBand.SeventyPlus, "Chen W."),
        Band(ConsistencyBand.FiftyPlus),
        Band(ConsistencyBand.BelowFifty, "Lena M."),
    ];

    private static CommunityBandsView Bands(List<BandView> bands) =>
        new(bands, bands.Sum(b => b.Count), CommunityTexts.ParticipantsInAlphabeticalOrder(bands.Sum(b => b.Count)));

    private static BandCount Count(ConsistencyBand band, int count) =>
        new(band, CommunityTexts.BandLabel(band), count, CommunityTexts.Participants(count));

    private static List<BandCount> FourCounts(int first = 2) =>
    [
        Count(ConsistencyBand.NinetyPlus, first),
        Count(ConsistencyBand.SeventyPlus, 1),
        Count(ConsistencyBand.FiftyPlus, 0),
        Count(ConsistencyBand.BelowFifty, 1),
    ];

    private static CatalogHabitPerformanceView Sufficient(HabitId habit, string name, ConsistencyBand band, int contributors) =>
        new(habit, name, true, band, contributors, CommunityTexts.BandLabel(band), CommunityTexts.Contributors(contributors));

    private static CatalogHabitPerformanceView Insufficient(HabitId habit, string name) =>
        new(habit, name, false, null, null, CommunityTexts.InsufficientCommunityData, CommunityTexts.FewerThanFive);

    private static List<CatalogHabitPerformanceView> Performance(int yogaContributors = 5) =>
    [
        Insufficient(Reading, "Reading"),
        Sufficient(Yoga, "Yoga", ConsistencyBand.NinetyPlus, yogaContributors),
    ];

    private static CommunityView Community(
        List<BandView>? bands = null, List<BandCount>? counts = null, List<CatalogHabitPerformanceView>? performance = null) =>
        new(Bands(bands ?? FourBands()), new BandSummaryView(counts ?? FourCounts()), performance ?? Performance());

    private static void AssertEqualWithEqualHash<T>(T first, T second)
        where T : class
    {
        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.True(first.Equals(second));
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    /// <summary>
    /// A view changed in one part is unequal and hashes differently. Two different views could share a hash code by
    /// chance, but for these fixed values (one process, one hash seed) a shared code means that part is not hashed.
    /// </summary>
    private static void AssertUnequalWithOtherHash<T>(T first, params T[] changed)
        where T : class
    {
        foreach (var other in changed)
        {
            Assert.NotEqual(first, other);
            Assert.NotEqual(first.GetHashCode(), other.GetHashCode());
        }
    }

    [Fact]
    public void BandViewsChangedInAnyOneFieldAreUnequalAndHashDifferently()
    {
        var band = Band(ConsistencyBand.NinetyPlus, "Anna K.", "Bohdan");

        AssertUnequalWithOtherHash(
            band,
            band with { Band = ConsistencyBand.SeventyPlus },
            band with { Label = CommunityTexts.BandLabel(ConsistencyBand.SeventyPlus) },
            band with { Names = ["Anna K.", "Chen W."] },
            band with { Count = 3 },
            band with { CountText = CommunityTexts.Participants(3) });
    }

    [Fact]
    public void CommunityBandsViewsChangedInAnyOnePartAreUnequalAndHashDifferently()
    {
        var bands = Bands(FourBands());

        AssertUnequalWithOtherHash(
            bands,
            Bands(FourBands("Olga")),
            bands with { Participants = 5 },
            bands with { ParticipantsText = CommunityTexts.ParticipantsInAlphabeticalOrder(5) });
    }

    [Fact]
    public void BandSummaryViewsWithAChangedCountHashDifferently() =>
        AssertUnequalWithOtherHash(new BandSummaryView(FourCounts()), new BandSummaryView(FourCounts(first: 3)));

    [Fact]
    public void CommunityViewsChangedInAnyOnePartAreUnequalAndHashDifferently() =>
        AssertUnequalWithOtherHash(
            Community(),
            Community(bands: FourBands("Olga")),
            Community(counts: FourCounts(first: 3)),
            Community(performance: Performance(yogaContributors: 6)));

    [Fact]
    public void BandViewsWithEqualDistinctNameListsAreEqual() =>
        AssertEqualWithEqualHash(Band(ConsistencyBand.NinetyPlus, "Anna K.", "Bohdan"), Band(ConsistencyBand.NinetyPlus, "Anna K.", "Bohdan"));

    [Fact]
    public void BandViewsDifferWithAChangedNameOrderOrLength()
    {
        var band = Band(ConsistencyBand.NinetyPlus, "Anna K.", "Bohdan");

        Assert.NotEqual(band, Band(ConsistencyBand.NinetyPlus, "Anna K.", "Chen W."));
        Assert.NotEqual(band, Band(ConsistencyBand.NinetyPlus, "Bohdan", "Anna K."));
        Assert.NotEqual(band, band with { Names = ["Anna K."] });
        Assert.NotEqual(band, band with { Names = ["Anna K.", "Bohdan", "Chen W."] });
    }

    [Fact]
    public void BandViewsCompareNamesOrdinally() =>
        Assert.NotEqual(Band(ConsistencyBand.NinetyPlus, "Anna K."), Band(ConsistencyBand.NinetyPlus, "anna k."));

    [Fact]
    public void CommunityBandsViewsWithEqualDistinctBandListsAreEqual() =>
        AssertEqualWithEqualHash(Bands(FourBands()), Bands(FourBands()));

    [Fact]
    public void CommunityBandsViewsDifferWithAChangedBandOrderOrLength()
    {
        var bands = Bands(FourBands());
        var reversed = FourBands();
        reversed.Reverse();

        Assert.NotEqual(bands, Bands(FourBands("Olga")));
        Assert.NotEqual(bands, bands with { Bands = reversed });
        Assert.NotEqual(bands, bands with { Bands = FourBands()[..3] });
    }

    [Fact]
    public void BandSummaryViewsWithEqualDistinctCountListsAreEqual() =>
        AssertEqualWithEqualHash(new BandSummaryView(FourCounts()), new BandSummaryView(FourCounts()));

    [Fact]
    public void BandSummaryViewsDifferWithAChangedCountOrderOrLength()
    {
        var summary = new BandSummaryView(FourCounts());
        var reversed = FourCounts();
        reversed.Reverse();

        Assert.NotEqual(summary, new BandSummaryView(FourCounts(first: 3)));
        Assert.NotEqual(summary, new BandSummaryView(reversed));
        Assert.NotEqual(summary, new BandSummaryView(FourCounts()[..3]));
    }

    [Fact]
    public void CommunityViewsWithEqualDistinctListsAreEqual() => AssertEqualWithEqualHash(Community(), Community());

    [Fact]
    public void CommunityViewsDifferWithAChangedPartElementOrderOrLength()
    {
        var community = Community();
        var reversed = Performance();
        reversed.Reverse();

        Assert.NotEqual(community, Community(bands: FourBands("Olga")));
        Assert.NotEqual(community, Community(counts: FourCounts(first: 3)));
        Assert.NotEqual(community, Community(performance: Performance(yogaContributors: 6)));
        Assert.NotEqual(community, Community(performance: reversed));
        Assert.NotEqual(community, Community(performance: Performance()[..1]));
    }

    [Fact]
    public void ParticipationViewsWithEqualFieldsAreEqual() =>
        AssertEqualWithEqualHash(
            new ParticipationView(true, "Anna K.", ConsistencyBand.NinetyPlus, "90%+"),
            new ParticipationView(true, "Anna K.", ConsistencyBand.NinetyPlus, "90%+"));

    [Fact]
    public void BandCountsWithEqualFieldsAreEqual() =>
        AssertEqualWithEqualHash(Count(ConsistencyBand.FiftyPlus, 1), Count(ConsistencyBand.FiftyPlus, 1));

    [Fact]
    public void CatalogHabitPerformanceViewsWithEqualFieldsAreEqual() =>
        AssertEqualWithEqualHash(
            Sufficient(Yoga, "Yoga", ConsistencyBand.NinetyPlus, 5), Sufficient(Yoga, "Yoga", ConsistencyBand.NinetyPlus, 5));

    /// <summary>
    /// D-7: an insufficient habit's entry carries no band and no count, so the entry of a habit with no contributor and
    /// that of a habit with 1 to 4 are the same, field by field.
    /// </summary>
    [Fact]
    public void InsufficientEntriesAreTheSameWhateverTheContributorCount()
    {
        var withNone = Insufficient(Reading, "Reading");
        var withFour = Insufficient(Reading, "Reading");

        AssertEqualWithEqualHash(withNone, withFour);
        Assert.False(withFour.IsSufficient);
        Assert.Null(withFour.Band);
        Assert.Null(withFour.Contributors);
        Assert.Equal(CommunityTexts.InsufficientCommunityData, withFour.BandText);
        Assert.Equal(CommunityTexts.FewerThanFive, withFour.ContributorsText);
    }
}
