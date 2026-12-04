namespace HT.Application.Suggestions;

/// <summary>
/// The outcome of <see cref="IHabitSuggestionStore.TrySuggestAsync"/> (research R-04): the store's outcome, not the use
/// case's <c>SuggestOutcome</c>.
/// </summary>
public enum SuggestWriteOutcome
{
    /// <summary>A new waiting suggestion was stored.</summary>
    Sent,

    /// <summary>The owner has no custom habit with this identifier; nothing was written.</summary>
    NotFound,

    /// <summary>A suggestion of the habit is already waiting; nothing was written (HP-010).</summary>
    AlreadyWaiting,
}
