using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.UnitTests.Domain.Community;

/// <summary>
/// FR-007 to FR-010, FR-014, FR-015, SC-002, SC-003 and research R-03 (US2-AS3, AS7, AS8, AS13; US3-AS1 to AS8): the
/// bands and the catalog habit performance from participants' counted results. The participants are built from their
/// counted results directly, so each case states exactly what the window gave.
/// </summary>
public class CommunityFiguresTests
{
    private static readonly HabitId Reading = new(Guid.Parse("0a1b2c3d-0000-4000-8000-0000000000c1"));

    private static readonly HabitId Walking = new(Guid.Parse("0a1b2c3d-0000-4000-8000-0000000000c2"));

    private static readonly HabitId Yoga = new(Guid.Parse("0a1b2c3d-0000-4000-8000-0000000000c3"));

    private static readonly int[] FourYogaMet = [10, 10, 9, 9];

    private static readonly int[] FiveYogaMet = [10, 10, 9, 9, 9];

    private static PublicDisplayName Name(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out _));
        return name;
    }

    /// <summary>A participant with <c>Met</c> Met results of <c>Counted</c> counted results on each habit given.</summary>
    private static CommunityParticipant Participant(string name, params (HabitId Habit, int Met, int Counted)[] parts) =>
        new(Name(name), [.. parts.SelectMany(part => Enumerable.Range(0, part.Counted).Select(i => new CountedResult(part.Habit, i < part.Met)))]);

    private static ConsistencyBand? BandIn(CommunityFigures figures, string name) =>
        figures.Bands.SingleOrDefault(band => band.Names.Contains(Name(name)))?.Band;

    private static string[] NamesIn(CommunityFigures figures, ConsistencyBand band) =>
        [.. figures.Bands.Single(members => members.Band == band).Names.Select(name => name.Value)];

    [Fact]
    public void A_participant_with_9_counted_results_is_in_no_band_and_one_with_10_is()
    {
        var figures = CommunityFigures.Of([Participant("Bohdan", (Reading, 9, 9)), Participant("Anna K.", (Reading, 9, 10))]);

        Assert.Null(BandIn(figures, "Bohdan"));
        Assert.Equal(ConsistencyBand.NinetyPlus, BandIn(figures, "Anna K."));
        Assert.Equal(1, figures.InABand);
    }

    [Fact]
    public void US2_AS3_participants_Met_in_9_8_7_6_5_4_and_0_of_10_are_in_their_bands_by_the_exact_limits()
    {
        int[] met = [9, 8, 7, 6, 5, 4, 0];
        var figures = CommunityFigures.Of([.. met.Select(m => Participant($"Met {m}", (Reading, m, 10)))]);

        ConsistencyBand?[] expected =
        [
            ConsistencyBand.NinetyPlus, ConsistencyBand.SeventyPlus, ConsistencyBand.SeventyPlus, ConsistencyBand.FiftyPlus,
            ConsistencyBand.FiftyPlus, ConsistencyBand.BelowFifty, ConsistencyBand.BelowFifty,
        ];
        Assert.Equal(expected, met.Select(m => BandIn(figures, $"Met {m}")));
        Assert.Equal(7, figures.InABand);
    }

    [Fact]
    public void US2_AS7_the_counted_results_of_all_goals_are_taken_together_not_averaged_per_goal()
    {
        // 19 of 19 and 3 of 10: together 22 of 29 (75.86%); an average of the two goals would be 65%.
        var marco = Participant("Marco R.", (Reading, 19, 19), (Walking, 3, 10));

        var figures = CommunityFigures.Of([marco]);

        Assert.Equal(ConsistencyBand.SeventyPlus, BandIn(figures, "Marco R."));
        Assert.Equal(ConsistencyBand.SeventyPlus, CommunityFigures.BandOf(marco));
    }

    [Fact]
    public void US2_AS13_names_in_a_band_are_in_alphabetical_order_ignoring_case()
    {
        var figures = CommunityFigures.Of(
            [Participant("Chen W.", (Reading, 10, 10)), Participant("anna K.", (Reading, 10, 10)), Participant("Bohdan", (Reading, 10, 10))]);

        Assert.Equal(["anna K.", "Bohdan", "Chen W."], NamesIn(figures, ConsistencyBand.NinetyPlus));
    }

    [Fact]
    public void The_bands_are_always_four_in_band_order_also_with_no_participant()
    {
        var figures = CommunityFigures.Of([]);

        Assert.Equal(
            [ConsistencyBand.NinetyPlus, ConsistencyBand.SeventyPlus, ConsistencyBand.FiftyPlus, ConsistencyBand.BelowFifty],
            figures.Bands.Select(band => band.Band));
        Assert.All(figures.Bands, band => Assert.Empty(band.Names));
        Assert.Equal(0, figures.InABand);
    }

    [Fact]
    public void InABand_counts_the_qualified_participants_the_sum_of_the_band_counts()
    {
        var figures = CommunityFigures.Of(
        [
            Participant("Anna K.", (Reading, 10, 10)), Participant("Bohdan", (Reading, 7, 10)), Participant("Chen W.", (Reading, 1, 10)),
            Participant("Dmytro", (Reading, 9, 9)),
        ]);

        Assert.Equal(3, figures.InABand);
        Assert.Equal(figures.InABand, figures.Bands.Sum(band => band.Names.Count));
        Assert.Equal([1, 1, 0, 1], figures.Bands.Select(band => band.Names.Count));
    }

    [Fact]
    public void US3_AS2_four_contributors_are_insufficient()
    {
        var figures = CommunityFigures.Of([.. FourYogaMet.Select((met, i) => Participant($"Yoga {i}", (Yoga, met, 10)))]);

        Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Yoga));
    }

    [Fact]
    public void US3_AS1_five_contributors_with_10_10_9_9_and_9_of_10_give_ninety_plus_with_5()
    {
        var figures = CommunityFigures.Of([.. FiveYogaMet.Select((met, i) => Participant($"Yoga {i}", (Yoga, met, 10)))]);

        var performance = figures.PerformanceOf(Yoga);

        Assert.True(performance.IsSufficient);
        Assert.Equal(ConsistencyBand.NinetyPlus, performance.Band);
        Assert.Equal(5, performance.Contributors);
    }

    private static List<CommunityParticipant> FourYogaContributors() =>
        [.. Enumerable.Range(0, 4).Select(i => Participant($"Yoga {i}", (Yoga, 10, 10)))];

    [Fact]
    public void US3_AS4_a_participant_in_no_band_who_has_results_on_the_habit_is_no_contributor()
    {
        var figures = CommunityFigures.Of([.. FourYogaContributors(), Participant("Not in a band", (Yoga, 9, 9))]);

        Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Yoga));
    }

    [Fact]
    public void US3_AS5_a_qualified_participant_with_no_counted_result_on_the_habit_is_no_contributor()
    {
        // Their Yoga results are Pending, so they are not among the counted results; Reading qualifies them.
        var figures = CommunityFigures.Of([.. FourYogaContributors(), Participant("Pending on Yoga", (Reading, 10, 10))]);

        Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Yoga));
        Assert.Equal(5, figures.InABand);
    }

    [Fact]
    public void US3_AS8_a_contributor_with_two_goals_on_the_habit_counts_once_with_both_together()
    {
        // 10 of 10 and 0 of 10 together are 10 of 20; with four at 10 of 10 the mean is exactly 90%.
        var figures = CommunityFigures.Of([.. FourYogaContributors(), Participant("Two Yoga goals", (Yoga, 10, 10), (Yoga, 0, 10))]);

        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 5), figures.PerformanceOf(Yoga));
    }

    [Fact]
    public void US3_AS7_a_mean_of_exactly_90_percent_is_ninety_plus_and_89_percent_seventy_plus()
    {
        var exact = CommunityFigures.Of([.. FourYogaContributors(), Participant("Half", (Yoga, 10, 20))]);
        var below = CommunityFigures.Of([.. FourYogaContributors(), Participant("Below half", (Yoga, 9, 20))]);

        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 5), exact.PerformanceOf(Yoga));
        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.SeventyPlus, 5), below.PerformanceOf(Yoga));
    }

    [Fact]
    public void Each_contributor_weighs_the_same_whatever_their_number_of_results()
    {
        // Pooled, 40 of 40 and 0 of 10 ×4 would be 40 of 80 (50%); the mean of 100%, 0%, 0%, 0%, 0% is 20%.
        var figures = CommunityFigures.Of(
            [Participant("Many", (Yoga, 40, 40)), .. Enumerable.Range(0, 4).Select(i => Participant($"None {i}", (Yoga, 0, 10)))]);

        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.BelowFifty, 5), figures.PerformanceOf(Yoga));
    }

    [Fact]
    public void A_contributors_results_on_other_habits_do_not_enter_their_community_consistency_on_the_habit()
    {
        var figures = CommunityFigures.Of(
            [.. Enumerable.Range(0, 5).Select(i => Participant($"Mixed {i}", (Yoga, 10, 10), (Reading, 0, 10)))]);

        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 5), figures.PerformanceOf(Yoga));
        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.BelowFifty, 5), figures.PerformanceOf(Reading));
        Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Walking));
    }

    [Fact]
    public void BandOf_is_null_with_9_counted_results_and_the_band_with_10()
    {
        Assert.Null(CommunityFigures.BandOf(Participant("Nine", (Reading, 9, 9))));
        Assert.Equal(ConsistencyBand.NinetyPlus, CommunityFigures.BandOf(Participant("Ten", (Reading, 9, 10))));
        Assert.Equal(ConsistencyBand.BelowFifty, CommunityFigures.BandOf(Participant("Zero", (Reading, 0, 10))));
    }

    [Fact]
    public void Null_arguments_are_refused()
    {
        Assert.Throws<ArgumentNullException>(() => CommunityFigures.Of(null!));
        Assert.Throws<ArgumentException>(() => CommunityFigures.Of([null!]));
        Assert.Throws<ArgumentNullException>(() => CommunityFigures.BandOf(null!));
        Assert.Throws<ArgumentNullException>(() => new CommunityParticipant(Name("Anna K."), null!));
    }
}
