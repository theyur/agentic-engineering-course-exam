using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using HT.IntegrationTests.Goals;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Habits.HabitSamples;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// US3 on SQL Server (FR-012 to FR-015, US3-AS1 to AS11, SC-004, SC-005, AC-035 to AC-037, Edge Cases):
/// <see cref="SuggestionReviewService"/>'s three decisions through the fixture's container. Approve creates an
/// independent Published catalog habit, Save as draft a Draft one, Reject none; the suggester's custom habit and goal
/// are unchanged and their state reads "Published in catalog", "Accepted" or "Not accepted"; the refusals leave
/// nothing created; the two habits stay independent afterwards. Suggestions are sent through the port at the spec's
/// instants and decided at the fixture's clock, which is never set. <c>HT-IT</c> is shared, so every test uses its own
/// prefixed accounts and names and checks only its own rows.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestionDecisionTests(DatabaseFixture database)
{
    private const string Description = "At least 1 minute of cold water.";
    private const string NotWaitingText = "This suggestion is not waiting for review.";

    private static readonly DateTimeOffset Sent = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private async Task<T> WithAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private Task<T> ReviewAsync<T>(Func<SuggestionReviewService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<SuggestionReviewService>()));

    private Task<T> CustomHabitsAsync<T>(Func<CustomHabitService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CustomHabitService>()));

    private Task<T> CatalogAdminAsync<T>(Func<CatalogAdministrationService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CatalogAdministrationService>()));

    private Task<T> CatalogAsync<T>(Func<CatalogService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CatalogService>()));

    private Task<T> CommunityAsync<T>(Func<CommunityService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CommunityService>()));

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private Task<ActingUser> AdministratorAsync(string email) => SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, email);

    private async Task<int> CountAsync(string sql, params (string Name, object Value)[] parameters) =>
        Convert.ToInt32(await Sql.ScalarAsync(database.ConnectionString, sql, parameters), System.Globalization.CultureInfo.InvariantCulture);

    private async Task<HabitId> HabitAsync(ActingUser user, string name)
    {
        var input = new HabitInput { Name = name, Description = Description, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        var created = await CustomHabitsAsync(s => s.CreateAsync(user, input, CancellationToken.None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    private async Task<CustomHabitView> ReadHabitAsync(ActingUser user, HabitId habit) =>
        (await CustomHabitsAsync(s => s.GetAsync(user, habit, CancellationToken.None))).Habit!;

    /// <summary>Sends the user's habit through the port at <see cref="Sent"/> and returns the waiting suggestion's id.</summary>
    private async Task<HabitSuggestionId> SendAsync(ActingUser user, HabitId habit, string name)
    {
        Assert.Equal(SuggestWriteOutcome.Sent, await WithAsync(s => s.GetRequiredService<IHabitSuggestionStore>()
            .TrySuggestAsync(user.AccountId!.Value, habit, null, Sent, CancellationToken.None)));
        return Assert.Single(await WaitingAsync(name)).Id;
    }

    private async Task<(ActingUser User, HabitId Habit, HabitSuggestionId Suggestion)> SentAsync(string email, string name)
    {
        var user = await UserAsync(email);
        var habit = await HabitAsync(user, name);
        return (user, habit, await SendAsync(user, habit, name));
    }

    private Task<IReadOnlyList<HabitSuggestionRecord>> WaitingAsync(string name) =>
        WithAsync(async s => (IReadOnlyList<HabitSuggestionRecord>)(await s.GetRequiredService<IHabitSuggestionStore>().ListWaitingAsync(CancellationToken.None))
            .Where(r => r.Name == name).ToList());

    private async Task<IReadOnlyList<DecidedSuggestion>> DecidedAsync(ActingUser admin, string name) =>
        (await ReviewAsync(s => s.ListHistoryAsync(admin, CancellationToken.None))).Entries.Where(e => e.Name == name).ToList();

    private async Task<IReadOnlyList<SuggestionQueueEntry>> QueuedAsync(ActingUser admin, string name) =>
        (await ReviewAsync(s => s.ListQueueAsync(admin, CancellationToken.None))).Entries.Where(e => e.Name == name).ToList();

    private static CatalogHabitInput Input(string name, params SuggestedStartingGoalInput[] goals) => new()
    {
        Name = name, Description = Description, Category = Category.Body, Intent = Intent.Build, Icon = "droplet", SuggestedStartingGoals = goals,
    };

    private Task<SuggestionDecisionResult> ApproveAsync(ActingUser admin, HabitSuggestionId id, CatalogHabitInput input) =>
        ReviewAsync(s => s.ApproveAsync(admin, id, input, CancellationToken.None));

    private Task<SuggestionDecisionResult> SaveAsDraftAsync(ActingUser admin, HabitSuggestionId id, CatalogHabitInput input) =>
        ReviewAsync(s => s.SaveAsDraftAsync(admin, id, input, CancellationToken.None));

    private Task<SuggestionRejectResult> RejectAsync(ActingUser admin, HabitSuggestionId id, string? reason) =>
        ReviewAsync(s => s.RejectAsync(admin, id, reason, CancellationToken.None));

    private Task<int> CatalogNamedAsync(string name) =>
        CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] = @key", ("@key", HabitName.KeyOf(name)));

    private async Task<GoalId> GoalAsync(ActingUser user, HabitId habit)
    {
        await using var scope = database.CreateScope();
        var goal = new NewGoal(new GoalHabit(habit, HabitKind.Custom), new DateOnly(2026, 11, 11), null, GoalSamples.YesNoOn(DayOfWeek.Monday));
        var created = await scope.ServiceProvider.GetRequiredService<IGoalStore>()
            .CreateAsync(user.AccountId!.Value, goal, NamedTimeZone.Utc, NamedTimeZone.Utc, CancellationToken.None);
        Assert.Equal(GoalWriteOutcomeKind.Created, created.Kind);
        return created.Id!.Value;
    }

    private async Task<string> GoalRowAsync(GoalId goal)
    {
        var row = Assert.Single(await Sql.QueryAsync(database.ConnectionString, "SELECT * FROM [Goals] WHERE [Id] = @id", ("@id", goal.Value)));
        return string.Join("; ", row.OrderBy(c => c.Key, StringComparer.Ordinal).Select(c => $"{c.Key}={c.Value}"));
    }

    /// <summary>The bands and the performance of every Published catalog habit but <paramref name="except"/>, by value.</summary>
    private async Task<string> FiguresAsync(HabitId? except)
    {
        var bands = (await CommunityAsync(s => s.GetBandsAsync(CancellationToken.None))).Bands;
        var performance = (await CommunityAsync(s => s.GetCatalogHabitPerformanceListAsync(CancellationToken.None))).Performance;
        return string.Join(" | ", bands.Bands.Select(b => $"{b.Band}:{b.Count}:{string.Join(",", b.Names)}"))
            + $" | {bands.Participants} || "
            + string.Join(" | ", performance.Where(p => p.Habit != except).Select(p => $"{p.HabitName}:{p.Band}:{p.Contributors}:{p.BandText}"));
    }

    [Fact]
    public async Task US3_AS1_approve_publishes_an_independent_catalog_habit_and_leaves_the_suggester_unchanged()
    {
        var admin = await AdministratorAsync("it-sd-approve-admin@example.com");
        var (user, habit, id) = await SentAsync("it-sd-approve@example.com", "It-Sd Cold shower");
        var goal = await GoalAsync(user, habit);
        var habitBefore = await ReadHabitAsync(user, habit);
        var goalBefore = await GoalRowAsync(goal);
        var figuresBefore = await FiguresAsync(null);

        var result = await ApproveAsync(admin, id, Input("It-Sd Cold showers", HabitSamples.Input(YesNo(1, SchedulePeriod.Day), true)));

        Assert.Equal((SuggestionDecisionOutcome.Published, (string?)null, (int?)null), (result.Outcome, result.Message, result.Position));
        var catalogId = result.CatalogHabitId!.Value;
        var browsed = Assert.Single((await CatalogAsync(s => s.BrowseAsync(new CatalogFilter(), CancellationToken.None))).Habits, h => h.Id == catalogId);
        Assert.Equal(("It-Sd Cold showers", Category.Body, Intent.Build, "droplet", (string?)Description),
            (browsed.Name, browsed.Category, browsed.Intent, browsed.Icon, browsed.Description));
        Assert.Equal("once a day", browsed.MarkedSuggestedStartingGoal!.Text);
        var details = (await CatalogAsync(s => s.GetDetailsAsync(user, catalogId, CancellationToken.None))).Details!;
        Assert.Equal((0, 0), (details.GoalCount, details.Goals!.Count));
        var goalView = Assert.Single(details.SuggestedStartingGoals);
        Assert.Equal((1, true, BuildOrReduce.Build, Measurement.YesNo, "once a day"),
            (goalView.Position, goalView.IsMarked, goalView.BuildOrReduce, goalView.Measurement, goalView.Text));
        Assert.Equal(CatalogHabitState.Published, (await CatalogAdminAsync(s => s.GetAsync(admin, catalogId, CancellationToken.None))).Habit!.State);

        Assert.Empty(await QueuedAsync(admin, "It-Sd Cold shower"));
        var decided = Assert.Single(await DecidedAsync(admin, "It-Sd Cold shower"));
        Assert.Equal((id, HabitSuggestionDecision.Published, "Published in catalog", database.Clock.GetUtcNow()),
            (decided.Id, decided.Decision, decided.DecisionText, decided.DecidedAt));

        var habitAfter = await ReadHabitAsync(user, habit);
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.PublishedInCatalog, "Published in catalog", null), habitAfter.Suggestion);
        Assert.Equal(habitBefore with { Suggestion = null }, habitAfter with { Suggestion = null });
        Assert.DoesNotContain((await CatalogAsync(s => s.BrowseAsync(new CatalogFilter(), CancellationToken.None))).Habits, h => h.Id == habit);
        Assert.Equal(goalBefore, await GoalRowAsync(goal));
        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [Goals] WHERE [CustomHabitId] = @habit AND [CatalogHabitId] IS NULL", ("@habit", habit.Value)));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [Goals] WHERE [CatalogHabitId] = @catalog", ("@catalog", catalogId.Value)));

        Assert.Equal(figuresBefore, await FiguresAsync(catalogId));
        var performance = (await CommunityAsync(s => s.GetCatalogHabitPerformanceAsync(catalogId, CancellationToken.None))).Performance!;
        Assert.Equal((false, (int?)null, "Insufficient community data"), (performance.IsSufficient, performance.Contributors, performance.BandText));
    }

    [Fact]
    public async Task US3_AS5_save_as_draft_gives_a_Draft_catalog_habit_not_in_the_public_catalog_and_Accepted()
    {
        var admin = await AdministratorAsync("it-sd-draft-admin@example.com");
        var (user, habit, id) = await SentAsync("it-sd-draft@example.com", "It-Sd Draft habit");

        var result = await SaveAsDraftAsync(admin, id, Input("It-Sd Draft catalog"));

        Assert.Equal((SuggestionDecisionOutcome.SavedAsDraft, (string?)null), (result.Outcome, result.Message));
        var catalogId = result.CatalogHabitId!.Value;
        Assert.Equal(CatalogHabitState.Draft, (await CatalogAdminAsync(s => s.GetAsync(admin, catalogId, CancellationToken.None))).Habit!.State);
        Assert.DoesNotContain((await CatalogAsync(s => s.BrowseAsync(new CatalogFilter(), CancellationToken.None))).Habits, h => h.Id == catalogId);
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Accepted, "Accepted", null), (await ReadHabitAsync(user, habit)).Suggestion);
        Assert.Equal("Accepted", Assert.Single(await DecidedAsync(admin, "It-Sd Draft habit")).DecisionText);
    }

    [Fact]
    public async Task US3_AS6_AS7_reject_with_and_without_a_reason_creates_no_catalog_habit_and_reads_Not_accepted()
    {
        var admin = await AdministratorAsync("it-sd-reject-admin@example.com");
        var (user, habit, id) = await SentAsync("it-sd-reject@example.com", "It-Sd Reject reason");
        var (bare, bareHabit, bareId) = await SentAsync("it-sd-reject-bare@example.com", "It-Sd Reject bare");

        var withReason = await RejectAsync(admin, id, "Too close to Swimming.");
        var withoutReason = await RejectAsync(admin, bareId, "   ");

        Assert.Equal((SuggestionRejectOutcome.Rejected, (string?)null), (withReason.Outcome, withReason.Message));
        Assert.Equal(SuggestionRejectOutcome.Rejected, withoutReason.Outcome);
        Assert.Equal(0, await CatalogNamedAsync("It-Sd Reject reason"));
        Assert.Equal(0, await CatalogNamedAsync("It-Sd Reject bare"));
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", "Too close to Swimming."),
            (await ReadHabitAsync(user, habit)).Suggestion);
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", null),
            (await ReadHabitAsync(bare, bareHabit)).Suggestion);
        var decided = Assert.Single(await DecidedAsync(admin, "It-Sd Reject reason"));
        Assert.Equal(("Not accepted", "Too close to Swimming."), (decided.DecisionText, decided.Reason));
        Assert.Null(Assert.Single(await DecidedAsync(admin, "It-Sd Reject bare")).Reason);
    }

    [Theory]
    [InlineData(CatalogHabitState.Draft)]
    [InlineData(CatalogHabitState.Published)]
    [InlineData(CatalogHabitState.Unpublished)]
    public async Task US3_AS10_a_name_taken_in_any_state_ignoring_case_leaves_nothing_created_and_the_suggestion_waiting(CatalogHabitState state)
    {
        var admin = await AdministratorAsync($"it-sd-taken-{state}-admin@example.com".ToLowerInvariant());
        var taken = $"It-Sd Taken {state}";
        var created = await CatalogAdminAsync(s => s.CreateAsync(admin, Input(taken), CancellationToken.None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        if (state != CatalogHabitState.Draft)
        {
            Assert.Equal(CatalogHabitPublishOutcome.Published,
                (await CatalogAdminAsync(s => s.PublishAsync(admin, created.HabitId!.Value, CancellationToken.None))).Outcome);
        }

        if (state == CatalogHabitState.Unpublished)
        {
            Assert.Equal(CatalogHabitUnpublishOutcome.Unpublished,
                (await CatalogAdminAsync(s => s.UnpublishAsync(admin, created.HabitId!.Value, CancellationToken.None))).Outcome);
        }

        var name = $"It-Sd Taken suggestion {state}";
        var (_, _, id) = await SentAsync($"it-sd-taken-{state}@example.com".ToLowerInvariant(), name);

        var approve = await ApproveAsync(admin, id, Input(taken.ToUpperInvariant()));
        var draft = await SaveAsDraftAsync(admin, id, Input($" {taken.ToLowerInvariant()} "));

        Assert.Equal((SuggestionDecisionOutcome.NameTaken, "A catalog habit with this name already exists."), (approve.Outcome, approve.Message));
        Assert.Equal(SuggestionDecisionOutcome.NameTaken, draft.Outcome);
        Assert.Equal(1, await CatalogNamedAsync(taken));
        Assert.Single(await QueuedAsync(admin, name));
        Assert.Empty(await DecidedAsync(admin, name));
    }

    [Fact]
    public async Task US3_AS9_a_failing_field_leaves_nothing_created_and_the_suggestion_waiting()
    {
        var admin = await AdministratorAsync("it-sd-field-admin@example.com");
        var (_, _, id) = await SentAsync("it-sd-field@example.com", "It-Sd Field");

        var result = await ApproveAsync(admin, id, Input("It-Sd Field catalog",
            HabitSamples.Input(YesNo(1, SchedulePeriod.Day), true), HabitSamples.Input(YesNo(1, SchedulePeriod.Day) with { Amount = 1 }, false)));

        Assert.Equal((SuggestionDecisionOutcome.YesNoHasAmountOrUnit, "A yes/no suggested starting goal has no amount or unit.", (int?)2),
            (result.Outcome, result.Message, result.Position));
        Assert.Null(result.CatalogHabitId);
        Assert.Equal(0, await CatalogNamedAsync("It-Sd Field catalog"));
        Assert.Single(await QueuedAsync(admin, "It-Sd Field"));
    }

    [Fact]
    public async Task US3_AS11_a_decided_or_deleted_suggestion_is_not_waiting_for_every_decision()
    {
        var admin = await AdministratorAsync("it-sd-notwaiting-admin@example.com");
        var (_, _, decidedId) = await SentAsync("it-sd-notwaiting-a@example.com", "It-Sd NotWaiting decided");
        Assert.Equal(SuggestionRejectOutcome.Rejected, (await RejectAsync(admin, decidedId, null)).Outcome);
        var (deleter, deletedHabit, deletedId) = await SentAsync("it-sd-notwaiting-b@example.com", "It-Sd NotWaiting deleted");
        Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await CustomHabitsAsync(s => s.DeleteAsync(deleter, deletedHabit, CancellationToken.None))).Outcome);

        foreach (var id in new[] { decidedId, deletedId })
        {
            var approve = await ApproveAsync(admin, id, Input("It-Sd NotWaiting catalog"));
            var draft = await SaveAsDraftAsync(admin, id, Input("It-Sd NotWaiting catalog"));
            var reject = await RejectAsync(admin, id, "Late.");

            Assert.Equal((SuggestionDecisionOutcome.NotWaiting, NotWaitingText), (approve.Outcome, approve.Message));
            Assert.Equal((SuggestionDecisionOutcome.NotWaiting, NotWaitingText), (draft.Outcome, draft.Message));
            Assert.Equal((SuggestionRejectOutcome.NotWaiting, NotWaitingText), (reject.Outcome, reject.Message));
        }

        Assert.Equal(0, await CatalogNamedAsync("It-Sd NotWaiting catalog"));
        Assert.Null(Assert.Single(await DecidedAsync(admin, "It-Sd NotWaiting decided")).Reason);
    }

    [Fact]
    public async Task FR014_renaming_the_custom_habit_and_editing_the_catalog_habit_after_approval_leave_each_other_alone()
    {
        var admin = await AdministratorAsync("it-sd-independent-admin@example.com");
        var (user, habit, id) = await SentAsync("it-sd-independent@example.com", "It-Sd Independent");
        var catalogId = (await ApproveAsync(admin, id, Input("It-Sd Independent catalog"))).CatalogHabitId!.Value;

        var renamed = new HabitInput { Name = "It-Sd Independent renamed", Description = Description, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        Assert.Equal(CustomHabitEditOutcome.Saved, (await CustomHabitsAsync(s => s.EditAsync(user, habit, renamed, CancellationToken.None))).Outcome);
        Assert.Equal("It-Sd Independent catalog", (await CatalogAdminAsync(s => s.GetAsync(admin, catalogId, CancellationToken.None))).Habit!.Name);

        var edited = Input("It-Sd Independent catalog edited") with { Description = "Edited by the administrator." };
        Assert.Equal(CatalogHabitEditOutcome.Saved, (await CatalogAdminAsync(s => s.EditAsync(admin, catalogId, edited, CancellationToken.None))).Outcome);
        var custom = await ReadHabitAsync(user, habit);
        Assert.Equal(("It-Sd Independent renamed", (string?)Description, "Published in catalog"), (custom.Name, custom.Description, custom.Suggestion!.Text));
    }

    [Fact]
    public async Task Deleting_the_custom_habit_right_after_approval_keeps_the_catalog_habit_and_the_history_row()
    {
        var admin = await AdministratorAsync("it-sd-delete-admin@example.com");
        var (user, habit, id) = await SentAsync("it-sd-delete@example.com", "It-Sd Delete after");
        var catalogId = (await ApproveAsync(admin, id, Input("It-Sd Delete after catalog"))).CatalogHabitId!.Value;

        Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await CustomHabitsAsync(s => s.DeleteAsync(user, habit, CancellationToken.None))).Outcome);

        Assert.Equal(CatalogHabitAdminOutcome.Found, (await CatalogAdminAsync(s => s.GetAsync(admin, catalogId, CancellationToken.None))).Outcome);
        Assert.Contains((await CatalogAsync(s => s.BrowseAsync(new CatalogFilter(), CancellationToken.None))).Habits, h => h.Id == catalogId);
        var decided = Assert.Single(await DecidedAsync(admin, "It-Sd Delete after"));
        Assert.Equal((id, "Published in catalog"), (decided.Id, decided.DecisionText));
        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Id] = @id AND [CustomHabitId] IS NULL", ("@id", id.Value)));
    }

    [Fact]
    public async Task AC035_approving_with_five_suggested_starting_goals_the_third_marked_keeps_their_order_and_mark()
    {
        var admin = await AdministratorAsync("it-sd-five-admin@example.com");
        var (_, _, id) = await SentAsync("it-sd-five@example.com", "It-Sd Five");
        SuggestedStartingGoalFields[] fields =
        [
            YesNo(1, SchedulePeriod.Day), Count(20, "pages", 3, SchedulePeriod.Week), YesNo(3, SchedulePeriod.Week),
            Duration(15, DurationUnit.Minutes, Weekdays), Count(10, "minutes", 1, SchedulePeriod.Day),
        ];

        var result = await ApproveAsync(admin, id, Input("It-Sd Five catalog", fields.Select((f, i) => HabitSamples.Input(f, i == 2)).ToArray()));

        Assert.Equal(SuggestionDecisionOutcome.Published, result.Outcome);
        var details = (await CatalogAdminAsync(s => s.GetAsync(admin, result.CatalogHabitId!.Value, CancellationToken.None))).Habit!;
        Assert.Equal([1, 2, 3, 4, 5], details.SuggestedStartingGoals.Select(g => g.Position));
        Assert.Equal([false, false, true, false, false], details.SuggestedStartingGoals.Select(g => g.IsMarked));
        Assert.Equal(
            [Measurement.YesNo, Measurement.Count, Measurement.YesNo, Measurement.Duration, Measurement.Count],
            details.SuggestedStartingGoals.Select(g => g.Measurement));
        Assert.Equal(3, details.MarkedSuggestedStartingGoal!.Position);
    }

    [Fact]
    public async Task FR006_AC036_AC037_publishing_a_draft_or_unpublishing_later_leaves_the_suggesters_state()
    {
        var admin = await AdministratorAsync("it-sd-later-admin@example.com");
        var (draftUser, draftHabit, draftId) = await SentAsync("it-sd-later-draft@example.com", "It-Sd Later draft");
        var (pubUser, pubHabit, pubId) = await SentAsync("it-sd-later-pub@example.com", "It-Sd Later published");
        var draftCatalog = (await SaveAsDraftAsync(admin, draftId, Input("It-Sd Later draft catalog"))).CatalogHabitId!.Value;
        var pubCatalog = (await ApproveAsync(admin, pubId, Input("It-Sd Later published catalog"))).CatalogHabitId!.Value;

        Assert.Equal(CatalogHabitPublishOutcome.Published, (await CatalogAdminAsync(s => s.PublishAsync(admin, draftCatalog, CancellationToken.None))).Outcome);
        Assert.Equal(CatalogHabitUnpublishOutcome.Unpublished, (await CatalogAdminAsync(s => s.UnpublishAsync(admin, pubCatalog, CancellationToken.None))).Outcome);

        Assert.Equal("Accepted", (await ReadHabitAsync(draftUser, draftHabit)).Suggestion!.Text);
        Assert.Equal("Published in catalog", (await ReadHabitAsync(pubUser, pubHabit)).Suggestion!.Text);
    }
}
