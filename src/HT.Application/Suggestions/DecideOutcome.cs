namespace HT.Application.Suggestions;

/// <summary>The outcome of <see cref="IHabitSuggestionStore.TryDecideAsync"/> (research R-04): the store's outcome.</summary>
public enum DecideOutcome
{
    /// <summary>The decision was stored, with the new catalog habit for a Published or SavedAsDraft decision.</summary>
    Decided,

    /// <summary>No suggestion with this identifier is waiting; nothing was written (HP-010).</summary>
    NotWaiting,

    /// <summary>The catalog already has the name's key; nothing was written and the suggestion stays waiting.</summary>
    NameTaken,
}
