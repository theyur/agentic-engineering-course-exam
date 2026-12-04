namespace HT.Domain.Suggestions;

/// <summary>
/// The suggestion state a custom habit's owner sees (FR-006): "Suggested", "Published in catalog", "Accepted" or "Not
/// accepted".
/// </summary>
public enum HabitSuggestionStatusKind
{
    /// <summary>A suggestion of the habit is waiting for review.</summary>
    Suggested,

    /// <summary>The latest decision approved and published it.</summary>
    PublishedInCatalog,

    /// <summary>The latest decision saved it as a draft.</summary>
    Accepted,

    /// <summary>The latest decision rejected it.</summary>
    NotAccepted,
}
