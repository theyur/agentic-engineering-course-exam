using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T048 (FR-006 to FR-009, SC-002, US2-AS1 to AS13, contracts/application-api.md "GetBandsAsync"): the four
/// Consistency Bands through <see cref="CommunityService.GetBandsAsync"/> over <see cref="Fakes.FakeCommunityStore"/>,
/// with the spec's goals seeded as Domain goals (<see cref="CommunitySeeds"/>), read at Monday 30 November 2026, 12:00
/// UTC. Each test owns its world and its clock.
/// </summary>
public sealed class CommunityBandsTests
{
    private static readonly string[] Labels = ["90%+", "70%+", "50%+", "Below 50%"];

    private readonly ParticipationWorld _world = new();

    private async Task<CommunityBandsView> ReadAsync()
    {
        var result = await _world.Service.GetBandsAsync(CancellationToken.None);
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Bands;
    }

    private async Task<string?> BandTextOfAsync(string name)
    {
        var bands = await ReadAsync();
        return bands.Bands.SingleOrDefault(band => band.Names.Contains(name, StringComparer.Ordinal))?.Label;
    }

    [Fact]
    public async Task With_no_participant_the_four_bands_are_in_band_order_with_their_labels_and_empty()
    {
        var bands = await ReadAsync();

        Assert.Equal(
            [ConsistencyBand.NinetyPlus, ConsistencyBand.SeventyPlus, ConsistencyBand.FiftyPlus, ConsistencyBand.BelowFifty],
            bands.Bands.Select(band => band.Band));
        Assert.Equal(Labels, bands.Bands.Select(band => band.Label));
        Assert.All(bands.Bands, band =>
        {
            Assert.Empty(band.Names);
            Assert.Equal(0, band.Count);
            Assert.Equal("0 participants", band.CountText);
        });
        Assert.Equal(0, bands.Participants);
        Assert.Equal("0 participants · names in alphabetical order", bands.ParticipantsText);
    }

    [Fact]
    public async Task US2_AS1_Anna_K_with_9_of_10_is_in_90_plus()
    {
        var anna = _world.Participant("Anna K.");
        _world.Daily(anna, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));

