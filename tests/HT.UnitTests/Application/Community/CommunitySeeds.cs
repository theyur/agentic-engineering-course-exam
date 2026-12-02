using HT.Domain.Accounts;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// The goals of slice 9 User Story 2's scenarios, seeded into a <see cref="ParticipationWorld"/>'s
/// <see cref="Fakes.FakeCommunityStore"/> (T048, T049): Domain goals in UTC with one attempt, built through their
/// constructors, with their records and exemptions. Each goal is on the catalog habit "Reading" unless a seed says
/// otherwise. Read at Monday 30 November 2026, 12:00 UTC, a daily result of 27 November and earlier is final and 28
/// and 29 November are Pending.
/// </summary>
internal static class CommunitySeeds
{
    public static readonly HabitId Reading = new(Guid.Parse("5e2b7c10-0000-4000-8000-0000000000c1"));

    public static readonly HabitId Walking = new(Guid.Parse("5e2b7c10-0000-4000-8000-0000000000c2"));

    public static readonly HabitId EveningWalk = new(Guid.Parse("5e2b7c10-0000-4000-8000-0000000000c3"));

    private static readonly RecordValue Yes = RecordValue.FromAnswer(YesNoAnswer.Yes);

    private static readonly RecordValue No = RecordValue.FromAnswer(YesNoAnswer.No);

    /// <summary>A registered user taking part under <paramref name="name"/>, with no goal yet.</summary>
    public static AccountId Participant(this ParticipationWorld world, string name) =>
        world.AddParticipant(EmailOf(name), name).AccountId!.Value;

    /// <summary>A registered user who does not take part, with no goal yet.</summary>
    public static AccountId NonParticipant(this ParticipationWorld world, string email) => world.Add(email).AccountId!.Value;

    /// <summary>
    /// A daily yes/no goal from <paramref name="start"/> with "Yes" on <paramref name="firstYes"/> to
    /// <paramref name="lastYes"/> (none when <paramref name="lastYes"/> is before <paramref name="firstYes"/>).
    /// </summary>
    public static void Daily(
        this ParticipationWorld world,
        AccountId owner,
        DateOnly start,
        DateOnly firstYes,
        DateOnly lastYes,
        HabitId? habit = null,
        HabitKind kind = HabitKind.Catalog,
        GoalEnding? ending = null,
        IReadOnlyList<GoalRecord>? moreRecords = null,
        GoalExemptions? exemptions = null)
    {
        var goal = GoalOn(owner, PerDay(), start, habit ?? Reading, kind, ending);
        world.Community.AddGoal(owner, goal, [.. YesOn(firstYes, lastYes), .. moreRecords ?? []], exemptions ?? GoalExemptions.None);
    }

    /// <summary>
    /// US2-AS3's goal: a daily goal from Wednesday 18 November with "Yes" on its first <paramref name="met"/> dates, so
    /// 18 to 27 November give 10 counted results, <paramref name="met"/> of them Met and the rest Missed.
    /// </summary>
    public static void TenCounted(this ParticipationWorld world, AccountId owner, int met) =>
        world.Daily(owner, Date(2026, 11, 18), Date(2026, 11, 18), Date(2026, 11, 18).AddDays(met - 1));

    /// <summary>US2-AS3: seven participants with 10 counted results each, Met in 9, 8, 7, 6, 5, 4 and 0 of them.</summary>
    public static IReadOnlyList<string> SevenOfScenario3(this ParticipationWorld world)
    {
        (string Name, int Met)[] seven =
            [("Met nine", 9), ("Met eight", 8), ("Met seven", 7), ("Met six", 6), ("Met five", 5), ("Met four", 4), ("Met none", 0)];
        foreach (var (name, met) in seven)
        {
            world.TenCounted(world.Participant(name), met);
        }

        return [.. seven.Select(participant => participant.Name)];
    }

    /// <summary>
    /// US2-AS5's goal: a commitment on every day of the week from 18 November, "Yes" on 18 to 27 November except Friday
    /// 20 November, which is Excused.
    /// </summary>
    public static void EveryDayWithOneExcused(this ParticipationWorld world, AccountId owner)
    {
        var goal = GoalOn(owner, OnDays(AllDays), Date(2026, 11, 18), Reading, HabitKind.Catalog, null);
        var records = YesOn(Date(2026, 11, 18), Date(2026, 11, 27)).Where(record => record.Date != Date(2026, 11, 20)).ToList();
        world.Community.AddGoal(owner, goal, records, new GoalExemptions([new Excusal(Date(2026, 11, 20), null)], []));
    }

    /// <summary>
    /// US2-AS6's goal: a daily goal from Friday 30 October, "No" on 30 October, a pause from 31 October to 17 November and
    /// "Yes" on 18 to 26 November.
    /// </summary>
    public static void PausedSince31October(this ParticipationWorld world, AccountId owner) =>
        world.Daily(
            owner,
            Date(2026, 10, 30),
            Date(2026, 11, 18),
            Date(2026, 11, 26),
            moreRecords: [Record(Date(2026, 10, 30), No)],
            exemptions: new GoalExemptions([], [new Pause(new PauseId(Guid.NewGuid()), Date(2026, 10, 31), Date(2026, 11, 17), null)]));

    public static string EmailOf(string name) =>
        "s9-bands-" + new string([.. name.Where(char.IsAsciiLetterOrDigit)]).ToLowerInvariant() + "@example.com";

    private static Goal GoalOn(AccountId owner, GoalTarget target, DateOnly start, HabitId habit, HabitKind kind, GoalEnding? ending) =>
        new(new GoalId(Guid.NewGuid()), owner, new GoalHabit(habit, kind), start, null, new GoalAttempt(1, start) { Ending = ending },
            [SettingsFrom(target, start, NamedTimeZone.Utc)]);

    private static GoalRecord Record(DateOnly date, RecordValue value) => new(new RecordId(Guid.NewGuid()), date, value);

    private static List<GoalRecord> YesOn(DateOnly first, DateOnly last) =>
        last < first ? [] : [.. Enumerable.Range(0, last.DayNumber - first.DayNumber + 1).Select(i => Record(first.AddDays(i), Yes))];
}
