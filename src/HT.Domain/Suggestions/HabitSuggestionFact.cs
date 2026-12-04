namespace HT.Domain.Suggestions;

/// <summary>
/// One stored suggestion of a custom habit, as <see cref="HabitSuggestionStatus.Of"/> needs it (FR-006, research R-02):
/// its state, and for a decided one the instant and order of the decision and, for a rejected one, the optional
/// reason. A waiting fact has none of these; a decided fact has both the instant and the order.
/// </summary>
public readonly record struct HabitSuggestionFact(HabitSuggestionState State, DateTimeOffset? DecidedAt, long? DecidedOrder, string? Reason)
{
    /// <summary>The stored state.</summary>
    public HabitSuggestionState State { get; } = Checked(State, DecidedAt, DecidedOrder, Reason);

    /// <summary>When the decision was stored; null while waiting.</summary>
    public DateTimeOffset? DecidedAt { get; } = DecidedAt;

    /// <summary>The decision's place in the order decisions were stored; null while waiting.</summary>
    public long? DecidedOrder { get; } = DecidedOrder;

    /// <summary>The rejection's reason; only for <see cref="HabitSuggestionState.Rejected"/>.</summary>
    public string? Reason { get; } = Reason;

    private static HabitSuggestionState Checked(HabitSuggestionState state, DateTimeOffset? decidedAt, long? decidedOrder, string? reason)
    {
        if (state == HabitSuggestionState.Waiting)
        {
            if (decidedAt is not null || decidedOrder is not null)
            {
                throw new ArgumentException("A waiting suggestion has no decision date or order.", nameof(State));
            }
        }
        else if (decidedAt is null || decidedOrder is null)
        {
            throw new ArgumentException("A decided suggestion needs its decision date and order.", nameof(State));
        }

        if (reason is not null && state != HabitSuggestionState.Rejected)
        {
            throw new ArgumentException("Only a rejected suggestion has a reason.", nameof(Reason));
        }

        return state;
    }
}
