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
/// FR-006, FR-013, D-2, D-3, SC-002 and research R-02 (US2-AS1, AS2, AS5, AS6, AS9, AS15): which results of one goal are
/// counted at a read time. Goals are built through their constructors, in UTC, and read at Monday 30 November 2026,
/// 12:00 (<c>2026-11-30T12:00:00Z</c>) unless a test says otherwise. A daily result of a date D ends at D + 1, 00:00
/// and is final 48 hours later, so at the read time 27 November and earlier are final and 28 and 29 November Pending.
/// </summary>
public class CountedResultsTests
{
    private static readonly DateTimeOffset ReadTime = Instants.Utc("2026-11-30T12:00:00Z");

    private static readonly HabitId Reading = new(Guid.Parse("0a1b2c3d-0000-4000-8000-0000000000a1"));

    private static readonly RecordValue Yes = RecordValue.FromAnswer(YesNoAnswer.Yes);

    private static readonly RecordValue No = RecordValue.FromAnswer(YesNoAnswer.No);

    private static Goal Daily(DateOnly start, HabitKind kind = HabitKind.Catalog, GoalEnding? ending = null) =>
        Single(PerDay(), start, kind, ending);

    private static Goal Single(GoalTarget target, DateOnly start, HabitKind kind = HabitKind.Catalog, GoalEnding? ending = null) =>
        new(new GoalId(Guid.NewGuid()), Owner, new GoalHabit(Reading, kind), start, null, new GoalAttempt(1, start) { Ending = ending },
            [SettingsFrom(target, start, NamedTimeZone.Utc)]);

    private static GoalRecord Record(DateOnly date, RecordValue value) => new(new RecordId(Guid.NewGuid()), date, value);

    /// <summary>One <paramref name="value"/> record on each date from <paramref name="first"/> to <paramref name="last"/>.</summary>
    private static List<GoalRecord> On(DateOnly first, DateOnly last, RecordValue value) =>
        [.. Enumerable.Range(0, last.DayNumber - first.DayNumber + 1).Select(i => Record(first.AddDays(i), value))];

    private static List<GoalRecord> YesOn(DateOnly first, DateOnly last) => On(first, last, Yes);

    private static void AssertCounts(IReadOnlyList<CountedResult> results, int counted, int met)
    {
        Assert.Equal(counted, results.Count);
        Assert.Equal(met, results.Count(result => result.IsMet));
    }

    [Fact]
    public void US2_AS1_a_daily_goal_from_18_November_with_Yes_on_18_to_26_has_10_counted_results_9_Met()
    {
        var results = CountedResults.Of(Daily(Date(2026, 11, 18)), YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), GoalExemptions.None, ReadTime);

