using HT.Application.Accounts;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Application.Habits.CatalogInputs;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Suggestions;

/// <summary>
/// Slice 11 (FR-031, FR-042, research R-03): <see cref="HabitSuggestionService.SuggestAsync"/> (built with the constructor
/// that takes the account store) and every use case of <see cref="SuggestionReviewService"/> refuse a deactivated acting
/// account with "This account is deactivated." right after "You are not signed in.", before the role check and any
/// suggestion, custom habit or catalog call, and change nothing. An active account, an acting user with no stored account
/// and a service built with the kept constructor are served as before. Each test owns its world and its clock.
/// </summary>
public sealed class SuggestionDeactivatedTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At0900 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Published2Dec = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset DeactivatedAt = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly AccountId Sender = new(Guid.NewGuid());

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeCustomHabitStore _customHabits = new();
    private readonly FakeCatalogHabitStore _catalog = new();
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly FakeTimeProvider _clock = new(Now);

    public SuggestionDeactivatedTests()
    {
        _suggestions = new FakeHabitSuggestionStore(_customHabits);
        _suggestions.SetSender(Sender, "Bohdan");
    }

    private HabitSuggestionService Suggestions => new(_suggestions, _customHabits, _clock, _accounts);

    private SuggestionReviewService Review => new(_suggestions, _catalog, _accounts, _clock, InstallationTimeZone.From(null));

    private static HabitDefinition ColdShower(string name = "Cold shower") =>
        Definition(name, Category.Body, Intent.Build, "droplet", "At least 1 minute of cold water.");

    private ActingUser Stored(Role role, bool deactivated)
    {
        var account = _accounts.Add($"s11.suggest.{Guid.NewGuid():N}@example.com", "walking42", role);
        if (deactivated)
        {
            _accounts.Deactivate(account.Id, DeactivatedAt, "Spam display name x7");
        }

        return ActingUser.ForAccount(account.Id, role);
    }

    /// <summary>Each of the six review use cases as the given user, on a waiting suggestion: (outcome name, message).</summary>
    private async Task<IReadOnlyList<(string Outcome, string? Message)>> EveryReviewUseCaseAsync(ActingUser user, HabitSuggestionId waiting)
    {
        var review = Review;
        var none = CancellationToken.None;
        var queue = await review.ListQueueAsync(user, none);
        var read = await review.GetWaitingAsync(user, waiting, none);
        var approved = await review.ApproveAsync(user, waiting, Input("S11 Cold showers"), none);
        var drafted = await review.SaveAsDraftAsync(user, waiting, Input("S11 Cold showers"), none);
        var rejected = await review.RejectAsync(user, waiting, "Not for the catalog.", none);
        var history = await review.ListHistoryAsync(user, none);
        return
        [
            (queue.Outcome.ToString(), queue.Message), (read.Outcome.ToString(), read.Message),
            (approved.Outcome.ToString(), approved.Message), (drafted.Outcome.ToString(), drafted.Message),
            (rejected.Outcome.ToString(), rejected.Message), (history.Outcome.ToString(), history.Message),
        ];
    }

    [Theory]
    [InlineData(Role.RegisteredUser)]
    [InlineData(Role.Administrator)]
    public async Task A_deactivated_account_suggesting_is_refused_before_any_store_call_and_nothing_changes(Role role)
    {
        var user = Stored(role, deactivated: true);
        var habit = _customHabits.Add(user.AccountId!.Value, ColdShower());

        var result = await Suggestions.SuggestAsync(user, habit.Id, "Many of my friends try this.", CancellationToken.None);

        Assert.Equal((SuggestOutcome.Deactivated, "This account is deactivated."), (result.Outcome, result.Message));
        Assert.Equal(0, _suggestions.Calls);
        Assert.Equal(0, _customHabits.Reads);
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task An_active_account_and_an_acting_user_with_no_stored_account_suggest_as_before()
    {
        var active = Stored(Role.RegisteredUser, deactivated: false);
        var unstored = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);

        foreach (var user in new[] { active, unstored })
        {
            var habit = _customHabits.Add(user.AccountId!.Value, ColdShower());
            var result = await Suggestions.SuggestAsync(user, habit.Id, null, CancellationToken.None);
            Assert.Equal(SuggestOutcome.Sent, result.Outcome);
        }
    }

    [Fact]
    public async Task A_suggestion_service_built_with_the_kept_constructor_skips_the_check()
    {
        var user = Stored(Role.RegisteredUser, deactivated: true);
        var habit = _customHabits.Add(user.AccountId!.Value, ColdShower());

        var result = await new HabitSuggestionService(_suggestions, _customHabits, _clock).SuggestAsync(user, habit.Id, null, CancellationToken.None);

        Assert.Equal(SuggestOutcome.Sent, result.Outcome);
    }

    [Theory]
    [InlineData(Role.Administrator)]
    [InlineData(Role.RegisteredUser)]
    public async Task A_deactivated_account_is_refused_by_every_review_use_case_before_any_store_call_and_nothing_changes(Role role)
    {
        var user = Stored(role, deactivated: true);
        var waiting = _suggestions.SeedWaiting(Sender, null, ColdShower(), At0900);
        _suggestions.SeedDecided(Sender, null, ColdShower("Decided"), At0900, HabitSuggestionDecision.Published, Published2Dec);

        var results = await EveryReviewUseCaseAsync(user, waiting);

        Assert.All(results, r => Assert.Equal(("Deactivated", (string?)"This account is deactivated."), r));
        Assert.Equal(0, _suggestions.Calls);
        Assert.Equal(0, _catalog.Reads);
        Assert.Equal(0, _catalog.WriteCount);
        Assert.Equal(HabitSuggestionState.Waiting, _suggestions.Suggestions.Single(s => s.Id == waiting).State);
    }

    [Fact]
    public async Task The_review_result_types_carry_the_named_outcome_and_no_data()
    {
        var admin = Stored(Role.Administrator, deactivated: true);
        var waiting = _suggestions.SeedWaiting(Sender, null, ColdShower(), At0900);

        var queue = await Review.ListQueueAsync(admin, CancellationToken.None);
        var read = await Review.GetWaitingAsync(admin, waiting, CancellationToken.None);
        var history = await Review.ListHistoryAsync(admin, CancellationToken.None);

        Assert.Equal((SuggestionQueueOutcome.Deactivated, 0), (queue.Outcome, queue.Count));
        Assert.Empty(queue.Entries);
        Assert.Equal(WaitingSuggestionOutcome.Deactivated, read.Outcome);
        Assert.Null(read.Suggestion);
        Assert.Equal(SuggestionHistoryOutcome.Deactivated, history.Outcome);
        Assert.Empty(history.Entries);
    }

    [Fact]
    public async Task An_active_administrator_reviews_as_before()
    {
        var admin = Stored(Role.Administrator, deactivated: false);
        var waiting = _suggestions.SeedWaiting(Sender, null, ColdShower(), At0900);

        var queue = await Review.ListQueueAsync(admin, CancellationToken.None);
        var rejected = await Review.RejectAsync(admin, waiting, null, CancellationToken.None);

        Assert.Equal((SuggestionQueueOutcome.Found, 1), (queue.Outcome, queue.Count));
        Assert.Equal(SuggestionRejectOutcome.Rejected, rejected.Outcome);
    }

    [Fact]
    public async Task An_administrator_with_no_stored_account_decides_and_reads_as_before()
    {
        var unstored = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);
        var waiting = _suggestions.SeedWaiting(Sender, null, ColdShower(), At0900);

        var queue = await Review.ListQueueAsync(unstored, CancellationToken.None);
        var approved = await Review.ApproveAsync(unstored, waiting, Input("S11 Cold showers"), CancellationToken.None);

        Assert.Equal((SuggestionQueueOutcome.NotSignedIn, AccountTexts.NotSignedIn), (queue.Outcome, queue.Message));
        Assert.Equal(SuggestionDecisionOutcome.Published, approved.Outcome);
    }

    [Fact]
    public async Task A_reactivated_administrator_reviews_again()
    {
        var admin = Stored(Role.Administrator, deactivated: true);
        _accounts.Reactivate(admin.AccountId!.Value);

        var queue = await Review.ListQueueAsync(admin, CancellationToken.None);

        Assert.Equal(SuggestionQueueOutcome.Found, queue.Outcome);
    }
}
