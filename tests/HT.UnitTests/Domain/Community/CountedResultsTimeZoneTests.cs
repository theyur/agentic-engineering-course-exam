using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.UnitTests.Domain.Time;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Domain.Community;

/// <summary>
/// FR-006, D-3, AC-036 and plan "Risks": each goal's window is placed on its own timeline, and a per-week result by its
/// Sunday. Every record a case uses lies on or after <see cref="Rolling30DayWindow.RecordsFrom"/> of the UTC date of the
/// read, as the store's read gives them.
/// </summary>
public class CountedResultsTimeZoneTests
{
    private static readonly DateTimeOffset ReadTime = Instants.Utc("2026-11-30T12:00:00Z");

    private static readonly HabitId Yoga = new(Guid.Parse("0a1b2c3d-0000-4000-8000-0000000000b2"));

    private static readonly NamedTimeZone Auckland = Zone("Pacific/Auckland");

    /// <summary>UTC−10 all year, with no clock change.</summary>
    private static readonly NamedTimeZone Honolulu = Zone("Pacific/Honolulu");

    private static readonly RecordValue Yes = RecordValue.FromAnswer(YesNoAnswer.Yes);

    private static Goal Single(GoalTarget target, DateOnly start, NamedTimeZone zone) =>
        new(new GoalId(Guid.NewGuid()), Owner, new GoalHabit(Yoga, HabitKind.Catalog), start, null, new GoalAttempt(1, start),
            [SettingsFrom(target, start, zone)]);

    private static List<GoalRecord> YesOn(params DateOnly[] dates) =>
        [.. dates.Select(date => new GoalRecord(new RecordId(Guid.NewGuid()), date, Yes))];

    private static DateOnly[] Dates(DateOnly first, DateOnly last) =>
        [.. Enumerable.Range(0, last.DayNumber - first.DayNumber + 1).Select(first.AddDays)];

    /// <summary>The counted results, after checking that the store's record read would have given every record.</summary>
    private static IReadOnlyList<CountedResult> Read(Goal goal, List<GoalRecord> records, DateTimeOffset now)
    {
        var from = Rolling30DayWindow.RecordsFrom(DateOnly.FromDateTime(now.UtcDateTime));
        Assert.All(records, record => Assert.True(record.Date >= from));
        return CountedResults.Of(goal, records, GoalExemptions.None, now);
    }

    private static void AssertCounts(IReadOnlyList<CountedResult> results, int counted, int met)
    {
        Assert.Equal(counted, results.Count);
        Assert.Equal(met, results.Count(result => result.IsMet));
        Assert.All(results, result => Assert.Equal(Yoga, result.Habit));
    }

    [Fact]
    public void AC_036_a_goal_in_Pacific_Auckland_is_placed_on_its_own_timeline()
    {
        // UTC+13 in November: at the read time it is Tuesday 1 December, 01:00 there, so the window is 1 to 30
        // November. A local date D ends at D 11:00 UTC and is final at D + 2, 11:00 UTC, so 18 to 28 November are final
        // (in UTC it would be 18 to 27); 28 November has no record and is Missed.
        var goal = Single(PerDay(), Date(2026, 11, 18), Auckland);

        Assert.Equal(Date(2026, 12, 1), GoalTimeline.CurrentDate(goal, ReadTime));
        Assert.Equal(new Rolling30DayWindow(Date(2026, 11, 1), Date(2026, 11, 30)), Rolling30DayWindow.Of(Date(2026, 12, 1)));
        AssertCounts(Read(goal, YesOn(Dates(Date(2026, 11, 18), Date(2026, 11, 27))), ReadTime), 11, 10);
    }

    [Fact]
    public void A_goal_10_hours_behind_UTC_has_Sunday_29_November_until_10_00_UTC_and_Monday_30_November_from_then()
    {
        // A local date D ends at D + 1, 10:00 UTC and is final at D + 3, 10:00 UTC.
        var goal = Single(PerDay(), Date(2026, 11, 18), Honolulu);
        var records = YesOn(Dates(Date(2026, 11, 18), Date(2026, 11, 26)));
        var before = Instants.Utc("2026-11-30T09:59:59Z");
        var at = Instants.Utc("2026-11-30T10:00:00Z");

        Assert.Equal(Date(2026, 11, 29), GoalTimeline.CurrentDate(goal, before));
        Assert.Equal(Date(2026, 11, 30), GoalTimeline.CurrentDate(goal, at));
        Assert.Equal(Date(2026, 11, 30), GoalTimeline.CurrentDate(goal, ReadTime));
        AssertCounts(Read(goal, records, before), 9, 9);
        AssertCounts(Read(goal, records, at), 10, 9);
    }

    /// <summary>
    /// Three times a week in UTC from Monday 19 October, with three "Yes" records in the week of 26 October to 1 November
    /// and none after, so that week is the only Met one and the others are Missed.
    /// </summary>
    private static (Goal Goal, List<GoalRecord> Records) WeeklyFrom19October() =>
        (Single(PerWeek(), Date(2026, 10, 19), NamedTimeZone.Utc), YesOn(Date(2026, 10, 26), Date(2026, 10, 27), Date(2026, 10, 28)));

    [Fact]
    public void A_week_whose_Sunday_is_the_first_date_of_the_window_counts_though_its_Monday_is_before_it()
    {
        // Read on Tuesday 1 December at 12:00: the window is 1 to 30 November. The weeks ending 1, 8, 15 and 22
        // November are final; the week ending 29 November is Pending until 2 December, 00:00.
        var (goal, records) = WeeklyFrom19October();

        AssertCounts(Read(goal, records, Instants.Utc("2026-12-01T12:00:00Z")), 4, 1);
    }

    [Fact]
    public void A_week_whose_Sunday_is_the_day_before_the_window_does_not_count()
    {
        // Read on Wednesday 2 December at 12:00: the window is 2 November to 1 December. The week ending 1 November is
        // outside it; the week ending 29 November is now final and Missed.
        var (goal, records) = WeeklyFrom19October();

        AssertCounts(Read(goal, records, Instants.Utc("2026-12-02T12:00:00Z")), 4, 0);
    }

    [Fact]
    public void A_week_whose_Monday_is_before_the_window_and_whose_Sunday_is_in_it_counts_with_its_records_before_the_window()
    {
        // Read on Thursday 3 December at 12:00: the window is 3 November to 2 December. The week of 2 to 8 November
        // counts, Met by its records of 2, 3 and 4 November, one of them before the window.
        var goal = Single(PerWeek(), Date(2026, 10, 19), NamedTimeZone.Utc);
        var records = YesOn(Date(2026, 11, 2), Date(2026, 11, 3), Date(2026, 11, 4));

        AssertCounts(Read(goal, records, Instants.Utc("2026-12-03T12:00:00Z")), 4, 1);
    }
}
