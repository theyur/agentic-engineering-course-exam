using HT.Domain.Accounts;
using HT.Domain.Suggestions;

namespace HT.Domain.Habits;

/// <summary>
/// A behaviour one registered user created for their own goals (FR-020): its fields and its owner. No suggested
/// starting goals (FR-006). Visible only to its owner. Immutable.
/// </summary>
public sealed class CustomHabit
{
    public CustomHabit(HabitId id, AccountId owner, HabitDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = id;
        Owner = owner;
        Definition = definition;
    }

    public HabitId Id { get; }

    public AccountId Owner { get; }

    public HabitDefinition Definition { get; }

    /// <summary>
    /// The owner's suggestion state of this habit (FR-006, specs/011 research R-02, R-05); null when it was never
    /// suggested. Set only by the owner-scoped reads of the custom-habit store, computed on read by
    /// <see cref="HabitSuggestionStatus.Of"/>; the constructor leaves it null.
    /// </summary>
    public HabitSuggestionStatus? Suggestion { get; init; }
}
