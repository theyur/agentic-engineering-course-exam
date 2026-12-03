using HT.Domain.Community;

namespace HT.UnitTests.Domain.Community;

/// <summary>
/// SC-002 and research R-03 (US2-AS3, US2-AS4, US3-AS7): the band limits compared exactly, as fractions, at, below and
/// above each limit, for one community consistency and for a mean of them, with no rounding.
/// </summary>
public class ConsistencyBandsTests
{
    [Theory]
    [InlineData(10, 10, ConsistencyBand.NinetyPlus)]
    [InlineData(9, 10, ConsistencyBand.NinetyPlus)]
    [InlineData(90, 100, ConsistencyBand.NinetyPlus)]
    [InlineData(89, 100, ConsistencyBand.SeventyPlus)]
    [InlineData(17, 19, ConsistencyBand.SeventyPlus)]
    [InlineData(7, 10, ConsistencyBand.SeventyPlus)]
    [InlineData(70, 100, ConsistencyBand.SeventyPlus)]
    [InlineData(69, 100, ConsistencyBand.FiftyPlus)]
    [InlineData(1, 2, ConsistencyBand.FiftyPlus)]
    [InlineData(5, 10, ConsistencyBand.FiftyPlus)]
    [InlineData(49, 100, ConsistencyBand.BelowFifty)]
    [InlineData(0, 10, ConsistencyBand.BelowFifty)]
    [InlineData(22, 29, ConsistencyBand.SeventyPlus)]
    [InlineData(int.MaxValue, int.MaxValue, ConsistencyBand.NinetyPlus)]
    public void Of_compares_each_limit_exactly(int met, int counted, ConsistencyBand expected)
    {
        Assert.Equal(expected, ConsistencyBands.Of(met, counted));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, -1)]
    public void Of_refuses_a_counted_value_that_is_not_positive(int met, int counted)
    {
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => ConsistencyBands.Of(met, counted));

        Assert.Equal("counted", thrown.ParamName);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(11, 10)]
    public void Of_refuses_a_met_value_outside_0_to_counted(int met, int counted)
    {
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => ConsistencyBands.Of(met, counted));

        Assert.Equal("met", thrown.ParamName);
        Assert.DoesNotContain(met.ToString(System.Globalization.CultureInfo.InvariantCulture), thrown.Message, StringComparison.Ordinal);
    }

    private static CommunityConsistency[] Consistencies(params (int Met, int Counted)[] values) =>
        [.. values.Select(v => new CommunityConsistency(v.Met, v.Counted))];

    [Fact]
    public void US3_AS7_a_mean_of_exactly_90_percent_is_ninety_plus()
    {
        var consistencies = Consistencies((10, 10), (10, 10), (10, 10), (10, 10), (10, 20));

        Assert.Equal(ConsistencyBand.NinetyPlus, ConsistencyBands.OfMean(consistencies));
    }

    [Fact]
    public void US3_AS7_a_mean_of_89_percent_is_seventy_plus()
    {
        var consistencies = Consistencies((10, 10), (10, 10), (10, 10), (10, 10), (9, 20));

        Assert.Equal(ConsistencyBand.SeventyPlus, ConsistencyBands.OfMean(consistencies));
    }

    [Fact]
    public void A_mean_with_denominators_3_and_7_of_exactly_90_percent_is_ninety_plus_and_just_below_is_seventy_plus()
    {
        // 8 × 3/3 + 3/7 + 4/7 = 9 over 10 values: exactly 90%. With 3/7 for 4/7 it is 62/70, just below.
        var exact = Consistencies((3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 7), (4, 7));
        var below = Consistencies((3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 3), (3, 7), (3, 7));

        Assert.Equal(ConsistencyBand.NinetyPlus, ConsistencyBands.OfMean(exact));
        Assert.Equal(ConsistencyBand.SeventyPlus, ConsistencyBands.OfMean(below));
    }

    [Fact]
    public void A_mean_with_denominators_3_and_7_of_exactly_50_percent_is_fifty_plus_and_just_below_is_below_fifty()
    {
        // 1/3 + 2/3 + 3/7 + 4/7 = 2 over 4 values: exactly 50%. With 3/7 for 4/7 it is 13/28, below.
        Assert.Equal(ConsistencyBand.FiftyPlus, ConsistencyBands.OfMean(Consistencies((1, 3), (2, 3), (3, 7), (4, 7))));
        Assert.Equal(ConsistencyBand.BelowFifty, ConsistencyBands.OfMean(Consistencies((1, 3), (2, 3), (3, 7), (3, 7))));
    }

    [Fact]
    public void A_mean_with_denominators_3_and_7_on_both_sides_of_70_percent()
    {
        // (2/3 + 5/7) / 2 = 29/42, below 70%; (3/3 + 3/7) / 2 = 30/42, above.
        Assert.Equal(ConsistencyBand.FiftyPlus, ConsistencyBands.OfMean(Consistencies((2, 3), (5, 7))));
        Assert.Equal(ConsistencyBand.SeventyPlus, ConsistencyBands.OfMean(Consistencies((3, 3), (3, 7))));
    }

    [Fact]
    public void A_mean_over_100_contributors_with_100_different_denominators_is_exact()
    {
        // Counted 10 to 109: 90 at 100% and 10 at 0% is exactly 90%; one more at 0% is 89%.
        var exact = Enumerable.Range(0, 100).Select(i => new CommunityConsistency(i < 90 ? 10 + i : 0, 10 + i)).ToArray();
        var below = Enumerable.Range(0, 100).Select(i => new CommunityConsistency(i < 89 ? 10 + i : 0, 10 + i)).ToArray();

        Assert.Equal(ConsistencyBand.NinetyPlus, ConsistencyBands.OfMean(exact));
        Assert.Equal(ConsistencyBand.SeventyPlus, ConsistencyBands.OfMean(below));
    }

    [Fact]
    public void A_mean_of_one_is_the_band_of_that_one()
    {
        Assert.Equal(ConsistencyBands.Of(17, 19), ConsistencyBands.OfMean(Consistencies((17, 19))));
        Assert.Equal(ConsistencyBand.BelowFifty, ConsistencyBands.OfMean(Consistencies((0, 10))));
    }

    [Fact]
    public void OfMean_refuses_null_and_an_empty_list()
    {
        Assert.Throws<ArgumentNullException>(() => ConsistencyBands.OfMean(null!));
        Assert.Throws<ArgumentException>(() => ConsistencyBands.OfMean([]));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, -1)]
    [InlineData(-1, 10)]
    [InlineData(11, 10)]
    public void OfMean_refuses_an_invalid_community_consistency(int met, int counted)
    {
        var thrown = Assert.Throws<ArgumentException>(() => ConsistencyBands.OfMean(Consistencies((10, 10), (met, counted))));

        Assert.Equal("consistencies", thrown.ParamName);
    }
}
