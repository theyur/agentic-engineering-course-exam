using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.Application.Operator;

/// <summary>
/// The demo data of demo community loading (slice 9 FR-031, research R-07, ADR 0029): the eight accounts
/// <c>demo8@example.com</c> to <c>demo15@example.com</c>, their public display names and their goals on seed catalog
/// habits, each accepted only when its habit is Published, with "Yes" records relative to the run date R. "R − k" is
/// the date k days before R. Every goal is a Build yes/no goal on fixed days, all seven days, with start date R − 30
/// (R − 10 for <c>demo14@example.com</c>), one attempt, no notes, no excusal and no pause; "Yes on the first n dates"
/// means a "Yes" record on each date from R − 30 to R − 31 + n. Pure: the data depends only on the date passed in. The
/// smoke check takes its expected names, bands, habits and figures from here (HP-012), so no expected text is typed
/// twice; a unit test computes them from <see cref="For"/> on every weekday.
/// </summary>
public static class DemoCommunity
{
    /// <summary>The first demo community account, which takes part as "Demo Ada" in "90%+" (smoke check part 8).</summary>
    public const string FirstEmail = "demo8@example.com";

    private const int DaysBeforeRun = 30;
    private const int GiaDaysBeforeRun = 10;
    private const int GiaLastDayBeforeRun = 3;

    private static readonly CatalogHabitState[] Published = [CatalogHabitState.Published];

    private static readonly DayOfWeek[] EveryDay =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday,
        DayOfWeek.Saturday, DayOfWeek.Sunday,
    ];

    private static readonly HabitName Yoga = SeedNameOf("Yoga");
    private static readonly HabitName Reading = SeedNameOf("Reading");
    private static readonly HabitName Walking = SeedNameOf("Walking");

    private static readonly GoalTarget YesEveryDay = TargetOf(new GoalTargetFields
    {
        BuildOrReduce = BuildOrReduce.Build,
        Measurement = Measurement.YesNo,
        ScheduleKind = ScheduleKind.FixedDays,
        Days = EveryDay.ToHashSet(),
    });

    private static readonly RecordValue Yes = RecordValue.FromAnswer(YesNoAnswer.Yes);

    /// <summary>The eight demo emails of FR-031, in creation order: <c>demo8@example.com</c> to <c>demo15@example.com</c>.</summary>
    public static IReadOnlyList<string> Emails { get; } =
    [
        FirstEmail, "demo9@example.com", "demo10@example.com", "demo11@example.com", "demo12@example.com",
        "demo13@example.com", "demo14@example.com", "demo15@example.com",
    ];

    /// <summary>
    /// One participant per band with its band (FR-031, smoke check parts 1 to 4): "Demo Ada" 90%+, "Demo Cleo" 70%+,
    /// "Demo Eva" 50%+ and "Demo Finn" Below 50%.
    /// </summary>
    public static IReadOnlyList<(PublicDisplayName Name, ConsistencyBand Band)> ExpectedBands { get; } =
    [
        (NameOf("Demo Ada"), ConsistencyBand.NinetyPlus),
        (NameOf("Demo Cleo"), ConsistencyBand.SeventyPlus),
        (NameOf("Demo Eva"), ConsistencyBand.FiftyPlus),
        (NameOf("Demo Finn"), ConsistencyBand.BelowFifty),
    ];

    /// <summary>
    /// The catalog habit performance of FR-031 (smoke check parts 5 to 7): "Yoga" 90%+ with 5 contributors, "Reading"
    /// 50%+ with 6, and "Walking" with neither (Insufficient community data). The names are the seed catalog's.
    /// </summary>
    public static IReadOnlyList<(HabitName Habit, ConsistencyBand? Band, int? Contributors)> ExpectedPerformance { get; } =
    [
        (Yoga, ConsistencyBand.NinetyPlus, 5),
        (Reading, ConsistencyBand.FiftyPlus, 6),
        (Walking, null, null),
    ];

    /// <summary>The band of <see cref="FirstEmail"/>, "Demo Ada" (smoke check part 8).</summary>
    public static ConsistencyBand SignInBand => ConsistencyBand.NinetyPlus;

    /// <summary>The eight accounts of FR-031 for the run date <paramref name="runDate"/>, in the order of <see cref="Emails"/>.</summary>
    public static IReadOnlyList<DemoParticipantAccount> For(DateOnly runDate)
    {
        var start = runDate.AddDays(-DaysBeforeRun);
        var giaStart = runDate.AddDays(-GiaDaysBeforeRun);
        return
        [
            Account(Emails[0], "Demo Ada", Goal(Yoga, start, 28), Goal(Reading, start, 28)),
            Account(Emails[1], "Demo Ben", Goal(Yoga, start, 27), Goal(Reading, start, 25)),
            Account(Emails[2], "Demo Cleo", Goal(Yoga, start, 25), Goal(Reading, start, 19)),
            Account(Emails[3], "Demo Dan", Goal(Yoga, start, 26), Goal(Reading, start, 20), Goal(Walking, start, 14)),
            Account(Emails[4], "Demo Eva", Goal(Yoga, start, 27), Goal(Reading, start, 7)),
            Account(Emails[5], "Demo Finn", Goal(Reading, start, 10), Goal(Walking, start, 10)),
            Account(Emails[6], "Demo Gia", Goal(Reading, giaStart, GiaDaysBeforeRun - GiaLastDayBeforeRun + 1)),
            new DemoParticipantAccount(Emails[7], null, [Goal(Yoga, start, 28), Goal(Walking, start, 28)]),
        ];
    }

    private static DemoParticipantAccount Account(string email, string name, params DemoHistoryGoal[] goals) =>
        new(email, NameOf(name), goals);

    /// <summary>A Build yes/no goal on all seven days from <paramref name="start"/>, with "Yes" on its first <paramref name="yesDays"/> dates.</summary>
    private static DemoHistoryGoal Goal(HabitName habit, DateOnly start, int yesDays) =>
        new(
            DemoGoal.OnCatalogHabit(habit.Value, Published, YesEveryDay, null, start),
            Enumerable.Range(0, yesDays).Select(i => new DemoRecord(start.AddDays(i), Yes)),
            []);

    private static PublicDisplayName NameOf(string text) =>
        PublicDisplayName.TryCreate(text, out var name, out _)
            ? name
            : throw new InvalidOperationException("A demo public display name fails the name checks.");

    private static GoalTarget TargetOf(GoalTargetFields fields) =>
        GoalTarget.TryCreate(fields, out var target, out _)
            ? target
            : throw new InvalidOperationException("A demo goal fails the target checks.");

    /// <summary>The name as the seed catalog spells it; a name that is not in the seed catalog is a programming error.</summary>
    private static HabitName SeedNameOf(string habitName)
    {
        var key = HabitName.KeyOf(habitName);
        // Stryker disable once Linq : the three names are in the seed catalog exactly once, so Single gives the same habit as SingleOrDefault
        return SeedCatalog.Habits.SingleOrDefault(h => h.Definition.Name.Key == key)?.Definition.Name
            ?? throw new InvalidOperationException("A demo goal names a habit that is not in the seed catalog.");
    }
}
