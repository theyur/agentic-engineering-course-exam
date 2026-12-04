namespace HT.Domain.Suggestions;

/// <summary>The stored state of one habit suggestion: waiting for review, or one of the three final decisions.</summary>
public enum HabitSuggestionState
{
    /// <summary>Waiting for review; at most one per custom habit.</summary>
    Waiting,

    /// <summary>Approved and published.</summary>
    Published,

    /// <summary>Saved as draft.</summary>
    SavedAsDraft,

    /// <summary>Rejected.</summary>
    Rejected,
}