        Assert.Equal("90%+", await BandTextOfAsync("Anna K."));
    }

    [Fact]
    public async Task US2_AS2_Bohdan_with_9_counted_results_is_in_no_band()
    {
        var bohdan = _world.Participant("Bohdan");
        _world.Daily(bohdan, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27));

        Assert.Null(await BandTextOfAsync("Bohdan"));
        Assert.Equal(0, (await ReadAsync()).Participants);
    }

    [Fact]
    public async Task US2_AS3_the_seven_participants_are_in_their_bands_with_the_limits_taken_exactly()
    {
        _world.SevenOfScenario3();

        var bands = await ReadAsync();

        Assert.Equal(["Met nine"], bands.Bands[0].Names);
        Assert.Equal(["Met eight", "Met seven"], bands.Bands[1].Names);
        Assert.Equal(["Met five", "Met six"], bands.Bands[2].Names);
        Assert.Equal(["Met four", "Met none"], bands.Bands[3].Names);
    }

    [Fact]
    public async Task US2_AS4_Chen_W_with_17_of_19_is_in_70_plus()
    {
        var chen = _world.Participant("Chen W.");
        _world.Daily(chen, Date(2026, 11, 9), Date(2026, 11, 9), Date(2026, 11, 25));

        Assert.Equal("70%+", await BandTextOfAsync("Chen W."));
    }

    [Fact]
    public async Task US2_AS5_Dmytro_with_an_Excused_commitment_has_9_counted_results_and_is_in_no_band()
    {
        _world.EveryDayWithOneExcused(_world.Participant("Dmytro"));

        Assert.Null(await BandTextOfAsync("Dmytro"));
    }

    [Fact]
    public async Task US2_AS6_Lena_M_with_a_pause_and_30_October_outside_the_window_is_in_90_plus()
    {
        _world.PausedSince31October(_world.Participant("Lena M."));

        Assert.Equal("90%+", await BandTextOfAsync("Lena M."));
    }

    [Fact]
    public async Task US2_AS7_Marco_R_with_22_of_29_over_two_goals_is_in_70_plus()
    {
        var marco = _world.Participant("Marco R.");
        _world.Daily(marco, Date(2026, 11, 9), Date(2026, 11, 9), Date(2026, 11, 27));
        _world.Daily(marco, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 20), CommunitySeeds.Walking);

        Assert.Equal("70%+", await BandTextOfAsync("Marco R."));
    }

    [Fact]
    public async Task US2_AS8_Olga_s_goal_on_a_custom_habit_is_not_counted_so_she_is_in_90_plus()
    {
        var olga = _world.Participant("Olga");
        _world.Daily(olga, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        _world.Daily(olga, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 17), CommunitySeeds.EveningWalk, HabitKind.Custom);

        Assert.Equal("90%+", await BandTextOfAsync("Olga"));
    }

    [Theory]
    [InlineData(28, "90%+")]
    [InlineData(27, null)]
    public async Task US2_AS9_Priya_S_s_ended_attempt_counts_up_to_its_ending(int endedOnDay, string? expected)
    {
        var priya = _world.Participant("Priya S.");
        _world.Daily(priya, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26), ending: EndedOn(Date(2026, 11, endedOnDay)));

        Assert.Equal(expected, await BandTextOfAsync("Priya S."));
    }

    [Fact]
    public async Task US2_AS12_a_registered_user_who_does_not_take_part_appears_nowhere()
    {
        var anna = _world.Participant("Anna K.");
        _world.Daily(anna, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        var other = _world.NonParticipant("s9-bands-not-taking-part@example.com");
        _world.Daily(other, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        var former = _world.Add("s9-bands-former@example.com", participation: new CommunityParticipation(false, ParticipationWorld.NameOf("Former"))).AccountId!.Value;
        _world.Daily(former, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));

        var bands = await ReadAsync();

        Assert.Equal(["Anna K."], bands.Bands.SelectMany(band => band.Names));
        Assert.Equal(1, bands.Participants);
    }

    [Fact]
    public async Task An_administrator_with_participation_stored_appears_nowhere()
    {
        var admin = _world.Add("s9-bands-admin@example.com", Role.Administrator, new CommunityParticipation(true, ParticipationWorld.NameOf("Admin"))).AccountId!.Value;
        _world.Daily(admin, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));

        Assert.Empty((await ReadAsync()).Bands.SelectMany(band => band.Names));
    }

    [Fact]
    public async Task US2_AS13_names_are_in_alphabetical_order_ignoring_case_whatever_the_seeding_order()
    {
        foreach (var name in new[] { "Chen W.", "anna K.", "Bohdan" })
        {
            _world.TenCounted(_world.Participant(name), 10);
        }

        var ninetyPlus = (await ReadAsync()).Bands[0];

        Assert.Equal(["anna K.", "Bohdan", "Chen W."], ninetyPlus.Names);
    }

    [Fact]
    public async Task Each_band_has_its_count_and_count_text_and_Participants_is_their_sum()
    {
        _world.SevenOfScenario3();
        var bohdan = _world.Participant("Bohdan");
        _world.Daily(bohdan, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27));

        var bands = await ReadAsync();

        Assert.Equal([1, 2, 2, 2], bands.Bands.Select(band => band.Count));
        Assert.Equal(["1 participant", "2 participants", "2 participants", "2 participants"], bands.Bands.Select(band => band.CountText));
        Assert.All(bands.Bands, band => Assert.Equal(band.Names.Count, band.Count));
        Assert.Equal(7, bands.Participants);
        Assert.Equal("7 participants · names in alphabetical order", bands.ParticipantsText);
    }

    [Fact]
    public async Task One_participant_in_a_band_gives_1_participant_in_the_sub_line()
    {
        _world.TenCounted(_world.Participant("Anna K."), 9);

        var bands = await ReadAsync();

        Assert.Equal(1, bands.Participants);
        Assert.Equal("1 participant · names in alphabetical order", bands.ParticipantsText);
    }

    [Fact]
    public async Task No_view_member_holds_a_percentage_a_result_count_or_a_streak()
    {
        Assert.Equal(["Band", "Label", "Names", "Count", "CountText"], typeof(BandView).GetProperties().Select(p => p.Name));
        Assert.Equal(["Bands", "Participants", "ParticipantsText"], typeof(CommunityBandsView).GetProperties().Select(p => p.Name));

        // Anna K. has 10 counted results, 9 Met (90%); none of these figures is in the view.
        _world.TenCounted(_world.Participant("Anna K."), 9);
        var bands = await ReadAsync();

        Assert.All(bands.Bands, band =>
        {
            Assert.All(band.Names, name => Assert.Equal("Anna K.", name));
            Assert.Equal(band.Names.Count, band.Count);
            Assert.Equal(CommunityTexts.Participants(band.Count), band.CountText);
        });
        Assert.Equal(Labels, bands.Bands.Select(band => band.Label));
    }

    [Fact]
    public async Task US2_AS11_turning_off_removes_the_participant_on_the_next_read_and_turning_on_brings_them_back()
    {
        var anna = _world.AddParticipant(CommunitySeeds.EmailOf("Anna K."), "Anna K.");
        _world.Daily(anna.AccountId!.Value, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));

        await _world.Service.SaveParticipationAsync(anna, false, null, CancellationToken.None);
        Assert.Null(await BandTextOfAsync("Anna K."));

        await _world.Service.SaveParticipationAsync(anna, true, "Anna K.", CancellationToken.None);
        Assert.Equal("90%+", await BandTextOfAsync("Anna K."));
    }

    [Fact]
    public async Task One_read_makes_one_consent_scoped_store_read_from_38_days_before_the_UTC_date_and_reads_the_clock_once()
    {
        var store = new CountingCommunityStore(_world.Community);
        var clock = new CountingClock(_world.Clock);
        var service = new CommunityService(store, _world.Catalog, _world.Accounts, clock);

        await service.GetBandsAsync(CancellationToken.None);

        Assert.Equal([new DateOnly(2026, 10, 23)], store.RecordsFrom);
        Assert.Equal(1, clock.Reads);
        Assert.Equal(0, _world.Community.ParticipationReads);
        Assert.Equal(0, _world.Community.ParticipantReads);
    }

    [Fact]
    public async Task US2_AS15_two_days_later_with_no_new_record_Anna_K_is_in_70_plus()
    {
        var anna = _world.Participant("Anna K.");
        _world.Daily(anna, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        _world.Clock.SetUtcNow(new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal("70%+", await BandTextOfAsync("Anna K."));
    }

    [Fact]
    public async Task Two_reads_of_the_same_facts_at_the_same_time_are_equal()
    {
        _world.SevenOfScenario3();

        Assert.Equal(await ReadAsync(), await ReadAsync());
    }

    /// <summary>Passes every call to the fake and keeps the first record date of each consent-scoped read.</summary>
    internal sealed class CountingCommunityStore(ICommunityStore inner) : ICommunityStore
    {
        public List<DateOnly> RecordsFrom { get; } = [];

        public Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken) =>
            inner.ReadParticipationAsync(owner, cancellationToken);

        public Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
            AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken) =>
            inner.TrySaveParticipationAsync(owner, takesPart, name, cancellationToken);

        public Task<CommunityParticipantFacts?> ReadParticipantAsync(AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken) =>
            inner.ReadParticipantAsync(owner, recordsFrom, cancellationToken);

        public Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(DateOnly recordsFrom, CancellationToken cancellationToken)
        {
            RecordsFrom.Add(recordsFrom);
            return inner.ReadParticipantsAsync(recordsFrom, cancellationToken);
        }
    }

    /// <summary>A clock that counts how often the time is read.</summary>
    internal sealed class CountingClock(TimeProvider inner) : TimeProvider
    {
        public int Reads { get; private set; }

        public override DateTimeOffset GetUtcNow()
        {
            Reads++;
            return inner.GetUtcNow();
        }
    }
}
