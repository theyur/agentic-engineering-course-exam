using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Time;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Operator;

/// <summary>
/// Slice 11 US5-AS1 to AS5, FR-050, HP-010 and research R-12 on SQL Server: demo administration loading, after the seed
/// catalog and the seven earlier demo tasks, creates <c>demo19@example.com</c> to <c>demo22@example.com</c>, each in one
/// transaction with its deactivation and feedback items, and the feedback list, the account list, the Open count, sign-in
/// and the community views show FR-050's data at the run time T. Each test resets <c>HT-IT-SEED</c> with
/// <see cref="HtDatabase.ResetAsync"/> and builds its own provider with its own <see cref="FakeTimeProvider"/> at T, so
/// <see cref="SeedDatabaseFixture.Clock"/> is never set or moved; every log line goes to a <see cref="LogCapture"/>. The
/// instants are FR-050's "T − k days" worked out by hand (tasks.md "Conventions"). The administrator lives in
/// <c>Europe/Kyiv</c> (UTC+2 in November and December), so each date shown is the same day as its UTC instant. The
/// emails this class creates itself start with "it-dal-".
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class DemoAdministrationLoadingTests(SeedDatabaseFixture database)
{
    private const string DemoPassword = "example2026";
    private const string AdministratorEmail = "it-dal-admin@example.com";
    private const string Reason = "Demo: misuse of the community display name.";
    private const string Note = "No action needed.";
    private const string RecordMessage = "The Record button on Today does nothing on my phone.";
    private const string ThanksMessage = "Thanks, a calm and clear app.";
    private const string SundayMessage = "Could the week start on Sunday for me?";
    private const string StretchingMessage = "Please add Stretching to the catalog.";

    /// <summary>FR-050's run time T (Conventions): Saturday 5 December 2026, 08:00 UTC.</summary>
    private static readonly DateTimeOffset RunTime = new(2026, 12, 5, 8, 0, 0, TimeSpan.Zero);

    private static readonly string[] Emails = ["demo19@example.com", "demo20@example.com", "demo21@example.com", "demo22@example.com"];

    private readonly LogCapture _log = new();

    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task US5_AS1_each_account_is_created_and_the_feedback_list_All_holds_exactly_FR_050s_four_items()
    {
        await using var services = await ResetAndLoadEarlierAsync();

        var result = await LoadAsync(services);

        Assert.Equal(DemoAdministrationLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, a => Assert.Equal((DemoAdministrationAccountOutcome.Created, "created"), (a.Outcome, a.Message)));

        var administrator = await AdministratorAsync(services);
        var all = await WithAsync<FeedbackReviewService, FeedbackListResult>(services, s => s.ListAsync(administrator, FeedbackFilter.All, null, None));
        Assert.Equal(FeedbackListOutcome.Found, all.Outcome);
        Assert.Equal(
            [
                ("demo20@example.com", FeedbackTopic.SomethingDoesNotWork, "Something does not work", RecordMessage, FeedbackState.Open, "Open", At(2026, 12, 4), new DateOnly(2026, 12, 4), new TimeOnly(10, 0)),
                ("demo21@example.com", FeedbackTopic.IdeaForTheApp, "Idea for the app", SundayMessage, FeedbackState.Open, "Open", At(2026, 12, 3), new DateOnly(2026, 12, 3), new TimeOnly(10, 0)),
                ("demo22@example.com", FeedbackTopic.CatalogContent, "Catalog content", StretchingMessage, FeedbackState.Open, "Open", At(2026, 12, 2), new DateOnly(2026, 12, 2), new TimeOnly(10, 0)),
                ("demo20@example.com", FeedbackTopic.Other, "Other", ThanksMessage, FeedbackState.Resolved, "Resolved", At(2026, 11, 27), new DateOnly(2026, 11, 27), new TimeOnly(10, 0)),
            ],
            all.Items.Select(i => (i.SenderEmail, i.Topic, i.TopicText, i.Message, i.State, i.StateText, i.SentAt, i.SentOn, i.SentAtTime)));

        // Reading the Resolved item gives its internal note; the Open ones have none.
        var notes = new List<string?>();
        foreach (var item in all.Items)
        {
            var read = await WithAsync<FeedbackReviewService, FeedbackReadResult>(services, s => s.GetAsync(administrator, item.Id, None));
            Assert.Equal(FeedbackReadOutcome.Found, read.Outcome);
            notes.Add(read.Feedback!.InternalNote);
        }

        Assert.Equal([null, null, null, Note], notes);
    }

    [Fact]
    public async Task US5_AS1_the_account_list_shows_demo19_deactivated_and_demo20_to_demo22_active_and_not_taking_part()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await AdministratorAsync(services);

        var list = await WithAsync<AccountAdministrationService, AccountListResult>(services, s => s.ListAsync(administrator, AccountStateFilter.All, "demo", None));

        Assert.Equal(AccountListOutcome.Found, list.Outcome);
        var own = list.Accounts.Where(a => Emails.Contains(a.Email)).ToList();
        var november = new DateOnly(2026, 11, 1);
        Assert.Equal(
            [
                ("demo19@example.com", november, "November 2026", AccountState.Deactivated, "Deactivated", (DateOnly?)new DateOnly(2026, 12, 4), (string?)Reason, (string?)null, (string?)null),
                ("demo20@example.com", november, "November 2026", AccountState.Active, "Active", null, null, null, "Not taking part"),
                ("demo21@example.com", november, "November 2026", AccountState.Active, "Active", null, null, null, "Not taking part"),
                ("demo22@example.com", november, "November 2026", AccountState.Active, "Active", null, null, null, "Not taking part"),
            ],
            own.Select(a => (a.Email, a.RegisteredMonth!.Value, a.RegisteredMonthText!, a.State, a.StateText, a.DeactivatedOn, a.DeactivationReason, a.PublicDisplayName, a.CommunityStateText)));

        // The stored facts behind the list: no name, the Kyiv zone, created at T − 10 days, not taking part.
        foreach (var email in Emails)
        {
            var user = await Sql.ReadUserAsync(database.ConnectionString, email);
            Assert.NotNull(user);
            Assert.Equal(
                ((object?)null, (object?)"Europe/Kyiv", (object?)At(2026, 11, 25), (object?)false, (object?)null),
                (user["Name"], user["TimeZone"], user["CreatedAt"], user["TakesPartInCommunity"], user["PublicDisplayName"]));
        }

        var demo19 = await Sql.ReadUserAsync(database.ConnectionString, "demo19@example.com");
        Assert.Equal(((object?)At(2026, 12, 4), (object?)Reason), (demo19!["DeactivatedAt"], demo19["DeactivationReason"]));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Goals] g JOIN [AspNetUsers] u ON u.[Id] = g.[OwnerId] WHERE u.[UserName] LIKE 'demo19%' OR u.[UserName] LIKE 'demo2_@example.com'"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CustomHabits] c JOIN [AspNetUsers] u ON u.[Id] = c.[OwnerId] WHERE u.[UserName] LIKE 'demo19%' OR u.[UserName] LIKE 'demo2_@example.com'"));
    }

    [Fact]
    public async Task US5_AS2_a_second_run_gives_already_exists_for_each_email_and_changes_nothing()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var once = await SnapshotAsync();

        var second = await LoadAsync(services);

        Assert.Equal(DemoAdministrationLoadingOutcome.Loaded, second.Outcome);
        Assert.Equal(Emails, second.Accounts.Select(a => a.Email));
        Assert.All(second.Accounts, a => Assert.Equal((DemoAdministrationAccountOutcome.AlreadyExists, "already exists"), (a.Outcome, a.Message)));
        Assert.Equal(once, await SnapshotAsync());
    }

    [Theory]
    [InlineData(null, "no demo password configured")]
    [InlineData("abc", "demo password does not meet the password rule")]
    public async Task No_or_a_weak_demo_password_creates_nothing(string? password, string message)
    {
        await using var services = await ResetAndLoadEarlierAsync();
        var before = await SnapshotAsync();

        var result = await WithAsync<DemoAdministrationService, DemoAdministrationLoadingResult>(services, s => s.LoadAsync(password, None));

        Assert.Equal(message, result.Message);
        Assert.Empty(result.Accounts);
        Assert.Equal(before, await SnapshotAsync());
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Feedback]"));
    }

    [Fact]
    public async Task An_existing_demo21_gives_already_exists_is_left_unchanged_and_the_others_are_created()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, "demo21@example.com");
        var before = await Sql.ReadUserAsync(database.ConnectionString, "demo21@example.com");

        var result = await LoadAsync(services);

        Assert.Equal(
            [DemoAdministrationAccountOutcome.Created, DemoAdministrationAccountOutcome.Created, DemoAdministrationAccountOutcome.AlreadyExists, DemoAdministrationAccountOutcome.Created],
            result.Accounts.Select(a => a.Outcome));
        Assert.Equal(before, await Sql.ReadUserAsync(database.ConnectionString, "demo21@example.com"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Feedback] f JOIN [AspNetUsers] u ON u.[Id] = f.[SenderId] WHERE u.[UserName] = N'demo21@example.com'"));
        Assert.Equal(3, await CountAsync("SELECT COUNT(*) FROM [Feedback]"));
    }

    [Fact]
    public async Task US5_AS3_the_community_views_are_the_same_as_after_demo_suggestion_loading()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        var before = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));

        await LoadAsync(services);

        var after = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));
        Assert.Equal(before.Community, after.Community);
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [AspNetUsers] WHERE [TakesPartInCommunity] = 1 AND ([UserName] LIKE 'demo19%' OR [UserName] LIKE 'demo2_@example.com')"));
    }

    [Fact]
    public async Task US5_AS4_the_Open_count_is_3_then_2_after_a_resolve_and_3_after_a_registered_user_sends_one()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await AdministratorAsync(services);

        Assert.Equal(3, await CountOpenAsync(services, administrator));

        var open = await WithAsync<FeedbackReviewService, FeedbackListResult>(services, s => s.ListAsync(administrator, FeedbackFilter.Open, null, None));
        var first = open.Items[0].Id;
        var resolved = await WithAsync<FeedbackReviewService, FeedbackStateResult>(services, s => s.ResolveAsync(administrator, first, None));
        Assert.Equal(FeedbackStateOutcome.Resolved, resolved.Outcome);
        Assert.Equal(2, await CountOpenAsync(services, administrator));

        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, "it-dal-sender@example.com");
        var sent = await WithAsync<FeedbackService, FeedbackSendResult>(services, s => s.SendAsync(user, FeedbackTopic.Other, "It-Dal one more", None));
        Assert.Equal(FeedbackSendOutcome.Sent, sent.Outcome);
        Assert.Equal(3, await CountOpenAsync(services, administrator));
    }

    [Fact]
    public async Task US5_AS5_demo19_with_the_demo_password_gives_the_deactivated_sign_in_result_and_the_others_sign_in()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);

        var refused = await WithAsync<AccountService, SignInResult>(services, s => s.SignInAsync("demo19@example.com", DemoPassword, None));

        Assert.Equal(SignInOutcome.Deactivated, refused.Outcome);
        Assert.Equal("This account is deactivated. Contact the administrators.", refused.Message);
        Assert.Null(refused.ActingUser);
        foreach (var email in Emails.Skip(1))
        {
            var signIn = await WithAsync<AccountService, SignInResult>(services, s => s.SignInAsync(email, DemoPassword, None));
            Assert.Equal(SignInOutcome.SignedIn, signIn.Outcome);
        }
    }

    [Fact]
    public async Task HP_010_no_log_line_holds_a_feedback_message_the_note_or_the_reason()
    {
        await using var services = await ResetAndLoadEarlierAsync();
        await LoadAsync(services);
        var administrator = await AdministratorAsync(services);
        var all = await WithAsync<FeedbackReviewService, FeedbackListResult>(services, s => s.ListAsync(administrator, FeedbackFilter.All, null, None));
        foreach (var item in all.Items)
        {
            await WithAsync<FeedbackReviewService, FeedbackReadResult>(services, s => s.GetAsync(administrator, item.Id, None));
        }

        await WithAsync<AccountAdministrationService, AccountListResult>(services, s => s.ListAsync(administrator, AccountStateFilter.All, null, None));
        await WithAsync<AccountService, SignInResult>(services, s => s.SignInAsync("demo19@example.com", DemoPassword, None));

        Assert.NotEmpty(_log.Entries);
        _log.AssertContainsNone(RecordMessage, ThanksMessage, SundayMessage, StretchingMessage, Note, Reason, "misuse");
    }

    [Fact]
    public async Task A_write_failure_after_the_account_leaves_no_row_of_it_and_names_no_message_note_or_reason()
    {
        const string email = "it-dal-rollback@example.com";
        await using var services = await ResetAndBuildAsync();
        Assert.True(Email.TryParse(email, out var parsed));
        Assert.True(FeedbackMessage.TryCreate("It Dal Zqmessage", out var message, out _));
        Assert.True(DeactivationReason.TryCreate("It Dal Zqreason", out var reason, out _));
        Assert.True(InternalNote.TryCreate("It Dal Zqnote", out var note, out _));
        Assert.True(NamedTimeZone.TryParse("Europe/Kyiv", out var kyiv));

        // An undefined topic is refused by the Feedback table's topic check after the account and the first item are
        // written: the writer's fault rolls them back. DemoFeedback refuses an undefined topic, so the row is built from a
        // valid record and the topic is changed with a `with` expression that skips the check of the positional property.
        var bad = new DemoFeedback(FeedbackTopic.Other, message, RunTime, false, note);
        DemoFeedback[] feedback = [new(FeedbackTopic.Other, message, RunTime.AddDays(-1), true, note), Unchecked(bad)];

        InvalidOperationException exception;
        await using (var scope = services.CreateAsyncScope())
        {
            exception = await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IDemoAdministrationStore>()
                .CreateDemoAdministrationAccountAsync(
                    parsed, DemoPassword, new DemoAccountProfile(null, kyiv, RunTime), new DemoDeactivation(RunTime, reason), feedback, None));
        }

        Assert.Equal(0, await Sql.CountUsersAsync(database.ConnectionString, email));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Feedback]"));
        Assert.Null(exception.InnerException);
        Assert.StartsWith("Demo administration account creation failed", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Zq", exception.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A copy of <paramref name="valid"/> with an undefined topic, which only the database refuses.</summary>
    private static DemoFeedback Unchecked(DemoFeedback valid)
    {
        var copy = valid with { };
        typeof(DemoFeedback).GetField("<Topic>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(copy, (FeedbackTopic)99);
        return copy;
    }

    /// <summary>Resets <c>HT-IT-SEED</c> and builds the application over it with a clock of its own at <see cref="RunTime"/>.</summary>
    private async Task<ServiceProvider> ResetAndBuildAsync()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var collection = new ServiceCollection()
            .AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.SetMinimumLevel(LogLevel.Trace);
                logging.AddProvider(_log);
            })
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        collection.AddSingleton<TimeProvider>(new FakeTimeProvider(RunTime));
        return collection.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    /// <summary>The reset database with the seed catalog and the seven earlier demo tasks, each creating its accounts.</summary>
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
        Assert.All((await provider.GetRequiredService<DemoSuggestionService>().LoadAsync(DemoPassword, None)).Accounts,
            a => Assert.Equal(DemoSuggestionAccountOutcome.Created, a.Outcome));
        return services;
    }

    private static Task<DemoAdministrationLoadingResult> LoadAsync(IServiceProvider services) =>
        WithAsync<DemoAdministrationService, DemoAdministrationLoadingResult>(services, s => s.LoadAsync(DemoPassword, None));

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>An administrator in <c>Europe/Kyiv</c>, created through the public account store port.</summary>
    private static async Task<ActingUser> AdministratorAsync(IServiceProvider services)
    {
        Assert.True(Email.TryParse(AdministratorEmail, out var email));
        Assert.True(NamedTimeZone.TryParse("Europe/Kyiv", out var kyiv));
        await using var scope = services.CreateAsyncScope();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>()
            .CreateAsync(email, Role.Administrator, HabitAccounts.Password, new NewAccountProfile(null, kyiv, RunTime.AddDays(-30)), None);
        var account = created.Account ?? throw new InvalidOperationException("The test email is taken.");
        return ActingUser.ForAccount(account.Id, account.Role);
    }

    private static async Task<int> CountOpenAsync(IServiceProvider services, ActingUser administrator)
    {
        var count = await WithAsync<FeedbackReviewService, FeedbackCountResult>(services, s => s.CountOpenAsync(administrator, None));
        Assert.Equal(FeedbackCountOutcome.Found, count.Outcome);
        return count.Count;
    }

    private static DateTimeOffset At(int year, int month, int day) => new(year, month, day, 8, 0, 0, TimeSpan.Zero);

    private async Task<int> CountAsync(string sql) =>
        (int)(await Sql.ScalarAsync(database.ConnectionString, sql))!;

    /// <summary>The account and feedback rows, each as one line of its columns in key order.</summary>
    private async Task<List<string>> SnapshotAsync() =>
    [
        .. await LinesAsync("Accounts", "SELECT [UserName], [Name], [TimeZone], [CreatedAt], [PasswordHash], [DeactivatedAt], [DeactivationReason], [TakesPartInCommunity] FROM [AspNetUsers] ORDER BY [UserName]"),
        .. await LinesAsync("Feedback", "SELECT * FROM [Feedback] ORDER BY [Id]"),
    ];

    private async Task<List<string>> LinesAsync(string table, string sql)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString, sql);
        return rows
            .Select(row => table + " " + string.Join(" | ", row.OrderBy(c => c.Key, StringComparer.Ordinal).Select(c => $"{c.Key}={c.Value}")))
            .ToList();
    }
}
