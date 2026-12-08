using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Operator;

/// <summary>
/// Slice 12 US1-AS1, US1-AS3, US3-AS2, US3-AS3, FR-001 to FR-004, FR-010, SC-004, HP-005 and research R-01 on SQL
/// Server: demo showcase loading, run on its own after the seed catalog, creates <c>demo23@example.com</c> taking part as
/// "John Doe" with the goals, records, notes, excusals and pause of FR-004 to FR-009 in one transaction, and
/// <c>demo23</c>'s goals read through the existing use cases at the run time give the plan's figures and every FR-010
/// state; run after every earlier startup task (US2-AS1, US2-AS2, FR-012, SC-003), the anonymous community views show
/// "John Doe" in "90%+" and "Yoga" in "90%+" with 6 contributors. Each test resets <c>HT-IT-SEED</c> with <see cref="HtDatabase.ResetAsync"/> and builds its own provider with
/// its own <see cref="FakeTimeProvider"/>, so <see cref="SeedDatabaseFixture.Clock"/> is never set or moved. The default
/// zone is UTC, so the run date R is the UTC date of the run time. The names this class creates itself have the prefix
/// "It Ds" or "it-ds-".
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class DemoShowcaseLoadingTests(SeedDatabaseFixture database)
{
    private const string DemoPassword = "example2026";
    private const string Demo23 = "demo23@example.com";

    /// <summary>Monday 14 December 2026, 10:00 UTC, the run time of the tests that do not vary the weekday.</summary>
    private static readonly DateTimeOffset Monday = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    /// <summary>The seed catalog habits of the five goals, in FR-004's order, with the category and intent the seed catalog gives them.</summary>
    private static readonly (string Name, Category Category, Intent Intent)[] ShowcaseHabits =
    [
        ("Yoga", Category.Body, Intent.Build),
        ("Language practice", Category.Mind, Intent.Build),
        ("Saving money", Category.Money, Intent.Build),
        ("Alcohol", Category.Health, Intent.Reduce),
        ("Watching TV", Category.Other, Intent.Reduce),
    ];

    private static CancellationToken None => CancellationToken.None;

    /// <summary>The seven weekdays of the week of Monday 14 December 2026, at 10:00 UTC.</summary>
    public static TheoryData<DateTimeOffset, DayOfWeek> RunTimes => new()
    {
        { new DateTimeOffset(2026, 12, 14, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Monday },
        { new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Tuesday },
        { new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Wednesday },
        { new DateTimeOffset(2026, 12, 17, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Thursday },
        { new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Friday },
        { new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Saturday },
        { new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Sunday },
    };

    [Fact]
    public async Task US1_AS1_FR_002_demo23_is_created_with_its_settings_participation_goals_and_the_plans_figures()
    {
        await using var services = await ResetAndBuildAsync(Monday);
        await LoadSeedCatalogAsync(services);

        var result = await LoadAsync(services);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        AssertCreated(Assert.Single(result.Accounts));

        await using (var scope = services.CreateAsyncScope())
        {
            Assert.True(Email.TryParse(Demo23, out var email));
            var stored = await scope.ServiceProvider.GetRequiredService<IAccountStore>().FindByEmailAsync(email, None);
            Assert.NotNull(stored);
            Assert.Equal(Role.RegisteredUser, stored.Role);
            Assert.Null(stored.Name);
            Assert.Equal("UTC", stored.StoredTimeZone);
            Assert.Equal(Monday, stored.CreatedAt);
        }

        Assert.Equal(0, await CountForDemo23Async("CustomHabits", "OwnerId"));
        var demo23 = await SignInAsync(services, Demo23);
        var participation = await ParticipationAsync(services, demo23);
        Assert.Equal((true, "John Doe"), (participation.TakesPart, participation.PublicDisplayName));

        var overview = await OverviewAsync(services, demo23);
        Assert.Equal(DemoShowcase.GoalNames.Order(StringComparer.Ordinal), overview.Goals.Select(g => g.Item.Name).Order(StringComparer.Ordinal));
        var goals = overview.Goals.ToDictionary(g => g.Item.Name, g => g.Item.Id, StringComparer.Ordinal);

        // The plan's "Expected figures" for R = 2026-12-14, read during R.
        (string Consistency, string Current, string Longest, int Bars)[] expected =
        [
            ("92% (36 of 39)", "4 commitments", "13 commitments", 12),
            ("93% (89 of 95)", "6 commitments", "24 commitments", 14),
            ("75% (9 of 12)", "1 week", "4 weeks", 12),
            ("76% (10 of 13)", "2 weeks", "3 weeks", 12),
            ("94% (96 of 102)", "3 days", "28 days", 14),
        ];
        var reports = new List<(string, string, string, int)>();
        foreach (var name in DemoShowcase.GoalNames)
        {
            var report = await ReportAsync(services, demo23, goals[name]);
            reports.Add((report.Stats.ConsistencyText, report.Stats.CurrentStreakText, report.Stats.LongestStreakText, report.Trend.Bars.Count));
        }

        Assert.Equal(expected, reports);
    }

    [Theory]
    [MemberData(nameof(RunTimes))]
    public async Task US1_AS1_AS3_FR_010_read_as_demo23_the_histories_hold_every_state_the_exemptions_and_the_vacation_results(
        DateTimeOffset runTime, DayOfWeek day)
    {
        var r = DateOnly.FromDateTime(runTime.UtcDateTime);
        Assert.Equal(day, r.DayOfWeek);
        await using var services = await ResetAndBuildAsync(runTime);
        await LoadSeedCatalogAsync(services);

        AssertCreated(Assert.Single((await LoadAsync(services)).Accounts));

        var demo23 = await SignInAsync(services, Demo23);
        var goals = (await OverviewAsync(services, demo23)).Goals.ToDictionary(g => g.Item.Name, g => g.Item.Id, StringComparer.Ordinal);
        var histories = new List<IReadOnlyList<HistoryEntry>>();
        foreach (var name in DemoShowcase.GoalNames)
        {
            histories.Add(await HistoryAsync(services, demo23, goals[name], r.AddDays(-104), r));
        }

        var all = histories.SelectMany(h => h).ToList();
        Assert.Contains(all, e => e.State == EvaluationState.Met);
        Assert.Contains(histories[1], e => e.State == EvaluationState.Failed && e.Records.Single().Amount < 15);
        Assert.Contains(histories[0], e => e.State == EvaluationState.Failed && e.Records.Single().Answer == YesNoAnswer.No);
        Assert.Contains(histories[3], e => e.State == EvaluationState.Failed && e.Records.Sum(x => x.Amount ?? 0) > 3);
        Assert.Contains(all, e => e.State == EvaluationState.Missed);
        Assert.Contains(all, e => e.State == EvaluationState.Pending);
        var forgot = histories[1].Single(e => e.FirstDate == r.AddDays(-15));
        Assert.Equal((EvaluationState.Missed, "Forgot, long day at work."), (forgot.State, forgot.Note));

        // US1-AS3: Yoga's two excused days with their reasons and week V's days Paused.
        var vacation = DemoShowcase.For(r)[0].Pauses.Single().FirstDay;
        Assert.Equal(
            [
                (DemoShowcase.For(r)[0].Excusals[0].Date, "Dentist appointment."),
                (DemoShowcase.For(r)[0].Excusals[1].Date, "Work trip."),
            ],
            histories[0].Where(e => e.State == EvaluationState.Excused).Select(e => (e.FirstDate, e.ExcusalReason)));
        Assert.Equal(
            [EvaluationState.Paused, EvaluationState.Paused, EvaluationState.Paused],
            histories[0].Where(e => e.FirstDate >= vacation && e.FirstDate <= vacation.AddDays(6)).Select(e => e.State));
        Assert.Equal(7, histories[1].Count(e => e.State == EvaluationState.Paused));
        Assert.Equal(vacation, Assert.Single(histories[2], e => e.State == EvaluationState.Paused).FirstDate);

        // Alcohol week V Failed (3 + 3 drinks) with the note "Vacation."; Watching TV every day of V Met (0 minutes).
        var alcohol = histories[3].Single(e => e.FirstDate == vacation);
        Assert.Equal((EvaluationState.Failed, "Vacation.", 6), (alcohol.State, alcohol.Note, alcohol.Records.Sum(x => x.Amount ?? 0)));
        var tv = histories[4].Where(e => e.FirstDate >= vacation && e.FirstDate <= vacation.AddDays(6)).ToList();
        Assert.Equal(7, tv.Count);
        Assert.All(tv, e => Assert.Equal((EvaluationState.Met, 0), (e.State, e.Records.Single().Amount ?? -1)));
        Assert.Equal("No TV on vacation.", tv[0].Note);

        // Every goal has a consistency with its count and both streaks, and its full trend.
        var bars = new List<int>();
        foreach (var name in DemoShowcase.GoalNames)
        {
            var report = await ReportAsync(services, demo23, goals[name]);
            Assert.NotNull(report.Stats.Consistency.Percentage);
            Assert.Contains(" of ", report.Stats.ConsistencyText, StringComparison.Ordinal);
            Assert.True(report.Stats.LongestStreak > 0);
            bars.Add(report.Trend.Bars.Count);
        }

        Assert.Equal([12, 14, 12, 12, 14], bars);
    }

    [Theory]
    [MemberData(nameof(RunTimes))]
    public async Task US2_AS1_AS2_FR_012_SC_003_after_every_startup_task_the_community_views_show_John_Doe_and_Yoga_with_6_contributors(
        DateTimeOffset runTime, DayOfWeek day)
    {
        Assert.Equal(day, DateOnly.FromDateTime(runTime.UtcDateTime).DayOfWeek);
        await using var services = await ResetAndBuildAsync(runTime);
        await LoadEveryEarlierTaskAsync(services);

        AssertCreated(Assert.Single((await LoadAsync(services)).Accounts));

        // Read as an anonymous visitor: the community views take no acting user.
        var community = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));
        Assert.Equal(CommunityViewOutcome.Found, community.Outcome);
        var bands = community.Community.Bands.Bands.ToDictionary(b => b.Label, b => b.Names, StringComparer.Ordinal);
        Assert.Equal(["Demo Ada", "Demo Ben", "John Doe"], bands["90%+"]);
        Assert.Equal(["Demo Cleo", "Demo Dan"], bands["70%+"]);
        Assert.Equal(["Demo Eva"], bands["50%+"]);
        Assert.Equal(["Demo Finn"], bands["Below 50%"]);
        Assert.All(DemoCommunity.ExpectedBands, expected =>
            Assert.Contains(expected.Name.Value, community.Community.Bands.Bands.Single(b => b.Band == expected.Band).Names));
        Assert.Equal(7, community.Community.Bands.Participants);

        var performance = community.Community.Performance.ToDictionary(p => p.HabitName, StringComparer.Ordinal);
        Assert.Equal(
            (true, (ConsistencyBand?)ConsistencyBand.NinetyPlus, (int?)6, "90%+", "6 contributors"),
            Row(performance["Yoga"]));
        Assert.Equal((true, (ConsistencyBand?)ConsistencyBand.FiftyPlus, (int?)6, "50%+", "6 contributors"), Row(performance["Reading"]));
        foreach (var habit in new[] { "Walking", "Language practice", "Saving money", "Alcohol", "Watching TV" })
        {
            Assert.Equal((false, (ConsistencyBand?)null, (int?)null, "Insufficient community data", "fewer than 5"), Row(performance[habit]));
        }

        Assert.All(DemoCommunityExpectations.WholeDemoDataPerformance, expected =>
            Assert.Equal((expected.Band, expected.Contributors), (performance[expected.Habit.Value].Band, performance[expected.Habit.Value].Contributors)));

        // Nothing of the content scan other than "John Doe" and the habit names where the views show them, and never the email.
        var texts = community.Community.Bands.Bands
            .SelectMany(b => new[] { b.Label, b.CountText }.Concat(b.Names))
            .Append(community.Community.Bands.ParticipantsText)
            .Concat(community.Community.Performance.SelectMany(p => new[] { p.HabitName, p.BandText, p.ContributorsText }))
            .ToList();
        string[] showable = ["John Doe", .. ShowcaseHabits.Select(h => h.Name)];
        string[] protectedValues = [.. ContentValues().Except(showable, StringComparer.Ordinal), Demo23, "demo23"];
        Assert.All(texts, text => Assert.DoesNotContain(protectedValues, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
        Assert.Contains("John Doe", texts);
    }

    private static (bool, ConsistencyBand?, int?, string, string) Row(CatalogHabitPerformanceView view) =>
        (view.IsSufficient, view.Band, view.Contributors, view.BandText, view.ContributorsText);

    [Fact]
    public async Task FR_004_with_Yoga_unpublished_the_Yoga_goal_is_left_out_with_all_its_data_and_the_results_are_unchanged()
    {
        await using var services = await ResetAndBuildAsync(Monday);
        foreach (var (name, category, intent) in ShowcaseHabits)
        {
            await CreateCatalogHabitAsync(services, name, category, intent, publish: name != "Yoga");
        }

        var result = await LoadAsync(services);

        AssertCreated(Assert.Single(result.Accounts));
        var demo23 = await SignInAsync(services, Demo23);
        Assert.Equal(
            DemoShowcase.GoalNames.Skip(1).Order(StringComparer.Ordinal),
            (await OverviewAsync(services, demo23)).Goals.Select(g => g.Item.Name).Order(StringComparer.Ordinal));
        var others = DemoShowcase.For(new DateOnly(2026, 12, 14)).Skip(1).ToList();
        Assert.Equal(4, await CountAsync("Goals"));
        Assert.Equal(others.Sum(g => g.History.Records.Count), await CountAsync("GoalRecords"));
        Assert.Equal(others.Sum(g => g.History.Notes.Count), await CountAsync("GoalNotes"));
        Assert.Equal(0, await CountAsync("GoalExcusals"));
        Assert.Equal(2, await CountAsync("GoalPauses"));
    }

    [Theory]
    [InlineData("JOHN DOE")]
    [InlineData("john doe")]
    public async Task US3_AS3_FR_001_with_John_Doe_held_by_another_account_demo23_is_not_created_at_all(string heldName)
    {
        await using var services = await ResetAndBuildAsync(Monday);
        await LoadSeedCatalogAsync(services);
        var user = await RegisterAsync(services, "it-ds-john@example.com");
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, true, heldName, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
        var before = await SnapshotAsync();

        var result = await LoadAsync(services);

        var refused = Assert.Single(result.Accounts);
        Assert.Equal(
            (Demo23, DemoShowcaseAccountOutcome.DisplayNameTaken, "public display name already taken"),
            (refused.Email, refused.Outcome, refused.Message));
        Assert.Null(refused.Goals);
        Assert.Null(refused.Records);
        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, Demo23));
        Assert.Equal(before, await SnapshotAsync());
        var holder = Assert.Single(await Sql.QueryAsync(
            database.ConnectionString, "SELECT [UserName] FROM [AspNetUsers] WHERE [PublicDisplayNameKey] = @key", ("@key", "JOHN DOE")));
        Assert.Equal("it-ds-john@example.com", holder["UserName"]);
    }

    [Fact]
    public async Task FR_002_HP_005_a_write_failure_after_the_showcase_data_rolls_demo23_back_and_names_no_content()
    {
        await using (var arrange = await ResetAndBuildAsync(Monday))
        {
            await LoadSeedCatalogAsync(arrange);
        }

        var before = await SnapshotAsync();
        using var capture = new LogCapture();
        await using var services = capture.BuildServices(database.ConnectionString);
        Assert.True(Email.TryParse(Demo23, out var email));
        var r = new DateOnly(2026, 12, 14);
        var showcase = DemoShowcase.For(r);
        var yoga = showcase[0].History.Goal;
        Assert.True(NoteText.TryCreate(DemoShowcase.BackPainNote, out var note, out _));

        // A sixth goal whose two notes share an entry key breaks the GoalNotes primary key after the account with its
        // name and all five showcase goals with their records, notes, excusals and pauses are written.
        var broken = new DemoPauseGoal(
            new DemoHistoryGoal(
                DemoGoal.OnCatalogHabit(yoga.CatalogHabitName!, [CatalogHabitState.Published], yoga.Target, null, yoga.StartDate),
                [],
                [new DemoNote(r.AddDays(-7), note!), new DemoNote(r.AddDays(-7), note!)]),
            [],
            []);

        InvalidOperationException exception;
        await using (var scope = services.CreateAsyncScope())
        {
            exception = await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IDemoShowcaseStore>()
                .CreateDemoShowcaseAccountAsync(
                    email, DemoPassword, new DemoAccountProfile(null, NamedTimeZone.Utc, Monday), DemoShowcase.PublicName, [.. showcase, broken], None));
        }

        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, Demo23));
        Assert.Equal(before, await SnapshotAsync());
        Assert.Null(exception.InnerException);
        Assert.StartsWith("Demo showcase loading failed", exception.Message, StringComparison.Ordinal);
        Assert.Contains("(SQL error 2627)", exception.Message, StringComparison.Ordinal);
        var values = ContentValues();
        Assert.DoesNotContain(values, v => exception.ToString().Contains(v, StringComparison.OrdinalIgnoreCase));
        capture.AssertContainsNone(values);
    }

    [Fact]
    public async Task SC_004_US3_AS2_a_second_run_gives_already_exists_and_changes_nothing()
    {
        await using var services = await ResetAndBuildAsync(Monday);
        await LoadSeedCatalogAsync(services);
        AssertCreated(Assert.Single((await LoadAsync(services)).Accounts));
        var once = await SnapshotAsync();

        var second = await LoadAsync(services);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, second.Outcome);
        AssertAlreadyExists(Assert.Single(second.Accounts));
        Assert.Equal(once, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task US3_AS2_an_existing_demo23_user_or_administrator_gives_already_exists_and_is_left_unchanged(bool administrator)
    {
        await using var services = await ResetAndBuildAsync(Monday);
        await LoadSeedCatalogAsync(services);
        if (administrator)
        {
            var created = await WithAsync<OperatorService, AdministratorCreationResult>(
                services, s => s.CreateAdministratorAsync("Demo23@Example.com", "curator2026", None));
            Assert.Equal(AdministratorCreationOutcome.Created, created.Outcome);
        }
        else
        {
            await RegisterAsync(services, "DEMO23@example.com");
        }

        var before = await SnapshotAsync();
        var user = await Sql.ReadUserAsync(database.ConnectionString, Demo23);
        Assert.NotNull(user);

        var result = await LoadAsync(services);

        AssertAlreadyExists(Assert.Single(result.Accounts));
        Assert.Equal(before, await SnapshotAsync());
        Assert.Equal(user, await Sql.ReadUserAsync(database.ConnectionString, Demo23));
        Assert.Equal(0, await CountForDemo23Async("Goals", "OwnerId"));
    }

    [Theory]
    [InlineData(null, "no demo password configured")]
    [InlineData("abc", "demo password does not meet the password rule")]
    public async Task FR_001_no_or_a_weak_demo_password_creates_nothing(string? password, string message)
    {
        await using var services = await ResetAndBuildAsync(Monday);
        await LoadSeedCatalogAsync(services);
        var before = await SnapshotAsync();

        var result = await WithAsync<DemoShowcaseService, DemoShowcaseLoadingResult>(services, s => s.LoadAsync(password, None));

        Assert.Equal(message, result.Message);
        Assert.Empty(result.Accounts);
        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, Demo23));
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task FR_003_no_result_or_log_entry_names_a_goal_habit_note_reason_or_the_public_display_name()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        using var capture = new LogCapture();
        await using var services = capture.BuildServices(database.ConnectionString);
        foreach (var (name, category, intent) in ShowcaseHabits)
        {
            await CreateCatalogHabitAsync(services, name, category, intent, publish: true);
        }

        var first = await LoadAsync(services);
        var second = await LoadAsync(services);

        var values = ContentValues();
        capture.AssertContainsNone(values);
        foreach (var result in new[] { first, second })
        {
            var texts = result.Accounts
                .SelectMany(a => new[] { a.Message, a.Goals?.Message, a.Records?.Message })
                .Append(result.Message)
                .OfType<string>();
            Assert.All(texts, text => Assert.DoesNotContain(values, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
            Assert.All(result.Accounts, a => Assert.Equal(Demo23, a.Email));
        }
    }

    /// <summary>
    /// The Conventions' content scan: <see cref="DemoShowcase"/>'s note and reason texts, its goal names, the five bare
    /// habit names and the public display name.
    /// </summary>
    private static string[] ContentValues() =>
    [
        DemoShowcase.DentistReason, DemoShowcase.WorkTripReason, DemoShowcase.VacationReason, DemoShowcase.BackPainNote,
        DemoShowcase.TiredNote, DemoShowcase.ForgotNote, DemoShowcase.BonusMonthNote, DemoShowcase.CarRepairNote,
        DemoShowcase.VacationNote, DemoShowcase.BirthdayNote, DemoShowcase.DryWeekNote, DemoShowcase.NoTvNote,
        DemoShowcase.FootballNote, DemoShowcase.MovieMarathonNote, .. DemoShowcase.GoalNames,
        .. ShowcaseHabits.Select(h => h.Name), DemoShowcase.PublicName.Value,
    ];

    /// <summary>Resets <c>HT-IT-SEED</c> and builds the application over it with a clock of its own at <paramref name="runTime"/>.</summary>
    private async Task<ServiceProvider> ResetAndBuildAsync(DateTimeOffset runTime)
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var collection = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        collection.AddSingleton<TimeProvider>(new FakeTimeProvider(runTime));
        return collection.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    /// <summary>The seed catalog, through demo loading, which also creates its own demo accounts.</summary>
    private static async Task LoadSeedCatalogAsync(IServiceProvider services)
    {
        var loaded = await WithAsync<DemoDataService, DemoLoadingResult>(services, s => s.LoadAsync(DemoPassword, None));
        Assert.Equal(DemoLoadingOutcome.Loaded, loaded.Outcome);
    }

    /// <summary>
    /// The seed catalog and every demo task before demo showcase loading, in the host's startup order (demo loading,
    /// demo history, demo report, demo pause, demo goal-change, demo community, demo suggestion and demo administration
    /// loading), each creating its accounts.
    /// </summary>
    private static async Task LoadEveryEarlierTaskAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        Assert.Equal(DemoLoadingOutcome.Loaded, (await provider.GetRequiredService<DemoDataService>().LoadAsync(DemoPassword, None)).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoHistoryService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoReportService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoPauseService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoGoalChangeService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.All((await provider.GetRequiredService<DemoCommunityService>().LoadAsync(DemoPassword, None)).Accounts,
            a => Assert.Equal(DemoCommunityAccountOutcome.Created, a.Outcome));
        Assert.All((await provider.GetRequiredService<DemoSuggestionService>().LoadAsync(DemoPassword, None)).Accounts,
            a => Assert.Equal(DemoSuggestionAccountOutcome.Created, a.Outcome));
        var administration = await provider.GetRequiredService<DemoAdministrationService>().LoadAsync(DemoPassword, None);
        Assert.Equal(DemoAdministrationLoadingOutcome.Loaded, administration.Outcome);
        Assert.All(administration.Accounts, a => Assert.Equal(DemoAdministrationAccountOutcome.Created, a.Outcome));
    }

    private static Task<DemoShowcaseLoadingResult> LoadAsync(IServiceProvider services) =>
        WithAsync<DemoShowcaseService, DemoShowcaseLoadingResult>(services, s => s.LoadAsync(DemoPassword, None));

    private static void AssertCreated(DemoShowcaseAccountResult account)
    {
        Assert.Equal(Demo23, account.Email);
        Assert.Equal(DemoShowcaseAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal("demo goals added", account.Goals!.Message);
        Assert.Equal("demo records added", account.Records!.Message);
    }

    private static void AssertAlreadyExists(DemoShowcaseAccountResult account)
    {
        Assert.Equal(Demo23, account.Email);
        Assert.Equal(DemoShowcaseAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.Goals);
        Assert.Null(account.Records);
    }

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<ActingUser> SignInAsync(IServiceProvider services, string email)
    {
        var signIn = await WithAsync<AccountService, SignInResult>(services, s => s.SignInAsync(email, DemoPassword, None));
        Assert.Equal(SignInOutcome.SignedIn, signIn.Outcome);
        return signIn.ActingUser!;
    }

    private static async Task<ActingUser> RegisterAsync(IServiceProvider services, string email)
    {
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, DemoPassword, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task<ParticipationView> ParticipationAsync(IServiceProvider services, ActingUser user)
    {
        var read = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(user, None));
        Assert.Equal(ParticipationReadOutcome.Found, read.Outcome);
        return read.Participation!;
    }

    private static async Task<GoalsOverview> OverviewAsync(IServiceProvider services, ActingUser user)
    {
        var result = await WithAsync<ReportService, GoalsOverviewResult>(services, s => s.GetGoalsOverviewAsync(user, None));
        Assert.Equal(GoalsOverviewOutcome.Found, result.Outcome);
        return result.Overview!;
    }

    private static async Task<GoalReport> ReportAsync(IServiceProvider services, ActingUser user, GoalId goal)
    {
        var result = await WithAsync<ReportService, GoalReportResult>(services, s => s.GetGoalReportAsync(user, goal, None));
        Assert.Equal(GoalReportOutcome.Found, result.Outcome);
        return result.Report!;
    }

    private static async Task<IReadOnlyList<HistoryEntry>> HistoryAsync(
        IServiceProvider services, ActingUser user, GoalId goal, DateOnly first, DateOnly last)
    {
        var result = await WithAsync<RecordingService, HistoryResult>(services, s => s.GetHistoryAsync(user, goal, first, last, None));
        Assert.Equal(HistoryOutcome.Found, result.Outcome);
        return result.History!.Entries;
    }

    /// <summary>A catalog habit made by the administrator: a Draft, published when <paramref name="publish"/> is true.</summary>
    private static async Task CreateCatalogHabitAsync(IServiceProvider services, string name, Category category, Intent intent, bool publish)
    {
        await using var scope = services.CreateAsyncScope();
        var admin = scope.ServiceProvider.GetRequiredService<CatalogAdministrationService>();
        var created = await admin.CreateAsync(
            Administrator, new CatalogHabitInput { Name = name, Category = category, Intent = intent, Icon = "brain" }, None);
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        if (publish)
        {
            var published = await admin.PublishAsync(Administrator, created.HabitId!.Value, None);
            Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        }
    }

    private async Task<int> CountAsync(string table) =>
        (int)(await Sql.ScalarAsync(database.ConnectionString, $"SELECT COUNT(*) FROM [{table}]"))!;

    /// <summary>The rows of <paramref name="table"/> whose <paramref name="ownerColumn"/> is demo23's account.</summary>
    private async Task<int> CountForDemo23Async(string table, string ownerColumn) =>
        (int)(await Sql.ScalarAsync(
            database.ConnectionString,
            $"SELECT COUNT(*) FROM [{table}] t JOIN [AspNetUsers] u ON u.[Id] = t.[{ownerColumn}] WHERE u.[NormalizedUserName] = @user",
            ("@user", Demo23.ToUpperInvariant())))!;

    /// <summary>The goal, record, note, excusal, pause and account rows, each as one line of its columns in key order.</summary>
    private async Task<List<string>> SnapshotAsync() =>
    [
        .. await LinesAsync("Goals", "SELECT * FROM [Goals] ORDER BY [Id]"),
        .. await LinesAsync("Versions", "SELECT * FROM [GoalSettingsVersions] ORDER BY [GoalId], [AppliesFrom]"),
        .. await LinesAsync("Attempts", "SELECT * FROM [GoalAttempts] ORDER BY [GoalId], [Number]"),
        .. await LinesAsync("Records", "SELECT * FROM [GoalRecords] ORDER BY [Sequence]"),
        .. await LinesAsync("Notes", "SELECT * FROM [GoalNotes] ORDER BY [GoalId], [EntryDate]"),
        .. await LinesAsync("Excusals", "SELECT * FROM [GoalExcusals] ORDER BY [GoalId], [Date]"),
        .. await LinesAsync("Pauses", "SELECT * FROM [GoalPauses] ORDER BY [Id]"),
        .. await LinesAsync(
            "Accounts",
            "SELECT [UserName], [Name], [TimeZone], [CreatedAt], [GoalsRevision], [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey] FROM [AspNetUsers] ORDER BY [UserName]"),
    ];

    private async Task<List<string>> LinesAsync(string table, string sql)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString, sql);
        return rows
            .Select(row => table + " " + string.Join(" | ", row.OrderBy(c => c.Key, StringComparer.Ordinal).Select(c => $"{c.Key}={c.Value}")))
            .ToList();
    }
}
