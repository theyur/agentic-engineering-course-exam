using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Accounts;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Habits.HabitSamples;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// US2 on SQL Server (FR-010, FR-011, FR-016, FR-017, US2-AS1 to AS7, AS9 to AS11, D-1, D-4):
/// <see cref="SuggestionReviewService"/>'s three reads through the fixture's container. Suggestions are sent and decided
/// through the port's <see cref="IHabitSuggestionStore.TrySuggestAsync"/> and <see cref="IHabitSuggestionStore.TryDecideAsync"/>
/// with the spec's instants, so the fixture's clock is never set. <c>HT-IT</c> is shared, so every test uses its own
/// prefixed accounts and names and checks inclusion, exclusion and the relative order of its own suggestions, never a
/// total. The exact <c>Count</c> is checked on a reset <c>HT-IT-SEED</c> (<see cref="SuggestionQueueCountTests"/>).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestionQueueTests(DatabaseFixture database)
{
    private const string Description = "At least 1 minute of cold water.";

    private static readonly DateTimeOffset At0900 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At1000 = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Published2Dec = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Draft3Dec = new(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Rejected4Dec = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

    private async Task<T> WithAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private Task<T> ReviewAsync<T>(Func<SuggestionReviewService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<SuggestionReviewService>()));

    private Task<T> CustomHabitsAsync<T>(Func<CustomHabitService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CustomHabitService>()));

    private Task<T> StoreAsync<T>(Func<IHabitSuggestionStore, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<IHabitSuggestionStore>()));

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private Task<ActingUser> AdministratorAsync(string email) => SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, email);

    private async Task RenameAsync(ActingUser user, string? name) =>
        Assert.Equal(NameChangeOutcome.Changed,
            (await WithAsync(s => s.GetRequiredService<ProfileService>().ChangeNameAsync(user, name, CancellationToken.None))).Outcome);

    private async Task<HabitId> HabitAsync(
        ActingUser user, string name, Category category = Category.Body, Intent intent = Intent.Build, string icon = "droplet",
        string? description = Description)
    {
        var input = new HabitInput { Name = name, Description = description, Category = category, Intent = intent, Icon = icon };
        var created = await CustomHabitsAsync(s => s.CreateAsync(user, input, CancellationToken.None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    /// <summary>Sends the user's habit through the port at <paramref name="at"/> and returns the waiting suggestion's id.</summary>
    private async Task<HabitSuggestionId> SendAsync(ActingUser user, HabitId habit, string name, DateTimeOffset at, string? message = null)
    {
        Assert.True(SuggestionMessage.TryCreate(message, out var text, out _));
        Assert.Equal(SuggestWriteOutcome.Sent,
            await StoreAsync(s => s.TrySuggestAsync(user.AccountId!.Value, habit, text, at, CancellationToken.None)));
        return Assert.Single(await StoreAsync(s => s.ListWaitingAsync(CancellationToken.None)), r => r.Name == name).Id;
    }

    private async Task<HabitId?> DecideAsync(HabitSuggestionId id, SuggestionDecisionCommand command, DateTimeOffset at)
    {
        var decided = await StoreAsync(s => s.TryDecideAsync(id, command, at, CancellationToken.None));
        Assert.Equal(DecideOutcome.Decided, decided.Outcome);
        return decided.CatalogHabit;
    }

    private static SuggestionDecisionCommand Reject(string? reason)
    {
        Assert.True(RejectReason.TryCreate(reason, out var text, out _));
        return SuggestionDecisionCommand.Reject(text);
    }

    private async Task<IReadOnlyList<SuggestionQueueEntry>> QueuedAsync(ActingUser admin, string prefix)
    {
        var queue = await ReviewAsync(s => s.ListQueueAsync(admin, CancellationToken.None));
        Assert.Equal((SuggestionQueueOutcome.Found, (string?)null), (queue.Outcome, queue.Message));
        Assert.Equal(queue.Entries.Count, queue.Count);
        return queue.Entries.Where(e => e.Name.StartsWith(prefix, StringComparison.Ordinal)).ToList();
    }

    private async Task<IReadOnlyList<DecidedSuggestion>> DecidedAsync(ActingUser admin, string prefix)
    {
        var history = await ReviewAsync(s => s.ListHistoryAsync(admin, CancellationToken.None));
        Assert.Equal((SuggestionHistoryOutcome.Found, (string?)null), (history.Outcome, history.Message));
        return history.Entries.Where(e => e.Name.StartsWith(prefix, StringComparison.Ordinal)).ToList();
    }

    private Task<WaitingSuggestionResult> ReadAsync(ActingUser admin, HabitSuggestionId id) =>
        ReviewAsync(s => s.GetWaitingAsync(admin, id, CancellationToken.None));

    [Fact]
    public async Task US2_AS1_two_users_suggestions_are_listed_oldest_first_with_their_fields_message_and_date()
    {
        var admin = await AdministratorAsync("it-sq-order-admin@example.com");
        var userA = await UserAsync("it-sq-order-a@example.com");
        var userB = await UserAsync("it-sq-order-b@example.com");
        var later = await HabitAsync(userB, "It-Sq Order Gratitude notes", Category.Mind, Intent.Build, "book-open", null);
        var earlier = await HabitAsync(userA, "It-Sq Order Cold shower");

        var laterId = await SendAsync(userB, later, "It-Sq Order Gratitude notes", At1000);
        var earlierId = await SendAsync(userA, earlier, "It-Sq Order Cold shower", At0900, "Many of my friends try this.");

        Assert.Equal(
            [
                new SuggestionQueueEntry(earlierId, "It-Sq Order Cold shower", Description, Category.Body, Intent.Build, "droplet",
                    "Many of my friends try this.", At0900, new DateOnly(2026, 12, 1)),
                new SuggestionQueueEntry(laterId, "It-Sq Order Gratitude notes", null, Category.Mind, Intent.Build, "book-open",
                    null, At1000, new DateOnly(2026, 12, 1)),
            ],
            await QueuedAsync(admin, "It-Sq Order "));
    }

    [Fact]
    public async Task US2_AS2_the_read_gives_the_senders_name_the_email_without_a_name_and_the_current_name_after_a_rename()
    {
        var admin = await AdministratorAsync("it-sq-sender-admin@example.com");
        var named = await UserAsync("it-sq-sender-named@example.com");
        var unnamed = await UserAsync("it-sq-sender-unnamed@example.com");
        await RenameAsync(named, "Bohdan");
        var namedId = await SendAsync(named, await HabitAsync(named, "It-Sq Sender named"), "It-Sq Sender named", At0900, "Useful.");
        var unnamedId = await SendAsync(unnamed, await HabitAsync(unnamed, "It-Sq Sender unnamed"), "It-Sq Sender unnamed", At1000);

        var read = await ReadAsync(admin, namedId);
        Assert.Equal((WaitingSuggestionOutcome.Found, (string?)null), (read.Outcome, read.Message));
        Assert.Equal(
            new WaitingSuggestion(namedId, "It-Sq Sender named", Description, Category.Body, Intent.Build, "droplet", "Useful.", At0900,
                new DateOnly(2026, 12, 1), "Bohdan"),
            read.Suggestion);
        Assert.Equal("it-sq-sender-unnamed@example.com", (await ReadAsync(admin, unnamedId)).Suggestion!.Sender);

        await RenameAsync(named, "Bohdan K.");
        Assert.Equal("Bohdan K.", (await ReadAsync(admin, namedId)).Suggestion!.Sender);
        await RenameAsync(named, null);
        Assert.Equal("it-sq-sender-named@example.com", (await ReadAsync(admin, namedId)).Suggestion!.Sender);
    }

    [Fact]
    public async Task US2_AS4_the_read_and_the_queue_show_the_copy_as_sent_after_an_edit()
    {
        var admin = await AdministratorAsync("it-sq-edit-admin@example.com");
        var user = await UserAsync("it-sq-edit@example.com");
        var habit = await HabitAsync(user, "It-Sq Edit before");
        var id = await SendAsync(user, habit, "It-Sq Edit before", At0900);

        var edited = new HabitInput { Name = "It-Sq Edit after", Description = "Changed.", Category = Category.Mind, Intent = Intent.Reduce, Icon = "book-open" };
        Assert.Equal(CustomHabitEditOutcome.Saved, (await CustomHabitsAsync(s => s.EditAsync(user, habit, edited, CancellationToken.None))).Outcome);

        var read = (await ReadAsync(admin, id)).Suggestion!;
        Assert.Equal(("It-Sq Edit before", Description, Category.Body, Intent.Build, "droplet"), (read.Name, read.Description, read.Category, read.Intent, read.Icon));
        var queued = Assert.Single(await QueuedAsync(admin, "It-Sq Edit "));
        Assert.Equal((id, "It-Sq Edit before", Description, Category.Body), (queued.Id, queued.Name, queued.Description, queued.Category));
    }

    [Fact]
    public async Task US2_AS5_a_suggestion_deleted_with_its_habit_while_waiting_is_in_neither_list()
    {
        var admin = await AdministratorAsync("it-sq-delete-admin@example.com");
        var user = await UserAsync("it-sq-delete@example.com");
        var habit = await HabitAsync(user, "It-Sq Delete waiting");
        var id = await SendAsync(user, habit, "It-Sq Delete waiting", At0900);
        Assert.Single(await QueuedAsync(admin, "It-Sq Delete "));

        Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await CustomHabitsAsync(s => s.DeleteAsync(user, habit, CancellationToken.None))).Outcome);

        Assert.Empty(await QueuedAsync(admin, "It-Sq Delete "));
        Assert.Empty(await DecidedAsync(admin, "It-Sq Delete "));
        Assert.Equal(WaitingSuggestionOutcome.NotWaiting, (await ReadAsync(admin, id)).Outcome);
    }

    [Fact]
    public async Task US2_AS9_the_history_lists_the_decisions_latest_first_with_sender_message_dates_decision_and_reason()
    {
        var admin = await AdministratorAsync("it-sq-history-admin@example.com");
        var userA = await UserAsync("it-sq-history-a@example.com");
        var userB = await UserAsync("it-sq-history-b@example.com");
        await RenameAsync(userA, "Bohdan");
        var publishedId = await SendAsync(userA, await HabitAsync(userA, "It-Sq History Cold shower"), "It-Sq History Cold shower", At0900,
            "Many of my friends try this.");
        var draftId = await SendAsync(userB, await HabitAsync(userB, "It-Sq History Plant care", Category.Home, Intent.Build, "sprout", null),
            "It-Sq History Plant care", At1000);
        var rejectedId = await SendAsync(userA, await HabitAsync(userA, "It-Sq History Night jogging", Category.Body, Intent.Build, "footprints", null),
            "It-Sq History Night jogging", At1000.AddMinutes(30));

        Assert.NotNull(await DecideAsync(publishedId,
            SuggestionDecisionCommand.Publish(Definition("It-Sq History Cold showers"), SuggestedStartingGoals.None), Published2Dec));
        Assert.NotNull(await DecideAsync(draftId,
            SuggestionDecisionCommand.SaveAsDraft(Definition("It-Sq History Plant care catalog"), SuggestedStartingGoals.None), Draft3Dec));
        Assert.Null(await DecideAsync(rejectedId, Reject("Too close to Swimming."), Rejected4Dec));

        Assert.Equal(
            [
                new DecidedSuggestion(rejectedId, "It-Sq History Night jogging", null, Category.Body, Intent.Build, "footprints", "Bohdan", null,
                    At1000.AddMinutes(30), new DateOnly(2026, 12, 1), HabitSuggestionDecision.Rejected, "Not accepted", Rejected4Dec,
                    new DateOnly(2026, 12, 4), "Too close to Swimming."),
                new DecidedSuggestion(draftId, "It-Sq History Plant care", null, Category.Home, Intent.Build, "sprout",
                    "it-sq-history-b@example.com", null, At1000, new DateOnly(2026, 12, 1), HabitSuggestionDecision.SavedAsDraft, "Accepted",
                    Draft3Dec, new DateOnly(2026, 12, 3), null),
                new DecidedSuggestion(publishedId, "It-Sq History Cold shower", Description, Category.Body, Intent.Build, "droplet", "Bohdan",
                    "Many of my friends try this.", At0900, new DateOnly(2026, 12, 1), HabitSuggestionDecision.Published,
                    "Published in catalog", Published2Dec, new DateOnly(2026, 12, 2), null),
            ],
            await DecidedAsync(admin, "It-Sq History "));
        Assert.Empty(await QueuedAsync(admin, "It-Sq History "));
        Assert.Equal(WaitingSuggestionOutcome.NotWaiting, (await ReadAsync(admin, publishedId)).Outcome);
        Assert.Equal("This suggestion is not waiting for review.", (await ReadAsync(admin, rejectedId)).Message);
    }

    [Fact]
    public async Task US2_AS10_a_decided_suggestion_whose_habit_is_deleted_later_is_still_listed_unchanged()
    {
        var admin = await AdministratorAsync("it-sq-kept-admin@example.com");
        var user = await UserAsync("it-sq-kept@example.com");
        await RenameAsync(user, "Hana");
        var habit = await HabitAsync(user, "It-Sq Kept Cold shower");
        var id = await SendAsync(user, habit, "It-Sq Kept Cold shower", At0900, "Try it.");
        await DecideAsync(id, Reject(null), Rejected4Dec);
        var before = Assert.Single(await DecidedAsync(admin, "It-Sq Kept "));

        Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await CustomHabitsAsync(s => s.DeleteAsync(user, habit, CancellationToken.None))).Outcome);

        var after = Assert.Single(await DecidedAsync(admin, "It-Sq Kept "));
        Assert.Equal(before, after);
        Assert.Equal(
            (id, "It-Sq Kept Cold shower", "Hana", "Try it.", "Not accepted", (string?)null),
            (after.Id, after.Name, after.Sender, after.Message, after.DecisionText, after.Reason));
    }

    [Fact]
    public async Task US2_AS6_a_registered_user_and_an_anonymous_visitor_are_refused_by_all_three_reads()
    {
        var user = await UserAsync("it-sq-refused@example.com");
        var id = await SendAsync(user, await HabitAsync(user, "It-Sq Refused"), "It-Sq Refused", At0900);

        foreach (var (actor, text) in new[] { (user, CatalogTexts.NotAdministrator), (ActingUser.Anonymous, AccountTexts.NotSignedIn) })
        {
            var registered = actor.AccountId is not null;
            var queue = await ReviewAsync(s => s.ListQueueAsync(actor, CancellationToken.None));
            var read = await ReadAsync(actor, id);
            var history = await ReviewAsync(s => s.ListHistoryAsync(actor, CancellationToken.None));

            Assert.Equal(
                (registered ? SuggestionQueueOutcome.NotAdministrator : SuggestionQueueOutcome.NotSignedIn, text, 0),
                (queue.Outcome, queue.Message, queue.Count));
            Assert.Equal(
                (registered ? WaitingSuggestionOutcome.NotAdministrator : WaitingSuggestionOutcome.NotSignedIn, text, (WaitingSuggestion?)null),
                (read.Outcome, read.Message, read.Suggestion));
            Assert.Equal(
                (registered ? SuggestionHistoryOutcome.NotAdministrator : SuggestionHistoryOutcome.NotSignedIn, text, 0),
                (history.Outcome, history.Message, history.Entries.Count));
        }

        Assert.Equal("Only administrators can manage the catalog.", CatalogTexts.NotAdministrator);
        Assert.Equal("You are not signed in.", AccountTexts.NotSignedIn);
    }

    [Fact]
    public async Task US2_AS7_an_unknown_identifier_is_not_waiting()
    {
        var admin = await AdministratorAsync("it-sq-unknown-admin@example.com");

        var read = await ReadAsync(admin, new HabitSuggestionId(Guid.NewGuid()));

        Assert.Equal(
            (WaitingSuggestionOutcome.NotWaiting, "This suggestion is not waiting for review.", (WaitingSuggestion?)null),
            (read.Outcome, read.Message, read.Suggestion));
    }
}

