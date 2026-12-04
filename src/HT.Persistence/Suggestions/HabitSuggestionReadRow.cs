namespace HT.Persistence.Suggestions;

/// <summary>
/// What the habit suggestion store's reads select (research R-04, R-07), as an unmapped result of a raw query: the
/// record's columns, the decision's order for the mapping check, and the sender's one value
/// <c>COALESCE(NULLIF(Name, ''), UserName)</c> (null from the queue's read). No owner, custom habit or other account
/// column. The enum columns are read as text and checked by the mapping.
/// </summary>
internal sealed class HabitSuggestionReadRow
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Intent { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public string? Message { get; set; }

    public DateTimeOffset SentAt { get; set; }

    public string? Sender { get; set; }

    public string State { get; set; } = string.Empty;

    public DateTimeOffset? DecidedAt { get; set; }

    public long? DecidedOrder { get; set; }

    public string? Reason { get; set; }
}

/// <summary>The suggestion's reference to its custom habit, as the decision's reads select it; null once the habit was deleted.</summary>
internal sealed class HabitSuggestionHabitRow
{
    public Guid? CustomHabitId { get; set; }
}
