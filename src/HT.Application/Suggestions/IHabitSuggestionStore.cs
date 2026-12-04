using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// The habit suggestion port (FR-001 to FR-005, FR-010 to FR-017; research R-01, R-04; ADR 0031).
/// <see cref="TrySuggestAsync"/> acts only on the given owner's custom habit. <see cref="ListWaitingAsync"/>,
/// <see cref="FindWaitingAsync"/>, <see cref="ListDecidedAsync"/> and <see cref="TryDecideAsync"/> are ADR 0031's
/// cross-sender members: they act on the suggestions of every sender and take no owner. Public for the AC reference
/// export (ADR 0010); architecture rules keep every HT.Ui type, and every HT.Application type other than
/// <c>HabitSuggestionService</c> and <c>SuggestionReviewService</c>, away from it. No member logs, and no fault names a
/// stored value (HP-013).
/// </summary>
public interface IHabitSuggestionStore
{
    /// <summary>
    /// Sends the owner's custom habit as a new waiting suggestion, in one transaction (research R-04): the habit's name,
    /// description, category, intent and icon are copied by the database at the instant of the insert, with
    /// <paramref name="message"/> and <paramref name="sentAt"/>. Acts only on the given owner's habit: another owner's
    /// habit, a catalog habit's identifier and no habit give <see cref="SuggestWriteOutcome.NotFound"/>. A waiting
    /// suggestion of the habit already gives <see cref="SuggestWriteOutcome.AlreadyWaiting"/> (HP-010); nothing is
    /// written then.
    /// </summary>
    Task<SuggestWriteOutcome> TrySuggestAsync(
        AccountId owner, HabitId customHabit, SuggestionMessage? message, DateTimeOffset sentAt, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0031's cross-sender read: every waiting suggestion of every sender, oldest first (by the time sent, then the
    /// order stored; FR-010). Carries the copied fields, the message and the time sent;
    /// <see cref="HabitSuggestionRecord.Sender"/> is null. Carries no identifier of a custom habit or an account, and
    /// nothing of the sender.
    /// </summary>
    Task<IReadOnlyList<HabitSuggestionRecord>> ListWaitingAsync(CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0031's cross-sender read of one waiting suggestion (FR-010, FR-011): the copied fields, the message, the time
    /// sent and the sender's one value, the account's current name or else its email (AC-016). Null when no suggestion
    /// with this identifier is waiting. Carries no identifier of a custom habit or an account.
    /// </summary>
    Task<HabitSuggestionRecord?> FindWaitingAsync(HabitSuggestionId suggestion, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0031's cross-sender decision on a waiting suggestion, in one transaction (research R-04): for
    /// <see cref="HabitSuggestionDecision.Published"/> and <see cref="HabitSuggestionDecision.SavedAsDraft"/> a new
    /// independent catalog habit is created, Published or Draft, from the command's definition and suggested starting
    /// goals (FR-013, FR-014); then the suggestion's state, <paramref name="decidedAt"/>, its order and, for a
    /// rejection, the reason are stored. A suggestion that is not waiting (decided, deleted with its habit, or unknown)
    /// gives <see cref="DecideOutcome.NotWaiting"/>; a catalog name key already taken gives
    /// <see cref="DecideOutcome.NameTaken"/>; nothing is written then. Never changes the sender's custom habit, goals or
    /// account.
    /// </summary>
    Task<DecideResult> TryDecideAsync(
        HabitSuggestionId suggestion, SuggestionDecisionCommand command, DateTimeOffset decidedAt, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0031's cross-sender read of every decided suggestion, latest decision first (by the time decided, then the
    /// order stored; FR-017), also those whose custom habit was deleted. Carries the copied fields, the message, the
    /// time sent, the sender's one value, the decision, its time and the reason. Carries no identifier of a custom
    /// habit, an account or the catalog habit created.
    /// </summary>
    Task<IReadOnlyList<HabitSuggestionRecord>> ListDecidedAsync(CancellationToken cancellationToken);
}
