namespace HT.Domain.Suggestions;

/// <summary>An administrator's decision on a waiting habit suggestion (FR-012). Final once stored.</summary>
public enum HabitSuggestionDecision
{
    /// <summary>Approved and published: a new Published catalog habit was created.</summary>
    Published,

    /// <summary>Saved as draft: a new Draft catalog habit was created.</summary>
    SavedAsDraft,

    /// <summary>Rejected, with an optional reason; no catalog habit was created.</summary>
    Rejected,
}
