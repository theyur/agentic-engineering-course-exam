using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Evaluation;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Reports;
using HT.Domain.Time;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 12 FR-004 to FR-010, US1-AS2, US1-AS3, SC-002, research R-03: the five goals of <c>demo23@example.com</c> with
/// their records, notes, excusals and the vacation pause relative to the run date R ("R − k" is the date k days before
/// R; V is the Monday on or before R − 56), and the figures they give when read at the run time. The run dates are the
/// seven days of the week of Monday 14 December 2026, so every weekday of R is covered; the run time is 10:00 UTC on R.
/// The expected data is built here from the spec's offsets, not taken from the code under test, and the figures are
/// computed through the real <see cref="Evaluator"/>, <see cref="Consistency"/>, <see cref="Streaks"/> and
/// <see cref="TrendBuilder"/>, as the goal's report computes them. Part 3 (FR-012, US2-AS2, HP-004, research R-04) adds
/// John to the participants of <see cref="DemoCommunity.For"/> and computes the community figures through
/// <see cref="CountedResults"/> and <see cref="CommunityFigures"/>, as <c>DemoCommunityTests</c> does for slice 9.
/// </summary>
public sealed class DemoShowcaseTests
{
    private static readonly DateOnly Monday14December = new(2026, 12, 14);

    private static readonly DayOfWeek[] EveryDay =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday,
        DayOfWeek.Saturday, DayOfWeek.Sunday,
    ];

    private static readonly string[] HabitNames = ["Yoga", "Language practice", "Saving money", "Alcohol", "Watching TV"];

    private static readonly Dictionary<string, HabitId> Habits = new(StringComparer.Ordinal)
    {
        ["Yoga"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000001")),
        ["Reading"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000002")),
        ["Walking"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000003")),
        ["Language practice"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000004")),
        ["Saving money"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000005")),
        ["Alcohol"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000006")),
        ["Watching TV"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000007")),
    };

    public static TheoryData<DateOnly, DayOfWeek> RunDates => new()
    {
        { new DateOnly(2026, 12, 14), DayOfWeek.Monday },
        { new DateOnly(2026, 12, 15), DayOfWeek.Tuesday },
        { new DateOnly(2026, 12, 16), DayOfWeek.Wednesday },
        { new DateOnly(2026, 12, 17), DayOfWeek.Thursday },
        { new DateOnly(2026, 12, 18), DayOfWeek.Friday },
        { new DateOnly(2026, 12, 19), DayOfWeek.Saturday },
        { new DateOnly(2026, 12, 20), DayOfWeek.Sunday },
    };

    // ---- Part 1: the data (FR-004 to FR-009) ----

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_004_the_five_goals_are_on_Published_seed_habits_in_order_with_their_targets_starting_on_R_minus_104(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);

        var goals = DemoShowcase.For(runDate);

        Assert.Equal(5, goals.Count);
        Assert.Equal(HabitNames, goals.Select(g => g.History.Goal.CatalogHabitName));
        var start = runDate.AddDays(-104);
        AssertGoal(goals[0].History, start, new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
            Days = new HashSet<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday },
        });
        AssertGoal(goals[1].History, start, new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Duration, Amount = 15, DurationUnit = DurationUnit.Minutes,
            ScheduleKind = ScheduleKind.FixedDays, Days = EveryDay.ToHashSet(),
        });
        AssertGoal(goals[2].History, start, new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Count, Amount = 100, CountUnit = "dollars",
            ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Week,
        });
        AssertGoal(goals[3].History, start, new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Reduce, Measurement = Measurement.Count, Amount = 3, CountUnit = "drinks",
            ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Week,
        });
        AssertGoal(goals[4].History, start, new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Reduce, Measurement = Measurement.Duration, Amount = 60, DurationUnit = DurationUnit.Minutes,
            ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        });
    }

    [Fact]
    public void FR_004_the_goal_names_are_the_derived_names_in_creation_order()
    {
        Assert.Equal(
            [
                "Yoga, 3 days a week", "Language practice, 15 min daily", "Saving money, 100 dollars, once a week",
                "Alcohol, at most 3 drinks, once a week", "Watching TV, at most 60 min a day",
            ],
            DemoShowcase.GoalNames);
        Assert.Equal(
            DemoShowcase.For(Monday14December)
                .Select(g => g.History.Goal.CatalogHabitName + ", " + GoalText.TargetText(g.History.Goal.Target)),
            DemoShowcase.GoalNames);
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_005_FR_006_Yoga_has_Yes_on_every_Yoga_day_except_the_excused_missed_and_paused_days_and_No_with_its_note(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);
        var dentist = FirstYogaDay(runDate.AddDays(-90));
        var workTrip = FirstYogaDay(runDate.AddDays(-20));
        var backPain = FirstYogaDay(runDate.AddDays(-35));
        DateOnly[] without = [dentist, workTrip, FirstYogaDay(runDate.AddDays(-75)), FirstYogaDay(runDate.AddDays(-12))];

        var yoga = DemoShowcase.For(runDate)[0];

        List<(DateOnly, YesNoAnswer?)> expected = [];
        for (var k = 104; k >= 2; k--)
        {
            var date = runDate.AddDays(-k);
            if (IsYogaDay(date) && !InWeek(vacation, date) && !without.Contains(date))
            {
                expected.Add((date, date == backPain ? YesNoAnswer.No : YesNoAnswer.Yes));
            }
        }

        Assert.Equal(expected, yoga.History.Records.Select(r => (r.Date, r.Value.Answer)));
        Assert.All(yoga.History.Records, r => Assert.Null(r.Value.Amount));
        Assert.Single(yoga.History.Records, r => r.Value.Answer == YesNoAnswer.No);
        Assert.Equal([(backPain, "Back pain.")], yoga.History.Notes.Select(n => (n.EntryDate, n.Text.Value)));
        Assert.Equal([(dentist, "Dentist appointment."), (workTrip, "Work trip.")], yoga.Excusals.Select(e => (e.Date, e.Reason?.Value)));
        Assert.Equal([(vacation, vacation.AddDays(6), "Vacation.")], yoga.Pauses.Select(p => (p.FirstDay, p.LastDay, p.Reason?.Value)));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_005_FR_007_Language_practice_has_15_or_20_minutes_daily_except_the_short_missed_and_paused_days_with_its_notes(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);

        var language = DemoShowcase.For(runDate)[1];

        List<(DateOnly, int?)> expected = [];
        for (var k = 104; k >= 2; k--)
        {
            var date = runDate.AddDays(-k);
            if (k is 70 or 69 or 15 || InWeek(vacation, date))
            {
                continue;
            }

            var minutes = k switch
            {
                80 or 40 => 10,
                9 => 12,
                _ => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 20 : 15,
            };
            expected.Add((date, minutes));
        }

        Assert.Equal(expected, language.History.Records.Select(r => (r.Date, r.Value.Amount)));
        Assert.All(language.History.Records, r => Assert.Null(r.Value.Answer));
        Assert.Equal(
            [(runDate.AddDays(-80), "Tired after work."), (runDate.AddDays(-15), "Forgot, long day at work.")],
            language.History.Notes.Select(n => (n.EntryDate, n.Text.Value)));
        Assert.Empty(language.Excusals);
        Assert.Equal([(vacation, vacation.AddDays(6), "Vacation.")], language.Pauses.Select(p => (p.FirstDay, p.LastDay, p.Reason?.Value)));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_005_FR_008_Saving_money_has_one_Friday_record_per_evaluated_week_with_its_exceptions_and_week_notes(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);
        var bonus = MondayOf(runDate.AddDays(-98));
        var carRepair = MondayOf(runDate.AddDays(-63));

        var saving = DemoShowcase.For(runDate)[2];

        List<(DateOnly, int?)> expected = [];
        for (var monday = FirstWeek(runDate); monday.AddDays(4) <= runDate.AddDays(-2); monday = monday.AddDays(7))
        {
            if (monday == vacation || monday == MondayOf(runDate.AddDays(-84)))
            {
                continue;
            }

            var amount = monday == bonus ? 150 : monday == carRepair ? 60 : monday == MondayOf(runDate.AddDays(-21)) ? 80 : 100;
            expected.Add((monday.AddDays(4), amount));
        }

        Assert.Equal(expected, saving.History.Records.Select(r => (r.Date, r.Value.Amount)));
        Assert.All(saving.History.Records, r => Assert.Equal(DayOfWeek.Friday, r.Date.DayOfWeek));
        Assert.Equal(vacation.AddDays(-7), carRepair);
        Assert.Equal(
            [(bonus, "Bonus month."), (carRepair, "Car repair this week.")],
            saving.History.Notes.Select(n => (n.EntryDate, n.Text.Value)));
        Assert.Empty(saving.Excusals);
        Assert.Equal([(vacation, vacation.AddDays(6), "Vacation.")], saving.Pauses.Select(p => (p.FirstDay, p.LastDay, p.Reason?.Value)));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_009_Alcohol_has_2_drinks_each_Saturday_with_its_exceptions_and_week_notes_and_no_pause(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);
        var birthday = MondayOf(runDate.AddDays(-28));
        var dryWeek = MondayOf(runDate.AddDays(-14));

        var alcohol = DemoShowcase.For(runDate)[3];

        List<(DateOnly, int?)> expected = [];
        for (var monday = FirstWeek(runDate); monday.AddDays(5) <= runDate.AddDays(-2); monday = monday.AddDays(7))
        {
            if (monday == MondayOf(runDate.AddDays(-77)))
            {
                continue;
            }

            if (monday == vacation)
            {
                expected.Add((monday.AddDays(2), 3));
                expected.Add((monday.AddDays(5), 3));
                continue;
            }

            expected.Add((monday.AddDays(5), monday == birthday ? 4 : monday == dryWeek ? 0 : 2));
        }

        Assert.Equal(expected, alcohol.History.Records.Select(r => (r.Date, r.Value.Amount)));
        Assert.Equal(
            [(vacation, "Vacation."), (birthday, "Friend's birthday."), (dryWeek, "Dry week.")],
            alcohol.History.Notes.Select(n => (n.EntryDate, n.Text.Value)));
        Assert.Empty(alcohol.Excusals);
        Assert.Empty(alcohol.Pauses);
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_009_Watching_TV_has_40_or_60_minutes_daily_0_in_the_vacation_with_its_exceptions_and_notes_and_no_pause(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);

        var tv = DemoShowcase.For(runDate)[4];

        List<(DateOnly, int?)> expected = [];
        for (var k = 104; k >= 2; k--)
        {
            var date = runDate.AddDays(-k);
            if (k is 45 or 44 or 6)
            {
                continue;
            }

            var minutes = InWeek(vacation, date) ? 0
                : k switch
                {
                    95 => 120,
                    66 => 90,
                    18 => 150,
                    _ => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 60 : 40,
                };
            expected.Add((date, minutes));
        }

        Assert.Equal(expected, tv.History.Records.Select(r => (r.Date, r.Value.Amount)));
        Assert.Equal(
            [(runDate.AddDays(-95), "Football final."), (vacation, "No TV on vacation."), (runDate.AddDays(-18), "Movie marathon.")],
            tv.History.Notes.Select(n => (n.EntryDate, n.Text.Value)));
        Assert.Empty(tv.Excusals);
        Assert.Empty(tv.Pauses);
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void The_vacation_is_one_whole_week_from_a_Monday_within_R_minus_62_to_R_minus_50(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);

        var goals = DemoShowcase.For(runDate);

        var pause = goals[0].Pauses.Single();
        Assert.Equal(DayOfWeek.Monday, pause.FirstDay.DayOfWeek);
        Assert.Equal(pause.FirstDay.AddDays(6), pause.LastDay);
        Assert.InRange(pause.FirstDay, runDate.AddDays(-62), runDate.AddDays(-56));
        Assert.InRange(pause.LastDay, runDate.AddDays(-56), runDate.AddDays(-50));
        Assert.All(goals.Take(3), g => Assert.Equal((pause.FirstDay, pause.LastDay), (g.Pauses.Single().FirstDay, g.Pauses.Single().LastDay)));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void The_per_week_goals_have_one_record_per_evaluated_week_two_in_the_Alcohol_vacation_week(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var goals = DemoShowcase.For(runDate);
        var vacation = Vacation(runDate);

        foreach (var goal in goals.Skip(2).Take(2))
        {
            var perWeek = goal.History.Records.GroupBy(r => MondayOf(r.Date)).ToList();
            Assert.All(perWeek, week => Assert.True(week.Key >= FirstWeek(runDate)));
            Assert.All(perWeek, week => Assert.Equal(week.Key == vacation && goal.Pauses.Count == 0 ? 2 : 1, week.Count()));
        }
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void Every_record_note_and_exemption_is_on_or_after_the_start_before_R_minus_1_in_date_order_and_none_collide(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);

        foreach (var goal in DemoShowcase.For(runDate))
        {
            var start = goal.History.Goal.StartDate;
            Assert.All(goal.History.Records, r => Assert.InRange(r.Date, start, runDate.AddDays(-2)));
            Assert.All(goal.History.Notes, n => Assert.InRange(n.EntryDate, start, runDate.AddDays(-2)));
            Assert.All(goal.Excusals, e => Assert.InRange(e.Date, start, runDate.AddDays(-2)));
            Assert.All(goal.Pauses, p => Assert.InRange(p.FirstDay, start, p.LastDay));
            Assert.Equal(goal.History.Records.Select(r => r.Date).Order(), goal.History.Records.Select(r => r.Date));
            Assert.Equal(goal.History.Notes.Select(n => n.EntryDate).Order(), goal.History.Notes.Select(n => n.EntryDate));
            Assert.Equal(goal.History.Records.Count, goal.History.Records.Select(r => r.Date).Distinct().Count());
            Assert.Equal(goal.History.Notes.Count, goal.History.Notes.Select(n => n.EntryDate).Distinct().Count());
            Assert.Equal(goal.Excusals.Count, goal.Excusals.Select(e => e.Date).Distinct().Count());

            // An excused commitment has no record; no record or excusal lies in a pause; pauses never overlap.
            Assert.DoesNotContain(goal.Excusals, e => goal.History.Records.Any(r => r.Date == e.Date));
            Assert.DoesNotContain(goal.Pauses, p => goal.History.Records.Any(r => r.Date >= p.FirstDay && r.Date <= p.LastDay));
            Assert.DoesNotContain(goal.Pauses, p => goal.Excusals.Any(e => e.Date >= p.FirstDay && e.Date <= p.LastDay));
            Assert.DoesNotContain(goal.Pauses, p => goal.Pauses.Any(q => !ReferenceEquals(p, q) && p.FirstDay <= q.LastDay && q.FirstDay <= p.LastDay));
        }
    }

    [Fact]
    public void On_Monday_14_December_the_dates_and_record_counts_are_those_of_the_plan()
    {
        var goals = DemoShowcase.For(Monday14December);

        Assert.Equal(new DateOnly(2026, 10, 19), goals[0].Pauses.Single().FirstDay);
        Assert.Equal(new DateOnly(2026, 10, 25), goals[0].Pauses.Single().LastDay);
        Assert.Equal(new DateOnly(2026, 9, 1), goals[0].History.Goal.StartDate);
        Assert.Equal(new DateOnly(2026, 9, 2), goals[0].History.Records[0].Date);
        Assert.Equal(new DateOnly(2026, 9, 11), goals[2].History.Records[0].Date);
        Assert.Equal(new DateOnly(2026, 9, 7), MondayOf(goals[2].History.Records[0].Date));
        Assert.Equal(new DateOnly(2026, 9, 12), goals[3].History.Records[0].Date);
        Assert.Equal([37, 93, 12, 14, 100], goals.Select(g => g.History.Records.Count));
        Assert.Equal(256, goals.Sum(g => g.History.Records.Count));
        Assert.Equal(11, goals.Sum(g => g.History.Notes.Count));
        Assert.Equal(2, goals.Sum(g => g.Excusals.Count));
        Assert.Equal(3, goals.Sum(g => g.Pauses.Count));
    }

    [Fact]
    public void On_Sunday_20_December_there_are_258_records()
    {
        Assert.Equal(258, DemoShowcase.For(new DateOnly(2026, 12, 20)).Sum(g => g.History.Records.Count));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void Each_record_value_passes_the_value_checks_of_its_goals_measurement(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);

        foreach (var goal in DemoShowcase.For(runDate))
        {
            Assert.All(goal.History.Records, r =>
            {
                Assert.True(RecordValue.TryCreate(goal.History.Goal.Target.Measurement, r.Value.Answer, r.Value.Amount, out var value, out _));
                Assert.Equal(r.Value, value);
            });
        }
    }

    [Fact]
    public void Every_note_and_reason_passes_its_checks_unchanged()
    {
        var goals = DemoShowcase.For(Monday14December);
        var reasons = goals
            .SelectMany(g => g.Excusals.Select(e => e.Reason).Concat(g.Pauses.Select(p => p.Reason)))
            .OfType<ExemptionReason>()
            .ToList();
        var notes = goals.SelectMany(g => g.History.Notes).Select(n => n.Text).ToList();

        Assert.Equal(5, reasons.Count);
        Assert.All(reasons, reason =>
        {
            Assert.True(ExemptionReason.TryCreate(reason.Value, out var again, out var tooLong));
            Assert.False(tooLong);
            Assert.Equal(reason, again);
        });
        Assert.Equal(11, notes.Count);
        Assert.All(notes, note =>
        {
            Assert.True(NoteText.TryCreate(note.Value, out var again, out _));
            Assert.Equal(note.Value, again!.Value);
        });
    }

    [Fact]
    public void The_reason_and_note_texts_are_those_of_the_spec()
    {
        Assert.Equal("Dentist appointment.", DemoShowcase.DentistReason);
        Assert.Equal("Work trip.", DemoShowcase.WorkTripReason);
        Assert.Equal("Vacation.", DemoShowcase.VacationReason);
        Assert.Equal("Back pain.", DemoShowcase.BackPainNote);
        Assert.Equal("Tired after work.", DemoShowcase.TiredNote);
        Assert.Equal("Forgot, long day at work.", DemoShowcase.ForgotNote);
        Assert.Equal("Bonus month.", DemoShowcase.BonusMonthNote);
        Assert.Equal("Car repair this week.", DemoShowcase.CarRepairNote);
        Assert.Equal("Vacation.", DemoShowcase.VacationNote);
        Assert.Equal("Friend's birthday.", DemoShowcase.BirthdayNote);
        Assert.Equal("Dry week.", DemoShowcase.DryWeekNote);
        Assert.Equal("No TV on vacation.", DemoShowcase.NoTvNote);
        Assert.Equal("Football final.", DemoShowcase.FootballNote);
        Assert.Equal("Movie marathon.", DemoShowcase.MovieMarathonNote);
    }

    [Fact]
    public void For_is_pure_two_calls_give_equal_data()
    {
        var first = DemoShowcase.For(Monday14December);
        var second = DemoShowcase.For(Monday14December);

        Assert.Equal(first.Select(Describe), second.Select(Describe));
    }

    [Fact]
    public void The_public_name_band_and_community_contributions_are_those_of_the_spec()
    {
        Assert.Equal("John Doe", DemoShowcase.PublicName.Value);
        Assert.True(PublicDisplayName.TryCreate(DemoShowcase.PublicName.Value, out var name, out _));
        Assert.Equal(DemoShowcase.PublicName, name);
        Assert.Equal(ConsistencyBand.NinetyPlus, DemoShowcase.SignInBand);
        Assert.Equal([("Yoga", ConsistencyBand.NinetyPlus)], DemoShowcase.CommunityContributions.Select(c => (c.Habit.Value, c.Band)));
    }

    [Fact]
    public void The_demo_email_is_demo23_and_no_earlier_demo_task_uses_it()
    {
        Assert.Equal("demo23@example.com", DemoShowcaseService.DemoEmail);
        string[] earlier =
        [
            .. DemoDataService.DemoEmails, DemoHistoryService.DemoEmail, DemoReportService.DemoEmail, DemoPauseService.DemoEmail,
            DemoGoalChangeService.DemoEmail, .. DemoCommunity.Emails,
        ];
        Assert.DoesNotContain(DemoShowcaseService.DemoEmail, earlier);
    }

    // ---- Part 2: the figures (FR-010, SC-002, US1-AS2, US1-AS3) ----

    [Fact]
    public void FR_010_SC_002_on_Monday_14_December_at_10_00_UTC_the_figures_are_those_of_the_plan()
    {
        var now = RunTime(Monday14December);

        var evaluated = DemoShowcase.For(Monday14December).Select(g => Evaluate(g, now)).ToList();

        Assert.Equal(
            [
                ("Yoga", 92, 36, 39, 4, 13, StreakUnit.Commitments, 12),
                ("Language practice", 93, 89, 95, 6, 24, StreakUnit.Commitments, 14),
                ("Saving money", 75, 9, 12, 1, 4, StreakUnit.Weeks, 12),
                ("Alcohol", 76, 10, 13, 2, 3, StreakUnit.Weeks, 12),
                ("Watching TV", 94, 96, 102, 3, 28, StreakUnit.Days, 14),
            ],
            evaluated.Select(e => (
                e.Habit, e.Consistency.Percentage, e.Consistency.Successful, e.Consistency.Counted, e.Streaks.Current,
                e.Streaks.Longest, e.Unit, e.Trend.Bars.Count)));
        Assert.Equal(
            [TrendSpan.Week, TrendSpan.Commitment, TrendSpan.Week, TrendSpan.Week, TrendSpan.Day],
            evaluated.Select(e => e.Trend.Span));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_010_every_weekday_the_histories_together_hold_every_state_and_every_goal_has_its_figures(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var now = RunTime(runDate);

        var evaluated = DemoShowcase.For(runDate).Select(g => Evaluate(g, now)).ToList();
        var all = evaluated.SelectMany(e => e.Entries.Select(entry => (Goal: e, Entry: entry))).ToList();

        Assert.Contains(all, x => x.Entry.State == EvaluationState.Met);
        // Failed from a partial Build amount, from a "No" and from a Reduce total over the limit.
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Failed && x.Goal.Target.BuildOrReduce == BuildOrReduce.Build
            && x.Goal.Target.Measurement != Measurement.YesNo && x.Entry.Records.Any(r => r.Amount > 0));
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Failed && x.Entry.Records.Any(r => r.Answer == YesNoAnswer.No));
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Failed && x.Goal.Target.BuildOrReduce == BuildOrReduce.Reduce
            && x.Entry.Records.Sum(r => r.Amount ?? 0) > x.Goal.Target.Amount);
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Missed && x.Entry.Note is null);
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Excused && x.Entry.Reason is not null);
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Paused);
        Assert.Contains(all, x => x.Entry.State == EvaluationState.Pending);

        // Missed with a note: Language practice on R − 15.
        var forgot = evaluated[1].Entries.Single(entry => entry.Entry.FirstDate == runDate.AddDays(-15));
        Assert.Equal((EvaluationState.Missed, "Forgot, long day at work."), (forgot.State, forgot.Note));

        Assert.All(evaluated, e =>
        {
            Assert.NotNull(e.Consistency.Percentage);
            Assert.True(e.Consistency.Counted > 0);
            Assert.True(e.Streaks.Longest >= e.Streaks.Current);
            Assert.True(e.Streaks.Longest > 0);
        });
        Assert.Equal([12, 14, 12, 12, 14], evaluated.Select(e => e.Trend.Bars.Count));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void SC_002_every_weekday_a_bar_has_no_value_exactly_when_its_day_or_week_has_no_record(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var now = RunTime(runDate);

        foreach (var goal in DemoShowcase.For(runDate))
        {
            var trend = Evaluate(goal, now).Trend;
            Assert.All(trend.Bars, bar => Assert.Equal(
                goal.History.Records.Any(r => r.Date >= bar.FirstDate && r.Date <= bar.LastDate),
                bar.Value is not null));
        }
    }

    [Fact]
    public void SC_002_on_Monday_14_December_R_minus_1_and_R_have_no_value_on_the_daily_goals_and_R_minus_6_none_on_Watching_TV()
    {
        var runDate = Monday14December;
        var evaluated = DemoShowcase.For(runDate).Select(g => Evaluate(g, RunTime(runDate))).ToList();

        foreach (var trend in new[] { evaluated[1].Trend, evaluated[4].Trend })
        {
            Assert.Null(trend.Bars.Single(b => b.FirstDate == runDate).Value);
            Assert.Null(trend.Bars.Single(b => b.FirstDate == runDate.AddDays(-1)).Value);
        }

        Assert.Null(evaluated[4].Trend.Bars.Single(b => b.FirstDate == runDate.AddDays(-6)).Value);
        Assert.NotNull(evaluated[4].Trend.Bars.Single(b => b.FirstDate == runDate.AddDays(-7)).Value);
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void US1_AS3_Yoga_shows_its_excused_days_with_reasons_and_week_V_Paused_Alcohol_week_V_Failed_with_its_note_and_TV_week_V_Met(
        DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var vacation = Vacation(runDate);
        var evaluated = DemoShowcase.For(runDate).Select(g => Evaluate(g, RunTime(runDate))).ToList();

        var yoga = evaluated[0].Entries;
        Assert.Equal(
            [
                (FirstYogaDay(runDate.AddDays(-90)), "Dentist appointment."),
                (FirstYogaDay(runDate.AddDays(-20)), "Work trip."),
            ],
            yoga.Where(e => e.State == EvaluationState.Excused).Select(e => (e.Entry.FirstDate, e.Reason)));
        var yogaVacation = yoga.Where(e => InWeek(vacation, e.Entry.FirstDate)).ToList();
        Assert.Equal(3, yogaVacation.Count);
        Assert.All(yogaVacation, e => Assert.Equal(EvaluationState.Paused, e.State));
        Assert.Equal(3, yoga.Count(e => e.State == EvaluationState.Paused));

        var alcoholWeek = evaluated[3].Entries.Single(e => e.Entry.FirstDate == vacation);
        Assert.Equal((EvaluationState.Failed, "Vacation.", 6), (alcoholWeek.State, alcoholWeek.Note, alcoholWeek.Records.Sum(r => r.Amount ?? 0)));

        var tvVacation = evaluated[4].Entries.Where(e => InWeek(vacation, e.Entry.FirstDate)).ToList();
        Assert.Equal(7, tvVacation.Count);
        Assert.All(tvVacation, e => Assert.Equal(EvaluationState.Met, e.State));
        Assert.Equal("No TV on vacation.", tvVacation[0].Note);

        foreach (var paused in evaluated.Take(3))
        {
            Assert.All(paused.Entries.Where(e => e.Entry.FirstDate <= vacation.AddDays(6) && e.Entry.LastDate >= vacation), e =>
                Assert.Equal(EvaluationState.Paused, e.State));
        }
    }

    // ---- Part 3: the community (FR-012, US2-AS2, HP-004) ----

    [Fact]
    public void FR_012_on_Monday_14_December_John_has_68_of_75_counted_results_in_90_plus()
    {
        var now = RunTime(Monday14December);

        var john = John(Monday14December, now);

        Assert.Equal((68, 75), (john.Results.Count(r => r.IsMet), john.Results.Count));
        Assert.Equal(
            [("Yoga", 10, 11), ("Language practice", 26, 28), ("Saving money", 3, 4), ("Alcohol", 3, 4), ("Watching TV", 26, 28)],
            HabitNames.Select(name =>
            {
                var onHabit = john.Results.Where(r => r.Habit == Habits[name]).ToList();
                return (name, onHabit.Count(r => r.IsMet), onHabit.Count);
            }));
        Assert.Equal(ConsistencyBand.NinetyPlus, CommunityFigures.BandOf(john));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_012_US2_AS2_with_John_the_bands_and_the_performance_are_those_of_the_spec(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var now = RunTime(runDate);
        var slice9 = Slice9Participants(runDate, now);
        var john = John(runDate, now);

        var alone = CommunityFigures.Of(slice9);
        var figures = CommunityFigures.Of([.. slice9, john]);

        // John qualifies and is in "90%+", the band of DemoShowcase.SignInBand.
        Assert.True(john.Results.Count >= 10);
        Assert.Equal(ConsistencyBand.NinetyPlus, CommunityFigures.BandOf(john));
        Assert.Equal(DemoShowcase.SignInBand, CommunityFigures.BandOf(john));
        Assert.Contains(DemoShowcase.PublicName, figures.Bands.Single(b => b.Band == ConsistencyBand.NinetyPlus).Names);

        // Every slice 9 participant keeps its band.
        Assert.All(slice9, p => Assert.Equal(CommunityFigures.BandOf(p), BandIn(figures, p.Name)));
        Assert.All(DemoCommunity.ExpectedBands, expected => Assert.Equal(expected.Band, BandIn(figures, expected.Name)));
        Assert.Equal(alone.InABand + 1, figures.InABand);

        // "Yoga" "90%+" with 6 contributors; "Reading" and "Walking" as slice 9; the four other showcase habits insufficient.
        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 6), figures.PerformanceOf(Habits["Yoga"]));
        Assert.Equal(alone.PerformanceOf(Habits["Reading"]), figures.PerformanceOf(Habits["Reading"]));
        Assert.Equal(alone.PerformanceOf(Habits["Walking"]), figures.PerformanceOf(Habits["Walking"]));
        Assert.All(HabitNames.Skip(1), name =>
        {
            Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Habits[name]));
            Assert.True(Contributors([.. slice9, john], Habits[name]) < 5);
        });

        // The smoke check's expectation equals the computed performance on the whole demo data.
        Assert.All(DemoCommunityExpectations.WholeDemoDataPerformance, expected =>
        {
            var performance = figures.PerformanceOf(Habits[expected.Habit.Value]);
            Assert.Equal((expected.Band, expected.Contributors), (performance.Band, performance.Contributors));
            Assert.Equal(expected.Band is not null, performance.IsSufficient);
        });
        Assert.All(DemoShowcase.CommunityContributions, c => Assert.Equal(c.Band, figures.PerformanceOf(Habits[c.Habit.Value]).Band));
    }

    [Fact]
    public void WholeDemoDataPerformance_differs_from_slice_9s_expected_performance_only_in_the_Yoga_row()
    {
        var whole = DemoCommunityExpectations.WholeDemoDataPerformance;
        var slice9 = DemoCommunity.ExpectedPerformance;

        Assert.Equal(slice9.Select(r => r.Habit), whole.Select(r => r.Habit));
        Assert.Equal(
            [("Yoga", (ConsistencyBand?)ConsistencyBand.NinetyPlus, (int?)6), ("Reading", ConsistencyBand.FiftyPlus, 6), ("Walking", null, null)],
            whole.Select(r => (r.Habit.Value, r.Band, r.Contributors)));
        Assert.Equal(
            ["Yoga"],
            whole.Zip(slice9).Where(pair => pair.First != pair.Second).Select(pair => pair.First.Habit.Value));
    }

    private static ConsistencyBand? BandIn(CommunityFigures figures, PublicDisplayName name) =>
        figures.Bands.SingleOrDefault(b => b.Names.Contains(name))?.Band;

    /// <summary>The qualified participants with at least one counted result on <paramref name="habit"/>.</summary>
    private static int Contributors(IReadOnlyList<CommunityParticipant> participants, HabitId habit) =>
        participants.Count(p => CommunityFigures.BandOf(p) is not null && p.Results.Any(r => r.Habit == habit));

    /// <summary>John Doe with the counted results of the five showcase goals, each with its excusals and pause, at <paramref name="now"/>.</summary>
    private static CommunityParticipant John(DateOnly runDate, DateTimeOffset now) =>
        new(
            DemoShowcase.PublicName,
            [.. DemoShowcase.For(runDate).SelectMany(g => CountedResults.Of(ToGoal(g.History), GoalRecords(g.History), ExemptionsOf(g), now))]);

    /// <summary>Each slice 9 account that takes part, with the counted results of all its goals at <paramref name="now"/>.</summary>
    private static List<CommunityParticipant> Slice9Participants(DateOnly runDate, DateTimeOffset now) =>
    [
        .. DemoCommunity.For(runDate)
            .Where(a => a.PublicDisplayName is not null)
            .Select(a => new CommunityParticipant(
                a.PublicDisplayName!.Value,
                [.. a.Goals.SelectMany(g => CountedResults.Of(ToGoal(g), GoalRecords(g), GoalExemptions.None, now))])),
    ];

    private static List<GoalRecord> GoalRecords(DemoHistoryGoal goal) =>
        [.. goal.Records.Select(r => new GoalRecord(new RecordId(Guid.NewGuid()), r.Date, r.Value))];

    // ---- Helpers ----

    private static DateTimeOffset RunTime(DateOnly runDate) => new(runDate.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);

    private static bool IsYogaDay(DateOnly date) => date.DayOfWeek is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday;

    private static DateOnly FirstYogaDay(DateOnly date)
    {
        while (!IsYogaDay(date))
        {
            date = date.AddDays(1);
        }

        return date;
    }

    private static DateOnly MondayOf(DateOnly date)
    {
        while (date.DayOfWeek != DayOfWeek.Monday)
        {
            date = date.AddDays(-1);
        }

        return date;
    }

    /// <summary>V: the Monday on or before R − 56.</summary>
    private static DateOnly Vacation(DateOnly runDate) => MondayOf(runDate.AddDays(-56));

    /// <summary>The per-week goals' first evaluated week: the first Monday on or after R − 104.</summary>
    private static DateOnly FirstWeek(DateOnly runDate)
    {
        var date = runDate.AddDays(-104);
        while (date.DayOfWeek != DayOfWeek.Monday)
        {
            date = date.AddDays(1);
        }

        return date;
    }

    private static bool InWeek(DateOnly monday, DateOnly date) => date >= monday && date <= monday.AddDays(6);

    private static string Describe(DemoPauseGoal goal) =>
        $"{goal.History.Goal.CatalogHabitName} {goal.History.Goal.StartDate} "
        + string.Join(",", goal.History.Records.Select(r => $"{r.Date}={r.Value.Answer}{r.Value.Amount}")) + " "
        + string.Join(",", goal.History.Notes.Select(n => $"{n.EntryDate}={n.Text.Value}")) + " "
        + string.Join(",", goal.Excusals.Select(e => $"{e.Date}={e.Reason?.Value}")) + " "
        + string.Join(",", goal.Pauses.Select(p => $"{p.FirstDay}-{p.LastDay}={p.Reason?.Value}"));

    private static void AssertGoal(DemoHistoryGoal goal, DateOnly start, GoalTargetFields fields)
    {
        Assert.True(GoalTarget.TryCreate(fields, out var target, out _));
        Assert.Contains(SeedCatalog.Habits, h => h.Definition.Name.Value == goal.Goal.CatalogHabitName && h.State == CatalogHabitState.Published);
        Assert.Null(goal.Goal.CustomHabitPosition);
        Assert.Equal(new[] { CatalogHabitState.Published }, goal.Goal.AcceptedStates);
        Assert.Equal(target, goal.Goal.Target);
        Assert.Null(goal.Goal.OwnName);
        Assert.Equal(start, goal.Goal.StartDate);
    }

    /// <summary>
    /// The goal as the report evaluates it at <paramref name="now"/>, as <c>GoalEvaluation</c> does: every entry of
    /// attempt 1 through the goal's current date, each with the target of its version, its records, its note and its
    /// exemption from the goal's <see cref="GoalExemptions"/>; consistency and streaks over the entries' states; the trend
    /// from the begun entries and, for a commitment-based yes/no goal, the current week's later commitments.
    /// </summary>
    private static Evaluated Evaluate(DemoPauseGoal demo, DateTimeOffset now)
    {
        var goal = ToGoal(demo.History);
        var exemptions = ExemptionsOf(demo);
        var latest = demo.History.Goal.Target;
        var current = GoalTimeline.CurrentDate(goal, now)!.Value;
        var notes = demo.History.Notes.ToDictionary(n => n.EntryDate, n => n.Text.Value);

        var entries = new List<EvaluatedEntry>();
        var begun = new List<(CalendarEntry Entry, GoalTarget Target, IReadOnlyList<RecordValue> Records, EvaluationState? Exemption)>();
        foreach (var entry in GoalTimeline.EntriesThrough(goal, current))
        {
            var target = GoalTimeline.VersionOf(goal, entry.FirstDate).Settings.Target;
            var records = demo.History.Records
                .Where(r => r.Date >= entry.FirstDate && r.Date <= entry.LastDate)
                .Select(r => r.Value)
                .ToList();
            var exemption = exemptions.ExemptionOf(entry, target.ScheduleKindOf);
            var state = Evaluator.Evaluate(target, entry.Starts, entry.Ends, records, now, exemption).State;
            var reason = state == EvaluationState.Excused ? exemptions.ExcusalOf(entry.Key)?.Reason?.Value : null;
            entries.Add(new EvaluatedEntry(entry, state, records, notes.GetValueOrDefault(entry.Key), reason));
            if (entry.Starts <= now)
            {
                begun.Add((entry, target, records, state is EvaluationState.Excused or EvaluationState.Paused ? state : null));
            }
        }

        IReadOnlyList<CalendarEntry> upcoming = [];
        if (latest.ScheduleKindOf == GoalScheduleKind.CommitmentBased && latest.Measurement == Measurement.YesNo
            && current.DayOfWeek != DayOfWeek.Sunday
            && GoalTimeline.TryEntries(goal, current.AddDays(1), current.AddDays(7 - (int)current.DayOfWeek), out var later))
        {
            upcoming = later;
        }

        var states = entries.Select(e => e.State).ToList();
        return new Evaluated(
            demo.History.Goal.CatalogHabitName!,
            latest,
            entries,
            Consistency.Of(states),
            Streaks.Of(states),
            StreakUnits.Of(latest),
            TrendBuilder.Of(latest, begun, upcoming, exemptions));
    }

    private static GoalExemptions ExemptionsOf(DemoPauseGoal demo) =>
        new(
            demo.Excusals.Select(e => new Excusal(e.Date, e.Reason)),
            demo.Pauses.Select(p => new Pause(new PauseId(Guid.NewGuid()), p.FirstDay, p.LastDay, p.Reason)));

    /// <summary>The Domain goal the store would write: attempt 1 and settings version 1 from the start date, in UTC.</summary>
    private static Goal ToGoal(DemoHistoryGoal goal)
    {
        var start = goal.Goal.StartDate;
        return new Goal(
            new GoalId(Guid.NewGuid()),
            new AccountId(Guid.NewGuid()),
            new GoalHabit(Habits[goal.Goal.CatalogHabitName!], HabitKind.Catalog),
            start,
            null,
            new GoalAttempt(GoalAttempt.First, start),
            [new GoalSettingsVersion(new GoalSettings(goal.Goal.Target, NamedTimeZone.Utc), start)]);
    }

    private sealed record EvaluatedEntry(
        CalendarEntry Entry, EvaluationState State, IReadOnlyList<RecordValue> Records, string? Note, string? Reason);

    private sealed record Evaluated(
        string Habit,
        GoalTarget Target,
        IReadOnlyList<EvaluatedEntry> Entries,
        Consistency Consistency,
        Streaks Streaks,
        StreakUnit Unit,
        Trend Trend);
}