        AssertCounts(results, 10, 9);
        Assert.All(results, result => Assert.Equal(Reading, result.Habit));
    }

    [Fact]
    public void US2_AS2_a_daily_goal_from_19_November_with_Yes_on_19_to_27_has_9_counted_results()
    {
        var results = CountedResults.Of(Daily(Date(2026, 11, 19)), YesOn(Date(2026, 11, 19), Date(2026, 11, 27)), GoalExemptions.None, ReadTime);

        AssertCounts(results, 9, 9);
    }

    [Fact]
    public void Records_that_reach_the_target_on_a_Pending_day_are_not_counted()
    {
        var results = CountedResults.Of(Daily(Date(2026, 11, 18)), YesOn(Date(2026, 11, 18), Date(2026, 11, 29)), GoalExemptions.None, ReadTime);

        AssertCounts(results, 10, 10);
    }

    [Fact]
    public void A_recorded_No_is_a_Failed_result_and_counts()
    {
        var records = YesOn(Date(2026, 11, 18), Date(2026, 11, 26));
        records[1] = Record(Date(2026, 11, 19), No);

        AssertCounts(CountedResults.Of(Daily(Date(2026, 11, 18)), records, GoalExemptions.None, ReadTime), 10, 8);
    }

    [Fact]
    public void US2_AS5_an_Excused_commitment_is_not_counted()
    {
        var goal = Single(OnDays(AllDays), Date(2026, 11, 18));
        var records = YesOn(Date(2026, 11, 18), Date(2026, 11, 27)).Where(record => record.Date != Date(2026, 11, 20)).ToList();
        var exemptions = new GoalExemptions([new Excusal(Date(2026, 11, 20), null)], []);

        AssertCounts(CountedResults.Of(goal, records, exemptions, ReadTime), 9, 9);
    }

    [Fact]
    public void US2_AS6_paused_days_are_not_counted_and_30_October_is_outside_the_window()
    {
        // "No" on 30 October would be a Failed result, and the paused days with no record Missed ones.
        var goal = Daily(Date(2026, 10, 30));
        List<GoalRecord> records = [Record(Date(2026, 10, 30), No), .. YesOn(Date(2026, 11, 18), Date(2026, 11, 26))];
        var exemptions = new GoalExemptions([], [new Pause(new PauseId(Guid.NewGuid()), Date(2026, 10, 31), Date(2026, 11, 17), null)]);

        AssertCounts(CountedResults.Of(goal, records, exemptions, ReadTime), 10, 9);
    }

    [Fact]
    public void Without_the_pause_the_same_goal_counts_every_final_date_in_the_window()
    {
        var goal = Daily(Date(2026, 10, 30));
        List<GoalRecord> records = [Record(Date(2026, 10, 30), No), .. YesOn(Date(2026, 11, 18), Date(2026, 11, 26))];

        // 31 October to 27 November: 28 final dates, 9 Met.
        AssertCounts(CountedResults.Of(goal, records, GoalExemptions.None, ReadTime), 28, 9);
    }

    [Fact]
    public void US2_AS8_a_goal_on_a_custom_habit_gives_none()
    {
        var goal = Daily(Date(2026, 11, 18), HabitKind.Custom);

        Assert.Empty(CountedResults.Of(goal, YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), GoalExemptions.None, ReadTime));
    }

    [Fact]
    public void A_goal_that_has_not_begun_gives_none()
    {
        var goal = Daily(Date(2026, 12, 1));

        Assert.Empty(CountedResults.Of(goal, [], GoalExemptions.None, ReadTime));
    }

    [Fact]
    public void US2_AS9_an_attempt_ended_on_Saturday_28_November_keeps_18_to_27_November()
    {
        var goal = Daily(Date(2026, 11, 18), ending: EndedOn(Date(2026, 11, 28)));

        AssertCounts(CountedResults.Of(goal, YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), GoalExemptions.None, ReadTime), 10, 9);
    }

    [Fact]
    public void US2_AS9_an_attempt_ended_on_Friday_27_November_has_9_because_27_November_belongs_to_no_attempt()
    {
        var goal = Daily(Date(2026, 11, 18), ending: EndedOn(Date(2026, 11, 27)));

        AssertCounts(CountedResults.Of(goal, YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), GoalExemptions.None, ReadTime), 9, 9);
    }

    [Fact]
    public void Two_attempts_with_a_gap_count_only_the_dates_inside_an_attempt()
    {
        // Attempt 1 from 9 November ended on 14 November (last date 13), attempt 2 from 18 November. 14 to 17 November
        // have no record and would be Missed if they counted.
        var goal = GoalOf(
            AttemptFrom(1, Date(2026, 11, 9), EndedOn(Date(2026, 11, 14)), SettingsFrom(PerDay(), Date(2026, 11, 9), NamedTimeZone.Utc)),
            AttemptFrom(2, Date(2026, 11, 18), null, SettingsFrom(PerDay(), Date(2026, 11, 18), NamedTimeZone.Utc)));
        List<GoalRecord> records = [.. YesOn(Date(2026, 11, 9), Date(2026, 11, 13)), .. YesOn(Date(2026, 11, 18), Date(2026, 11, 27))];

        AssertCounts(CountedResults.Of(goal, records, GoalExemptions.None, ReadTime), 15, 15);
    }

    [Fact]
    public void AC_071_a_settings_change_inside_the_window_judges_each_date_by_the_version_of_its_date()
    {
        // At least 10 pages a day from 18 November, at least 20 from 23 November; 15 pages on each date from 18 to 27
        // November: Met under the first version (18 to 22), Failed under the second (23 to 27).
        var start = Date(2026, 11, 18);
        var goal = new Goal(
            new GoalId(Guid.NewGuid()), Owner, new GoalHabit(Reading, HabitKind.Catalog), start, null, new GoalAttempt(1, start),
            [
                SettingsFrom(Target(CountTimes(10, "pages", 1, SchedulePeriod.Day)), start, NamedTimeZone.Utc),
                SettingsFrom(Target(CountTimes(20, "pages", 1, SchedulePeriod.Day)), Date(2026, 11, 23), NamedTimeZone.Utc),
            ]);
        var records = On(start, Date(2026, 11, 27), RecordValue.FromAmount(15));

        AssertCounts(CountedResults.Of(goal, records, GoalExemptions.None, ReadTime), 10, 5);
    }

    [Fact]
    public void US2_AS15_read_on_Wednesday_2_December_18_to_29_November_give_9_of_12()
    {
        var results = CountedResults.Of(
            Daily(Date(2026, 11, 18)), YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), GoalExemptions.None, Instants.Utc("2026-12-02T12:00:00Z"));

        AssertCounts(results, 12, 9);
    }

    [Fact]
    public void Read_at_23_59_59_of_29_November_27_November_is_Pending_and_at_midnight_it_is_final()
    {
        var goal = Daily(Date(2026, 11, 18));
        var records = YesOn(Date(2026, 11, 18), Date(2026, 11, 27));

        AssertCounts(CountedResults.Of(goal, records, GoalExemptions.None, Instants.Utc("2026-11-29T23:59:59Z")), 9, 9);
        AssertCounts(CountedResults.Of(goal, records, GoalExemptions.None, Instants.Utc("2026-11-30T00:00:00Z")), 10, 10);
    }

    [Fact]
    public void Records_outside_every_entry_are_ignored()
    {
        // Records before the start date and after the read time belong to no counted entry.
        List<GoalRecord> records = [Record(Date(2026, 11, 10), Yes), .. YesOn(Date(2026, 11, 18), Date(2026, 11, 26)), Record(Date(2026, 12, 1), Yes)];

        AssertCounts(CountedResults.Of(Daily(Date(2026, 11, 18)), records, GoalExemptions.None, ReadTime), 10, 9);
    }

    [Fact]
    public void Null_arguments_are_refused()
    {
        var goal = Daily(Date(2026, 11, 18));

        Assert.Throws<ArgumentNullException>(() => CountedResults.Of(null!, [], GoalExemptions.None, ReadTime));
        Assert.Throws<ArgumentNullException>(() => CountedResults.Of(goal, null!, GoalExemptions.None, ReadTime));
        Assert.Throws<ArgumentNullException>(() => CountedResults.Of(goal, [], null!, ReadTime));
    }
}
