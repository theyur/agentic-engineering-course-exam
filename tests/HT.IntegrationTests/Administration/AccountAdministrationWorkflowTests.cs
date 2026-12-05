using System.Text.Json;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using SignInResult = HT.Application.Accounts.SignInResult;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Administration;

/// <summary>
/// US3 on SQL Server (specs/012 FR-020 to FR-026, US3-AS1 to AS16, SC-001, SC-004): deactivating and reactivating
/// through <see cref="AccountAdministrationService"/> with the results and list states, sign-in after deactivation, every
/// value of the account kept (FR-026), the renewed security stamp, the administrator target, no administrator in the list,
/// a deactivated account's waiting habit suggestion still decided, and no private value in a list entry (research R-11).
/// <c>HT-IT</c> is shared, so emails start with "it-aw-" and the checks read only this test's rows. The fixture's clock
/// (Wednesday 11 November 2026, 09:00Z) is never set: it is the deactivation's time.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class AccountAdministrationWorkflowTests(DatabaseFixture database)
{
    private const string Password = HabitAccounts.Password;
    private const string AccountName = "Zqawaccount Olena";
    private const string GoalName = "Zqawgoal morning";
    private const string NoteText = "Zqawnote felt strong";
    private const string HabitName = "It-Aw Zqawhabit cold shower";
    private const string PauseReason = "Zqawpause travel";
    private const string ExcusalReason = "Zqawexcusal sick";
    private const string EndingNote = "Zqawending stopped";
    private const string Reason = "Spam display name x7";

    private static readonly DateOnly Wed11 = new(2026, 11, 11);
    private static readonly DateOnly Thu12 = new(2026, 11, 12);
    private static readonly DateOnly Fri13 = new(2026, 11, 13);

    private static CancellationToken None => CancellationToken.None;

    private static GoalTargetFields YesNoEveryDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private Task<T> AdministrationAsync<T>(Func<AccountAdministrationService, Task<T>> call) => WithAsync(call);

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private Task<ActingUser> AdministratorAsync(string email) => SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, email);

    private Task<SignInResult> SignInAsync(string email, string password) =>
        WithAsync<AccountService, SignInResult>(s => s.SignInAsync(email, password, None));

    private Task<AccountListResult> ListAsync(ActingUser admin, AccountStateFilter filter, string? search) =>
        AdministrationAsync(s => s.ListAsync(admin, filter, search, None));

    private static string Json(object? result) => JsonSerializer.Serialize(result, result?.GetType() ?? typeof(object));

    /// <summary>Registers through <see cref="AccountService"/> with an account name and the Kyiv zone.</summary>
    private async Task<ActingUser> NamedUserAsync(string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(s => s.RegisterAsync(email, Password, "Europe/Kyiv", AccountName, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private async Task<string?> SecurityStampAsync(ActingUser user)
    {
        await using var scope = database.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<HtUser>>();
        var stored = await users.FindByIdAsync(user.AccountId!.Value.Value.ToString());
        return await users.GetSecurityStampAsync(stored!);
    }

    [Fact]
    public async Task US3_AS1_deactivate_and_reactivate_give_their_results_and_list_states()
    {
        var admin = await AdministratorAsync("it-aw-admin1@example.com");
        var user = await UserAsync("it-aw-state@example.com");
        var id = user.AccountId!.Value;

        var deactivated = await AdministrationAsync(s => s.DeactivateAsync(admin, id, "  " + Reason + "  ", None));
        var listedDeactivated = Assert.Single((await ListAsync(admin, AccountStateFilter.Deactivated, "it-aw-state@")).Accounts);
        var activeWhileDeactivated = await ListAsync(admin, AccountStateFilter.Active, "it-aw-state@");
        var reactivated = await AdministrationAsync(s => s.ReactivateAsync(admin, id, None));
        var listedActive = Assert.Single((await ListAsync(admin, AccountStateFilter.Active, "it-aw-state@")).Accounts);

        Assert.Equal((AccountDeactivateOutcome.AccountDeactivated, "Account deactivated."), (deactivated.Outcome, deactivated.Message));
        Assert.Equal(id, listedDeactivated.Id);
        Assert.Equal((AccountState.Deactivated, "Deactivated"), (listedDeactivated.State, listedDeactivated.StateText));
        Assert.Equal((Wed11, Reason), (listedDeactivated.DeactivatedOn!.Value, listedDeactivated.DeactivationReason));
        Assert.Null(listedDeactivated.CommunityStateText);
        Assert.Empty(activeWhileDeactivated.Accounts);
        Assert.Equal((AccountReactivateOutcome.Reactivated, "Account reactivated."), (reactivated.Outcome, reactivated.Message));
        Assert.Equal((AccountState.Active, "Active", "Not taking part"), (listedActive.State, listedActive.StateText, listedActive.CommunityStateText));
        Assert.Null(listedActive.DeactivatedOn);
        Assert.Null(listedActive.DeactivationReason);
        var row = await Sql.ReadUserAsync(database.ConnectionString, "it-aw-state@example.com");
        Assert.Null(row!["DeactivatedAt"]);
        Assert.Null(row["DeactivationReason"]);
    }

    [Fact]
    public async Task US3_AS2_AS3_a_deactivated_account_signs_in_only_to_the_notice_and_the_wrong_password_still_fails()
    {
        var admin = await AdministratorAsync("it-aw-admin2@example.com");
        var user = await UserAsync("it-aw-signin@example.com");
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated,
            (await AdministrationAsync(s => s.DeactivateAsync(admin, user.AccountId!.Value, Reason, None))).Outcome);

        var right = await SignInAsync("it-aw-signin@example.com", Password);
        var wrong = await SignInAsync("it-aw-signin@example.com", "walking43");

        Assert.Equal((SignInOutcome.Deactivated, "This account is deactivated. Contact the administrators."), (right.Outcome, right.Message));
        Assert.Null(right.ActingUser);
        Assert.Null(right.PasswordVersion);
        Assert.Equal((SignInOutcome.Failed, "Email or password is not correct."), (wrong.Outcome, wrong.Message));
        Assert.Equal(1, (int)(await Sql.ReadUserAsync(database.ConnectionString, "it-aw-signin@example.com"))!["FailedSignInCount"]!);
    }

    [Fact]
    public async Task FR_026_SC_004_deactivate_and_reactivate_keep_every_value_of_the_account_and_its_password()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var admin = await AdministratorAsync("it-aw-admin3@example.com");
        var user = await NamedUserAsync("it-aw-kept@example.com");
        var publicName = $"Zqawpublic {suffix}";
        Assert.Equal(ParticipationSaveOutcome.Saved,
            (await WithAsync<CommunityService, ParticipationSaveResult>(s => s.SaveParticipationAsync(user, true, publicName, None))).Outcome);

        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(user,
            new HabitInput { Name = HabitName, Description = "Cold water.", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        var recorded = await GoalAsync(user, habit, GoalName);
        var excused = await GoalAsync(user, habit, null);
        var ended = await GoalAsync(user, habit, null);
        Assert.Equal(RecordWriteOutcome.Recorded, (await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(user, recorded, Wed11,
            new RecordInput { Answer = YesNoAnswer.Yes, Note = NoteText }, None))).Outcome);
        Assert.Equal(PauseOutcome.Paused, (await WithAsync<PauseService, PauseResult>(s => s.PauseAsync(user, recorded, Thu12, Fri13, PauseReason, None))).Outcome);
        Assert.Equal(ExcuseOutcome.Excused, (await WithAsync<ExcusalService, ExcuseResult>(s => s.ExcuseAsync(user, excused, Wed11, ExcusalReason, None))).Outcome);
        Assert.Equal(GoalEndOutcome.Ended, (await WithAsync<GoalChangeService, GoalEndResult>(s => s.EndAsync(user, ended, Outcome.Abandoned, EndingNote, None))).Outcome);
        Assert.Equal(SuggestOutcome.Sent, (await WithAsync<HabitSuggestionService, SuggestResult>(s => s.SuggestAsync(user, habit, "Zqawmessage try it", None))).Outcome);

        var before = await OwnerReadsAsync(user, habit, recorded, excused, ended);
        var rowBefore = await Sql.ReadUserAsync(database.ConnectionString, "it-aw-kept@example.com");

        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated,
            (await AdministrationAsync(s => s.DeactivateAsync(admin, user.AccountId!.Value, Reason, None))).Outcome);
        Assert.Equal(AccountReactivateOutcome.Reactivated, (await AdministrationAsync(s => s.ReactivateAsync(admin, user.AccountId!.Value, None))).Outcome);

        var after = await OwnerReadsAsync(user, habit, recorded, excused, ended);
        var rowAfter = await Sql.ReadUserAsync(database.ConnectionString, "it-aw-kept@example.com");

        Assert.Equal(before.Count, after.Count);
        for (var i = 0; i < before.Count; i++)
        {
            Assert.Equal(before[i], after[i]);
        }

        foreach (var column in new[] { "UserName", "Email", "PasswordHash", "Role", "Name", "TimeZone", "CreatedAt", "TakesPartInCommunity", "PublicDisplayName" })
        {
            Assert.Equal(rowBefore![column], rowAfter![column]);
        }

        Assert.Contains(before, json => json.Contains(NoteText, StringComparison.Ordinal));
        Assert.Contains(before, json => json.Contains(PauseReason, StringComparison.Ordinal));
        Assert.Contains(before, json => json.Contains(HabitName, StringComparison.Ordinal));
        var signedIn = await SignInAsync("it-aw-kept@example.com", Password);
        Assert.Equal(SignInOutcome.SignedIn, signedIn.Outcome);
        Assert.Equal(user.AccountId, signedIn.ActingUser!.AccountId);
    }

    [Fact]
    public async Task HP_006_deactivating_renews_the_security_stamp()
    {
        var admin = await AdministratorAsync("it-aw-admin4@example.com");
        var user = await UserAsync("it-aw-stamp@example.com");
        var before = await SecurityStampAsync(user);

        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated,
            (await AdministrationAsync(s => s.DeactivateAsync(admin, user.AccountId!.Value, Reason, None))).Outcome);
        var after = await SecurityStampAsync(user);

        Assert.False(string.IsNullOrEmpty(after));
        Assert.NotEqual(before, after);
    }

    [Fact]
    public async Task US3_AS9_AS13_an_administrator_cannot_be_deactivated_is_already_active_and_is_never_listed()
    {
        var admin = await AdministratorAsync("it-aw-admin5@example.com");
        var other = await AdministratorAsync("it-aw-adm-x1@example.com");

        var deactivated = await AdministrationAsync(s => s.DeactivateAsync(admin, other.AccountId!.Value, Reason, None));
        var reactivated = await AdministrationAsync(s => s.ReactivateAsync(admin, other.AccountId!.Value, None));
        var listed = await ListAsync(admin, AccountStateFilter.All, "it-aw-adm");

        Assert.Equal((AccountDeactivateOutcome.AdministratorAccount, "Administrator accounts cannot be deactivated."), (deactivated.Outcome, deactivated.Message));
        Assert.Equal((AccountReactivateOutcome.AlreadyActive, "This account is already active."), (reactivated.Outcome, reactivated.Message));
        Assert.Equal(AccountListOutcome.Found, listed.Outcome);
        Assert.Empty(listed.Accounts);
        Assert.Null((await Sql.ReadUserAsync(database.ConnectionString, "it-aw-adm-x1@example.com"))!["DeactivatedAt"]);
    }

    [Fact]
    public async Task US3_AS11_the_list_is_in_email_order_filters_by_state_and_searches_ignoring_case()
    {
        var admin = await AdministratorAsync("it-aw-admin6@example.com");
        await UserAsync("it-aw-acc-b1@example.com");
        var a1 = await UserAsync("it-aw-acc-a1@example.com");
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated,
            (await AdministrationAsync(s => s.DeactivateAsync(admin, a1.AccountId!.Value, Reason, None))).Outcome);

        var all = (await ListAsync(admin, AccountStateFilter.All, "it-aw-acc-")).Accounts.Select(e => e.Email).ToList();
        var active = (await ListAsync(admin, AccountStateFilter.Active, "it-aw-acc-")).Accounts.Select(e => e.Email).ToList();
        var deactivated = (await ListAsync(admin, AccountStateFilter.Deactivated, "it-aw-acc-")).Accounts.Select(e => e.Email).ToList();
        var searched = (await ListAsync(admin, AccountStateFilter.All, "  IT-AW-ACC-A1 ")).Accounts.Select(e => e.Email).ToList();

        Assert.Equal(["it-aw-acc-a1@example.com", "it-aw-acc-b1@example.com"], all);
        Assert.Equal(["it-aw-acc-b1@example.com"], active);
        Assert.Equal(["it-aw-acc-a1@example.com"], deactivated);
        Assert.Equal(["it-aw-acc-a1@example.com"], searched);
    }

    [Fact]
    public async Task Edge_case_a_deactivated_accounts_waiting_suggestion_stays_in_the_queue_is_approved_and_is_in_the_history_after_reactivation()
    {
        var admin = await AdministratorAsync("it-aw-admin7@example.com");
        var user = await UserAsync("it-aw-suggester@example.com");
        const string name = "It-Aw Suggested evening walk";
        var catalogName = $"It-Aw Catalog evening walk {Guid.NewGuid():N}"[..40];
        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(user,
            new HabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        Assert.Equal(SuggestOutcome.Sent, (await WithAsync<HabitSuggestionService, SuggestResult>(s => s.SuggestAsync(user, habit, null, None))).Outcome);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated,
            (await AdministrationAsync(s => s.DeactivateAsync(admin, user.AccountId!.Value, Reason, None))).Outcome);

        var queue = await WithAsync<SuggestionReviewService, SuggestionQueueResult>(s => s.ListQueueAsync(admin, None));
        var waiting = Assert.Single(queue.Entries, e => e.Name == name);
        var approved = await WithAsync<SuggestionReviewService, SuggestionDecisionResult>(s => s.ApproveAsync(admin, waiting.Id,
            new CatalogHabitInput { Name = catalogName, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None));
        Assert.Equal(SuggestionDecisionOutcome.Published, approved.Outcome);
        Assert.Equal(AccountReactivateOutcome.Reactivated, (await AdministrationAsync(s => s.ReactivateAsync(admin, user.AccountId!.Value, None))).Outcome);

        var history = await WithAsync<SuggestionReviewService, SuggestionHistoryResult>(s => s.ListHistoryAsync(admin, None));
        Assert.Contains(history.Entries, e => e.Name == name && e.Decision == HabitSuggestionDecision.Published);
    }

    [Fact]
    public async Task R_11_no_list_entry_holds_the_account_name_zone_goal_name_note_custom_habit_or_a_figure()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var admin = await AdministratorAsync("it-aw-admin8@example.com");
        var user = await NamedUserAsync("it-aw-private@example.com");
        var habitName = $"It-Aw Zqawprivate habit {suffix}";
        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(user,
            new HabitInput { Name = habitName, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        var goal = await GoalAsync(user, habit, GoalName);
        Assert.Equal(RecordWriteOutcome.Recorded, (await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(user, goal, Wed11,
            new RecordInput { Answer = YesNoAnswer.Yes, Note = NoteText }, None))).Outcome);
        Assert.Equal(ParticipationSaveOutcome.Saved, (await WithAsync<CommunityService, ParticipationSaveResult>(s =>
            s.SaveParticipationAsync(user, true, $"Zqawshown {suffix}", None))).Outcome);

        var all = await ListAsync(admin, AccountStateFilter.All, null);
        var entry = Assert.Single(all.Accounts, e => e.Email == "it-aw-private@example.com");

        Assert.Equal($"Zqawshown {suffix}", entry.PublicDisplayName);
        Assert.Equal("November 2026", entry.RegisteredMonthText);
        // The marked values in no entry of the shared list; the zone and a figure's percent sign not in this account's entry.
        string[] marked = [AccountName, "Zqawaccount", GoalName, NoteText, habitName, habit.Value.ToString(), goal.Value.ToString()];
        foreach (var listed in all.Accounts)
        {
            var json = Json(listed);
            Assert.DoesNotContain(marked, value => json.Contains(value, StringComparison.OrdinalIgnoreCase));
        }

        var own = Json(entry);
        Assert.DoesNotContain(["Europe/Kyiv", "Kyiv", "%"], value => own.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<GoalId> GoalAsync(ActingUser user, HabitId habit, string? name)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(user,
            new GoalInput { Habit = new GoalHabit(habit, HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11, Name = name }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    /// <summary>Every owner read of the seeded values, each as the JSON of its result.</summary>
    private async Task<List<string>> OwnerReadsAsync(ActingUser user, HabitId habit, GoalId recorded, GoalId excused, GoalId ended)
    {
        var results = new List<object>
        {
            await WithAsync<AccountService, AccountDetailsResult>(s => s.GetAccountDetailsAsync(user, None)),
            await WithAsync<ProfileService, ProfileReadResult>(s => s.GetProfileAsync(user, None)),
            await WithAsync<ProfileService, TimeZoneReadResult>(s => s.GetTimeZoneAsync(user, None)),
            await WithAsync<CommunityService, ParticipationReadResult>(s => s.GetParticipationAsync(user, None)),
            await WithAsync<CustomHabitService, CustomHabitListResult>(s => s.ListAsync(user, None)),
            await WithAsync<CustomHabitService, CustomHabitResult>(s => s.GetAsync(user, habit, None)),
            await WithAsync<GoalService, GoalListResult>(s => s.ListAsync(user, None)),
            await WithAsync<RecordingService, HistoryResult>(s => s.GetHistoryAsync(user, recorded, Wed11, Fri13, None)),
            await WithAsync<RecordingService, HistoryResult>(s => s.GetHistoryAsync(user, excused, Wed11, Fri13, None)),
            await WithAsync<RecordingService, RecentNotesResult>(s => s.GetRecentNotesAsync(user, recorded, None)),
            await WithAsync<PauseService, PausesResult>(s => s.GetPausesAsync(user, recorded, None)),
            await WithAsync<AttemptService, AttemptListResult>(s => s.GetAttemptsAsync(user, ended, None)),
            await WithAsync<AttemptService, GoalHistoryListResult>(s => s.GetGoalHistoryAsync(user, None)),
        };
        foreach (var goal in new[] { recorded, excused, ended })
        {
            results.Add(await WithAsync<GoalService, GoalReadResult>(s => s.GetAsync(user, goal, None)));
        }

        return [.. results.Select(Json)];
    }
}
