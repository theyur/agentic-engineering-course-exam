using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Persistence.Suggestions;

/// <summary>
/// A row of <c>HabitSuggestions</c> (data-model.md "Tables", research R-01): the copy of the custom habit's five fields
/// at the instant of sending, the message, the instant and order sent, the state and, once decided, the instant, order
/// and reason of the decision. <see cref="OwnerId"/> and <see cref="CustomHabitId"/> are read only for the owner's own
/// suggestion states and the sender's one value; they never leave the stores. No catalog habit identifier is stored
/// (FR-014). The stores write the rows with conditional statements; the model exists for the migration.
/// </summary>
internal sealed class HabitSuggestionRow
{
    public Guid Id { get; set; }

    public Guid OwnerId { get; set; }

    /// <summary>Set at insert; cleared by the custom habit's delete for decided rows (FR-005).</summary>
    public Guid? CustomHabitId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Category Category { get; set; }

    public Intent Intent { get; set; }

    public string Icon { get; set; } = string.Empty;

    public string? Message { get; set; }

    public DateTimeOffset SentAt { get; set; }

    /// <summary><c>NEXT VALUE FOR HabitSuggestionOrder</c> at insert.</summary>
    public long SentOrder { get; set; }

    public HabitSuggestionState State { get; set; }

    /// <summary>Set exactly when <see cref="State"/> is not <see cref="HabitSuggestionState.Waiting"/>.</summary>
    public DateTimeOffset? DecidedAt { get; set; }

    /// <summary><c>NEXT VALUE FOR HabitSuggestionOrder</c> at the decision; set with <see cref="DecidedAt"/>.</summary>
    public long? DecidedOrder { get; set; }

    /// <summary>Only for <see cref="HabitSuggestionState.Rejected"/>.</summary>
    public string? Reason { get; set; }
}
