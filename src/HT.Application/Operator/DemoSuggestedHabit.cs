using HT.Domain.Habits;

namespace HT.Application.Operator;

/// <summary>
/// One custom habit of a demo suggester account (slice 10 FR-030, research R-09), as it is passed to
/// <see cref="IDemoSuggestionStore"/>: its fields and its one habit suggestion. A Published or SavedAsDraft suggestion
/// creates its catalog habit with these fields unchanged and no suggested starting goal. Immutable data; it is never
/// logged (HP-013).
/// </summary>
/// <param name="Habit">The custom habit's fields, which the suggestion copies.</param>
/// <param name="Suggestion">The habit's suggestion.</param>
public sealed record DemoSuggestedHabit(HabitDefinition Habit, DemoSuggestion Suggestion)
{
    public HabitDefinition Habit { get; } = Habit ?? throw new ArgumentNullException(nameof(Habit));

    public DemoSuggestion Suggestion { get; } = Suggestion ?? throw new ArgumentNullException(nameof(Suggestion));
}
