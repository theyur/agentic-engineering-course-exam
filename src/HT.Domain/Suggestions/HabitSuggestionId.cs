namespace HT.Domain.Suggestions;

/// <summary>
/// The identifier of a habit suggestion (FR-002). Created by the store at insert, as custom habit identifiers are; an
/// identifier may belong to no suggestion.
/// </summary>
public readonly record struct HabitSuggestionId(Guid Value)
{
    public override string ToString() => Value.ToString();
}
