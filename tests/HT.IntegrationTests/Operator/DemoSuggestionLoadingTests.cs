using HT.Application;
using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using HT.IntegrationTests.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Operator;

/// <summary>
/// Slice 10 US5-AS1 to AS10, FR-030 and research R-09 on SQL Server: demo suggestion loading, after the seed catalog and
/// the six earlier demo tasks, creates <c>demo16@example.com</c> to <c>demo18@example.com</c> with their custom habits,
/// habit suggestions and the catalog habits their decided suggestions created, each in one transaction, and the queue,
/// the history, the catalog and the owners' custom habits show FR-030's data at the run time T. Each test resets
/// <c>HT-IT-SEED</c> with <see cref="HtDatabase.ResetAsync"/> and builds its own provider with its own
/// <see cref="FakeTimeProvider"/> at T, so <see cref="SeedDatabaseFixture.Clock"/> is never set or moved. The default zone
/// is UTC. The instants are FR-030's "T − k days" worked out by hand. The names this class creates itself have the
/// prefix "It Dsl" or "it-dsl-".
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class DemoSuggestionLoadingTests(SeedDatabaseFixture database)
{
    private const string DemoPassword = "example2026";
    private const string AdministratorEmail = "it-dsl-admin@example.com";
    private const string ColdShowerMessage = "Many of my friends try this; it would be good to have it ready.";
    private const string StretchBreaksMessage = "Useful for anyone who works at a desk.";
    private const string Reason = "Too close to Walking.";

    /// <summary>FR-030's run time T: Friday 4 December 2026, 08:00 UTC.</summary>
    private static readonly DateTimeOffset RunTime = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    private static readonly string[] Earlier =
    [
        .. DemoDataService.DemoEmails, DemoHistoryService.DemoEmail, DemoReportService.DemoEmail, DemoPauseService.DemoEmail,
        DemoGoalChangeService.DemoEmail, .. DemoCommunity.Emails,
    ];

    private static readonly string[] NotInCatalog = ["Night jogging", "Cold shower", "Gratitude notes", "No phone in bed"];

    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task US5_AS1_a_valid_password_creates_the_three_accounts_with_their_custom_habits_and_suggestions()
    {
        await using var services = await ResetAndLoadEarlierAsync();

        var result = await LoadAsync(services);

        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(DemoSuggestions.Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertCreated);

        await using var scope = services.CreateAsyncScope();
        var accounts = scope.ServiceProvider.GetRequiredService<IAccountStore>();
        (string Email, string? Name)[] expected = [("demo16@example.com", "Demo Hana"), ("demo17@example.com", null), ("demo18@example.com", "Demo Ivo")];
        foreach (var (text, name) in expected)
        {
            Assert.True(Email.TryParse(text, out var email));
            var stored = await accounts.FindByEmailAsync(email, None);
            Assert.NotNull(stored);
            Assert.Equal((Role.RegisteredUser, name, "UTC", RunTime), (stored.Role, stored.Name, stored.StoredTimeZone, stored.CreatedAt));
        }

        Assert.Equal(6, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions]"));
        Assert.Equal(6, await CountAsync("SELECT COUNT(*) FROM [CustomHabits] c JOIN [AspNetUsers] u ON u.[Id] = c.[OwnerId] WHERE u.[UserName] IN ('demo16@example.com', 'demo17@example.com', 'demo18@example.com')"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Goals] g JOIN [AspNetUsers] u ON u.[Id] = g.[OwnerId] WHERE u.[UserName] IN ('demo16@example.com', 'demo17@example.com', 'demo18@example.com')"));
        Assert.Equal(6, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] s JOIN [CustomHabits] c ON c.[Id] = s.[CustomHabitId] AND c.[OwnerId] = s.[OwnerId] AND c.[Name] = s.[Name]"));
    }

    [Fact]
    public async Task US5_AS2_the_queue_holds_exactly_the_three_waiting_suggestions_oldest_first_with_their_senders()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, AdministratorEmail);

        var queue = await WithAsync<SuggestionReviewService, SuggestionQueueResult>(services, s => s.ListQueueAsync(administrator, None));

        Assert.Equal(SuggestionQueueOutcome.Found, queue.Outcome);
        Assert.Equal(3, queue.Count);
        Assert.Equal(
            [
                ("No phone in bed", (string?)"Leave the phone outside the bedroom at night.", Category.Health, Intent.Reduce, "smartphone", (string?)null, At(2026, 12, 1), new DateOnly(2026, 12, 1)),
                ("Gratitude notes", "Write down three things you are grateful for.", Category.Mind, Intent.Build, "pen-line", null, At(2026, 12, 2), new DateOnly(2026, 12, 2)),
                ("Cold shower", "At least 1 minute of cold water at the end of a shower.", Category.Body, Intent.Build, "droplet", ColdShowerMessage, At(2026, 12, 3), new DateOnly(2026, 12, 3)),
            ],
            queue.Entries.Select(e => (e.Name, e.Description, e.Category, e.Intent, e.Icon, e.Message, e.SentAt, e.SentOn)));

        var senders = new List<string>();
        foreach (var entry in queue.Entries)
        {
            var waiting = await WithAsync<SuggestionReviewService, WaitingSuggestionResult>(services, s => s.GetWaitingAsync(administrator, entry.Id, None));
            Assert.Equal(WaitingSuggestionOutcome.Found, waiting.Outcome);
            Assert.Equal(entry.Message, waiting.Suggestion!.Message);
            senders.Add(waiting.Suggestion.Sender);
        }

        Assert.Equal(["Demo Ivo", "demo17@example.com", "Demo Hana"], senders);
        Assert.Equal(DemoSuggestions.ExpectedQueue, queue.Entries.Zip(senders, (e, sender) => (e.Name, sender, e.Message)));
    }

    [Fact]
    public async Task US5_AS3_the_history_holds_exactly_the_three_decided_suggestions_latest_first_with_their_decisions()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, AdministratorEmail);

        var history = await WithAsync<SuggestionReviewService, SuggestionHistoryResult>(services, s => s.ListHistoryAsync(administrator, None));

        Assert.Equal(SuggestionHistoryOutcome.Found, history.Outcome);
        Assert.Equal(
            [
                ("Night jogging", "Demo Ivo", (string?)null, At(2026, 11, 28), HabitSuggestionDecision.Rejected, "Not accepted", At(2026, 11, 29), new DateOnly(2026, 11, 29), (string?)Reason),
                ("Plant care", "demo17@example.com", null, At(2026, 11, 26), HabitSuggestionDecision.SavedAsDraft, "Accepted", At(2026, 11, 27), new DateOnly(2026, 11, 27), null),
                ("Stretch breaks", "Demo Hana", StretchBreaksMessage, At(2026, 11, 24), HabitSuggestionDecision.Published, "Published in catalog", At(2026, 11, 25), new DateOnly(2026, 11, 25), null),
            ],
            history.Entries.Select(e => (e.Name, e.Sender, e.Message, e.SentAt, e.Decision, e.DecisionText, e.DecidedAt, e.DecidedOn, e.Reason)));
        Assert.Equal(DemoSuggestions.ExpectedDecided, history.Entries.Select(e => (e.Name, e.DecisionText, e.Reason)));
        Assert.Equal(
            [(Category.Body, Intent.Build, "footprints", (string?)"A short run after dark."), (Category.Home, Intent.Build, "sprout", null),
                (Category.Body, Intent.Build, "person-standing", "A few minutes of stretching after each hour at a desk.")],
            history.Entries.Select(e => (e.Category, e.Intent, e.Icon, e.Description)));
    }

    [Fact]
    public async Task US5_AS4_the_catalog_includes_Stretch_breaks_the_administrators_list_the_Draft_Plant_care_and_no_other_demo_habit()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, AdministratorEmail);

        var browse = await WithAsync<CatalogService, CatalogBrowseResult>(services, s => s.BrowseAsync(new CatalogFilter(), None));
        var stretch = Assert.Single(browse.Habits, h => h.Name == "Stretch breaks");
        Assert.Equal(
            (Category.Body, Intent.Build, "person-standing", (string?)"A few minutes of stretching after each hour at a desk.", (SuggestedStartingGoalView?)null),
            (stretch.Category, stretch.Intent, stretch.Icon, stretch.Description, stretch.MarkedSuggestedStartingGoal));
        var published = SeedCatalog.Habits.Where(h => h.State == CatalogHabitState.Published).Select(h => h.Definition.Name.Value);
        Assert.Equal(
            published.Append("Stretch breaks").Order(StringComparer.Ordinal),
            browse.Habits.Select(h => h.Name).Order(StringComparer.Ordinal));

        var list = await WithAsync<CatalogAdministrationService, CatalogHabitListResult>(services, s => s.ListAsync(administrator, null, None));
        Assert.Equal(CatalogHabitListOutcome.Found, list.Outcome);
        Assert.Equal(SeedCatalog.Habits.Count + 2, list.Total);
        var plant = Assert.Single(list.Habits, h => h.Name == "Plant care");
        Assert.Equal((Category.Home, Intent.Build, CatalogHabitState.Draft), (plant.Category, plant.Intent, plant.State));
        Assert.Equal(CatalogHabitState.Published, Assert.Single(list.Habits, h => h.Name == "Stretch breaks").State);
        Assert.DoesNotContain(list.Habits, h => NotInCatalog.Contains(h.Name));

        foreach (var id in new[] { plant.Id, stretch.Id })
        {
            var details = await WithAsync<CatalogAdministrationService, CatalogHabitAdminResult>(services, s => s.GetAsync(administrator, id, None));
            Assert.Empty(details.Habit!.SuggestedStartingGoals);
            Assert.Null(details.Habit.MarkedSuggestedStartingGoal);
        }

        var plantDetails = await WithAsync<CatalogAdministrationService, CatalogHabitAdminResult>(services, s => s.GetAsync(administrator, plant.Id, None));
        Assert.Equal(("sprout", (string?)null), (plantDetails.Habit!.Icon, plantDetails.Habit.Description));
    }

    [Fact]
    public async Task US5_AS5_the_three_accounts_custom_habits_show_FR_030s_suggestion_states()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);

        foreach (var email in DemoSuggestions.Emails)
        {
            var user = await SignInAsync(services, email);
            var list = await WithAsync<CustomHabitService, CustomHabitListResult>(services, s => s.ListAsync(user, None));
            Assert.Equal(CustomHabitListOutcome.Found, list.Outcome);
            Assert.Equal(
                DemoSuggestions.ExpectedTags[email].OrderBy(t => t.Habit, StringComparer.Ordinal),
                list.Habits.Select(h => (h.Name, h.Suggestion!.Text, h.Suggestion.Reason)).OrderBy(t => t.Name, StringComparer.Ordinal));
        }

        var demo18 = await SignInAsync(services, "demo18@example.com");
        var habits = (await WithAsync<CustomHabitService, CustomHabitListResult>(services, s => s.ListAsync(demo18, None))).Habits;
        var jogging = Assert.Single(habits, h => h.Name == "Night jogging").Suggestion!;
        Assert.Equal((HabitSuggestionStatusKind.NotAccepted, "Not accepted", (string?)Reason), (jogging.Kind, jogging.Text, jogging.Reason));
    }

    [Fact]
    public async Task US5_AS10_demo1_to_demo15_have_no_suggestion_and_their_custom_habits_no_suggestion_state()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);

        foreach (var email in Earlier)
        {
            Assert.Equal(0, await CountAsync(
                "SELECT COUNT(*) FROM [HabitSuggestions] s JOIN [AspNetUsers] u ON u.[Id] = s.[OwnerId] WHERE u.[UserName] = @user", ("@user", email)));
        }

        foreach (var email in DemoDataService.DemoEmails)
        {
            var user = await SignInAsync(services, email);
            var list = await WithAsync<CustomHabitService, CustomHabitListResult>(services, s => s.ListAsync(user, None));
            Assert.NotEmpty(list.Habits);
            Assert.All(list.Habits, h => Assert.Null(h.Suggestion));
        }
    }

    [Fact]
    public async Task US5_AS6_a_second_run_gives_already_exists_for_each_email_and_changes_nothing()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var once = await SnapshotAsync();

        var second = await LoadAsync(services);

        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, second.Outcome);
        Assert.Equal(DemoSuggestions.Emails, second.Accounts.Select(a => a.Email));
        Assert.All(second.Accounts, AssertAlreadyExists);
        Assert.Equal(once, await SnapshotAsync());
    }

    [Theory]
    [InlineData(null, "no demo password configured")]
    [InlineData("abc", "demo password does not meet the password rule")]
    public async Task US5_AS9_no_or_a_weak_demo_password_creates_nothing(string? password, string message)
    {
        await using var services = await ResetAndLoadEarlierAsync();
        var before = await SnapshotAsync();

        var result = await WithAsync<DemoSuggestionService, DemoSuggestionLoadingResult>(services, s => s.LoadAsync(password, None));

        Assert.Equal(message, result.Message);
        Assert.Empty(result.Accounts);
        Assert.Equal(before, await SnapshotAsync());
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions]"));
    }

    [Fact]
    public async Task US5_AS7_an_existing_demo17_gives_already_exists_is_left_unchanged_and_the_others_are_created()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await RegisterAsync(services, "demo17@example.com");
        var before = await Sql.ReadUserAsync(database.ConnectionString, "demo17@example.com");

        var result = await LoadAsync(services);

        AssertCreated(result.Accounts[0]);
        AssertAlreadyExists(result.Accounts[1]);
        AssertCreated(result.Accounts[2]);
        Assert.Equal(before, await Sql.ReadUserAsync(database.ConnectionString, "demo17@example.com"));
        Assert.Equal(0, await CountForAsync("demo17@example.com", "SELECT COUNT(*) FROM [CustomHabits] t JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId]"));
        Assert.Equal(0, await CountForAsync("demo17@example.com", "SELECT COUNT(*) FROM [HabitSuggestions] t JOIN [AspNetUsers] u ON u.[Id] = t.[OwnerId]"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [Name] = N'Plant care'"));
        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [Name] = N'Stretch breaks'"));
        Assert.Equal(4, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions]"));
    }

    [Fact]
    public async Task US5_AS8_a_catalog_habit_Plant_care_created_first_makes_demo17_catalog_habit_name_already_taken_with_nothing_stored()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        var administrator = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, AdministratorEmail);
        var created = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(
            administrator, new CatalogHabitInput { Name = "plant CARE", Category = Category.Mind, Intent = Intent.Build, Icon = "brain" }, None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);

        var result = await LoadAsync(services);

        var refused = result.Accounts[1];
        Assert.Equal(("demo17@example.com", DemoSuggestionAccountOutcome.CatalogHabitNameTaken, "catalog habit name already taken"), (refused.Email, refused.Outcome, refused.Message));
        Assert.Null(refused.CustomHabitsMessage);
        Assert.Null(refused.SuggestionsMessage);
        AssertCreated(result.Accounts[0]);
        AssertCreated(result.Accounts[2]);
        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, "demo17@example.com"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CustomHabits] WHERE [Name] IN (N'Gratitude notes', N'Plant care')"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Name] IN (N'Gratitude notes', N'Plant care')"));
        var plants = await Sql.QueryAsync(database.ConnectionString, "SELECT [Name], [Category], [State] FROM [CatalogHabits] WHERE [NameKey] = @key", ("@key", "PLANT CARE"));
        var plant = Assert.Single(plants);
        Assert.Equal(("plant CARE", "Mind", "Draft"), ((string)plant["Name"]!, (string)plant["Category"]!, (string)plant["State"]!));
        Assert.Equal(4, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions]"));
    }

    [Fact]
    public async Task A_write_failure_in_the_middle_of_an_account_leaves_no_row_of_it_and_names_no_habit_message_reason_or_name()
    {
        const string email = "it-dsl-rollback@example.com";
        await using var services = await ResetAndBuildAsync();
        Assert.True(Email.TryParse(email, out var parsed));
        Assert.True(SuggestionMessage.TryCreate("It Dsl Zqmessage", out var message, out _));
        var catalogHabit = HabitOf("It Dsl Zqpublished");
        var habit = HabitOf("It Dsl Zqhabit");

        // A second custom habit with the first one's name is refused by the owner's name key, after the account and the
        // first custom habit are written: the writer's fault rolls them back.
        DemoSuggestedHabit[] habits =
        [
            new(catalogHabit, new DemoSuggestion(RunTime.AddDays(-2), message, HabitSuggestionDecision.Published, RunTime.AddDays(-1), null)),
            new(habit, new DemoSuggestion(RunTime.AddDays(-1), message, null, null, null)),
            new(habit, new DemoSuggestion(RunTime.AddDays(-1), null, null, null, null)),
        ];

        InvalidOperationException exception;
        await using (var scope = services.CreateAsyncScope())
        {
            exception = await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IDemoSuggestionStore>()
                .CreateDemoSuggesterAsync(parsed, DemoPassword, new DemoAccountProfile("It Dsl Zqname", NamedTimeZone.Utc, RunTime), habits, None));
        }

        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, email));
        foreach (var table in new[] { "CustomHabits", "HabitSuggestions", "CatalogHabits" })
        {
            Assert.Equal(0, await CountAsync($"SELECT COUNT(*) FROM [{table}]"));
        }

        Assert.Null(exception.InnerException);
        Assert.StartsWith("Demo suggester account creation failed", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Zq", exception.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task The_store_writes_each_accounts_orders_of_sending_and_deciding_in_the_order_of_their_instants()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);

        // Each account is its own transaction, written in DemoSuggestions.Emails order, so the orders follow the instants
        // within one account and every account's orders come after the previous account's.
        var rows = await Sql.QueryAsync(
            database.ConnectionString,
            "SELECT u.[UserName], s.[SentAt], s.[SentOrder], s.[DecidedAt], s.[DecidedOrder] FROM [HabitSuggestions] s JOIN [AspNetUsers] u ON u.[Id] = s.[OwnerId]");
        var previous = 0L;
        foreach (var email in DemoSuggestions.Emails)
        {
            var own = rows.Where(r => (string)r["UserName"]! == email).ToList();
            var events = own.Select(r => (At: (DateTimeOffset)r["SentAt"]!, Order: (long)r["SentOrder"]!))
                .Concat(own.Where(r => r["DecidedAt"] is not null).Select(r => (At: (DateTimeOffset)r["DecidedAt"]!, Order: (long)r["DecidedOrder"]!)))
                .ToList();

            Assert.Equal(3, events.Count);
            Assert.Equal(events.OrderBy(e => e.Order).Select(e => e.At), events.OrderBy(e => e.At).Select(e => e.At));
            Assert.Equal(events.OrderBy(e => e.At).Select(e => e.Order), events.OrderBy(e => e.Order).Select(e => e.Order));
            Assert.Equal(3, events.Select(e => e.Order).Distinct().Count());
            Assert.True(events.Min(e => e.Order) > previous);
            previous = events.Max(e => e.Order);
        }
    }

    /// <summary>Resets <c>HT-IT-SEED</c> and builds the application over it with a clock of its own at <see cref="RunTime"/>.</summary>
    private async Task<ServiceProvider> ResetAndBuildAsync()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var collection = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        collection.AddSingleton<TimeProvider>(new FakeTimeProvider(RunTime));
        return collection.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    /// <summary>The reset database with the seed catalog and the six earlier demo tasks, each creating its accounts.</summary>
    private async Task<ServiceProvider> ResetAndLoadEarlierAsync()
    {
        var services = await ResetAndBuildAsync();
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        Assert.Equal(DemoLoadingOutcome.Loaded, (await provider.GetRequiredService<DemoDataService>().LoadAsync(DemoPassword, None)).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoHistoryService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoReportService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoPauseService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.Equal(DemoAccountOutcome.Created, Assert.Single((await provider.GetRequiredService<DemoGoalChangeService>().LoadAsync(DemoPassword, None)).Accounts).Outcome);
        Assert.All((await provider.GetRequiredService<DemoCommunityService>().LoadAsync(DemoPassword, None)).Accounts,
            a => Assert.Equal(DemoCommunityAccountOutcome.Created, a.Outcome));
        return services;
    }

    private static Task<DemoSuggestionLoadingResult> LoadAsync(IServiceProvider services) =>
        WithAsync<DemoSuggestionService, DemoSuggestionLoadingResult>(services, s => s.LoadAsync(DemoPassword, None));

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static DateTimeOffset At(int year, int month, int day) => new(year, month, day, 8, 0, 0, TimeSpan.Zero);

    private static HabitDefinition HabitOf(string name) =>
        HabitDefinition.TryCreate(name, null, Category.Mind, Intent.Build, "brain", out var definition, out _)
            ? definition
            : throw new ArgumentException("The test habit is not valid.", nameof(name));

    private static async Task<ActingUser> SignInAsync(IServiceProvider services, string email)
    {
        var signIn = await WithAsync<AccountService, SignInResult>(services, s => s.SignInAsync(email, DemoPassword, None));
        Assert.Equal(SignInOutcome.SignedIn, signIn.Outcome);
        return signIn.ActingUser!;
    }

    private static async Task RegisterAsync(IServiceProvider services, string email)
    {
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, DemoPassword, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
    }

    private async Task<int> CountAsync(string sql, params (string Name, object Value)[] parameters) =>
        (int)(await Sql.ScalarAsync(database.ConnectionString, sql, parameters))!;

    /// <summary>Runs <paramref name="sql"/>, which joins the account as <c>u</c>, for the account <paramref name="email"/> only.</summary>
    private Task<int> CountForAsync(string email, string sql) =>
        CountAsync(sql + " WHERE u.[UserName] = @user", ("@user", email));

    /// <summary>The account, custom habit, catalog habit and suggestion rows, each as one line of its columns in key order.</summary>
    private async Task<List<string>> SnapshotAsync() =>
    [
        .. await LinesAsync("Accounts", "SELECT [UserName], [Name], [TimeZone], [CreatedAt], [PasswordHash] FROM [AspNetUsers] ORDER BY [UserName]"),
        .. await LinesAsync("CustomHabits", "SELECT * FROM [CustomHabits] ORDER BY [Id]"),
        .. await LinesAsync("CatalogHabits", "SELECT * FROM [CatalogHabits] ORDER BY [Id]"),
        .. await LinesAsync("Suggestions", "SELECT * FROM [HabitSuggestions] ORDER BY [Id]"),
    ];

    private async Task<List<string>> LinesAsync(string table, string sql)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString, sql);
        return rows
            .Select(row => table + " " + string.Join(" | ", row.OrderBy(c => c.Key, StringComparer.Ordinal).Select(c => $"{c.Key}={c.Value}")))
            .ToList();
    }

    private static void AssertCreated(DemoSuggestionAccountResult account)
    {
        Assert.Equal(DemoSuggestionAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal("demo custom habits added", account.CustomHabitsMessage);
        Assert.Equal("demo suggestions added", account.SuggestionsMessage);
    }

    private static void AssertAlreadyExists(DemoSuggestionAccountResult account)
    {
        Assert.Equal(DemoSuggestionAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.CustomHabitsMessage);
        Assert.Null(account.SuggestionsMessage);
    }
}
