using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.UnitTests.Fakes;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T058 (FR-011, US4-AS1, AC-052, contracts/application-api.md "GetCommunityAsync"): the Community page's one
/// read through <see cref="CommunityService.GetCommunityAsync"/> over <see cref="FakeCommunityStore"/> and
/// <see cref="FakeCatalogHabitStore"/>, read at Monday 30 November 2026, 12:00 UTC. Each test owns its world and its
/// clock, so every read of a test happens at the same instant.
/// </summary>
public sealed class CommunityReadTests
{
    private readonly ParticipationWorld _world = new();

    /// <summary>
    /// The seven participants of US2-AS3 on "Reading", five contributors on the Published "Yoga", a non-participant, a
    /// participant in no band, and the Published "Pilates" with no contributor and a Draft "Rowing".
    /// </summary>
    private void SeedCommunity()
    {
        _world.Catalog.Add(HabitSamples.Catalog("Pilates"));
        _world.Catalog.Add(HabitSamples.Catalog("Rowing", CatalogHabitState.Draft));
        var yoga = _world.Catalog.Add(HabitSamples.Catalog("Yoga"));
        _world.SevenOfScenario3();
        foreach (var (name, met) in new[] { ("Yoga one", 10), ("Yoga two", 10), ("Yoga three", 9), ("Yoga four", 9), ("Yoga five", 9) })
        {
            _world.Daily(_world.Participant(name), Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 18).AddDays(met - 1), yoga.Id);
        }

        var bohdan = _world.Participant("Bohdan");
        _world.Daily(bohdan, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27));
        _world.TenCounted(_world.NonParticipant("s9-community-outsider@example.com"), 10);
    }

    private static async Task<CommunityView> ReadAsync(CommunityService service)
    {
        var result = await service.GetCommunityAsync(CancellationToken.None);
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Community;
    }

    [Fact]
    public async Task AC_052_each_part_equals_its_own_use_case_at_the_same_instant()
    {
        SeedCommunity();

        var community = await ReadAsync(_world.Service);
        var bands = (await _world.Service.GetBandsAsync(CancellationToken.None)).Bands;
        var summary = (await _world.Service.GetBandSummaryAsync(CancellationToken.None)).Summary;
        var performance = (await _world.Service.GetCatalogHabitPerformanceListAsync(CancellationToken.None)).Performance;

        Assert.Equal(bands, community.Bands);
        Assert.Equal(summary, community.Summary);
        Assert.Equal(performance, community.Performance);
        Assert.Equal([1 + 5, 2, 2, 2], community.Summary.Bands.Select(band => band.Count));
        Assert.Equal(["Pilates", "Yoga"], community.Performance.Select(entry => entry.HabitName));
    }

    [Fact]
    public async Task HP_002_it_reads_the_participants_and_the_Published_catalog_habits_once_each()
    {
        SeedCommunity();

        await ReadAsync(_world.Service);

        Assert.Equal(1, _world.Community.ParticipantsReads);
        Assert.Equal(1, _world.Catalog.PublishedListReads);
        Assert.Equal(0, _world.Community.ParticipantReads);
        Assert.Equal(0, _world.Community.ParticipationReads);
    }

    [Fact]
    public async Task AC_052_two_reads_of_the_same_facts_at_the_same_instant_are_equal()
    {
        SeedCommunity();

        var first = await ReadAsync(_world.Service);
        var second = await ReadAsync(_world.Service);

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public async Task An_empty_community_gives_empty_bands_zero_counts_and_no_performance_entry()
    {
        var community = await ReadAsync(_world.Service);

        Assert.All(community.Bands.Bands, band => Assert.Empty(band.Names));
        Assert.Equal(0, community.Bands.Participants);
        Assert.All(community.Summary.Bands, band => Assert.Equal("0 participants", band.CountText));
        Assert.Empty(community.Performance);
    }

    [Fact]
    public async Task FR_011_the_services_of_a_visitors_a_registered_users_and_an_administrators_page_give_equal_views()
    {
        SeedCommunity();
        _world.Add("s9-community-admin@example.com", Role.Administrator);
        _world.AddParticipant("s9-community-reader@example.com", "Reader");

        // The page builds the same service for every audience: the view members take no acting user.
        var forVisitor = new CommunityService(_world.Community, _world.Catalog, _world.Accounts, _world.Clock);
        var forRegisteredUser = new CommunityService(_world.Community, _world.Catalog, _world.Accounts, _world.Clock);
        var forAdministrator = new CommunityService(_world.Community, _world.Catalog, _world.Accounts, _world.Clock);

        var visitor = await ReadAsync(forVisitor);
        var registeredUser = await ReadAsync(forRegisteredUser);
        var administrator = await ReadAsync(forAdministrator);

        Assert.Equal(visitor, registeredUser);
        Assert.Equal(visitor, administrator);
        Assert.Equal(
            [typeof(CancellationToken)],
            typeof(CommunityService).GetMethod(nameof(CommunityService.GetCommunityAsync))!.GetParameters()
                .Select(parameter => parameter.ParameterType));
    }
}