/// <summary>
/// FR-010 on a reset <c>HT-IT-SEED</c>: the queue's <c>Count</c> is exactly the number of waiting suggestions, and an
/// empty queue and history after the reset.
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class SuggestionQueueCountTests(SeedDatabaseFixture database)
{
    [Fact]
    public async Task The_count_is_the_number_of_waiting_suggestions()
    {
        await using var services = await database.ResetAndBuildAsync();
        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, "it-sq-count-admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, "it-sq-count@example.com");

        await using (var empty = services.CreateAsyncScope())
        {
            var review = empty.ServiceProvider.GetRequiredService<SuggestionReviewService>();
            var queue = await review.ListQueueAsync(admin, CancellationToken.None);
            Assert.Equal((SuggestionQueueOutcome.Found, 0), (queue.Outcome, queue.Count));
            Assert.Empty((await review.ListHistoryAsync(admin, CancellationToken.None)).Entries);
        }

        string[] names = ["It-Sq Count One", "It-Sq Count Two", "It-Sq Count Three"];
        var ids = new List<HabitSuggestionId>();
        await using (var scope = services.CreateAsyncScope())
        {
            var habits = scope.ServiceProvider.GetRequiredService<CustomHabitService>();
            var store = scope.ServiceProvider.GetRequiredService<IHabitSuggestionStore>();
            for (var i = 0; i < names.Length; i++)
            {
                var created = await habits.CreateAsync(user,
                    new HabitInput { Name = names[i], Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, CancellationToken.None);
                Assert.Equal(SuggestWriteOutcome.Sent, await store.TrySuggestAsync(
                    user.AccountId!.Value, created.HabitId!.Value, null, new DateTimeOffset(2026, 12, 1, 9 + i, 0, 0, TimeSpan.Zero), CancellationToken.None));
            }

            ids.AddRange((await store.ListWaitingAsync(CancellationToken.None)).Select(r => r.Id));
            Assert.True(RejectReason.TryCreate(null, out var reason, out _));
            Assert.Equal(DecideOutcome.Decided, (await store.TryDecideAsync(
                ids[1], SuggestionDecisionCommand.Reject(reason), new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero), CancellationToken.None)).Outcome);
        }

        await using var read = services.CreateAsyncScope();
        var service = read.ServiceProvider.GetRequiredService<SuggestionReviewService>();
        var result = await service.ListQueueAsync(admin, CancellationToken.None);
        Assert.Equal(2, result.Count);
        Assert.Equal(["It-Sq Count One", "It-Sq Count Three"], result.Entries.Select(e => e.Name));
        Assert.Equal(["It-Sq Count Two"], (await service.ListHistoryAsync(admin, CancellationToken.None)).Entries.Select(e => e.Name));
    }
}

/// <summary>Administrator accounts for the suggestion review tests, created through the public account store port.</summary>
internal static class SuggestionAccounts
{
    /// <summary>Creates an administrator with this email in UTC (deleting an earlier one) and returns it as an acting user.</summary>
    public static async Task<ActingUser> AdministratorAsync(IServiceProvider services, string connectionString, string email)
    {
        await Sql.DeleteUserAsync(connectionString, email);
        Assert.True(Email.TryParse(email, out var parsed));
        await using var scope = services.CreateAsyncScope();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>()
            .CreateAsync(parsed, Role.Administrator, HabitAccounts.Password, TestProfiles.Utc, CancellationToken.None);
        var account = created.Account ?? throw new InvalidOperationException("The test email is taken.");
        return ActingUser.ForAccount(account.Id, account.Role);
    }
}
