namespace HT.Domain.Suggestions;

/// <summary>
/// The suggestion state a custom habit's owner sees (FR-006): <paramref name="Kind"/>, and for
/// <see cref="HabitSuggestionStatusKind.NotAccepted"/> the rejection's optional <paramref name="Reason"/>. Computed on
/// read from the stored suggestions, never stored.
/// </summary>
public sealed record HabitSuggestionStatus(HabitSuggestionStatusKind Kind, string? Reason)
{
    /// <summary>
    /// The state of one custom habit from all its suggestions, in any order (FR-006, AC-056): none gives null; a
    /// waiting one gives <see cref="HabitSuggestionStatusKind.Suggested"/>; otherwise the latest decided one, by
    /// <see cref="HabitSuggestionFact.DecidedAt"/> and then <see cref="HabitSuggestionFact.DecidedOrder"/> (both
    /// largest wins, the history's order), gives its kind and, when rejected, its reason.
    /// </summary>
    public static HabitSuggestionStatus? Of(IReadOnlyList<HabitSuggestionFact> suggestions)
    {
        ArgumentNullException.ThrowIfNull(suggestions);

        HabitSuggestionFact? latest = null;
        foreach (var fact in suggestions)
        {
            if (fact.State == HabitSuggestionState.Waiting)
            {
                return new HabitSuggestionStatus(HabitSuggestionStatusKind.Suggested, null);
            }

            if (latest is not { } current || IsLater(fact, current))
            {
                latest = fact;
            }
        }

        return latest switch
        {
            null => null,
            { State: HabitSuggestionState.Published } => new HabitSuggestionStatus(HabitSuggestionStatusKind.PublishedInCatalog, null),
            { State: HabitSuggestionState.SavedAsDraft } => new HabitSuggestionStatus(HabitSuggestionStatusKind.Accepted, null),
            { } rejected => new HabitSuggestionStatus(HabitSuggestionStatusKind.NotAccepted, rejected.Reason),
        };
    }

    private static bool IsLater(HabitSuggestionFact fact, HabitSuggestionFact than)
    {
        var byDate = fact.DecidedAt!.Value.CompareTo(than.DecidedAt!.Value);
        // Stryker disable once Equality : DecidedOrder comes from one sequence (data-model.md), so two decided facts never share it and >= gives the same
        var laterOrder = fact.DecidedOrder!.Value > than.DecidedOrder!.Value;
        return byDate > 0 || (byDate == 0 && laterOrder);
    }
}
