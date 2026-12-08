using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.Application.Operator;

/// <summary>
/// The demo data of <see cref="DemoShowcaseService.DemoEmail"/> (slice 12 FR-004 to FR-009, research R-03, ADR 0036):
/// five goals on catalog habits of the seed catalog, each accepted only when its habit is Published, starting 104 days
/// before the run date R, with their records, notes, excusals and the vacation pause relative to R. "R − k" is the date
/// k days before R; V is the Monday on or before R − 56, so the vacation V to V + 6 is one whole Monday-to-Sunday week
/// between R − 62 and R − 50; a "Yoga day" is a Monday, Wednesday or Friday. No record is on R − 1 or R. The excusals
/// and the pause are facts on past dates, which the user rules would refuse, so only this task writes them. Built as
/// <see cref="DemoPauses"/> builds demo6's goals. Pure: the data depends only on the date passed in. The smoke check
/// takes its expected goal names, public display name and band from here, so no expected text is typed twice.
/// </summary>
public static class DemoShowcase
{
    /// <summary>The reason of the excusal of "Yoga" on the first Yoga day on or after R − 90 (FR-006).</summary>
    public const string DentistReason = "Dentist appointment.";

    /// <summary>The reason of the excusal of "Yoga" on the first Yoga day on or after R − 20 (FR-006).</summary>
    public const string WorkTripReason = "Work trip.";

    /// <summary>The reason of the pause V to V + 6 on the three Build goals (FR-005).</summary>
    public const string VacationReason = "Vacation.";

    /// <summary>The note of "Yoga" on the first Yoga day on or after R − 35, which has "No" (FR-006).</summary>
    public const string BackPainNote = "Back pain.";

    /// <summary>The note of "Language practice" on R − 80, which has 10 minutes (FR-007).</summary>
    public const string TiredNote = "Tired after work.";

    /// <summary>The note of "Language practice" on R − 15, which has no record (FR-007).</summary>
    public const string ForgotNote = "Forgot, long day at work.";

    /// <summary>The week's note of "Saving money" in the week containing R − 98, which has 150 dollars (FR-008).</summary>
    public const string BonusMonthNote = "Bonus month.";

    /// <summary>The week's note of "Saving money" in the week containing R − 63, which has 60 dollars (FR-008).</summary>
    public const string CarRepairNote = "Car repair this week.";

    /// <summary>The week's note of "Alcohol" in the vacation week V, which has 3 + 3 drinks (FR-009).</summary>
    public const string VacationNote = "Vacation.";

    /// <summary>The week's note of "Alcohol" in the week containing R − 28, which has 4 drinks (FR-009).</summary>
    public const string BirthdayNote = "Friend's birthday.";

    /// <summary>The week's note of "Alcohol" in the week containing R − 14, which has 0 drinks (FR-009).</summary>
    public const string DryWeekNote = "Dry week.";

    /// <summary>The note of "Watching TV" on V, which has 0 minutes (FR-009).</summary>
    public const string NoTvNote = "No TV on vacation.";

    /// <summary>The note of "Watching TV" on R − 95, which has 120 minutes (FR-009).</summary>
    public const string FootballNote = "Football final.";

    /// <summary>The note of "Watching TV" on R − 18, which has 150 minutes (FR-009).</summary>
    public const string MovieMarathonNote = "Movie marathon.";

    private const int DaysBeforeRun = 104;
    private const int LastDayBeforeRun = 2;
    private const int VacationDaysBeforeRun = 56;
    private const int DaysPerWeek = 7;

    private const int LanguageMinutes = 15;
    private const int LanguageWeekendMinutes = 20;
    private const int LanguageShortMinutes = 10;
    private const int LanguageAlmostMinutes = 12;

    private const int Dollars = 100;
    private const int BonusDollars = 150;
    private const int CarRepairDollars = 60;
    private const int ShortDollars = 80;

    private const int Drinks = 2;
    private const int VacationDrinks = 3;
    private const int BirthdayDrinks = 4;
    private const int DryWeekDrinks = 0;
    private const int DrinkLimit = 3;

    private const int TvMinutes = 40;
    private const int TvWeekendMinutes = 60;
    private const int FootballMinutes = 120;
    private const int LateTvMinutes = 90;
    private const int MovieMarathonMinutes = 150;

    private static readonly CatalogHabitState[] Published = [CatalogHabitState.Published];

