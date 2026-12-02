using System.Text.Json;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using static HT.IntegrationTests.Goals.GoalSamples;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 9 T041 (FR-001 to FR-003, FR-018): taking part through the use cases over the real stores on SQL Server. An
/// account registered through <see cref="AccountService"/> reads its participation, takes part, renames, turns off and on
/// again, each step read back through <see cref="CommunityService"/>; turning off changes none of its goals, records,
/// notes, excusals, pauses or attempts, read through the existing use cases before and after; an administrator is refused
/// and its row stays as it was. The test builds its own provider with its own <see cref="FakeTimeProvider"/> over the
/// fixture's connection string and moves only that clock: the goal "Reading, 20 min every day" (UTC) starts on Monday 9
/// November 2026, created at 08:00Z that day; 25 min with a note are recorded on Friday 13 at 12:00Z; at Wednesday 18,
/// 10:00Z Tuesday 17 is excused and Monday 23 to Friday 27 paused, each with a reason, and participation changes. Shared
/// database: emails start with "it-cwf-" and names with "Icw-" and a fresh suffix.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class ParticipationWorkflowTests(DatabaseFixture database)
{
    private static readonly DateOnly Mon9 = new(2026, 11, 9);
    private static readonly DateOnly Fri13 = new(2026, 11, 13);
    private static readonly DateOnly Tue17 = new(2026, 11, 17);
    private static readonly DateOnly Mon23 = new(2026, 11, 23);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);
    private static readonly DateOnly Sun29 = new(2026, 11, 29);

    private static readonly DateTimeOffset ClockStart = new(2026, 11, 9, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Fri13Noon = new(2026, 11, 13, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Wed18TenOClock = new(2026, 11, 18, 10, 0, 0, TimeSpan.Zero);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static GoalTargetFields Reading20MinDaily => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Duration, Amount = 20, DurationUnit = DurationUnit.Minutes,
        ScheduleKind = ScheduleKind.FixedDays, Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    [Fact]
    public async Task A_registered_account_reads_takes_part_renames_turns_off_and_on_again()
    {
        var clock = new FakeTimeProvider(Wed18TenOClock);
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var user = await RegisterAsync(services, $"it-cwf-steps-{suffix}@example.com");

        Assert.Equal(new ParticipationView(false, null, null, null), await ReadAsync(services, user));

        await AssertSavedAsync(services, user, true, $"  Icw-{suffix} Anna K.  ", "You take part in community comparison.");
        Assert.Equal(new ParticipationView(true, $"Icw-{suffix} Anna K.", null, CommunityTexts.NotInABandYet), await ReadAsync(services, user));

        await AssertSavedAsync(services, user, true, $"Icw-{suffix} Anna Kovalenko", "You take part in community comparison.");
        Assert.Equal($"Icw-{suffix} Anna Kovalenko", (await ReadAsync(services, user)).PublicDisplayName);

        await AssertSavedAsync(services, user, false, null, "You no longer take part. Your private history stays.");
        Assert.Equal(new ParticipationView(false, $"Icw-{suffix} Anna Kovalenko", null, null), await ReadAsync(services, user));

        await AssertSavedAsync(services, user, true, $"Icw-{suffix} Anna Kovalenko", "You take part in community comparison.");
        Assert.Equal(new ParticipationView(true, $"Icw-{suffix} Anna Kovalenko", null, CommunityTexts.NotInABandYet), await ReadAsync(services, user));
    }

    [Fact]
    public async Task Turning_off_changes_no_goal_record_note_excusal_pause_or_attempt()
    {
        var clock = new FakeTimeProvider(ClockStart);
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var user = await RegisterAsync(services, $"it-cwf-private-{suffix}@example.com");
        var habit = new GoalHabit(await CatalogHabitAsync(services, $"Icw Reading {suffix}"), HabitKind.Catalog);
        var goal = await CreateGoalAsync(services, user, habit);

        clock.SetUtcNow(Fri13Noon);
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(services,
            s => s.RecordAsync(user, goal, Fri13, new RecordInput { Amount = 25, Note = $"Icw note {suffix}" }, None));
        Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);

        clock.SetUtcNow(Wed18TenOClock);
        var excused = await WithAsync<ExcusalService, ExcuseResult>(services, s => s.ExcuseAsync(user, goal, Tue17, $"Icw excusal {suffix}", None));
        Assert.Equal(ExcuseOutcome.Excused, excused.Outcome);
        var paused = await WithAsync<PauseService, PauseResult>(services, s => s.PauseAsync(user, goal, Mon23, Fri27, $"Icw pause {suffix}", None));
        Assert.Equal(PauseOutcome.Paused, paused.Outcome);
        await AssertSavedAsync(services, user, true, $"Icw-{suffix} Private", "You take part in community comparison.");
        var before = await PrivateHistoryAsync(services, user, goal);

        await AssertSavedAsync(services, user, false, null, "You no longer take part. Your private history stays.");

        Assert.Equal(before, await PrivateHistoryAsync(services, user, goal));
        Assert.Contains($"Icw note {suffix}", before, StringComparison.Ordinal);
        Assert.Contains($"Icw excusal {suffix}", before, StringComparison.Ordinal);
        Assert.Contains($"Icw pause {suffix}", before, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_administrator_is_refused_and_its_row_is_unchanged()
    {
        var clock = new FakeTimeProvider(Wed18TenOClock);
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var admin = await AdministratorAsync(services, $"it-cwf-admin-{suffix}@example.com");
        var before = await RowAsync(admin.AccountId!.Value);

        var read = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(admin, None));
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services,
            s => s.SaveParticipationAsync(admin, true, $"Icw-{suffix} Admin", None));

        Assert.Equal((ParticipationReadOutcome.NotForAdministrators, "Community comparison is for registered users."), (read.Outcome, read.Message));
        Assert.Null(read.Participation);
        Assert.Equal((ParticipationSaveOutcome.NotForAdministrators, "Community comparison is for registered users."), (saved.Outcome, saved.Message));
        Assert.Equal(before, await RowAsync(admin.AccountId!.Value));
        Assert.Equal("False||", before);
    }

    /// <summary>The goal's attempts, history, recent notes and pauses as the owner's use cases give them, as one JSON text.</summary>
    private static async Task<string> PrivateHistoryAsync(IServiceProvider services, ActingUser user, GoalId goal)
    {
        var attempts = await WithAsync<AttemptService, AttemptListResult>(services, s => s.GetAttemptsAsync(user, goal, None));
        var history = await WithAsync<RecordingService, HistoryResult>(services, s => s.GetHistoryAsync(user, goal, Mon9, Sun29, None));
        var notes = await WithAsync<RecordingService, RecentNotesResult>(services, s => s.GetRecentNotesAsync(user, goal, None));
        var pauses = await WithAsync<PauseService, PausesResult>(services, s => s.GetPausesAsync(user, goal, None));
        Assert.Equal(AttemptListOutcome.Found, attempts.Outcome);
        Assert.Equal(HistoryOutcome.Found, history.Outcome);
        Assert.Equal(PausesOutcome.Found, pauses.Outcome);
        return JsonSerializer.Serialize(new object[] { attempts, history, notes, pauses });
    }

    private async Task<string> RowAsync(AccountId account)
    {
        var row = Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            "SELECT [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey] FROM [AspNetUsers] WHERE [Id] = @id",
            ("@id", account.Value)));
        return string.Join("|", row.Values);
    }

    private static async Task AssertSavedAsync(IServiceProvider services, ActingUser user, bool takesPart, string? name, string message)
    {
        var result = await WithAsync<CommunityService, ParticipationSaveResult>(services,
            s => s.SaveParticipationAsync(user, takesPart, name, None));
        Assert.Equal((ParticipationSaveOutcome.Saved, message), (result.Outcome, result.Message));
    }

    private static async Task<ParticipationView> ReadAsync(IServiceProvider services, ActingUser user)
    {
        var result = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(user, None));
        Assert.Equal(ParticipationReadOutcome.Found, result.Outcome);
        return result.Participation!;
    }

    /// <summary>Registers through <see cref="AccountService"/> (deleting an earlier account with this email).</summary>
    private async Task<ActingUser> RegisterAsync(IServiceProvider services, string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, HabitAccounts.Password, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private async Task<ActingUser> AdministratorAsync(IServiceProvider services, string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        Assert.True(Email.TryParse(email, out var parsed));
        await using var scope = services.CreateAsyncScope();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>()
            .CreateAsync(parsed, Role.Administrator, HabitAccounts.Password, HT.IntegrationTests.Accounts.TestProfiles.Utc, None);
        var account = created.Account ?? throw new InvalidOperationException("The test email is taken.");
        return ActingUser.ForAccount(account.Id, account.Role);
    }

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider services, ActingUser user, GoalHabit habit)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(services,
            s => s.CreateAsync(user, new GoalInput { Habit = habit, Target = Reading20MinDaily, StartDate = Mon9 }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>The application as the integration tests build it, with the test's own clock.</summary>
    private ServiceProvider BuildServices(FakeTimeProvider clock)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(clock);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
