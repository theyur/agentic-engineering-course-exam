using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// One unit test's own world for the participation use cases (slice 9 T039, T040): a <see cref="CommunityService"/> over
/// a <see cref="FakeAccountStore"/>, a <see cref="FakeCommunityStore"/>, a <see cref="FakeCatalogHabitStore"/> and a
/// <see cref="FakeTimeProvider"/> at the spec's read time, Monday 30 November 2026, 12:00 UTC. Accounts are added to both
/// the account store and the community store, so the access checks find them and the store holds their participation.
/// </summary>
internal sealed class ParticipationWorld
{
    /// <summary>The spec's read time (spec "What acceptance tests can reach").</summary>
    public static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private static readonly HabitId Reading = new(Guid.Parse("7c1e2a40-0000-4000-8000-0000000000b1"));

    public ParticipationWorld()
    {
        Clock = new FakeTimeProvider(ReadTime);
        Service = new CommunityService(Community, Catalog, Accounts, Clock);
    }

    public FakeAccountStore Accounts { get; } = new();

    public FakeCommunityStore Community { get; } = new();

    public FakeCatalogHabitStore Catalog { get; } = new();

    public FakeTimeProvider Clock { get; }

    public CommunityService Service { get; }

    /// <summary>A stored account with its role and its stored participation, as the acting user it signs in as.</summary>
    public ActingUser Add(string email, Role role = Role.RegisteredUser, CommunityParticipation? participation = null)
    {
        var account = Accounts.Add(email, "correct horse battery", role);
        Community.AddAccount(account.Id, role, participation ?? CommunityParticipation.None);
        return ActingUser.ForAccount(account.Id, role);
    }

    /// <summary>A stored registered user taking part under <paramref name="name"/>.</summary>
    public ActingUser AddParticipant(string email, string name) =>
        Add(email, participation: new CommunityParticipation(true, NameOf(name)));

    public static PublicDisplayName NameOf(string text) =>
        PublicDisplayName.TryCreate(text, out var name, out _) ? name : throw new ArgumentException("Not a valid name.", nameof(text));

    /// <summary>
    /// Seeds a daily yes/no goal on a catalog habit (UTC) from <paramref name="start"/>, with "Yes" recorded on each date
    /// from <paramref name="firstYes"/> to <paramref name="lastYes"/>.
    /// </summary>
    public void AddDailyGoal(ActingUser user, DateOnly start, DateOnly firstYes, DateOnly lastYes)
    {
        var owner = user.AccountId!.Value;
        var goal = new Goal(new GoalId(Guid.NewGuid()), owner, new GoalHabit(Reading, HabitKind.Catalog), start, null,
            new GoalAttempt(1, start), [SettingsFrom(PerDay(), start, NamedTimeZone.Utc)]);
        var yes = RecordValue.FromAnswer(YesNoAnswer.Yes);
        var records = Enumerable.Range(0, lastYes.DayNumber - firstYes.DayNumber + 1)
            .Select(i => new GoalRecord(new RecordId(Guid.NewGuid()), firstYes.AddDays(i), yes))
            .ToList();
        Community.AddGoal(owner, goal, records, GoalExemptions.None);
    }
}
