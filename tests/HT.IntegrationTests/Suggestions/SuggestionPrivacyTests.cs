using System.Text.Json;
using System.Text.Json.Nodes;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// US4 on SQL Server (FR-020 to FR-022, US4-AS1 to AS4, SC-003, SC-005): a waiting and a rejected suggestion appear in no
/// catalog result; another registered user gets nothing of a suggestion, its state, message or reason from any use case
/// they can call with the identifiers the test knows; the results of all six review members carry none of the sender's
/// goal name, notes, ending note, pause reason, public display name, custom habit identifier or account identifier, and
/// the sender's account name only as <c>Sender</c>; an administrator gets "Custom habits are for registered users." from
/// every custom-habit use case. Results are checked as their JSON serialization, so a new member cannot slip past. Each
/// private value carries its own marker word. <c>HT-IT</c> is shared, so emails start with "it-sp-", habit names with
/// "It-Sp", and the checks read only this test's values. The fixture's clock (Wednesday 11 November 2026, 09:00Z) is
/// never set.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestionPrivacyTests(DatabaseFixture database)
{
    private const string AccountName = "Zqspaccount Hana";
    private const string PublicName = "Zqsppublic Hana";
    private const string GoalName = "Zqspgoal morning";
    private const string NoteMarker = "Zqspnote";
    private const string EndingNote = "Zqspending stopped";
    private const string PauseReason = "Zqsppause travel";
    private const string Message = "Zqspmessage many friends try it.";
    private const string RejectReasonText = "Zqspreason too close to Swimming.";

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

    private Task<T> CustomHabitsAsync<T>(Func<CustomHabitService, Task<T>> call) => WithAsync(call);

    private Task<T> ReviewAsync<T>(Func<SuggestionReviewService, Task<T>> call) => WithAsync(call);

    private Task<T> CatalogAsync<T>(Func<CatalogService, Task<T>> call) => WithAsync(call);

    private Task<T> CatalogAdminAsync<T>(Func<CatalogAdministrationService, Task<T>> call) => WithAsync(call);

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private Task<ActingUser> AdministratorAsync(string email) => SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, email);

    /// <summary>Registers through <see cref="AccountService"/> with an account name, in UTC.</summary>
    private async Task<ActingUser> NamedUserAsync(string email, string name)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(s => s.RegisterAsync(email, HabitAccounts.Password, "UTC", name, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private async Task<HabitId> HabitAsync(ActingUser user, string name)
    {
        var input = new HabitInput { Name = name, Description = "Cold water.", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        var created = await CustomHabitsAsync(s => s.CreateAsync(user, input, None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    private async Task<HabitSuggestionId> SuggestAsync(ActingUser user, HabitId habit, string name, string? message)
    {
        var sent = await WithAsync<HabitSuggestionService, SuggestResult>(s => s.SuggestAsync(user, habit, message, None));
        Assert.Equal(SuggestOutcome.Sent, sent.Outcome);
        return Assert.Single(await WithAsync<IHabitSuggestionStore, IReadOnlyList<HabitSuggestionRecord>>(s => s.ListWaitingAsync(None)), r => r.Name == name).Id;
    }

    private static CatalogHabitInput Input(string name) => new()
    {
        Name = name, Description = "Cold water.", Category = Category.Body, Intent = Intent.Build, Icon = "droplet",
    };

    private static string Json(object? result) => JsonSerializer.Serialize(result, result?.GetType() ?? typeof(object));

    private static void AssertHoldsNone(object? result, IEnumerable<string> values)
    {
        var json = Json(result);
        Assert.DoesNotContain(values, value => json.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// The JSON of <paramref name="result"/> with every <c>Sender</c> member removed, after checking that each one is
    /// exactly <see cref="AccountName"/> or another test's sender.
    /// </summary>
    private static (string Json, int Senders) WithoutSenders(object result)
    {
        var node = JsonNode.Parse(Json(result));
        var senders = 0;
        Strip(node);
        return (node?.ToJsonString() ?? string.Empty, senders);

        void Strip(JsonNode? current)
        {
            switch (current)
            {
                case JsonObject obj:
                    if (obj["Sender"] is { } sender)
                    {
                        var value = sender.GetValue<string>();
                        Assert.True(value == AccountName || !value.Contains(AccountName, StringComparison.OrdinalIgnoreCase));
                        senders += value == AccountName ? 1 : 0;
                        obj.Remove("Sender");
                    }

                    foreach (var (_, child) in obj.ToList())
                    {
                        Strip(child);
                    }

                    break;
                case JsonArray array:
                    foreach (var child in array)
                    {
                        Strip(child);
                    }

                    break;
            }
        }
    }

    [Fact]
    public async Task US4_AS1_FR_020_a_waiting_and_a_rejected_suggestion_appear_in_no_catalog_result_and_an_approved_one_only_as_its_catalog_habit()
    {
        var admin = await AdministratorAsync("it-sp-catalog-admin@example.com");
        var user = await UserAsync("it-sp-catalog@example.com");
        var waitingHabit = await HabitAsync(user, "It-Sp Waiting nightwalk");
        var rejectedHabit = await HabitAsync(user, "It-Sp Rejected nightwalk");
        var approvedHabit = await HabitAsync(user, "It-Sp Approved nightwalk");
        var waiting = await SuggestAsync(user, waitingHabit, "It-Sp Waiting nightwalk", null);
        var rejected = await SuggestAsync(user, rejectedHabit, "It-Sp Rejected nightwalk", null);
        var approved = await SuggestAsync(user, approvedHabit, "It-Sp Approved nightwalk", null);
        Assert.Equal(SuggestionRejectOutcome.Rejected, (await ReviewAsync(s => s.RejectAsync(admin, rejected, "No.", None))).Outcome);
        var published = await ReviewAsync(s => s.ApproveAsync(admin, approved, Input("It-Sp Catalog nightwalk"), None));
        Assert.Equal(SuggestionDecisionOutcome.Published, published.Outcome);
        var catalogHabit = published.CatalogHabitId!.Value;

        string[] hidden = ["It-Sp Waiting nightwalk", "It-Sp Rejected nightwalk", "It-Sp Approved nightwalk"];
        HabitId[] ids = [waitingHabit, rejectedHabit, approvedHabit, new(waiting.Value), new(rejected.Value), new(approved.Value)];
        var results = new List<object?>
        {
            await CatalogAsync(s => s.BrowseAsync(new CatalogFilter(), None)),
            await CatalogAsync(s => s.BrowseAsync(new CatalogFilter { Search = "nightwalk" }, None)),
            await CatalogAsync(s => s.BrowseAsync(user, new CatalogFilter { Search = "nightwalk" }, false, None)),
            await CatalogAsync(s => s.BrowseAsync(user, new CatalogFilter { Search = "nightwalk" }, true, None)),
            await CatalogAsync(s => s.BrowseAsync(admin, new CatalogFilter(), false, None)),
            await CatalogAsync(s => s.GetHomePreviewAsync(None)),
            await CatalogAdminAsync(s => s.ListAsync(admin, null, None)),
            await CatalogAdminAsync(s => s.ListAsync(admin, "nightwalk", None)),
        };
        foreach (var id in ids)
        {
            var details = await CatalogAsync(s => s.GetDetailsAsync(id, None));
            Assert.Equal(CatalogHabitDetailsOutcome.NotInCatalog, details.Outcome);
            var userDetails = await CatalogAsync(s => s.GetDetailsAsync(user, id, None));
            Assert.NotEqual(CatalogHabitDetailsOutcome.Found, userDetails.Outcome);
            var adminRead = await CatalogAdminAsync(s => s.GetAsync(admin, id, None));
            Assert.Null(adminRead.Habit);
            results.AddRange([details, userDetails, adminRead]);
        }

        Assert.All(results, result => AssertHoldsNone(result, hidden));

        // The approved suggestion is only its new, independent catalog habit, under the administrator's name.
        var searched = await CatalogAsync(s => s.BrowseAsync(new CatalogFilter { Search = "nightwalk" }, None));
        var entry = Assert.Single(searched.Habits);
        Assert.Equal((catalogHabit, "It-Sp Catalog nightwalk"), (entry.Id, entry.Name));
        Assert.DoesNotContain(entry.Id, ids);
        Assert.Equal(["It-Sp Catalog nightwalk"], (await CatalogAdminAsync(s => s.ListAsync(admin, "nightwalk", None))).Habits.Select(h => h.Name));
    }

    [Fact]
    public async Task US4_AS2_FR_021_another_user_gets_nothing_of_a_suggestion_its_state_message_or_reason_from_any_use_case()
    {
        var admin = await AdministratorAsync("it-sp-other-admin@example.com");
        var owner = await UserAsync("it-sp-other-owner@example.com");
        var other = await UserAsync("it-sp-other@example.com");
        var waitingHabit = await HabitAsync(owner, "It-Sp Zqspwaiting habit");
        var rejectedHabit = await HabitAsync(owner, "It-Sp Zqsprejected habit");
        var waiting = await SuggestAsync(owner, waitingHabit, "It-Sp Zqspwaiting habit", Message);
        var rejected = await SuggestAsync(owner, rejectedHabit, "It-Sp Zqsprejected habit", Message);
        Assert.Equal(SuggestionRejectOutcome.Rejected, (await ReviewAsync(s => s.RejectAsync(admin, rejected, RejectReasonText, None))).Outcome);
        var ownHabit = await HabitAsync(other, "It-Sp Own habit");

        string[] hidden = ["Zqspwaiting", "Zqsprejected", "Zqspmessage", "Zqspreason", $"\"{SuggestionTexts.Suggested}\"", SuggestionTexts.NotAccepted];
        var results = new List<object?>();

        var list = await CustomHabitsAsync(s => s.ListAsync(other, None));
        Assert.Equal(CustomHabitListOutcome.Found, list.Outcome);
        var own = Assert.Single(list.Habits);
        Assert.Equal((ownHabit, (HabitSuggestionStatusView?)null), (own.Id, own.Suggestion));
        results.Add(list);
        results.Add(await CustomHabitsAsync(s => s.GetAsync(other, ownHabit, None)));

        foreach (var habit in new[] { waitingHabit, rejectedHabit })
        {
            var read = await CustomHabitsAsync(s => s.GetAsync(other, habit, None));
            Assert.Equal((CustomHabitOutcome.NotFound, CustomHabitTexts.NotFound), (read.Outcome, read.Message));
            var edited = await CustomHabitsAsync(s => s.EditAsync(other, habit,
                new HabitInput { Name = "It-Sp Taken over", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None));
            Assert.Equal(CustomHabitEditOutcome.NotFound, edited.Outcome);
            var deleted = await CustomHabitsAsync(s => s.DeleteAsync(other, habit, None));
            Assert.Equal(CustomHabitDeleteOutcome.NotFound, deleted.Outcome);
            var suggested = await WithAsync<HabitSuggestionService, SuggestResult>(s => s.SuggestAsync(other, habit, null, None));
            Assert.Equal((SuggestOutcome.NotFound, CustomHabitTexts.NotFound), (suggested.Outcome, suggested.Message));
            var started = await WithAsync<GoalService, GoalStartResult>(s => s.StartNewGoalAsync(other, new GoalHabit(habit, HabitKind.Custom), null, None));
            Assert.Equal(GoalStartOutcome.CustomHabitNotFound, started.Outcome);
            var created = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(other,
                new GoalInput { Habit = new GoalHabit(habit, HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11 }, None));
            Assert.Equal(GoalCreateOutcome.CustomHabitNotFound, created.Outcome);
            var details = await CatalogAsync(s => s.GetDetailsAsync(other, habit, None));
            Assert.NotEqual(CatalogHabitDetailsOutcome.Found, details.Outcome);
            var performance = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(s => s.GetCatalogHabitPerformanceAsync(habit, None));
            Assert.Equal(CatalogHabitPerformanceOutcome.NotFound, performance.Outcome);
            results.AddRange([read, edited, deleted, suggested, started, created, details, performance]);
        }

        foreach (var suggestion in new[] { waiting, rejected })
        {
            var waitingRead = await ReviewAsync(s => s.GetWaitingAsync(other, suggestion, None));
            Assert.Equal(WaitingSuggestionOutcome.NotAdministrator, waitingRead.Outcome);
            var approved = await ReviewAsync(s => s.ApproveAsync(other, suggestion, Input("It-Sp Other approve"), None));
            Assert.Equal(SuggestionDecisionOutcome.NotAdministrator, approved.Outcome);
            var drafted = await ReviewAsync(s => s.SaveAsDraftAsync(other, suggestion, Input("It-Sp Other draft"), None));
            Assert.Equal(SuggestionDecisionOutcome.NotAdministrator, drafted.Outcome);
            var rejectedByOther = await ReviewAsync(s => s.RejectAsync(other, suggestion, null, None));
            Assert.Equal(SuggestionRejectOutcome.NotAdministrator, rejectedByOther.Outcome);
            results.AddRange([waitingRead, approved, drafted, rejectedByOther]);
        }

        var queue = await ReviewAsync(s => s.ListQueueAsync(other, None));
        Assert.Equal((SuggestionQueueOutcome.NotAdministrator, 0), (queue.Outcome, queue.Count));
        var history = await ReviewAsync(s => s.ListHistoryAsync(other, None));
        Assert.Equal(SuggestionHistoryOutcome.NotAdministrator, history.Outcome);
        Assert.Empty(history.Entries);
        results.AddRange([queue, history]);
        results.Add(await WithAsync<GoalService, GoalListResult>(s => s.ListAsync(other, None)));
        results.Add(await WithAsync<ProfileService, ProfileReadResult>(s => s.GetProfileAsync(other, None)));
        results.Add(await WithAsync<ProfileService, HomeHeadingResult>(s => s.GetHomeHeadingAsync(other, None)));
        results.Add(await CatalogAsync(s => s.BrowseAsync(other, new CatalogFilter(), false, None)));
        results.Add(await CatalogAsync(s => s.BrowseAsync(other, new CatalogFilter(), true, None)));

        Assert.All(results, result => AssertHoldsNone(result, hidden));

        // The owner still reads their own states.
        Assert.Equal(SuggestionTexts.Suggested, (await CustomHabitsAsync(s => s.GetAsync(owner, waitingHabit, None))).Habit!.Suggestion!.Text);
        Assert.Equal(
            new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, SuggestionTexts.NotAccepted, RejectReasonText),
            (await CustomHabitsAsync(s => s.GetAsync(owner, rejectedHabit, None))).Habit!.Suggestion);
    }

    [Fact]
    public async Task US4_AS3_FR_022_SC_005_the_review_members_carry_no_goal_record_note_reason_public_name_or_identifier_and_the_account_name_only_as_Sender()
    {
        var admin = await AdministratorAsync("it-sp-review-admin@example.com");
        var sender = await NamedUserAsync("it-sp-review@example.com", AccountName);
        var participation = await WithAsync<CommunityService, ParticipationSaveResult>(s => s.SaveParticipationAsync(sender, true, PublicName, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, participation.Outcome);

        var habits = new List<HabitId>();
        foreach (var name in new[] { "It-Sp Review waiting", "It-Sp Review published", "It-Sp Review draft", "It-Sp Review rejected" })
        {
            habits.Add(await HabitAsync(sender, name));
        }

        // A named goal with noted records and a pause with a reason, and an ended goal with a note, on the first habit.
        var goal = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(sender,
            new GoalInput { Habit = new GoalHabit(habits[0], HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11, Name = GoalName }, None));
        Assert.Equal(GoalCreateOutcome.Created, goal.Outcome);
        var goalId = goal.GoalId!.Value;
        var paused = await WithAsync<PauseService, PauseResult>(s => s.PauseAsync(sender, goalId, Thu12, Fri13, PauseReason, None));
        Assert.Equal(PauseOutcome.Paused, paused.Outcome);
        var endedGoal = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(sender,
            new GoalInput { Habit = new GoalHabit(habits[0], HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11 }, None));
        Assert.Equal(GoalCreateOutcome.Created, endedGoal.Outcome);

        // A noted record on each goal, today (the fixture's clock; a goal cannot start in the past).
        foreach (var (noted, tag) in new[] { (goalId, "kept"), (endedGoal.GoalId!.Value, "ended") })
        {
            var recorded = await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(sender, noted, Wed11,
                new RecordInput { Answer = YesNoAnswer.Yes, Note = $"{NoteMarker} {tag}" }, None));
            Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);
        }

        var ended = await WithAsync<GoalChangeService, GoalEndResult>(s => s.EndAsync(sender, endedGoal.GoalId!.Value, Outcome.Abandoned, EndingNote, None));
        Assert.Equal(GoalEndOutcome.Ended, ended.Outcome);

        var suggestions = new List<HabitSuggestionId>();
        foreach (var (habit, name) in habits.Zip(new[] { "It-Sp Review waiting", "It-Sp Review published", "It-Sp Review draft", "It-Sp Review rejected" }))
        {
            suggestions.Add(await SuggestAsync(sender, habit, name, Message));
        }

        var results = new List<object>
        {
            await ReviewAsync(s => s.ListQueueAsync(admin, None)),
            await ReviewAsync(s => s.GetWaitingAsync(admin, suggestions[0], None)),
            await ReviewAsync(s => s.ApproveAsync(admin, suggestions[1], Input("It-Sp Review catalog published"), None)),
            await ReviewAsync(s => s.SaveAsDraftAsync(admin, suggestions[2], Input("It-Sp Review catalog draft"), None)),
            await ReviewAsync(s => s.RejectAsync(admin, suggestions[3], RejectReasonText, None)),
            await ReviewAsync(s => s.ListHistoryAsync(admin, None)),
        };
        Assert.Equal(SuggestionDecisionOutcome.Published, ((SuggestionDecisionResult)results[2]).Outcome);
        Assert.Equal(SuggestionDecisionOutcome.SavedAsDraft, ((SuggestionDecisionResult)results[3]).Outcome);
        Assert.Equal(SuggestionRejectOutcome.Rejected, ((SuggestionRejectResult)results[4]).Outcome);

        // The queue and the reads carry the message; the history carries the reject reason; nothing else private.
        var queue = (SuggestionQueueResult)results[0];
        Assert.Equal(Message, Assert.Single(queue.Entries, e => e.Name == "It-Sp Review waiting").Message);
        var waitingRead = (WaitingSuggestionResult)results[1];
        Assert.Equal(AccountName, waitingRead.Suggestion!.Sender);
        var history = (SuggestionHistoryResult)results[5];
        var decided = history.Entries.Where(e => e.Name.StartsWith("It-Sp Review ", StringComparison.Ordinal)).ToList();
        Assert.Equal(3, decided.Count);
        Assert.All(decided, e => Assert.Equal((AccountName, Message), (e.Sender, e.Message)));
        Assert.Equal(RejectReasonText, Assert.Single(decided, e => e.Name == "It-Sp Review rejected").Reason);

        var account = sender.AccountId!.Value.Value.ToString();
        string[] forbidden =
        [
            GoalName, NoteMarker, EndingNote, PauseReason, PublicName, "Zqsppublic", AccountName, "it-sp-review@", account,
            .. habits.Select(h => h.Value.ToString()),
        ];
        var senders = 0;
        foreach (var result in results)
        {
            var (json, count) = WithoutSenders(result);
            senders += count;
            Assert.DoesNotContain(forbidden, value => json.Contains(value, StringComparison.OrdinalIgnoreCase));
        }

        // The account name appears as the waiting suggestion's sender and the three decided ones', and nowhere else.
        Assert.Equal(4, senders);
    }

    [Fact]
    public async Task US4_AS4_an_administrator_gets_Custom_habits_are_for_registered_users_from_every_custom_habit_use_case()
    {
        var admin = await AdministratorAsync("it-sp-admin-habits@example.com");
        var user = await UserAsync("it-sp-admin-habits-owner@example.com");
        var habit = await HabitAsync(user, "It-Sp Admin suggested");
        await SuggestAsync(user, habit, "It-Sp Admin suggested", Message);
        const string Expected = "Custom habits are for registered users.";

        var list = await CustomHabitsAsync(s => s.ListAsync(admin, None));
        var read = await CustomHabitsAsync(s => s.GetAsync(admin, habit, None));
        var create = await CustomHabitsAsync(s => s.CreateAsync(admin,
            new HabitInput { Name = "It-Sp Admin new", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None));
        var edit = await CustomHabitsAsync(s => s.EditAsync(admin, habit,
            new HabitInput { Name = "It-Sp Admin edit", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None));
        var delete = await CustomHabitsAsync(s => s.DeleteAsync(admin, habit, None));
        var suggest = await WithAsync<HabitSuggestionService, SuggestResult>(s => s.SuggestAsync(admin, habit, null, None));

        Assert.Equal((CustomHabitListOutcome.NotForAdministrators, Expected), (list.Outcome, list.Message));
        Assert.Empty(list.Habits);
        Assert.Equal((CustomHabitOutcome.NotForAdministrators, Expected, (CustomHabitView?)null), (read.Outcome, read.Message, read.Habit));
        Assert.Equal((CustomHabitCreateOutcome.NotForAdministrators, Expected), (create.Outcome, create.Message));
        Assert.Equal((CustomHabitEditOutcome.NotForAdministrators, Expected), (edit.Outcome, edit.Message));
        Assert.Equal((CustomHabitDeleteOutcome.NotForAdministrators, Expected), (delete.Outcome, delete.Message));
        Assert.Equal((SuggestOutcome.NotForAdministrators, Expected), (suggest.Outcome, suggest.Message));
        Assert.All(new object[] { list, read, create, edit, delete, suggest }, r => AssertHoldsNone(r, ["It-Sp Admin suggested", "Zqspmessage"]));

        // The habit and its waiting suggestion are unchanged.
        var owned = (await CustomHabitsAsync(s => s.GetAsync(user, habit, None))).Habit!;
        Assert.Equal(("It-Sp Admin suggested", SuggestionTexts.Suggested), (owned.Name, owned.Suggestion!.Text));
    }
}
