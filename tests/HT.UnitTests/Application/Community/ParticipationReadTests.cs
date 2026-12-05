using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T040 (FR-001, US1-AS1, AS9, US2-AS2, US2-AS14, contracts/application-api.md "GetParticipationAsync"): reading
/// one's own participation through <see cref="CommunityService.GetParticipationAsync"/> over the fakes, at Monday 30
/// November 2026, 12:00 UTC. A daily result of a date D is final from D + 2, 24:00, so at the read time 27 November and
/// earlier are final and 28 and 29 November are Pending.
/// </summary>
public sealed class ParticipationReadTests
{
    private const string NotInABandYet = "Not in a band yet: you need at least 10 finalized results in the last 30 days.";

    private readonly ParticipationWorld _world = new();

    private Task<ParticipationReadResult> ReadAsync(ActingUser user) =>
        _world.Service.GetParticipationAsync(user, CancellationToken.None);

    private async Task<ParticipationView> FoundAsync(ActingUser user)
    {
        var result = await ReadAsync(user);
        Assert.Equal(ParticipationReadOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Participation!;
    }

    [Fact]
    public async Task US1_AS1_a_new_account_does_not_take_part_and_has_no_name()
    {
        var user = _world.Add("s9-read-new@example.com");

        Assert.Equal(new ParticipationView(false, null, null, null), await FoundAsync(user));
        Assert.Equal(0, _world.Community.ParticipantReads);
    }

    [Fact]
    public async Task US1_AS9_a_former_participant_does_not_take_part_and_keeps_the_name()
    {
        var user = _world.Add("s9-read-former@example.com", participation: new CommunityParticipation(false, ParticipationWorld.NameOf("Anna K.")));

        Assert.Equal(new ParticipationView(false, "Anna K.", null, null), await FoundAsync(user));
    }

    [Fact]
    public async Task US2_AS1_a_participant_with_9_of_10_counted_results_is_in_the_90_plus_band()
    {
        var user = _world.AddParticipant("s9-read-band@example.com", "Anna K.");
        _world.AddDailyGoal(user, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));

        Assert.Equal(new ParticipationView(true, "Anna K.", ConsistencyBand.NinetyPlus, "90%+"), await FoundAsync(user));
    }

    [Fact]
    public async Task US2_AS2_a_participant_with_9_counted_results_is_not_in_a_band_yet()
    {
        var user = _world.AddParticipant("s9-read-noband@example.com", "Bohdan");
        _world.AddDailyGoal(user, Date(2026, 11, 19), Date(2026, 11, 19), Date(2026, 11, 27));

        Assert.Equal(new ParticipationView(true, "Bohdan", null, NotInABandYet), await FoundAsync(user));
    }

    [Fact]
    public async Task A_participant_with_no_goal_is_not_in_a_band_yet()
    {
        var user = _world.AddParticipant("s9-read-nogoal@example.com", "Chen W.");

        Assert.Equal(new ParticipationView(true, "Chen W.", null, NotInABandYet), await FoundAsync(user));
    }

    [Fact]
    public async Task The_record_read_starts_38_days_before_the_UTC_date_of_the_read_time()
    {
        var recording = new RecordingCommunityStore(_world.Community);
        var service = new CommunityService(recording, _world.Catalog, _world.Accounts, _world.Clock);
        var user = _world.AddParticipant("s9-read-from@example.com", "Dana");

        Assert.Equal(ParticipationReadOutcome.Found, (await service.GetParticipationAsync(user, CancellationToken.None)).Outcome);

        Assert.Equal([new DateOnly(2026, 10, 23)], recording.RecordsFrom);
    }

