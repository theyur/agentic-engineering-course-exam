using HT.Domain.Suggestions;

namespace HT.Application.Operator;

/// <summary>
/// The habit suggestion of one demo custom habit (slice 10 FR-030, research R-09): when it was sent, its optional
/// message and, for a decided one, the decision, when it was made and, for a rejected one, the optional reason. Stored
/// directly as a fact by demo suggestion loading. Immutable data; it is never logged (HP-013).
/// </summary>
/// <param name="SentAt">The instant the suggestion was sent.</param>
/// <param name="Message">The trimmed message; null for none.</param>
/// <param name="Decision">The decision; null while the suggestion waits for review.</param>
/// <param name="DecidedAt">The instant of the decision; set exactly when <paramref name="Decision"/> is.</param>
/// <param name="Reason">The rejection's reason; only for <see cref="HabitSuggestionDecision.Rejected"/>.</param>
public sealed record DemoSuggestion(
    DateTimeOffset SentAt,
    SuggestionMessage? Message,
    HabitSuggestionDecision? Decision,
    DateTimeOffset? DecidedAt,
    RejectReason? Reason)
{
    /// <summary>The decision; null while waiting. Checked against <see cref="DecidedAt"/> and <see cref="Reason"/>.</summary>
    public HabitSuggestionDecision? Decision { get; } = Checked(SentAt, Decision, DecidedAt, Reason);

    private static HabitSuggestionDecision? Checked(
        DateTimeOffset sentAt, HabitSuggestionDecision? decision, DateTimeOffset? decidedAt, RejectReason? reason)
    {
        if (decision is null != decidedAt is null)
        {
            throw new ArgumentException("A demo suggestion has a decision date exactly when it has a decision.", nameof(DecidedAt));
        }

        if (decidedAt < sentAt)
        {
            throw new ArgumentException("A demo suggestion is decided after it is sent.", nameof(DecidedAt));
        }

        if (reason is not null && decision != HabitSuggestionDecision.Rejected)
        {
            throw new ArgumentException("Only a rejected demo suggestion has a reason.", nameof(Reason));
        }

        return decision;
    }
}
