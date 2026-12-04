using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using HT.IntegrationTests.Accounts;
using HT.IntegrationTests.Goals;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Habits.HabitSamples;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// US1 on SQL Server (FR-001 to FR-006, US1-AS1 to AS8, US2-AS4, US2-AS5, Edge Cases): <see cref="HabitSuggestionService"/>
/// and <see cref="CustomHabitService"/> through the fixture's container. Sending reads back "Suggested" with the habit
/// unchanged, a habit with a goal can be sent and keeps its goal, the queued copy stays as sent, a delete while waiting
/// removes it, a decided habit can be sent again, the refusals, and a message with line breaks. The database is shared,
/// so every test uses its own prefixed accounts and names and checks only its own suggestions. The fixture's clock is
/// never set.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestTests(DatabaseFixture database)
{
    private const string Description = "At least 1 minute of cold water.";

    private async Task<T> WithAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private Task<SuggestResult> SuggestAsync(ActingUser user, HabitId habit, string? message = null) =>
        WithAsync(s => s.GetRequiredService<HabitSuggestionService>().SuggestAsync(user, habit, message, CancellationToken.None));

    private Task<T> CustomHabitsAsync<T>(Func<CustomHabitService, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<CustomHabitService>()));

    private Task<T> StoreAsync<T>(Func<IHabitSuggestionStore, Task<T>> call) =>
        WithAsync(s => call(s.GetRequiredService<IHabitSuggestionStore>()));

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);

    private async Task<HabitId> HabitAsync(ActingUser user, string name, string? description = Description)
    {
        var input = new HabitInput { Name = name, Description = description, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        var created = await CustomHabitsAsync(s => s.CreateAsync(user, input, CancellationToken.None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    private async Task<CustomHabitView> ReadAsync(ActingUser user, HabitId habit) =>
        (await CustomHabitsAsync(s => s.GetAsync(user, habit, CancellationToken.None))).Habit!;

    private async Task<IReadOnlyList<HabitSuggestionRecord>> WaitingNamedAsync(string name) =>
        (await StoreAsync(s => s.ListWaitingAsync(CancellationToken.None))).Where(r => r.Name == name).ToList();

    private async Task<IReadOnlyList<HabitSuggestionRecord>> DecidedNamedAsync(string name) =>
        (await StoreAsync(s => s.ListDecidedAsync(CancellationToken.None))).Where(r => r.Name == name).ToList();

    private Task<object?> ScalarAsync(string sql, params (string Name, object Value)[] parameters) =>
        Sql.ScalarAsync(database.ConnectionString, sql, parameters);

    [Fact]
    public async Task US1_AS1_a_suggested_custom_habit_reads_back_Suggested_with_its_fields_unchanged()
    {
        var user = await UserAsync("it-su-send@example.com");
        var habit = await HabitAsync(user, "It-Su Cold shower");
        var before = await ReadAsync(user, habit);
        Assert.Null(before.Suggestion);

        var result = await SuggestAsync(user, habit, "Many of my friends try this.");

        Assert.Equal((SuggestOutcome.Sent, (string?)null), (result.Outcome, result.Message));
        var after = await ReadAsync(user, habit);
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Suggested, "Suggested", null), after.Suggestion);
        Assert.Equal(before, after with { Suggestion = null });
        var listed = Assert.Single((await CustomHabitsAsync(s => s.ListAsync(user, CancellationToken.None))).Habits, h => h.Id == habit);
        Assert.Equal("Suggested", listed.Suggestion!.Text);

        var sent = Assert.Single(await WaitingNamedAsync("It-Su Cold shower"));
        Assert.Equal(
            ("It-Su Cold shower", Description, Category.Body, Intent.Build, "droplet", "Many of my friends try this.", database.Clock.GetUtcNow()),
            (sent.Name, sent.Description, sent.Category, sent.Intent, sent.Icon, sent.Message, sent.SentAt));
    }

    [Fact]
    public async Task FR004_a_habit_used_by_a_goal_can_be_suggested_and_the_goal_stays_on_it()
    {
        var user = await UserAsync("it-su-goal@example.com");
        var habit = await HabitAsync(user, "It-Su Goal habit");
        await using (var scope = database.CreateScope())
        {
            var goal = new NewGoal(new GoalHabit(habit, HabitKind.Custom), new DateOnly(2026, 11, 11), null, GoalSamples.YesNoOn(DayOfWeek.Monday));
            var created = await scope.ServiceProvider.GetRequiredService<IGoalStore>()
                .CreateAsync(user.AccountId!.Value, goal, NamedTimeZone.Utc, NamedTimeZone.Utc, CancellationToken.None);
            Assert.Equal(GoalWriteOutcomeKind.Created, created.Kind);
        }

        var result = await SuggestAsync(user, habit);

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        var read = await ReadAsync(user, habit);
        Assert.Equal((1, "Suggested"), (read.GoalCount, read.Suggestion!.Text));
        Assert.Equal(1, await ScalarAsync("SELECT COUNT(*) FROM [Goals] WHERE [CustomHabitId] = @habit", ("@habit", habit.Value)));
    }

    [Fact]
    public async Task Editing_the_habit_after_sending_leaves_the_queued_copy_as_sent()
    {
        var user = await UserAsync("it-su-edit@example.com");
        var habit = await HabitAsync(user, "It-Su Edit before");
        Assert.Equal(SuggestOutcome.Sent, (await SuggestAsync(user, habit)).Outcome);

        var edited = new HabitInput { Name = "It-Su Edit after", Description = "Changed.", Category = Category.Mind, Intent = Intent.Reduce, Icon = "book-open" };
        Assert.Equal(CustomHabitEditOutcome.Saved, (await CustomHabitsAsync(s => s.EditAsync(user, habit, edited, CancellationToken.None))).Outcome);

        var sent = Assert.Single(await WaitingNamedAsync("It-Su Edit before"));
        Assert.Equal((Description, Category.Body, Intent.Build, "droplet"), (sent.Description, sent.Category, sent.Intent, sent.Icon));
        Assert.Empty(await WaitingNamedAsync("It-Su Edit after"));
        Assert.Equal(("It-Su Edit after", "Suggested"), ((await ReadAsync(user, habit)).Name, (await ReadAsync(user, habit)).Suggestion!.Text));
    }

    [Fact]
    public async Task Deleting_the_habit_while_waiting_removes_it_from_the_queue_and_the_history()
    {
        var user = await UserAsync("it-su-delete@example.com");
        var habit = await HabitAsync(user, "It-Su Delete");
        Assert.Equal(SuggestOutcome.Sent, (await SuggestAsync(user, habit)).Outcome);
        Assert.Single(await WaitingNamedAsync("It-Su Delete"));

        Assert.Equal(CustomHabitDeleteOutcome.Deleted, (await CustomHabitsAsync(s => s.DeleteAsync(user, habit, CancellationToken.None))).Outcome);

        Assert.Empty(await WaitingNamedAsync("It-Su Delete"));
        Assert.Empty(await DecidedNamedAsync("It-Su Delete"));
        Assert.Equal(0, await ScalarAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [OwnerId] = @owner", ("@owner", user.AccountId!.Value.Value)));
    }

    [Fact]
    public async Task US2_AS4_AS5_a_decided_suggestion_is_suggested_again_with_the_current_fields_and_shows_Suggested()
    {
        var user = await UserAsync("it-su-again@example.com");
        var habit = await HabitAsync(user, "It-Su Again");
        Assert.Equal(SuggestOutcome.Sent, (await SuggestAsync(user, habit, "First.")).Outcome);
        var first = Assert.Single(await WaitingNamedAsync("It-Su Again"));
        Assert.True(RejectReason.TryCreate("Too close to Swimming.", out var reason, out _));
        var decided = await StoreAsync(s => s.TryDecideAsync(first.Id, SuggestionDecisionCommand.Reject(reason), database.Clock.GetUtcNow(), CancellationToken.None));
        Assert.Equal(DecideOutcome.Decided, decided.Outcome);
        Assert.Equal(
            new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", "Too close to Swimming."),
            (await ReadAsync(user, habit)).Suggestion);

        var edited = new HabitInput { Name = "It-Su Again renamed", Description = "Now shorter.", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        Assert.Equal(CustomHabitEditOutcome.Saved, (await CustomHabitsAsync(s => s.EditAsync(user, habit, edited, CancellationToken.None))).Outcome);
        var result = await SuggestAsync(user, habit, "Second.");

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Equal("Suggested", (await ReadAsync(user, habit)).Suggestion!.Text);
        var again = Assert.Single(await WaitingNamedAsync("It-Su Again renamed"));
        Assert.Equal(("Now shorter.", "Second."), (again.Description, again.Message));
        Assert.Single(await DecidedNamedAsync("It-Su Again"));
    }

    [Fact]
    public async Task A_second_suggestion_while_one_waits_is_refused()
    {
        var user = await UserAsync("it-su-twice@example.com");
        var habit = await HabitAsync(user, "It-Su Twice");
        Assert.Equal(SuggestOutcome.Sent, (await SuggestAsync(user, habit)).Outcome);

        var result = await SuggestAsync(user, habit, "Again.");

        Assert.Equal((SuggestOutcome.AlreadyWaiting, "This custom habit is already waiting for review."), (result.Outcome, result.Message));
        Assert.Single(await WaitingNamedAsync("It-Su Twice"));
    }

    [Fact]
    public async Task SC003_an_administrator_and_an_anonymous_visitor_are_refused_and_nothing_is_written()
    {
        var user = await UserAsync("it-su-refused@example.com");
        var habit = await HabitAsync(user, "It-Su Refused");
        var admin = await AdministratorAsync("it-su-admin@example.com");

        var byAdmin = await SuggestAsync(admin, habit);
        var byVisitor = await SuggestAsync(ActingUser.Anonymous, habit);

        Assert.Equal((SuggestOutcome.NotForAdministrators, "Custom habits are for registered users."), (byAdmin.Outcome, byAdmin.Message));
        Assert.Equal((SuggestOutcome.NotSignedIn, AccountTexts.NotSignedIn), (byVisitor.Outcome, byVisitor.Message));
        Assert.Empty(await WaitingNamedAsync("It-Su Refused"));
        Assert.Null((await ReadAsync(user, habit)).Suggestion);
    }

    [Fact]
    public async Task Another_users_habit_does_not_exist_and_nothing_is_written()
    {
        var owner = await UserAsync("it-su-owner@example.com");
        var other = await UserAsync("it-su-other@example.com");
        var habit = await HabitAsync(owner, "It-Su Not yours");

        var result = await SuggestAsync(other, habit);

        Assert.Equal((SuggestOutcome.NotFound, "This custom habit does not exist."), (result.Outcome, result.Message));
        Assert.Empty(await WaitingNamedAsync("It-Su Not yours"));
    }

    [Fact]
    public async Task A_message_with_line_breaks_inside_is_kept_and_trimmed_at_the_ends()
    {
        var user = await UserAsync("it-su-lines@example.com");
        var habit = await HabitAsync(user, "It-Su Lines");

        var result = await SuggestAsync(user, habit, "  Many of my friends try this.\r\nIt helps in the morning.\n  ");

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Equal("Many of my friends try this.\r\nIt helps in the morning.", Assert.Single(await WaitingNamedAsync("It-Su Lines")).Message);
    }

    [Fact]
    public async Task A_message_of_501_characters_is_refused_and_nothing_is_written()
    {
        var user = await UserAsync("it-su-long@example.com");
        var habit = await HabitAsync(user, "It-Su Long");

        var result = await SuggestAsync(user, habit, new string('m', 501));

        Assert.Equal((SuggestOutcome.MessageTooLong, "The message can have at most 500 characters."), (result.Outcome, result.Message));
        Assert.Empty(await WaitingNamedAsync("It-Su Long"));
    }

    private async Task<ActingUser> AdministratorAsync(string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        Assert.True(Email.TryParse(email, out var parsed));
        await using var scope = database.CreateScope();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>()
            .CreateAsync(parsed, Role.Administrator, HabitAccounts.Password, TestProfiles.Utc, CancellationToken.None);
        var account = created.Account ?? throw new InvalidOperationException("The test email is taken.");
        return ActingUser.ForAccount(account.Id, account.Role);
    }
}
