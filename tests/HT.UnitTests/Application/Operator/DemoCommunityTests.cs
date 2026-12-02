using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 9 FR-031, US6-AS1 to AS4, research R-07 and R-08: the eight accounts of demo community loading with their public
/// display names, goals and "Yes" records relative to the run date R, and the community figures they give when read at
/// the run time. The run dates are the seven days of the week of Monday 23 November 2026; the run time is 10:00 UTC on
/// R, so R − 30 to R − 3 are final (each daily result of a date D is final from D + 3, 00:00) and R − 2 and R − 1 are
/// Pending. The figures are computed through <see cref="CountedResults"/> and <see cref="CommunityFigures"/>, not taken
/// from the code under test, and compared with FR-031's and with the smoke-check members.
/// </summary>
public sealed class DemoCommunityTests
{
    private static readonly DayOfWeek[] EveryDay =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday,
        DayOfWeek.Saturday, DayOfWeek.Sunday,
    ];

    /// <summary>FR-031's bands at any run time: each band with its members' public display names, in order.</summary>
    private static readonly (ConsistencyBand Band, string[] Names)[] ExpectedBands =
    [
        (ConsistencyBand.NinetyPlus, ["Demo Ada", "Demo Ben"]),
        (ConsistencyBand.SeventyPlus, ["Demo Cleo", "Demo Dan"]),
        (ConsistencyBand.FiftyPlus, ["Demo Eva"]),
        (ConsistencyBand.BelowFifty, ["Demo Finn"]),
    ];

    private static readonly Dictionary<string, HabitId> Habits =new(StringComparer.Ordinal)
    {
        ["Yoga"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000001")),
        ["Reading"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000002")),
        ["Walking"] = new HabitId(Guid.Parse("8d1c0000-0000-4000-8000-000000000003")),
    };

    /// <summary>FR-031's table: email, public display name, and for each goal its habit, its start (k of R − k) and its "Yes" dates (k of each R − k).</summary>
    private static readonly (string Email, string? Name, (string Habit, int Start, int[] YesDays)[] Goals)[] Expected =
    [
        ("demo8@example.com", "Demo Ada", [("Yoga", 30, First(28)), ("Reading", 30, First(28))]),
        ("demo9@example.com", "Demo Ben", [("Yoga", 30, First(27)), ("Reading", 30, First(25))]),
        ("demo10@example.com", "Demo Cleo", [("Yoga", 30, First(25)), ("Reading", 30, First(19))]),
        ("demo11@example.com", "Demo Dan", [("Yoga", 30, First(26)), ("Reading", 30, First(20)), ("Walking", 30, First(14))]),
        ("demo12@example.com", "Demo Eva", [("Yoga", 30, First(27)), ("Reading", 30, First(7))]),
        ("demo13@example.com", "Demo Finn", [("Reading", 30, First(10)), ("Walking", 30, First(10))]),
        ("demo14@example.com", "Demo Gia", [("Reading", 10, [10, 9, 8, 7, 6, 5, 4, 3])]),
        ("demo15@example.com", null, [("Yoga", 30, First(28)), ("Walking", 30, First(28))]),
    ];

    public static TheoryData<DateOnly, DayOfWeek> RunDates => new()
    {
        { new DateOnly(2026, 11, 23), DayOfWeek.Monday },
        { new DateOnly(2026, 11, 24), DayOfWeek.Tuesday },
        { new DateOnly(2026, 11, 25), DayOfWeek.Wednesday },
        { new DateOnly(2026, 11, 26), DayOfWeek.Thursday },
        { new DateOnly(2026, 11, 27), DayOfWeek.Friday },
        { new DateOnly(2026, 11, 28), DayOfWeek.Saturday },
        { new DateOnly(2026, 11, 29), DayOfWeek.Sunday },
    };

    [Fact]
    public void The_emails_are_demo8_to_demo15_in_order_and_FirstEmail_is_demo8()
    {
        Assert.Equal("demo8@example.com", DemoCommunity.FirstEmail);
        Assert.Equal(Expected.Select(e => e.Email), DemoCommunity.Emails);
        string[] earlier =
        [
            .. DemoDataService.DemoEmails, DemoHistoryService.DemoEmail, DemoReportService.DemoEmail, DemoPauseService.DemoEmail,
            DemoGoalChangeService.DemoEmail,
        ];
        Assert.DoesNotContain(DemoCommunity.Emails, earlier.Contains);
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_031_For_gives_the_eight_accounts_names_goals_start_dates_and_record_dates(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        Assert.True(GoalTarget.TryCreate(
            new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                Days = EveryDay.ToHashSet(),
            },
            out var target,
            out _));

        var accounts = DemoCommunity.For(runDate);

        Assert.Equal(Expected.Length, accounts.Count);
        Assert.All(Expected.Zip(accounts), pair =>
        {
            var (expected, account) = pair;
            Assert.Equal(expected.Email, account.Email);
            Assert.Equal(expected.Name, account.PublicDisplayName?.Value);
            Assert.Equal(expected.Goals.Length, account.Goals.Count);
            Assert.All(expected.Goals.Zip(account.Goals), goals =>
            {
                var (want, goal) = goals;
                Assert.Equal(want.Habit, goal.Goal.CatalogHabitName);
                Assert.Null(goal.Goal.CustomHabitPosition);
                Assert.Equal(new[] { CatalogHabitState.Published }, goal.Goal.AcceptedStates);
                Assert.Equal(target, goal.Goal.Target);
                Assert.Null(goal.Goal.OwnName);
                Assert.Equal(runDate.AddDays(-want.Start), goal.Goal.StartDate);
                Assert.Equal(want.YesDays.Select(k => runDate.AddDays(-k)), goal.Records.Select(r => r.Date));
                Assert.All(goal.Records, r => Assert.Equal(YesNoAnswer.Yes, r.Value.Answer));
                Assert.Empty(goal.Notes);
            });
        });
    }

    [Fact]
    public void Every_public_display_name_passes_the_name_checks_and_starts_with_Demo()
    {
        var names = DemoCommunity.For(new DateOnly(2026, 11, 25)).Select(a => a.PublicDisplayName).OfType<PublicDisplayName>().ToList();

        Assert.Equal(7, names.Count);
        Assert.All(names, name =>
        {
            Assert.True(PublicDisplayName.TryCreate(name.Value, out var checkedName, out _));
            Assert.Equal(name.Value, checkedName.Value);
            Assert.StartsWith("Demo ", name.Value, StringComparison.Ordinal);
        });
        Assert.Equal(names.Count, names.Distinct().Count());
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void Every_goal_passes_the_Goal_constructors_invariants(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);

        var goals = DemoCommunity.For(runDate).SelectMany(a => a.Goals).ToList();

        Assert.Equal(16, goals.Count);
        Assert.All(goals, goal => Assert.NotNull(ToGoal(goal, new AccountId(Guid.NewGuid()))));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void FR_031_read_at_the_run_time_the_figures_are_FR_031s(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var now = new DateTimeOffset(runDate.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);

        var participants = Participants(runDate, now);
        var figures = CommunityFigures.Of(participants);

        Assert.Equal(
            [
                ("Demo Ada", 56, 56), ("Demo Ben", 52, 56), ("Demo Cleo", 44, 56), ("Demo Dan", 60, 84), ("Demo Eva", 34, 56),
                ("Demo Finn", 20, 56), ("Demo Gia", 8, 8),
            ],
            participants.Select(p => (p.Name.Value, p.Results.Count(r => r.IsMet), p.Results.Count)));
        Assert.Equal(
            ExpectedBands,
            figures.Bands.Select(b => (b.Band, b.Names.Select(n => n.Value).ToArray())));
        Assert.Equal(6, figures.InABand);
        Assert.Null(CommunityFigures.BandOf(participants.Single(p => p.Name.Value == "Demo Gia")));

        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 5), figures.PerformanceOf(Habits["Yoga"]));
        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.FiftyPlus, 6), figures.PerformanceOf(Habits["Reading"]));
        Assert.Equal(CatalogHabitPerformance.Insufficient, figures.PerformanceOf(Habits["Walking"]));
    }

    [Theory]
    [MemberData(nameof(RunDates))]
    public void The_smoke_check_members_equal_the_computed_figures(DateOnly runDate, DayOfWeek day)
    {
        Assert.Equal(day, runDate.DayOfWeek);
        var now = new DateTimeOffset(runDate.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);
        var participants = Participants(runDate, now);
        var figures = CommunityFigures.Of(participants);

        Assert.Equal(
            [("Demo Ada", ConsistencyBand.NinetyPlus), ("Demo Cleo", ConsistencyBand.SeventyPlus), ("Demo Eva", ConsistencyBand.FiftyPlus), ("Demo Finn", ConsistencyBand.BelowFifty)],
            DemoCommunity.ExpectedBands.Select(e => (e.Name.Value, e.Band)));
        Assert.All(DemoCommunity.ExpectedBands, expected =>
            Assert.Contains(expected.Name, figures.Bands.Single(b => b.Band == expected.Band).Names));

        Assert.Equal(["Yoga", "Reading", "Walking"], DemoCommunity.ExpectedPerformance.Select(e => e.Habit.Value));
        Assert.All(DemoCommunity.ExpectedPerformance, expected =>
        {
            Assert.Contains(SeedCatalog.Habits, h => h.Definition.Name.Value == expected.Habit.Value && h.State == CatalogHabitState.Published);
            var performance = figures.PerformanceOf(Habits[expected.Habit.Value]);
            Assert.Equal((expected.Band, expected.Contributors), (performance.Band, performance.Contributors));
            Assert.Equal(expected.Band is not null, performance.IsSufficient);
        });

        var ada = participants.Single(p => p.Name.Value == DemoCommunity.For(runDate).Single(a => a.Email == DemoCommunity.FirstEmail).PublicDisplayName!.Value.Value);
        Assert.Equal(DemoCommunity.SignInBand, CommunityFigures.BandOf(ada));
    }

    [Fact]
    public void For_is_pure_two_calls_give_equal_data()
    {
        var runDate = new DateOnly(2026, 11, 25);

        var first = DemoCommunity.For(runDate);
        var second = DemoCommunity.For(runDate);

        Assert.Equal(
            first.Select(a => (a.Email, a.PublicDisplayName, string.Join(",", a.Goals.Select(g => $"{g.Goal.CatalogHabitName} {g.Goal.StartDate} {g.Records.Count}")))),
            second.Select(a => (a.Email, a.PublicDisplayName, string.Join(",", a.Goals.Select(g => $"{g.Goal.CatalogHabitName} {g.Goal.StartDate} {g.Records.Count}")))));
    }

    [Fact]
    public void A_participant_account_refuses_a_blank_email_and_null_goals()
    {
        Assert.Throws<ArgumentException>(() => new DemoParticipantAccount(" ", null, []));
        Assert.Throws<ArgumentNullException>(() => new DemoParticipantAccount("demo8@example.com", null, null!));
    }

    /// <summary>The k of R − k for the first <paramref name="n"/> dates from R − 30: 30, 29, … 31 − n.</summary>
    private static int[] First(int n) => [.. Enumerable.Range(0, n).Select(i => 30 - i)];

    /// <summary>Each account that takes part, with the counted results of all its goals at <paramref name="now"/>.</summary>
    private static List<CommunityParticipant> Participants(DateOnly runDate, DateTimeOffset now) =>
    [
        .. DemoCommunity.For(runDate)
            .Where(a => a.PublicDisplayName is not null)
            .Select(a =>
            {
                var owner = new AccountId(Guid.NewGuid());
                var results = a.Goals
                    .SelectMany(g => CountedResults.Of(
                        ToGoal(g, owner),
                        [.. g.Records.Select(r => new GoalRecord(new RecordId(Guid.NewGuid()), r.Date, r.Value))],
                        GoalExemptions.None,
                        now))
                    .ToList();
                return new CommunityParticipant(a.PublicDisplayName!.Value, results);
            }),
    ];

    /// <summary>The Domain goal the store would write: attempt 1 and settings version 1 from the start date, in UTC.</summary>
    private static Goal ToGoal(DemoHistoryGoal goal, AccountId owner)
    {
        var start = goal.Goal.StartDate;
        return new Goal(
            new GoalId(Guid.NewGuid()),
            owner,
            new GoalHabit(Habits[goal.Goal.CatalogHabitName!], HabitKind.Catalog),
            start,
            null,
            new GoalAttempt(GoalAttempt.First, start),
            [new GoalSettingsVersion(new GoalSettings(goal.Goal.Target, NamedTimeZone.Utc), start)]);
    }
}