    private static readonly DayOfWeek[] EveryDay =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday,
        DayOfWeek.Saturday, DayOfWeek.Sunday,
    ];

    private static readonly DayOfWeek[] YogaDays = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday];

    private static readonly Spec Yoga = new(
        "Yoga",
        TargetOf(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.YesNo,
            ScheduleKind = ScheduleKind.FixedDays,
            Days = YogaDays.ToHashSet(),
        }));

    private static readonly Spec LanguagePractice = new(
        "Language practice",
        TargetOf(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.Duration,
            Amount = LanguageMinutes,
            DurationUnit = DurationUnit.Minutes,
            ScheduleKind = ScheduleKind.FixedDays,
            Days = EveryDay.ToHashSet(),
        }));

    private static readonly Spec SavingMoney = new(
        "Saving money",
        TargetOf(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.Count,
            Amount = Dollars,
            CountUnit = "dollars",
            ScheduleKind = ScheduleKind.Times,
            Times = 1,
            Period = SchedulePeriod.Week,
        }));

    private static readonly Spec Alcohol = new(
        "Alcohol",
        TargetOf(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Reduce,
            Measurement = Measurement.Count,
            Amount = DrinkLimit,
            CountUnit = "drinks",
            ScheduleKind = ScheduleKind.Times,
            Times = 1,
            Period = SchedulePeriod.Week,
        }));

    private static readonly Spec WatchingTv = new(
        "Watching TV",
        TargetOf(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Reduce,
            Measurement = Measurement.Duration,
            Amount = TvWeekendMinutes,
            DurationUnit = DurationUnit.Minutes,
            ScheduleKind = ScheduleKind.Times,
            Times = 1,
            Period = SchedulePeriod.Day,
        }));

    private static readonly RecordValue Yes = RecordValue.FromAnswer(YesNoAnswer.Yes);
    private static readonly RecordValue No = RecordValue.FromAnswer(YesNoAnswer.No);

    /// <summary>
    /// The names the Goals page shows for the five goals, in creation order (slice 4 FR-010, FR-004): "Yoga, 3 days a
    /// week", "Language practice, 15 min daily", "Saving money, 100 dollars, once a week", "Alcohol, at most 3 drinks,
    /// once a week" and "Watching TV, at most 60 min a day".
    /// </summary>
    public static IReadOnlyList<string> GoalNames { get; } =
    [
        .. new[] { Yoga, LanguagePractice, SavingMoney, Alcohol, WatchingTv }
            .Select(spec => spec.HabitName + ", " + GoalText.TargetText(spec.Target)),
    ];

    /// <summary>The public display name of the account, "John Doe" (OD-5, an owner exception to slice 9's "Demo …" rule).</summary>
    public static PublicDisplayName PublicName { get; } = NameOf("John Doe");

    /// <summary>The band of <see cref="PublicName"/> on the whole demo data, "90%+" (FR-012, smoke check 13).</summary>
    public static ConsistencyBand SignInBand => ConsistencyBand.NinetyPlus;

    /// <summary>
    /// The catalog habits on which the account is a contributor that FR-012 guarantees, each with the habit's band on
    /// the whole demo data: "Yoga" "90%+" (research R-04). The names are the seed catalog's.
    /// </summary>
    public static IReadOnlyList<(HabitName Habit, ConsistencyBand Band)> CommunityContributions { get; } =
        [(SeedHabitNameOf("Yoga"), ConsistencyBand.NinetyPlus)];

    /// <summary>
    /// The five goals of FR-004 for the run date <paramref name="runDate"/>, in creation order: Yoga, Language practice,
    /// Saving money, Alcohol, Watching TV.
    /// </summary>
    public static IReadOnlyList<DemoPauseGoal> For(DateOnly runDate)
    {
        var start = runDate.AddDays(-DaysBeforeRun);
        var last = runDate.AddDays(-LastDayBeforeRun);
        var vacation = MondayOnOrBefore(runDate.AddDays(-VacationDaysBeforeRun));
        var dates = new Dates(runDate, start, last, vacation, MondayOnOrAfter(start));
        return
        [
            YogaGoal(dates),
            LanguagePracticeGoal(dates),
            SavingMoneyGoal(dates),
            AlcoholGoal(dates),
            WatchingTvGoal(dates),
        ];
    }

    /// <summary>
    /// "Yes" on every Yoga day from R − 104 to R − 2, except: no record, excused with "Dentist appointment." and "Work
    /// trip.", on the first Yoga days on or after R − 90 and R − 20; no record on the first Yoga days on or after R − 75
    /// and R − 12; "No", with the note "Back pain.", on the first Yoga day on or after R − 35; nothing in the pause.
    /// </summary>
    private static DemoPauseGoal YogaGoal(Dates dates)
    {
        var dentist = FirstYogaDayOnOrAfter(dates.Before(90));
        var workTrip = FirstYogaDayOnOrAfter(dates.Before(20));
        var backPain = FirstYogaDayOnOrAfter(dates.Before(35));
        DateOnly[] missed = [dentist, workTrip, FirstYogaDayOnOrAfter(dates.Before(75)), FirstYogaDayOnOrAfter(dates.Before(12))];

        var records = dates.EveryDate()
            .Where(date => IsYogaDay(date) && !dates.IsVacation(date) && !missed.Contains(date))
            .Select(date => new DemoRecord(date, date == backPain ? No : Yes))
            .ToList();
        DemoExcusal[] excusals = [new(dentist, Reason(DentistReason)), new(workTrip, Reason(WorkTripReason))];
        var history = new DemoHistoryGoal(Yoga.GoalFrom(dates.Start), records, [Note(backPain, BackPainNote)]);
        return new DemoPauseGoal(history, excusals, [VacationPause(dates)]);
    }

    /// <summary>
    /// 20 minutes on Saturdays and Sundays and 15 on other days, from R − 104 to R − 2, except: 10 minutes, with the
    /// note "Tired after work.", on R − 80; 10 minutes on R − 40; 12 minutes on R − 9; no record on R − 70 and R − 69;
    /// no record, with the note "Forgot, long day at work.", on R − 15; nothing in the pause.
    /// </summary>
    private static DemoPauseGoal LanguagePracticeGoal(Dates dates)
    {
        var tired = dates.Before(80);
        var forgot = dates.Before(15);
        DateOnly[] missed = [dates.Before(70), dates.Before(69), forgot];

        var records = dates.EveryDate()
            .Where(date => !dates.IsVacation(date) && !missed.Contains(date))
            .Select(date => Amount(Measurement.Duration, date, LanguageMinutesOn(dates, date)))
            .ToList();
        var history = new DemoHistoryGoal(
            LanguagePractice.GoalFrom(dates.Start), records, [Note(tired, TiredNote), Note(forgot, ForgotNote)]);
        return new DemoPauseGoal(history, [], [VacationPause(dates)]);
    }

    private static int LanguageMinutesOn(Dates dates, DateOnly date)
    {
        if (date == dates.Before(80) || date == dates.Before(40))
        {
            return LanguageShortMinutes;
        }

        if (date == dates.Before(9))
        {
            return LanguageAlmostMinutes;
        }

        return IsWeekend(date) ? LanguageWeekendMinutes : LanguageMinutes;
    }

    /// <summary>
    /// 100 dollars on the Friday of every evaluated week whose Friday is on or before R − 2, except: 150, with the week's
    /// note "Bonus month.", in the week containing R − 98; 60, with the week's note "Car repair this week.", in the week
    /// containing R − 63; 80 in the week containing R − 21; no record in the week containing R − 84 and in the paused
    /// week V.
    /// </summary>
    private static DemoPauseGoal SavingMoneyGoal(Dates dates)
    {
        var bonus = MondayOnOrBefore(dates.Before(98));
        var carRepair = MondayOnOrBefore(dates.Before(63));
        var shortWeek = MondayOnOrBefore(dates.Before(21));
        var skipped = MondayOnOrBefore(dates.Before(84));

        var records = new List<DemoRecord>();
        foreach (var monday in dates.WeeksEndingOnOrBefore(DayOfWeek.Friday))
        {
            if (monday == skipped || monday == dates.Vacation)
            {
                continue;
            }

            var amount = monday == bonus ? BonusDollars
                : monday == carRepair ? CarRepairDollars
                : monday == shortWeek ? ShortDollars
                : Dollars;
            records.Add(Amount(Measurement.Count, DayOf(monday, DayOfWeek.Friday), amount));
        }

        var history = new DemoHistoryGoal(
            SavingMoney.GoalFrom(dates.Start), records, [Note(bonus, BonusMonthNote), Note(carRepair, CarRepairNote)]);
        return new DemoPauseGoal(history, [], [VacationPause(dates)]);
    }

    /// <summary>
    /// 2 drinks on the Saturday of every evaluated week whose Saturday is on or before R − 2, except: in the vacation week
    /// V, 3 on its Wednesday and 3 on its Saturday, with the week's note "Vacation."; 4, with the week's note "Friend's
    /// birthday.", in the week containing R − 28; 0, with the week's note "Dry week.", in the week containing R − 14; no
    /// record in the week containing R − 77. Not paused.
    /// </summary>
    private static DemoPauseGoal AlcoholGoal(Dates dates)
    {
        var birthday = MondayOnOrBefore(dates.Before(28));
        var dryWeek = MondayOnOrBefore(dates.Before(14));
        var skipped = MondayOnOrBefore(dates.Before(77));

        var records = new List<DemoRecord>();
        foreach (var monday in dates.WeeksEndingOnOrBefore(DayOfWeek.Saturday))
        {
            var saturday = DayOf(monday, DayOfWeek.Saturday);
            if (monday == skipped)
            {
                continue;
            }

            if (monday == dates.Vacation)
            {
                records.Add(Amount(Measurement.Count, DayOf(monday, DayOfWeek.Wednesday), VacationDrinks));
                records.Add(Amount(Measurement.Count, saturday, VacationDrinks));
                continue;
            }

            var amount = monday == birthday ? BirthdayDrinks
                : monday == dryWeek ? DryWeekDrinks
                : Drinks;
            records.Add(Amount(Measurement.Count, saturday, amount));
        }

        DemoNote[] notes = [Note(dates.Vacation, VacationNote), Note(birthday, BirthdayNote), Note(dryWeek, DryWeekNote)];
        return new DemoPauseGoal(new DemoHistoryGoal(Alcohol.GoalFrom(dates.Start), records, notes), [], []);
    }

    /// <summary>
    /// 40 minutes Monday to Friday and 60 on Saturdays and Sundays, from R − 104 to R − 2, except: 0 minutes from V to
    /// V + 6, with the note "No TV on vacation." on V; 120 minutes, with the note "Football final.", on R − 95; 90 minutes
    /// on R − 66; 150 minutes, with the note "Movie marathon.", on R − 18; no record on R − 45, R − 44 and R − 6. Not
    /// paused.
    /// </summary>
    private static DemoPauseGoal WatchingTvGoal(Dates dates)
    {
        var football = dates.Before(95);
        var movieMarathon = dates.Before(18);
        DateOnly[] missed = [dates.Before(45), dates.Before(44), dates.Before(6)];

        var records = dates.EveryDate()
            .Where(date => !missed.Contains(date))
            .Select(date => Amount(Measurement.Duration, date, TvMinutesOn(dates, date)))
            .ToList();
        DemoNote[] notes =
        [
            Note(football, FootballNote), Note(dates.Vacation, NoTvNote), Note(movieMarathon, MovieMarathonNote),
        ];
        return new DemoPauseGoal(new DemoHistoryGoal(WatchingTv.GoalFrom(dates.Start), records, notes), [], []);
    }

    private static int TvMinutesOn(Dates dates, DateOnly date)
    {
        if (dates.IsVacation(date))
        {
            return 0;
        }

        if (date == dates.Before(95))
        {
            return FootballMinutes;
        }

        if (date == dates.Before(66))
        {
            return LateTvMinutes;
        }

        if (date == dates.Before(18))
        {
            return MovieMarathonMinutes;
        }

        return IsWeekend(date) ? TvWeekendMinutes : TvMinutes;
    }

    private static DemoGoalPause VacationPause(Dates dates) =>
        new(dates.Vacation, dates.Vacation.AddDays(DaysPerWeek - 1), Reason(VacationReason));

    private static bool IsYogaDay(DateOnly date) => YogaDays.Contains(date.DayOfWeek);

    private static bool IsWeekend(DateOnly date) => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>The first Monday, Wednesday or Friday on or after <paramref name="date"/>.</summary>
    private static DateOnly FirstYogaDayOnOrAfter(DateOnly date)
    {
        var day = date;
        while (!IsYogaDay(day))
        {
            day = day.AddDays(1);
        }

        return day;
    }

    /// <summary>The Monday of the Monday-to-Sunday week that contains <paramref name="date"/>.</summary>
    private static DateOnly MondayOnOrBefore(DateOnly date) =>
        date.AddDays(-(((int)date.DayOfWeek + DaysPerWeek - (int)DayOfWeek.Monday) % DaysPerWeek));

    /// <summary>The first Monday on or after <paramref name="date"/>: the first evaluated week of a per-week goal starting then.</summary>
    private static DateOnly MondayOnOrAfter(DateOnly date)
    {
        var monday = MondayOnOrBefore(date);
        return monday == date ? date : monday.AddDays(DaysPerWeek);
    }

    /// <summary>The day <paramref name="day"/> of the week that starts on <paramref name="monday"/>.</summary>
    private static DateOnly DayOf(DateOnly monday, DayOfWeek day) =>
        monday.AddDays(((int)day + DaysPerWeek - (int)DayOfWeek.Monday) % DaysPerWeek);

    private static DemoRecord Amount(Measurement measurement, DateOnly date, int amount) =>
        RecordValue.TryCreate(measurement, null, amount, out var value, out _)
            ? new DemoRecord(date, value)
            : throw new InvalidOperationException("A demo record fails the value checks.");

    // Stryker disable once Logical : the texts are this class's non-blank constants, which TryCreate accepts with a note, so || gives the same
    private static DemoNote Note(DateOnly entryDate, string text) =>
        NoteText.TryCreate(text, out var note, out _) && note is not null
            ? new DemoNote(entryDate, note)
            : throw new InvalidOperationException("A demo note fails the note checks.");

    // Stryker disable once Logical : the texts are this class's non-blank constants, which TryCreate accepts with a reason, so || gives the same
    private static ExemptionReason Reason(string text) =>
        ExemptionReason.TryCreate(text, out var reason, out _) && reason is not null
            ? reason
            : throw new InvalidOperationException("A demo reason fails the reason checks.");

    private static PublicDisplayName NameOf(string text) =>
        PublicDisplayName.TryCreate(text, out var name, out _)
            ? name
            : throw new InvalidOperationException("A demo public display name fails the name checks.");

    private static string SeedNameOf(string habitName)
    {
        var key = HabitName.KeyOf(habitName);
        // Stryker disable once Linq : the five names are in the seed catalog exactly once, so Single gives the same habit as SingleOrDefault
        return SeedCatalog.Habits.SingleOrDefault(h => h.Definition.Name.Key == key)?.Definition.Name.Value
            ?? throw new InvalidOperationException("A demo goal names a habit that is not in the seed catalog.");
    }

    /// <summary>The name as the seed catalog spells it; a name that is not in the seed catalog is a programming error.</summary>
    private static HabitName SeedHabitNameOf(string habitName)
    {
        var key = HabitName.KeyOf(habitName);
        // Stryker disable once Linq : the name is in the seed catalog exactly once, so Single gives the same habit as SingleOrDefault
        return SeedCatalog.Habits.SingleOrDefault(h => h.Definition.Name.Key == key)?.Definition.Name
            ?? throw new InvalidOperationException("A demo goal names a habit that is not in the seed catalog.");
    }

    private static GoalTarget TargetOf(GoalTargetFields fields) =>
        GoalTarget.TryCreate(fields, out var target, out _)
            ? target
            : throw new InvalidOperationException("A demo goal fails the target checks.");

    /// <summary>
    /// The dates of one run: R, the start R − 104, the last recorded date R − 2, the vacation Monday V and the Monday of
    /// the per-week goals' first evaluated week.
    /// </summary>
    private sealed record Dates(DateOnly RunDate, DateOnly Start, DateOnly Last, DateOnly Vacation, DateOnly FirstWeek)
    {
        /// <summary>R − <paramref name="days"/>.</summary>
        public DateOnly Before(int days) => RunDate.AddDays(-days);

        public bool IsVacation(DateOnly date) => date >= Vacation && date <= Vacation.AddDays(DaysPerWeek - 1);

        /// <summary>Every date from the start to R − 2, in date order.</summary>
        public IEnumerable<DateOnly> EveryDate()
        {
            for (var date = Start; date <= Last; date = date.AddDays(1))
            {
                yield return date;
            }
        }

        /// <summary>The Monday of every evaluated week whose <paramref name="day"/> is on or before R − 2, in date order.</summary>
        public IEnumerable<DateOnly> WeeksEndingOnOrBefore(DayOfWeek day)
        {
            for (var monday = FirstWeek; DayOf(monday, day) <= Last; monday = monday.AddDays(DaysPerWeek))
            {
                yield return monday;
            }
        }
    }

    /// <summary>One goal before its start date is known: the seed catalog habit's name and the target.</summary>
    private sealed record Spec(string HabitName, GoalTarget Target)
    {
        public DemoGoal GoalFrom(DateOnly start) => DemoGoal.OnCatalogHabit(HabitName, Published, Target, null, start);

        /// <summary>The name as the seed catalog spells it; a name that is not in the seed catalog is a programming error.</summary>
        public string HabitName { get; } = SeedNameOf(HabitName);
    }
}
