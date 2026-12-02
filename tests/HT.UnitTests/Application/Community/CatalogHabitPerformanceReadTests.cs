using HT.Application.Accounts;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.UnitTests.Fakes;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T053 (FR-012 to FR-015, SC-003, US3-AS1 to AS11, contracts/application-api.md
/// "GetCatalogHabitPerformanceListAsync" and "GetCatalogHabitPerformanceAsync"): the catalog habit performance through
/// <see cref="CommunityService"/> over <see cref="FakeCommunityStore"/> and <see cref="FakeCatalogHabitStore"/>, read at
/// Monday 30 November 2026, 12:00 UTC. Unless a test says otherwise, each contributor takes part and has one daily goal on
/// the Published catalog habit "Yoga" from Wednesday 18 November, so 18 to 27 November give 10 counted results. Each test
/// owns its world and its clock.
/// </summary>
public sealed class CatalogHabitPerformanceReadTests
{
    private readonly ParticipationWorld _world = new();
    private readonly CatalogHabit _yoga;

    public CatalogHabitPerformanceReadTests() => _yoga = _world.Catalog.Add(HabitSamples.Catalog("Yoga"));

    /// <summary>A participant with one daily goal on <paramref name="habit"/> from 18 November, Met on its first <paramref name="met"/> dates of 10.</summary>
    private AccountId Contributor(string name, int met, HabitId? habit = null)
    {
        var owner = _world.Participant(name);
        TenOn(owner, met, habit ?? _yoga.Id);
        return owner;
    }

    private void TenOn(AccountId owner, int met, HabitId habit) =>
        _world.Daily(owner, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 18).AddDays(met - 1), habit);

    /// <summary>A participant with one daily goal on Yoga from Sunday 8 November: 8 to 27 November give 20 counted results.</summary>
    private void TwentyOnYoga(string name, int met) =>
        _world.Daily(_world.Participant(name), Date(2026, 11, 8), Date(2026, 11, 8), Date(2026, 11, 8).AddDays(met - 1), _yoga.Id);

    private void FourOfScenario2()
    {
        Contributor("Yoga one", 10);
        Contributor("Yoga two", 10);
        Contributor("Yoga three", 9);
        Contributor("Yoga four", 9);
    }

    private async Task<CatalogHabitPerformanceView> ReadAsync(HabitId habit)
    {
        var result = await _world.Service.GetCatalogHabitPerformanceAsync(habit, CancellationToken.None);
        Assert.Equal(CatalogHabitPerformanceOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return Assert.IsType<CatalogHabitPerformanceView>(result.Performance);
    }

    private async Task<IReadOnlyList<CatalogHabitPerformanceView>> ReadListAsync()
    {
        var result = await _world.Service.GetCatalogHabitPerformanceListAsync(CancellationToken.None);
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Performance;
    }

    private static void AssertSufficient(CatalogHabitPerformanceView view, ConsistencyBand band, string bandText, int contributors)
    {
        Assert.True(view.IsSufficient);
        Assert.Equal(band, view.Band);
        Assert.Equal(contributors, view.Contributors);
        Assert.Equal(bandText, view.BandText);
        Assert.Equal(contributors + " contributors", view.ContributorsText);
    }

    private static void AssertInsufficient(CatalogHabitPerformanceView view)
    {
        Assert.False(view.IsSufficient);
        Assert.Null(view.Band);
        Assert.Null(view.Contributors);
        Assert.Equal("Insufficient community data", view.BandText);
        Assert.Equal("fewer than 5", view.ContributorsText);
    }

    [Fact]
    public async Task US3_AS1_five_contributors_with_10_10_9_9_9_of_10_give_90_plus_and_5_contributors()
    {
        FourOfScenario2();
        Contributor("Yoga five", 9);

        var view = await ReadAsync(_yoga.Id);

        Assert.Equal(_yoga.Id, view.Habit);
        Assert.Equal("Yoga", view.HabitName);
        AssertSufficient(view, ConsistencyBand.NinetyPlus, "90%+", 5);
    }

    [Fact]
    public async Task US3_AS2_four_contributors_give_insufficient_community_data_with_no_band_and_no_count()
    {
        FourOfScenario2();

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS3_a_fifth_user_with_a_Yoga_goal_who_does_not_take_part_is_no_contributor()
    {
        FourOfScenario2();
        TenOn(_world.NonParticipant("s9-perf-nonparticipant@example.com"), 10, _yoga.Id);

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS4_a_fifth_participant_in_no_band_is_no_contributor()
    {
        FourOfScenario2();
        var unqualified = _world.Participant("Yoga nine counted");
        _world.Daily(unqualified, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27), _yoga.Id);

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS5_a_fifth_participant_with_only_Pending_Yoga_results_is_no_contributor()
    {
        FourOfScenario2();
        var pendingOnly = Contributor("Yoga pending", 10, CommunitySeeds.Reading);
        _world.Daily(pendingOnly, Date(2026, 11, 28), Date(2026, 11, 28), Date(2026, 11, 29), _yoga.Id);

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS6_a_fifth_participant_with_a_custom_habit_named_Yoga_is_no_contributor()
    {
        FourOfScenario2();
        var custom = Contributor("Yoga custom", 10, CommunitySeeds.Reading);
        _world.Daily(custom, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 27), new HabitId(Guid.NewGuid()), HabitKind.Custom);

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS7_a_mean_of_exactly_90_percent_gives_90_plus()
    {
        Contributor("Yoga one", 10);
        Contributor("Yoga two", 10);
        Contributor("Yoga three", 10);
        Contributor("Yoga four", 10);
        TwentyOnYoga("Yoga twenty", 10);

        AssertSufficient(await ReadAsync(_yoga.Id), ConsistencyBand.NinetyPlus, "90%+", 5);
    }

    [Fact]
    public async Task US3_AS7_a_mean_of_89_percent_gives_70_plus()
    {
        Contributor("Yoga one", 10);
        Contributor("Yoga two", 10);
        Contributor("Yoga three", 10);
        Contributor("Yoga four", 10);
        TwentyOnYoga("Yoga twenty", 9);

        AssertSufficient(await ReadAsync(_yoga.Id), ConsistencyBand.SeventyPlus, "70%+", 5);
    }

    [Fact]
    public async Task US3_AS8_a_contributors_two_goals_on_the_habit_count_together_as_one_contributor()
    {
        Contributor("Yoga one", 10);
        Contributor("Yoga two", 10);
        Contributor("Yoga three", 10);
        var twoGoals = Contributor("Yoga two goals", 10);
        TenOn(twoGoals, 0, _yoga.Id);
        Contributor("Yoga four", 10);

        // 100, 100, 100, 100 and 10 of 20 (50): mean 90%. Counted as two contributors it would be 6 with a mean of 83%.
        AssertSufficient(await ReadAsync(_yoga.Id), ConsistencyBand.NinetyPlus, "90%+", 5);
    }

    [Fact]
    public async Task US3_AS9_one_contributor_turning_participation_off_gives_insufficient_on_the_next_read()
    {
        FourOfScenario2();
        var fifth = Contributor("Yoga five", 9);
        AssertSufficient(await ReadAsync(_yoga.Id), ConsistencyBand.NinetyPlus, "90%+", 5);

        var saved = await _world.Service.SaveParticipationAsync(
            ActingUser.ForAccount(fifth, Role.RegisteredUser), false, null, CancellationToken.None);
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);

        AssertInsufficient(await ReadAsync(_yoga.Id));
    }

    [Fact]
    public async Task US3_AS11_the_list_holds_every_Published_habit_in_name_order_and_hides_2_contributors_from_none()
    {
        var rowing = _world.Catalog.Add(HabitSamples.Catalog("Rowing"));
        var pilates = _world.Catalog.Add(HabitSamples.Catalog("Pilates"));
        FourOfScenario2();
        Contributor("Yoga five", 9);
        Contributor("Pilates one", 10, pilates.Id);
        Contributor("Pilates two", 10, pilates.Id);

        var list = await ReadListAsync();

        Assert.Equal(["Pilates", "Rowing", "Yoga"], list.Select(entry => entry.HabitName));
        Assert.Equal([pilates.Id, rowing.Id, _yoga.Id], list.Select(entry => entry.Habit));
        AssertInsufficient(list[0]);
        AssertInsufficient(list[1]);
        AssertSufficient(list[2], ConsistencyBand.NinetyPlus, "90%+", 5);
        Assert.Equal(list[1], list[0] with { Habit = rowing.Id, HabitName = "Rowing" });
    }

    [Fact]
    public async Task The_entry_of_one_habit_is_exactly_its_entry_in_the_list()
    {
        var pilates = _world.Catalog.Add(HabitSamples.Catalog("Pilates"));
        FourOfScenario2();
        Contributor("Yoga five", 9);

        var list = await ReadListAsync();

        Assert.Equal(list.Single(entry => entry.Habit == _yoga.Id), await ReadAsync(_yoga.Id));
        Assert.Equal(list.Single(entry => entry.Habit == pilates.Id), await ReadAsync(pilates.Id));
    }

    [Fact]
    public async Task With_no_Published_habit_the_list_is_empty()
    {
        var world = new ParticipationWorld();
        world.Catalog.Add(HabitSamples.Catalog("Draft habit", CatalogHabitState.Draft));

        var result = await world.Service.GetCatalogHabitPerformanceListAsync(CancellationToken.None);

        Assert.Empty(result.Performance);
    }

    public static TheoryData<CatalogHabitState?> NotPublished => new() { (CatalogHabitState?)null, CatalogHabitState.Draft, CatalogHabitState.Unpublished };

    [Theory]
    [MemberData(nameof(NotPublished))]
    public async Task US3_AS10_an_unknown_a_Draft_or_an_Unpublished_identifier_gives_NotFound_before_any_participant_is_read(
        CatalogHabitState? state)
    {
        var habit = state is { } stored ? _world.Catalog.Add(HabitSamples.Catalog("Pilates", stored)).Id : new HabitId(Guid.NewGuid());
        Contributor("Pilates one", 10, habit);

        var result = await _world.Service.GetCatalogHabitPerformanceAsync(habit, CancellationToken.None);

        Assert.Equal(CatalogHabitPerformanceOutcome.NotFound, result.Outcome);
        Assert.Equal("This catalog habit does not exist.", result.Message);
        Assert.Null(result.Performance);
        Assert.Equal(0, _world.Community.ParticipantsReads);
    }

    [Fact]
    public async Task US3_AS10_a_goal_on_an_Unpublished_habit_has_no_entry_but_still_counts_in_its_owners_band()
    {
        var unpublished = _world.Catalog.Add(HabitSamples.Catalog("Pilates", CatalogHabitState.Unpublished));
        Contributor("Pilates owner", 10, unpublished.Id);

        var list = await ReadListAsync();
        var bands = await _world.Service.GetBandsAsync(CancellationToken.None);

        Assert.DoesNotContain(list, entry => entry.Habit == unpublished.Id);
        Assert.Equal(["Pilates owner"], bands.Bands.Bands[0].Names);
    }
}