    [Fact]
    public async Task US1_AS12_an_administrator_is_refused_with_no_store_call()
    {
        var admin = _world.Add("s9-read-admin@example.com", Role.Administrator);

        var result = await ReadAsync(admin);

        Assert.Equal(ParticipationReadOutcome.NotForAdministrators, result.Outcome);
        Assert.Equal("Community comparison is for registered users.", result.Message);
        Assert.Null(result.Participation);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task US1_AS13_an_anonymous_visitor_is_refused_with_no_store_call()
    {
        var result = await ReadAsync(ActingUser.Anonymous);

        Assert.Equal(ParticipationReadOutcome.NotSignedIn, result.Outcome);
        Assert.Equal("You are not signed in.", result.Message);
        Assert.Null(result.Participation);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task FR_031_a_deactivated_account_is_refused_with_no_store_call()
    {
        var user = _world.AddParticipant("s11-read-deactivated@example.com", "Anna K.");
        _world.Accounts.Deactivate(user.AccountId!.Value, new DateTimeOffset(2026, 11, 29, 9, 0, 0, TimeSpan.Zero), "Spam display name x7");

        var result = await ReadAsync(user);

        Assert.Equal(ParticipationReadOutcome.Deactivated, result.Outcome);
        Assert.Equal("This account is deactivated.", result.Message);
        Assert.Null(result.Participation);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task An_account_that_is_not_stored_is_refused_with_no_store_call()
    {
        var result = await ReadAsync(ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser));

        Assert.Equal(ParticipationReadOutcome.NotSignedIn, result.Outcome);
        Assert.Equal("You are not signed in.", result.Message);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task The_store_s_null_participation_gives_not_signed_in()
    {
        var user = _world.Add("s9-read-removed@example.com");
        _world.Community.RemoveAccount(user.AccountId!.Value);

        var result = await ReadAsync(user);

        Assert.Equal(ParticipationReadOutcome.NotSignedIn, result.Outcome);
        Assert.Equal("You are not signed in.", result.Message);
        Assert.Null(result.Participation);
    }

    [Fact]
    public async Task Participation_turned_off_between_the_two_reads_gives_not_taking_part_with_the_first_read_s_name()
    {
        var user = _world.AddParticipant("s9-read-race@example.com", "Anna K.");
        _world.AddDailyGoal(user, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        _world.Community.BeforeNextParticipantRead = () =>
            _world.Community.TrySaveParticipationAsync(user.AccountId!.Value, false, null, CancellationToken.None).GetAwaiter().GetResult();

        Assert.Equal(new ParticipationView(false, "Anna K.", null, null), await FoundAsync(user));
        Assert.Equal(1, _world.Community.ParticipantReads);
    }

    [Fact]
    public async Task Reading_one_s_own_participation_reads_only_the_acting_user_s_rows_and_never_every_participant()
    {
        var other = _world.AddParticipant("s9-read-other@example.com", "Bohdan");
        _world.AddDailyGoal(other, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 26));
        var user = _world.AddParticipant("s9-read-self@example.com", "Anna K.");

        await FoundAsync(user);

        Assert.Equal(0, _world.Community.ParticipantsReads);
        Assert.Equal([user.AccountId!.Value], _world.Community.ParticipationReadOwners);
        Assert.Equal([user.AccountId!.Value], _world.Community.ParticipantReadOwners);
    }

    private void AssertNoStoreCall()
    {
        Assert.Equal(0, _world.Community.ParticipationReads);
        Assert.Equal(0, _world.Community.ParticipantReads);
        Assert.Equal(0, _world.Community.ParticipantsReads);
        Assert.Equal(0, _world.Community.ParticipationWrites);
    }

    /// <summary>Passes every call to the fake and keeps the first record date of each owner read.</summary>
    private sealed class RecordingCommunityStore(ICommunityStore inner) : ICommunityStore
    {
        public List<DateOnly> RecordsFrom { get; } = [];

        public Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken) =>
            inner.ReadParticipationAsync(owner, cancellationToken);

        public Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
            AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken) =>
            inner.TrySaveParticipationAsync(owner, takesPart, name, cancellationToken);

        public Task<CommunityParticipantFacts?> ReadParticipantAsync(AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken)
        {
            RecordsFrom.Add(recordsFrom);
            return inner.ReadParticipantAsync(owner, recordsFrom, cancellationToken);
        }

        public Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(DateOnly recordsFrom, CancellationToken cancellationToken) =>
            inner.ReadParticipantsAsync(recordsFrom, cancellationToken);
    }
}
