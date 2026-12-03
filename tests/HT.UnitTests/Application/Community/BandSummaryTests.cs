using HT.Application.Community;
using HT.Domain.Community;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T049 (FR-010, US4-AS2, AC-053, AC-054, contracts/application-api.md "GetBandSummaryAsync"): the band summary
/// through <see cref="CommunityService.GetBandSummaryAsync"/> over <see cref="Fakes.FakeCommunityStore"/>, read at
/// Monday 30 November 2026, 12:00 UTC. Each test owns its world, so it holds exactly the participants it seeds.
/// </summary>
public sealed class BandSummaryTests
{
    private readonly ParticipationWorld _world = new();

    private async Task<BandSummaryView> ReadAsync()
    {
        var result = await _world.Service.GetBandSummaryAsync(CancellationToken.None);
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Summary;
    }

    [Fact]
    public async Task US4_AS2_the_seven_participants_of_US2_AS3_give_1_2_2_and_2_in_band_order()
    {
        _world.SevenOfScenario3();

        var summary = await ReadAsync();

        Assert.Equal(
            [
                new BandCount(ConsistencyBand.NinetyPlus, "90%+", 1, "1 participant"),
                new BandCount(ConsistencyBand.SeventyPlus, "70%+", 2, "2 participants"),
                new BandCount(ConsistencyBand.FiftyPlus, "50%+", 2, "2 participants"),
                new BandCount(ConsistencyBand.BelowFifty, "Below 50%", 2, "2 participants"),
            ],
            summary.Bands);
    }

    [Fact]
    public async Task A_participant_with_fewer_than_10_counted_results_is_not_counted()
    {
        _world.SevenOfScenario3();
        var bohdan = _world.Participant("Bohdan");
        _world.Daily(bohdan, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27));

        Assert.Equal([1, 2, 2, 2], (await ReadAsync()).Bands.Select(band => band.Count));
    }

    [Fact]
    public async Task AC_054_no_participant_gives_four_zeros_with_0_participants()
    {
        var summary = await ReadAsync();

        Assert.Equal(
            [
                new BandCount(ConsistencyBand.NinetyPlus, "90%+", 0, "0 participants"),
                new BandCount(ConsistencyBand.SeventyPlus, "70%+", 0, "0 participants"),
                new BandCount(ConsistencyBand.FiftyPlus, "50%+", 0, "0 participants"),
                new BandCount(ConsistencyBand.BelowFifty, "Below 50%", 0, "0 participants"),
            ],
            summary.Bands);
    }

    [Fact]
    public async Task The_summary_equals_the_counts_of_the_bands_read_at_the_same_time()
    {
        _world.SevenOfScenario3();
        _world.TenCounted(_world.Participant("Anna K."), 10);

        var summary = await ReadAsync();
        var bands = (await _world.Service.GetBandsAsync(CancellationToken.None)).Bands;

        Assert.Equal(
            bands.Bands.Select(band => new BandCount(band.Band, band.Label, band.Count, band.CountText)),
            summary.Bands);
        Assert.Equal(bands.Participants, summary.Bands.Sum(band => band.Count));
    }

    [Fact]
    public async Task The_summary_names_no_participant()
    {
        Assert.Equal(["Band", "Label", "Count", "CountText"], typeof(BandCount).GetProperties().Select(p => p.Name));
        _world.SevenOfScenario3();

        var summary = await ReadAsync();

        Assert.DoesNotContain(summary.Bands, band => band.Label.Contains("Met", StringComparison.Ordinal) || band.CountText.Contains("Met", StringComparison.Ordinal));
    }
}
