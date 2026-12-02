using System.Diagnostics;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Operator;

/// <summary>
/// Slice 9 US6-AS1 to AS8, FR-030, FR-031, SC-007 and research R-07 on SQL Server: demo community loading, after the
/// seed catalog and the five earlier demo tasks (demo loading, demo history, demo report, demo pause and demo
/// goal-change loading), creates <c>demo8@example.com</c> to <c>demo15@example.com</c> with their participation, goals
/// and records, each in one transaction, and the community views read at the run time give FR-031's figures on every
/// weekday. Each test resets <c>HT-IT-SEED</c> with <see cref="HtDatabase.ResetAsync"/> and builds its own provider with
/// its own <see cref="FakeTimeProvider"/>, so <see cref="SeedDatabaseFixture.Clock"/> is never set or moved. The default
/// zone is UTC, so the run date R is the UTC date of the run time.
/// <para>
/// The email branch of the shared <c>CreateUserAsync</c> that slice 9 changes is reached only when two writers race on
/// one email, so it is staged with concurrent calls from two scopes. A public display name taken "at insert" is not
/// staged: the key check holds an UPDLOCK, HOLDLOCK range lock until the commit, so a concurrent writer of the same key
/// waits for it and meets the key check, never the unique index (research R-10, plan Work order step 4). The names this
/// class creates itself have the prefix "It Dcl" or "it-dcl-".
/// </para>
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class DemoCommunityLoadingTests(SeedDatabaseFixture database)
{
    private const string DemoPassword = "example2026";
    private const int Rounds = 20;

    /// <summary>Wednesday 25 November 2026, 10:00 UTC, the run time of the tests that do not vary the weekday.</summary>
    private static readonly DateTimeOffset Wednesday = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);

    /// <summary>The longest the Community page's read may take (SC-007, as in <c>CommunityTimingTests</c>).</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);

    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly string[] Earlier =
    [
        .. DemoDataService.DemoEmails, DemoHistoryService.DemoEmail, DemoReportService.DemoEmail, DemoPauseService.DemoEmail,
        DemoGoalChangeService.DemoEmail,
    ];

    /// <summary>The bands the loaded demo community shows: each band's label with its members' public display names, in order.</summary>
    private static readonly (string Label, string[] Names)[] ExpectedBands =
    [
        ("90%+", ["Demo Ada", "Demo Ben"]),
        ("70%+", ["Demo Cleo", "Demo Dan"]),
        ("50%+", ["Demo Eva"]),
        ("Below 50%", ["Demo Finn"]),
    ];

    private static CancellationToken None => CancellationToken.None;

    /// <summary>The seven weekdays of the week of Monday 23 November 2026, at 10:00 UTC.</summary>
    public static TheoryData<DateTimeOffset, DayOfWeek> RunTimes => new()
    {
        { new DateTimeOffset(2026, 11, 23, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Monday },
        { new DateTimeOffset(2026, 11, 24, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Tuesday },
        { new DateTimeOffset(2026, 11, 25, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Wednesday },
        { new DateTimeOffset(2026, 11, 26, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Thursday },
        { new DateTimeOffset(2026, 11, 27, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Friday },
        { new DateTimeOffset(2026, 11, 28, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Saturday },
        { new DateTimeOffset(2026, 11, 29, 10, 0, 0, TimeSpan.Zero), DayOfWeek.Sunday },
    };

    [Theory]
    [MemberData(nameof(RunTimes))]
    public async Task US6_AS1_to_AS4_SC_007_the_eight_accounts_are_created_and_the_community_views_give_FR_031s_figures(
        DateTimeOffset runTime, DayOfWeek day)
    {
        Assert.Equal(day, DateOnly.FromDateTime(runTime.UtcDateTime).DayOfWeek);
        await using var services = await ResetAndBuildAsync(runTime);
        await LoadEarlierTasksAsync(services);

        var result = await LoadAsync(services);

        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(DemoCommunity.Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertCreated);

        var bands = (await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None))).Bands;
        Assert.Equal(
            ExpectedBands,
            bands.Bands.Select(b => (b.Label, b.Names.ToArray())));
        Assert.Equal(6, bands.Participants);

        var summary = (await WithAsync<CommunityService, BandSummaryResult>(services, s => s.GetBandSummaryAsync(None))).Summary;
        Assert.Equal([2, 2, 1, 1], summary.Bands.Select(b => b.Count));

        var performance = (await WithAsync<CommunityService, CatalogHabitPerformanceListResult>(
            services, s => s.GetCatalogHabitPerformanceListAsync(None))).Performance;
        var published = SeedCatalog.Habits.Where(h => h.State == CatalogHabitState.Published).Select(h => h.Definition.Name.Value).ToList();
        Assert.Equal(published.Order(StringComparer.Ordinal), performance.Select(p => p.HabitName).Order(StringComparer.Ordinal));
        Assert.All(performance, entry =>
        {
            var expected = entry.HabitName switch
            {
                "Yoga" => (true, (ConsistencyBand?)ConsistencyBand.NinetyPlus, (int?)5, "90%+", "5 contributors"),
                "Reading" => (true, ConsistencyBand.FiftyPlus, 6, "50%+", "6 contributors"),
                _ => (false, null, null, "Insufficient community data", "fewer than 5"),
            };
            Assert.Equal(expected, (entry.IsSufficient, entry.Band, entry.Contributors, entry.BandText, entry.ContributorsText));
        });

        var gia = await ParticipationAsync(services, "demo14@example.com");
        Assert.Equal((true, "Demo Gia", (ConsistencyBand?)null), (gia.TakesPart, gia.PublicDisplayName, gia.Band));
        Assert.Equal("Not in a band yet: you need at least 10 finalized results in the last 30 days.", gia.BandText);
        var ada = await ParticipationAsync(services, DemoCommunity.FirstEmail);
        Assert.Equal((true, "Demo Ada", (ConsistencyBand?)ConsistencyBand.NinetyPlus), (ada.TakesPart, ada.PublicDisplayName, ada.Band));
        var demo15 = await ParticipationAsync(services, "demo15@example.com");
        Assert.Equal((false, (string?)null, (ConsistencyBand?)null), (demo15.TakesPart, demo15.PublicDisplayName, demo15.Band));
        Assert.Equal(0, await CountTakingPartAsync(Earlier));

        // SC-007, with T059's bound: after the first run, the Community page's read with the demo data.
        var stopwatch = Stopwatch.StartNew();
        var community = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));
        stopwatch.Stop();
        Assert.Equal(CommunityViewOutcome.Found, community.Outcome);
        Assert.Equal(bands, community.Community.Bands);
        Assert.True(stopwatch.Elapsed < Limit, $"The community read took {stopwatch.Elapsed.TotalMilliseconds:0} ms.");
    }

    [Fact]
    public async Task US6_AS1_the_accounts_have_the_default_zone_no_name_the_run_time_and_FR_031s_rows()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        await LoadAsync(services);

        await using (var scope = services.CreateAsyncScope())
        {
            foreach (var text in DemoCommunity.Emails)
            {
                Assert.True(Email.TryParse(text, out var email));
                var stored = await scope.ServiceProvider.GetRequiredService<IAccountStore>().FindByEmailAsync(email, None);
                Assert.NotNull(stored);
                Assert.Equal(Role.RegisteredUser, stored.Role);
                Assert.Null(stored.Name);
                Assert.Equal("UTC", stored.StoredTimeZone);
                Assert.Equal(Wednesday, stored.CreatedAt);
            }
        }

        var rows = await Sql.QueryAsync(
            database.ConnectionString,
            """
            SELECT u.[UserName], u.[TakesPartInCommunity], u.[PublicDisplayName], u.[PublicDisplayNameKey],
                   (SELECT COUNT(*) FROM [Goals] g WHERE g.[OwnerId] = u.[Id]) AS [Goals],
                   (SELECT COUNT(*) FROM [GoalRecords] r JOIN [Goals] g ON g.[Id] = r.[GoalId] WHERE g.[OwnerId] = u.[Id]) AS [Records]
            FROM [AspNetUsers] u WHERE u.[UserName] LIKE 'demo%' ORDER BY u.[UserName]
            """);
        var byEmail = rows.ToDictionary(r => (string)r["UserName"]!, StringComparer.Ordinal);
        (string Email, bool TakesPart, string? Name, int Goals, int Records)[] expected =
        [
            ("demo8@example.com", true, "Demo Ada", 2, 56),
            ("demo9@example.com", true, "Demo Ben", 2, 52),
            ("demo10@example.com", true, "Demo Cleo", 2, 44),
            ("demo11@example.com", true, "Demo Dan", 3, 60),
            ("demo12@example.com", true, "Demo Eva", 2, 34),
            ("demo13@example.com", true, "Demo Finn", 2, 20),
            ("demo14@example.com", true, "Demo Gia", 1, 8),
            ("demo15@example.com", false, null, 2, 56),
        ];
        Assert.All(expected, e =>
        {
            var row = byEmail[e.Email];
            Assert.Equal(
                (e.TakesPart, e.Name, e.Name?.ToUpperInvariant(), e.Goals, e.Records),
                ((bool)row["TakesPartInCommunity"]!, row["PublicDisplayName"] as string, row["PublicDisplayNameKey"] as string, (int)row["Goals"]!, (int)row["Records"]!));
        });
        Assert.Equal(0, await CountForDemoCommunityAsync("SELECT COUNT(*) FROM [GoalNotes] c JOIN [Goals] t ON t.[Id] = c.[GoalId] JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId]"));
        Assert.Equal(0, await CountForDemoCommunityAsync("SELECT COUNT(*) FROM [CustomHabits] t JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId]"));
        Assert.Equal(16, await CountForDemoCommunityAsync("SELECT COUNT(*) FROM [GoalAttempts] c JOIN [Goals] t ON t.[Id] = c.[GoalId] JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId] WHERE c.[Number] = 1 AND c.[EndingDate] IS NULL"));
        Assert.Equal(16, await CountForDemoCommunityAsync("SELECT COUNT(*) FROM [GoalSettingsVersions] c JOIN [Goals] t ON t.[Id] = c.[GoalId] JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId] WHERE c.[TimeZone] = 'UTC' AND c.[AppliesFrom] = t.[StartDate]"));
    }

    [Fact]
    public async Task US6_AS5_a_second_run_gives_already_exists_for_each_email_and_changes_nothing()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        await LoadAsync(services);
        var once = await SnapshotAsync();

        var second = await LoadAsync(services);

        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, second.Outcome);
        Assert.Equal(DemoCommunity.Emails, second.Accounts.Select(a => a.Email));
        Assert.All(second.Accounts, AssertAlreadyExists);
        Assert.Equal(once, await SnapshotAsync());
    }

    [Theory]
    [InlineData(null, "no demo password configured")]
    [InlineData("abc", "demo password does not meet the password rule")]
    public async Task US6_AS6_no_or_a_weak_demo_password_creates_nothing(string? password, string message)
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        var before = await SnapshotAsync();

        var result = await WithAsync<DemoCommunityService, DemoCommunityLoadingResult>(services, s => s.LoadAsync(password, None));

        Assert.Equal(message, result.Message);
        Assert.Empty(result.Accounts);
        Assert.Equal(DemoCommunity.Emails.Select(_ => 0), await CountUsersAsync(DemoCommunity.Emails));
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task US6_AS7_FR_030_demo1_to_demo7_do_not_take_part_and_their_figures_stay_the_same()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        Assert.Equal(0, await CountTakingPartAsync(Earlier));
        var before = await FiguresAsync(services, Earlier);

        await LoadAsync(services);

        Assert.Equal(before, await FiguresAsync(services, Earlier));
        Assert.Equal(0, await CountTakingPartAsync(Earlier));
        var bands = (await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None))).Bands;
        Assert.All(bands.Bands, band => Assert.All(band.Names, name => Assert.StartsWith("Demo ", name, StringComparison.Ordinal)));
    }

    [Fact]
    public async Task US6_AS8_a_registered_user_taking_part_as_demo_ada_makes_demo8_public_display_name_already_taken_and_absent()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        var user = await RegisterAsync(services, "it-dcl-ada@example.com");
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, true, "demo ada", None));
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);

        var result = await LoadAsync(services);

        var refused = result.Accounts[0];
        Assert.Equal((DemoCommunity.FirstEmail, DemoCommunityAccountOutcome.DisplayNameTaken, "public display name already taken"), (refused.Email, refused.Outcome, refused.Message));
        Assert.Null(refused.Goals);
        Assert.Null(refused.Records);
        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, DemoCommunity.FirstEmail));
        Assert.All(result.Accounts.Skip(1), AssertCreated);
        Assert.Equal(DemoCommunity.Emails.Skip(1).Select(_ => 1), await CountUsersAsync(DemoCommunity.Emails.Skip(1)));
        var holders = await Sql.QueryAsync(database.ConnectionString,
            "SELECT [UserName], [PublicDisplayName] FROM [AspNetUsers] WHERE [PublicDisplayNameKey] = @key", ("@key", "DEMO ADA"));
        var holder = Assert.Single(holders);
        Assert.Equal(("it-dcl-ada@example.com", "demo ada"), ((string)holder["UserName"]!, (string)holder["PublicDisplayName"]!));
    }

    [Fact]
    public async Task US6_AS5_an_existing_demo9_gives_already_exists_is_left_unchanged_and_the_others_are_created()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        await LoadEarlierTasksAsync(services);
        await RegisterAsync(services, "demo9@example.com");
        var before = await Sql.ReadUserAsync(database.ConnectionString, "demo9@example.com");

        var result = await LoadAsync(services);

        AssertAlreadyExists(result.Accounts[1]);
        Assert.All(result.Accounts.Where((_, i) => i != 1), AssertCreated);
        Assert.Equal(before, await Sql.ReadUserAsync(database.ConnectionString, "demo9@example.com"));
        Assert.Equal(0, await CountForAsync("demo9@example.com", "SELECT COUNT(*) FROM [Goals] t JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId]"));
        var bands = (await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None))).Bands;
        Assert.DoesNotContain(bands.Bands, band => band.Names.Contains("Demo Ben"));
    }

    [Fact]
    public async Task A_write_failure_in_the_middle_of_an_account_leaves_no_row_of_it_and_names_no_goal_habit_name_or_value()
    {
        const string email = "it-dcl-rollback@example.com";
        await using var services = await ResetAndBuildAsync(Wednesday);
        await CreatePublishedHabitAsync(services, "It Dcl Zqhabit");
        Assert.True(Email.TryParse(email, out var parsed));
        Assert.True(PublicDisplayName.TryCreate("It Dcl Zqname", out var name, out _));
        Assert.True(GoalTarget.TryCreate(
            new GoalTargetFields { BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day },
            out var target,
            out _));
        Assert.True(NoteText.TryCreate("It Dcl Zqnote", out var note, out _));
        var start = new DateOnly(2026, 10, 26);
        var day = new DateOnly(2026, 11, 10);

        // Two notes under the same entry key break the GoalNotes primary key, after the key check, the account with its
        // name, the goal with its attempt and version, its record and its first note are written.
        var goal = new DemoHistoryGoal(
            DemoGoal.OnCatalogHabit("It Dcl Zqhabit", [CatalogHabitState.Published], target, null, start),
            [new DemoRecord(day, RecordValue.FromAnswer(YesNoAnswer.Yes))],
            [new DemoNote(day, note!), new DemoNote(day, note!)]);

        InvalidOperationException exception;
        await using (var scope = services.CreateAsyncScope())
        {
            exception = await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IDemoCommunityStore>()
                .CreateDemoCommunityAccountAsync(parsed, DemoPassword, new DemoAccountProfile(null, NamedTimeZone.Utc, Wednesday), name, [goal], None));
        }

        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, email));
        Assert.Equal(0, (int)(await Sql.ScalarAsync(database.ConnectionString, "SELECT COUNT(*) FROM [AspNetUsers] WHERE [PublicDisplayNameKey] IS NOT NULL"))!);
        foreach (var table in new[] { "Goals", "GoalAttempts", "GoalSettingsVersions", "GoalRecords", "GoalNotes" })
        {
            Assert.Equal(0, (int)(await Sql.ScalarAsync(database.ConnectionString, $"SELECT COUNT(*) FROM [{table}]"))!);
        }

        Assert.Null(exception.InnerException);
        Assert.StartsWith("Demo community account creation failed", exception.Message, StringComparison.Ordinal);
        Assert.Contains("(SQL error 2627)", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Zq", exception.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Two_concurrent_demo_community_writers_of_one_email_with_two_free_names_give_one_Created_and_one_EmailTaken()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        var prefix = Guid.NewGuid().ToString("N")[..8];

        for (var round = 0; round < Rounds; round++)
        {
            var email = EmailOf($"it-dcl-ce-{prefix}-{round}@example.com");
            var first = NameOf($"It Dcl {prefix} {round} A");
            var second = NameOf($"It Dcl {prefix} {round} B");

            var outcomes = await Task.WhenAll(
                CreateCommunityAccountAsync(services, email, first), CreateCommunityAccountAsync(services, email, second));

            Assert.Equal([CreateDemoCommunityAccountOutcome.Created, CreateDemoCommunityAccountOutcome.EmailTaken], outcomes.Order().ToArray());
            Assert.Equal(1, await Sql.CountUsersAsync(database.ConnectionString, email.Value));
            var winner = outcomes[0] == CreateDemoCommunityAccountOutcome.Created ? first : second;
            var row = await Sql.ReadUserAsync(database.ConnectionString, email.Value);
            Assert.Equal(winner.Key, row!["PublicDisplayNameKey"]);
        }
    }

    [Fact]
    public async Task Two_concurrent_demo_history_writers_of_one_email_give_one_Created_and_one_EmailTaken()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        var prefix = Guid.NewGuid().ToString("N")[..8];

        for (var round = 0; round < Rounds; round++)
        {
            var email = EmailOf($"it-dcl-he-{prefix}-{round}@example.com");

            var outcomes = await Task.WhenAll(CreateHistoryAccountAsync(services, email), CreateHistoryAccountAsync(services, email));

            Assert.Equal([CreateDemoAccountOutcome.Created, CreateDemoAccountOutcome.EmailTaken], outcomes.Order().ToArray());
            Assert.Equal(1, await Sql.CountUsersAsync(database.ConnectionString, email.Value));
        }
    }

    [Fact]
    public async Task Two_concurrent_demo_community_writers_of_two_emails_with_one_name_give_one_Created_and_one_DisplayNameTaken()
    {
        await using var services = await ResetAndBuildAsync(Wednesday);
        var prefix = Guid.NewGuid().ToString("N")[..8];

        for (var round = 0; round < Rounds; round++)
        {
            var first = EmailOf($"it-dcl-cn-{prefix}-{round}-a@example.com");
            var second = EmailOf($"it-dcl-cn-{prefix}-{round}-b@example.com");
            var name = NameOf($"It Dcl {prefix} {round} N");

            var outcomes = await Task.WhenAll(
                CreateCommunityAccountAsync(services, first, name), CreateCommunityAccountAsync(services, second, name));

            Assert.Equal([CreateDemoCommunityAccountOutcome.Created, CreateDemoCommunityAccountOutcome.DisplayNameTaken], outcomes.Order().ToArray());
            var (winner, loser) = outcomes[0] == CreateDemoCommunityAccountOutcome.Created ? (first, second) : (second, first);
            Assert.Equal(1, await Sql.CountUsersAsync(database.ConnectionString, winner.Value));
            Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, loser.Value));
            var holders = await Sql.QueryAsync(database.ConnectionString,
                "SELECT [UserName] FROM [AspNetUsers] WHERE [PublicDisplayNameKey] = @key", ("@key", name.Key));
            Assert.Equal(winner.Value, (string)Assert.Single(holders)["UserName"]!);
        }
    }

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

    /// <summary>The seed catalog with demo loading, then demo history, demo report, demo pause and demo goal-change loading, each creating its account.</summary>
    private static async Task LoadEarlierTasksAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        Assert.Equal(DemoLoadingOutcome.Loaded, (await provider.GetRequiredService<DemoDataService>().LoadAsync(DemoPassword, None)).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoHistoryService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoReportService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoPauseService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoGoalChangeService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
    }

    private static Task<DemoCommunityLoadingResult> LoadAsync(IServiceProvider services) =>
        WithAsync<DemoCommunityService, DemoCommunityLoadingResult>(services, s => s.LoadAsync(DemoPassword, None));

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>One <see cref="IDemoCommunityStore"/> call with no goals, from a scope of its own.</summary>
    private static async Task<CreateDemoCommunityAccountOutcome> CreateCommunityAccountAsync(IServiceProvider services, Email email, PublicDisplayName name)
    {
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IDemoCommunityStore>()
            .CreateDemoCommunityAccountAsync(email, DemoPassword, new DemoAccountProfile(null, NamedTimeZone.Utc, Wednesday), name, [], None);
    }

    /// <summary>One <see cref="IDemoHistoryStore"/> call with no goals, from a scope of its own.</summary>
    private static async Task<CreateDemoAccountOutcome> CreateHistoryAccountAsync(IServiceProvider services, Email email)
    {
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IDemoHistoryStore>()
            .CreateDemoHistoryAccountAsync(email, DemoPassword, new DemoAccountProfile(null, NamedTimeZone.Utc, Wednesday), [], None);
    }

    private static Email EmailOf(string text) =>
        Email.TryParse(text, out var email) ? email : throw new ArgumentException("The test email is not valid.", nameof(text));

    private static PublicDisplayName NameOf(string text) =>
        PublicDisplayName.TryCreate(text, out var name, out _) ? name : throw new ArgumentException("The test name is not valid.", nameof(text));

    private static async Task<ParticipationView> ParticipationAsync(IServiceProvider services, string email)
    {
        var user = await SignInAsync(services, email);
        var read = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(user, None));
        Assert.Equal(ParticipationReadOutcome.Found, read.Outcome);
        return read.Participation!;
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

    private static async Task CreatePublishedHabitAsync(IServiceProvider services, string name)
    {
        await using var scope = services.CreateAsyncScope();
        var admin = scope.ServiceProvider.GetRequiredService<CatalogAdministrationService>();
        var created = await admin.CreateAsync(
            Administrator, new CatalogHabitInput { Name = name, Category = Category.Mind, Intent = Intent.Build, Icon = "brain" }, None);
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        var published = await admin.PublishAsync(Administrator, created.HabitId!.Value, None);
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
    }

    /// <summary>Each account's goals with their consistency and streak texts, its dashboard counts and its goal history, as one line each.</summary>
    private static async Task<List<string>> FiguresAsync(IServiceProvider services, IEnumerable<string> emails)
    {
        var lines = new List<string>();
        foreach (var email in emails)
        {
            var user = await SignInAsync(services, email);
            var overview = await WithAsync<ReportService, GoalsOverviewResult>(services, s => s.GetGoalsOverviewAsync(user, None));
            Assert.Equal(GoalsOverviewOutcome.Found, overview.Outcome);
            lines.AddRange(overview.Overview!.Goals.Select(g =>
                $"{email} {g.Item.Name}: {g.Stats.ConsistencyText}, {g.Stats.CurrentStreakText}, {g.Stats.LongestStreakText}, {g.PausedUntil}, {g.Item.IsEnded}"));
            var dashboard = await WithAsync<ReportService, DashboardResult>(services, s => s.GetDashboardAsync(user, None));
            Assert.Equal(DashboardOutcome.Found, dashboard.Outcome);
            lines.Add($"{email} dashboard: {dashboard.Dashboard!.Counts}");
        }

        return lines;
    }

    /// <summary>The number of accounts of each email, in order.</summary>
    private async Task<List<int>> CountUsersAsync(IEnumerable<string> emails)
    {
        var counts = new List<int>();
        foreach (var email in emails)
        {
            counts.Add(await Sql.CountUsersAsync(database.ConnectionString, email));
        }

        return counts;
    }

    /// <summary>The accounts among <paramref name="emails"/> that take part or have a public display name.</summary>
    private async Task<int> CountTakingPartAsync(IEnumerable<string> emails)
    {
        var count = 0;
        foreach (var email in emails)
        {
            count += (int)(await Sql.ScalarAsync(
                database.ConnectionString,
                "SELECT COUNT(*) FROM [AspNetUsers] WHERE [UserName] = @user AND ([TakesPartInCommunity] = 1 OR [PublicDisplayName] IS NOT NULL OR [PublicDisplayNameKey] IS NOT NULL)",
                ("@user", email)))!;
        }

        return count;
    }

    /// <summary>Runs <paramref name="sql"/>, which joins the account as <c>u</c>, for the demo community accounts only.</summary>
    private async Task<int> CountForDemoCommunityAsync(string sql)
    {
        var count = 0;
        foreach (var email in DemoCommunity.Emails)
        {
            count += await CountForAsync(email, sql);
        }

        return count;
    }

    /// <summary>Runs <paramref name="sql"/>, which joins the account as <c>u</c>, for the account <paramref name="email"/> only.</summary>
    private async Task<int> CountForAsync(string email, string sql)
    {
        var scoped = sql.Contains(" WHERE ", StringComparison.Ordinal) ? sql + " AND u.[UserName] = @user" : sql + " WHERE u.[UserName] = @user";
        return (int)(await Sql.ScalarAsync(database.ConnectionString, scoped, ("@user", email)))!;
    }

    /// <summary>The goal, version, attempt, record, note, excusal, pause and account rows, each as one line of its columns in key order.</summary>
    private async Task<List<string>> SnapshotAsync() =>
    [
        .. await LinesAsync("Goals", "SELECT * FROM [Goals] ORDER BY [Id]"),
        .. await LinesAsync("Versions", "SELECT * FROM [GoalSettingsVersions] ORDER BY [GoalId], [AttemptNumber], [AppliesFrom]"),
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

    private static void AssertCreated(DemoCommunityAccountResult account)
    {
        Assert.Equal(DemoCommunityAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal("demo goals added", account.Goals!.Message);
        Assert.Equal("demo records added", account.Records!.Message);
    }

    private static void AssertAlreadyExists(DemoCommunityAccountResult account)
    {
        Assert.Equal(DemoCommunityAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.Goals);
        Assert.Null(account.Records);
    }
}
