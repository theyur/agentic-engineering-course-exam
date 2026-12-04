using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Habits;

/// <summary>
/// FR-006, US1-AS5, AS6, D-3: <see cref="CustomHabitService.ListAsync"/> and <see cref="CustomHabitService.GetAsync"/>
/// give each of the owner's custom habits its suggestion state, computed from its habit suggestions: none, "Suggested"
/// while one waits, otherwise the latest decision's word and, for "Not accepted", its reason. Another user's habits never
/// carry them, and an administrator is still refused by every custom-habit use case (US4-AS4).
/// </summary>
public sealed class CustomHabitSuggestionStateTests
{
    private static readonly DateTimeOffset Dec1 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec2 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Dec3 = new(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);

    private static readonly ActingUser UserA = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
    private static readonly ActingUser UserB = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
    private static readonly ActingUser Admin = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private readonly FakeCustomHabitStore _store = new();
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly FakeGoalStore _goals;

    public CustomHabitSuggestionStateTests()
    {
        _goals = new FakeGoalStore(new FakeAccountStore(), new FakeCatalogHabitStore(), _store);
        _suggestions = new FakeHabitSuggestionStore(_store);
    }

    private CustomHabitService Service => new(_store, _goals);

    private CustomHabit Own(ActingUser user, string name = "Cold shower") =>
        _store.Add(user.AccountId!.Value, Definition(name, Category.Body, Intent.Build, "droplet"));

    private void Decide(CustomHabit habit, HabitSuggestionDecision decision, DateTimeOffset decidedAt, string? reason = null) =>
        _suggestions.SeedDecided(habit.Owner, habit.Id, habit.Definition, Dec1, decision, decidedAt, reason);

    /// <summary>The state from both reads; they must agree.</summary>
    private async Task<HabitSuggestionStatusView?> StateOf(ActingUser user, CustomHabit habit)
    {
        var listed = Assert.Single((await Service.ListAsync(user, CancellationToken.None)).Habits, h => h.Id == habit.Id);
        var read = (await Service.GetAsync(user, habit.Id, CancellationToken.None)).Habit!;
        Assert.Equal(listed.Suggestion, read.Suggestion);
        return read.Suggestion;
    }

    [Fact]
    public async Task A_never_suggested_habit_has_no_state()
    {
        var habit = Own(UserA);

        Assert.Null(await StateOf(UserA, habit));
    }

    [Fact]
    public async Task US1_AS5_a_waiting_suggestion_gives_Suggested()
    {
        var habit = Own(UserA);
        _suggestions.SeedWaiting(habit.Owner, habit.Id, habit.Definition, Dec1);

        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Suggested, "Suggested", null), await StateOf(UserA, habit));
    }

    [Fact]
    public async Task US1_AS6_a_published_suggestion_gives_Published_in_catalog()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.Published, Dec2);

        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.PublishedInCatalog, "Published in catalog", null), await StateOf(UserA, habit));
    }

    [Fact]
    public async Task US1_AS6_a_suggestion_saved_as_draft_gives_Accepted()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.SavedAsDraft, Dec2);

        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Accepted, "Accepted", null), await StateOf(UserA, habit));
    }

    [Fact]
    public async Task US1_AS6_a_rejected_suggestion_gives_Not_accepted_with_its_reason()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.Rejected, Dec2, "Too close to Swimming.");

        Assert.Equal(
            new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", "Too close to Swimming."),
            await StateOf(UserA, habit));
    }

    [Fact]
    public async Task US1_AS6_a_rejected_suggestion_with_no_reason_gives_Not_accepted_alone()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.Rejected, Dec2);

        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", null), await StateOf(UserA, habit));
    }

    [Fact]
    public async Task D3_the_latest_decision_gives_the_state()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.Published, Dec3);
        Decide(habit, HabitSuggestionDecision.Rejected, Dec2, "Too close to Swimming.");

        Assert.Equal(SuggestionTexts.PublishedInCatalog, (await StateOf(UserA, habit))!.Text);
    }

    [Fact]
    public async Task A_new_suggestion_after_a_decision_gives_Suggested_again()
    {
        var habit = Own(UserA);
        Decide(habit, HabitSuggestionDecision.Rejected, Dec2, "Too close to Swimming.");
        var suggest = new HabitSuggestionService(_suggestions, _store, new FakeTimeProvider(Dec3));

        var result = await suggest.SuggestAsync(UserA, habit.Id, null, CancellationToken.None);

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Equal(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Suggested, "Suggested", null), await StateOf(UserA, habit));
    }

    [Fact]
    public async Task Another_users_habits_never_carry_the_acting_users_states()
    {
        var habitOfA = Own(UserA);
        var habitOfB = Own(UserB);
        _suggestions.SeedWaiting(habitOfA.Owner, habitOfA.Id, habitOfA.Definition, Dec1);

        var listOfB = await Service.ListAsync(UserB, CancellationToken.None);
        var readOfA = await Service.GetAsync(UserB, habitOfA.Id, CancellationToken.None);

        Assert.Null(Assert.Single(listOfB.Habits).Suggestion);
        Assert.Equal(habitOfB.Id, Assert.Single(listOfB.Habits).Id);
        Assert.Equal((CustomHabitOutcome.NotFound, CustomHabitTexts.NotFound), (readOfA.Outcome, readOfA.Message));
        Assert.Null(readOfA.Habit);
    }

    [Fact]
    public async Task US4_AS4_an_administrator_is_refused_by_every_custom_habit_use_case()
    {
        var habit = Own(UserA);
        _suggestions.SeedWaiting(habit.Owner, habit.Id, habit.Definition, Dec1);
        var input = new HabitInput { Name = "Cold shower", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };
        const string Refusal = "Custom habits are for registered users.";

        var list = await Service.ListAsync(Admin, CancellationToken.None);
        var read = await Service.GetAsync(Admin, habit.Id, CancellationToken.None);
        var create = await Service.CreateAsync(Admin, input, CancellationToken.None);
        var edit = await Service.EditAsync(Admin, habit.Id, input, CancellationToken.None);
        var delete = await Service.DeleteAsync(Admin, habit.Id, CancellationToken.None);

        Assert.Equal((CustomHabitListOutcome.NotForAdministrators, Refusal), (list.Outcome, list.Message));
        Assert.Empty(list.Habits);
        Assert.Equal((CustomHabitOutcome.NotForAdministrators, Refusal), (read.Outcome, read.Message));
        Assert.Null(read.Habit);
        Assert.Equal((CustomHabitCreateOutcome.NotForAdministrators, Refusal), (create.Outcome, create.Message));
        Assert.Equal((CustomHabitEditOutcome.NotForAdministrators, Refusal), (edit.Outcome, edit.Message));
        Assert.Equal((CustomHabitDeleteOutcome.NotForAdministrators, Refusal), (delete.Outcome, delete.Message));
        Assert.Empty(_store.ReadOwners);
    }
}
