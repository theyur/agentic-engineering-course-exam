using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.UnitTests.Domain.Suggestions;

/// <summary>
/// FR-006, D-3, AC-056: the owner's suggestion state is computed from all suggestions of one custom habit, in any
/// order: a waiting one wins, otherwise the latest decision by date decided, then by decision order.
/// </summary>
public class HabitSuggestionStatusTests
{
    private static readonly DateTimeOffset Second = new(2026, 12, 2, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Third = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly HabitSuggestionStatus Suggested = new(HabitSuggestionStatusKind.Suggested, null);
    private static readonly HabitSuggestionStatus Accepted = new(HabitSuggestionStatusKind.Accepted, null);

    private static HabitSuggestionFact Waiting() => new(HabitSuggestionState.Waiting, null, null, null);

    private static HabitSuggestionFact Decided(HabitSuggestionState state, DateTimeOffset at, long order, string? reason = null) =>
        new(state, at, order, reason);

    [Fact]
    public void No_suggestion_gives_no_state()
    {
        Assert.Null(HabitSuggestionStatus.Of([]));
    }

    [Fact]
    public void A_null_list_is_refused()
    {
        Assert.Throws<ArgumentNullException>(() => HabitSuggestionStatus.Of(null!));
    }

    [Fact]
    public void One_waiting_suggestion_gives_suggested()
    {
        Assert.Equal(Suggested, HabitSuggestionStatus.Of([Waiting()]));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void A_waiting_suggestion_wins_over_decided_ones_in_any_position(int position)
    {
        var facts = new List<HabitSuggestionFact>
        {
            Decided(HabitSuggestionState.Rejected, Second, 1, "Too close to Swimming."),
            Decided(HabitSuggestionState.Published, Third, 2),
        };
        facts.Insert(position, Waiting());

        Assert.Equal(Suggested, HabitSuggestionStatus.Of(facts));
    }

    [Theory]
    [InlineData(HabitSuggestionState.Published, HabitSuggestionStatusKind.PublishedInCatalog, null)]
    [InlineData(HabitSuggestionState.SavedAsDraft, HabitSuggestionStatusKind.Accepted, null)]
    [InlineData(HabitSuggestionState.Rejected, HabitSuggestionStatusKind.NotAccepted, null)]
    [InlineData(HabitSuggestionState.Rejected, HabitSuggestionStatusKind.NotAccepted, "Too close to Swimming.")]
    public void One_decision_gives_its_kind_and_reason(HabitSuggestionState state, HabitSuggestionStatusKind kind, string? reason)
    {
        Assert.Equal(new HabitSuggestionStatus(kind, reason), HabitSuggestionStatus.Of([Decided(state, Second, 1, reason)]));
    }

    [Fact]
    public void The_latest_date_decided_wins_in_either_order()
    {
        var older = Decided(HabitSuggestionState.Rejected, Second, 2, "Too close to Swimming.");
        var newer = Decided(HabitSuggestionState.SavedAsDraft, Third, 1);

        Assert.Equal(Accepted, HabitSuggestionStatus.Of([older, newer]));
        Assert.Equal(Accepted, HabitSuggestionStatus.Of([newer, older]));
    }

    [Fact]
    public void The_latest_of_three_wins_in_any_order()
    {
        var first = Decided(HabitSuggestionState.Published, Second.AddDays(-1), 1);
        var middle = Decided(HabitSuggestionState.SavedAsDraft, Second, 2);
        var last = Decided(HabitSuggestionState.Rejected, Third, 3, "No.");
        var expected = new HabitSuggestionStatus(HabitSuggestionStatusKind.NotAccepted, "No.");

        Assert.Equal(expected, HabitSuggestionStatus.Of([first, middle, last]));
        Assert.Equal(expected, HabitSuggestionStatus.Of([last, middle, first]));
        Assert.Equal(expected, HabitSuggestionStatus.Of([middle, last, first]));
    }

    [Fact]
    public void Dates_compare_as_instants_not_as_local_times()
    {
        // 10:00 at +02:00 is 08:00 UTC, before 09:00 UTC.
        var earlierInstant = Decided(HabitSuggestionState.Published, new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.FromHours(2)), 2);
        var laterInstant = Decided(HabitSuggestionState.SavedAsDraft, Second, 1);

        Assert.Equal(Accepted, HabitSuggestionStatus.Of([earlierInstant, laterInstant]));
        Assert.Equal(Accepted, HabitSuggestionStatus.Of([laterInstant, earlierInstant]));
    }

    [Fact]
    public void Equal_dates_are_decided_by_the_larger_order_in_either_order()
    {
        var before = Decided(HabitSuggestionState.Published, Second, 7);
        var after = Decided(HabitSuggestionState.Rejected, Second, 8, "Too close to Swimming.");
        var expected = new HabitSuggestionStatus(HabitSuggestionStatusKind.NotAccepted, "Too close to Swimming.");

        Assert.Equal(expected, HabitSuggestionStatus.Of([before, after]));
        Assert.Equal(expected, HabitSuggestionStatus.Of([after, before]));
    }

    [Fact]
    public void A_later_date_wins_over_a_larger_order()
    {
        var earlierLargerOrder = Decided(HabitSuggestionState.Published, Second, 9);
        var laterSmallerOrder = Decided(HabitSuggestionState.SavedAsDraft, Third, 1);

        Assert.Equal(Accepted, HabitSuggestionStatus.Of([earlierLargerOrder, laterSmallerOrder]));
        Assert.Equal(Accepted, HabitSuggestionStatus.Of([laterSmallerOrder, earlierLargerOrder]));
    }

    [Theory]
    [InlineData(HabitSuggestionState.Published, false, false)]
    [InlineData(HabitSuggestionState.Published, true, false)]
    [InlineData(HabitSuggestionState.SavedAsDraft, false, true)]
    [InlineData(HabitSuggestionState.Rejected, false, false)]
    public void A_decided_fact_needs_its_date_and_order(HabitSuggestionState state, bool withDate, bool withOrder)
    {
        DateTimeOffset? at = withDate ? Second : null;
        long? order = withOrder ? 1 : null;

        var thrown = Assert.Throws<ArgumentException>(() => new HabitSuggestionFact(state, at, order, null));
        Assert.Equal("State", thrown.ParamName);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void A_waiting_fact_has_no_date_or_order(bool withDate, bool withOrder)
    {
        DateTimeOffset? at = withDate ? Second : null;
        long? order = withOrder ? 1 : null;

        var thrown = Assert.Throws<ArgumentException>(() => new HabitSuggestionFact(HabitSuggestionState.Waiting, at, order, null));
        Assert.Equal("State", thrown.ParamName);
    }

    [Theory]
    [InlineData(HabitSuggestionState.Waiting, false)]
    [InlineData(HabitSuggestionState.Published, true)]
    [InlineData(HabitSuggestionState.SavedAsDraft, true)]
    public void Only_a_rejected_fact_has_a_reason(HabitSuggestionState state, bool decided)
    {
        DateTimeOffset? at = decided ? Second : null;
        long? order = decided ? 1 : null;

        var thrown = Assert.Throws<ArgumentException>(() => new HabitSuggestionFact(state, at, order, "A reason."));
        Assert.Equal("Reason", thrown.ParamName);
        Assert.DoesNotContain("A reason.", thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_fact_keeps_its_values()
    {
        var fact = new HabitSuggestionFact(HabitSuggestionState.Rejected, Third, 4, "Too close to Swimming.");

        Assert.Equal(HabitSuggestionState.Rejected, fact.State);
        Assert.Equal(Third, fact.DecidedAt);
        Assert.Equal(4, fact.DecidedOrder);
        Assert.Equal("Too close to Swimming.", fact.Reason);
        Assert.Equal(default, Waiting());
    }

    [Fact]
    public void A_custom_habit_has_no_suggestion_state_unless_a_read_sets_it()
    {
        Assert.True(HabitDefinition.TryCreate("Cold shower", null, Category.Health, Intent.Build, "droplet", out var definition, out _));
        var habit = new CustomHabit(new HabitId(Guid.NewGuid()), new AccountId(Guid.NewGuid()), definition!);
        var status = new HabitSuggestionStatus(HabitSuggestionStatusKind.Suggested, null);

        Assert.Null(habit.Suggestion);
        Assert.Same(status, new CustomHabit(habit.Id, habit.Owner, habit.Definition) { Suggestion = status }.Suggestion);
    }
}
