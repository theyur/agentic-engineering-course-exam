using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Suggestions;

/// <summary>
/// US1 (FR-001 to FR-007, US1-AS1 to AS8, SC-003, AC-011): <see cref="HabitSuggestionService.SuggestAsync"/> over the
/// fakes. Every outcome with its literal text, FR-007's check order step against step, no store call on a refusal and
/// only the acting user's account reaching the stores, the message's trimming and limit, the clock's instant, and the
/// races the fake's hook stages. Each test owns its world and its clock.
/// </summary>
public sealed class SuggestTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static readonly ActingUser UserA = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
    private static readonly ActingUser UserB = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
    private static readonly ActingUser Admin = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly string Chars500 = new('m', 500);
    private static readonly string Chars501 = new('m', 501);

    private readonly FakeCustomHabitStore _customHabits = new();
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly FakeTimeProvider _clock = new(Now);

    public SuggestTests() => _suggestions = new FakeHabitSuggestionStore(_customHabits);

    private HabitSuggestionService Service => new(_suggestions, _customHabits, _clock);

    private CustomHabit Own(ActingUser user, string name = "Cold shower") =>
        _customHabits.Add(user.AccountId!.Value, Definition(name, Category.Body, Intent.Build, "droplet", "At least 1 minute of cold water."));

    private Task<SuggestResult> Suggest(ActingUser user, HabitId habit, string? message = null) =>
        Service.SuggestAsync(user, habit, message, CancellationToken.None);

    [Fact]
    public async Task US1_AS1_a_registered_user_sends_their_own_custom_habit_with_a_message()
    {
        var habit = Own(UserA);

        var result = await Suggest(UserA, habit.Id, "Many of my friends try this.");

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Null(result.Message);
        var stored = Assert.Single(_suggestions.Suggestions);
        Assert.Equal(
            (UserA.AccountId!.Value, (HabitId?)habit.Id, habit.Definition, "Many of my friends try this.", HabitSuggestionState.Waiting),
            (stored.Owner, stored.CustomHabit, stored.Definition, stored.Message, stored.State));
        Assert.Equal(SuggestionTexts.Suggested, Assert.Single((await Read()).Habits).Suggestion!.Text);
    }

    [Fact]
    public async Task The_date_sent_is_the_clocks_instant()
    {
        var habit = Own(UserA);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero));

        await Suggest(UserA, habit.Id);

        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), Assert.Single(_suggestions.Suggestions).SentAt);
    }

    [Fact]
    public async Task FR004_the_custom_habit_and_its_goal_count_are_unchanged_after_sending()
    {
        var goals = new FakeGoalStore(new FakeAccountStore(), new FakeCatalogHabitStore(), _customHabits);
        var habits = new CustomHabitService(_customHabits, goals);
        var habit = Own(UserA);
        var before = (await habits.GetAsync(UserA, habit.Id, CancellationToken.None)).Habit!;

        var result = await Suggest(UserA, habit.Id, "Many of my friends try this.");

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        var after = (await habits.GetAsync(UserA, habit.Id, CancellationToken.None)).Habit!;
        Assert.Equal(before with { Suggestion = after.Suggestion }, after);
        Assert.Equal(0, after.GoalCount);
        Assert.Equal(habit.Definition, _customHabits.Get(habit.Id)!.Definition);
        Assert.Equal(0, _customHabits.WriteCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" \t\r\n ")]
    public async Task US1_AS2_no_message_empty_or_only_spaces_sends_no_message(string? message)
    {
        var habit = Own(UserA);

        var result = await Suggest(UserA, habit.Id, message);

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Null(Assert.Single(_suggestions.Suggestions).Message);
    }

    [Fact]
    public async Task A_message_is_stored_trimmed_with_its_line_breaks_inside_kept()
    {
        var habit = Own(UserA);

        await Suggest(UserA, habit.Id, "  Many of my friends\ntry this.  ");

        Assert.Equal("Many of my friends\ntry this.", Assert.Single(_suggestions.Suggestions).Message);
    }

    [Fact]
    public async Task US1_AS3_a_message_of_500_characters_is_sent()
    {
        var habit = Own(UserA);

        var result = await Suggest(UserA, habit.Id, " " + Chars500 + " ");

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Equal(Chars500, Assert.Single(_suggestions.Suggestions).Message);
    }

    [Fact]
    public async Task US1_AS3_a_message_of_501_characters_is_refused_and_nothing_is_written()
    {
        var habit = Own(UserA);

        var result = await Suggest(UserA, habit.Id, Chars501);

        Assert.Equal(SuggestOutcome.MessageTooLong, result.Outcome);
        Assert.Equal("The message can have at most 500 characters.", result.Message);
        Assert.Equal(0, _suggestions.Calls);
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task US1_AS4_a_second_suggestion_while_one_waits_is_refused()
    {
        var habit = Own(UserA);
        await Suggest(UserA, habit.Id, "First.");

        var result = await Suggest(UserA, habit.Id, "Second.");

        Assert.Equal(SuggestOutcome.AlreadyWaiting, result.Outcome);
        Assert.Equal("This custom habit is already waiting for review.", result.Message);
        Assert.Equal("First.", Assert.Single(_suggestions.Suggestions).Message);
    }

    [Fact]
    public async Task A_decided_suggestion_does_not_stop_a_new_one()
    {
        var habit = Own(UserA);
        _suggestions.SeedDecided(
            UserA.AccountId!.Value, habit.Id, habit.Definition, Now.AddDays(-3), HabitSuggestionDecision.Rejected, Now.AddDays(-2), "Too close to Swimming.");

        var result = await Suggest(UserA, habit.Id);

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        Assert.Equal(SuggestionTexts.Suggested, Assert.Single((await Read()).Habits).Suggestion!.Text);
    }

    [Fact]
    public async Task SC003_an_anonymous_visitor_is_refused_with_no_store_call()
    {
        var habit = Own(UserA);

        var result = await Suggest(ActingUser.Anonymous, habit.Id, Chars501);

        Assert.Equal(SuggestOutcome.NotSignedIn, result.Outcome);
        Assert.Equal(AccountTexts.NotSignedIn, result.Message);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task SC003_FR007_an_administrator_with_an_unknown_id_and_a_501_character_message_gets_NotForAdministrators()
    {
        var result = await Suggest(Admin, new HabitId(Guid.NewGuid()), Chars501);

        Assert.Equal(SuggestOutcome.NotForAdministrators, result.Outcome);
        Assert.Equal("Custom habits are for registered users.", result.Message);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task SC003_an_administrator_is_refused_even_for_a_habit_of_their_own_account()
    {
        var habit = _customHabits.Add(Admin.AccountId!.Value, Definition("Cold shower"));

        var result = await Suggest(Admin, habit.Id);

        Assert.Equal(SuggestOutcome.NotForAdministrators, result.Outcome);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task SC003_FR007_another_users_habit_with_a_501_character_message_gets_NotFound()
    {
        var habitOfB = Own(UserB);

        var result = await Suggest(UserA, habitOfB.Id, Chars501);

        Assert.Equal(SuggestOutcome.NotFound, result.Outcome);
        Assert.Equal("This custom habit does not exist.", result.Message);
        Assert.Equal(0, _suggestions.Calls);
        Assert.Equal([UserA.AccountId!.Value], _customHabits.ReadOwners);
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task FR007_a_501_character_message_on_a_waiting_habit_gets_MessageTooLong()
    {
        var habit = Own(UserA);
        await Suggest(UserA, habit.Id);

        var result = await Suggest(UserA, habit.Id, Chars501);

        Assert.Equal(SuggestOutcome.MessageTooLong, result.Outcome);
        Assert.Equal(1, _suggestions.SuggestCalls);
    }

    [Fact]
    public async Task A_catalog_habits_id_and_an_unknown_id_do_not_exist()
    {
        var catalogHabit = Reading();

        var catalog = await Suggest(UserA, catalogHabit.Id);
        var unknown = await Suggest(UserA, new HabitId(Guid.NewGuid()));

        Assert.All(new[] { catalog, unknown }, r => Assert.Equal((SuggestOutcome.NotFound, CustomHabitTexts.NotFound), (r.Outcome, r.Message)));
        Assert.Equal(0, _suggestions.Calls);
    }

    [Fact]
    public async Task Only_the_acting_users_account_reaches_the_stores()
    {
        var habit = Own(UserA);
        Own(UserB, "Stretch breaks");

        await Suggest(UserA, habit.Id, "Many of my friends try this.");

        Assert.Equal([UserA.AccountId!.Value], _customHabits.ReadOwners);
        Assert.Equal([UserA.AccountId!.Value], _suggestions.SuggestOwners);
    }

    [Fact]
    public async Task The_habit_deleted_between_the_check_and_the_write_gives_NotFound()
    {
        var habit = Own(UserA);
        _suggestions.BeforeNextWrite = () => _customHabits.DeleteAsync(UserA.AccountId!.Value, habit.Id, CancellationToken.None).GetAwaiter().GetResult();

        var result = await Suggest(UserA, habit.Id);

        Assert.Equal(SuggestOutcome.NotFound, result.Outcome);
        Assert.Equal("This custom habit does not exist.", result.Message);
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task A_suggestion_decided_and_waiting_again_between_the_check_and_the_write_gives_AlreadyWaiting()
    {
        var habit = Own(UserA);
        var owner = UserA.AccountId!.Value;
        _suggestions.SeedDecided(owner, habit.Id, habit.Definition, Now.AddDays(-3), HabitSuggestionDecision.Published, Now.AddDays(-2));
        _suggestions.BeforeNextWrite = () => _suggestions.SeedWaiting(owner, habit.Id, habit.Definition, Now.AddMinutes(-1));

        var result = await Suggest(UserA, habit.Id, "Again.");

        Assert.Equal(SuggestOutcome.AlreadyWaiting, result.Outcome);
        Assert.Equal("This custom habit is already waiting for review.", result.Message);
        Assert.Single(_suggestions.Suggestions, s => s.State == HabitSuggestionState.Waiting);
        Assert.DoesNotContain(_suggestions.Suggestions, s => s.Message == "Again.");
    }

    [Fact]
    public async Task The_acting_user_is_required()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Service.SuggestAsync(null!, new HabitId(Guid.NewGuid()), null, CancellationToken.None));
    }

    private void AssertNoStoreCall()
    {
        Assert.Equal(0, _suggestions.Calls);
        Assert.Empty(_customHabits.ReadOwners);
        Assert.Empty(_suggestions.Suggestions);
    }

    private Task<CustomHabitListResult> Read() =>
        new CustomHabitService(_customHabits, new FakeGoalStore(new FakeAccountStore(), new FakeCatalogHabitStore(), _customHabits))
            .ListAsync(UserA, CancellationToken.None);
}
