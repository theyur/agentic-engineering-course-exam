using HT.Domain.Accounts;
using HT.Domain.Feedback;

namespace HT.Application.Feedback;

/// <summary>
/// The feedback port (FR-001 to FR-004, FR-010 to FR-015; research R-07; ADR 0033). <see cref="AddAsync"/> stores what a
/// registered user sends. No member reads by sender, so no use case can give a sender their own feedback (FR-004). The
/// review members act across senders for an administrator only: <c>FeedbackReviewService</c> checks the acting
/// administrator first. Architecture rules keep every HT.Application type other than <c>FeedbackService</c> and
/// <c>FeedbackReviewService</c>, and every HT.Ui type, away from the port. Public for the AC reference export (ADR 0010).
/// No member logs, and no fault names a stored value (HP-010).
/// </summary>
public interface IFeedbackStore
{
    /// <summary>
    /// Stores a new Open item with a new identifier and no internal note: the sending account, the topic, the trimmed
    /// message and the supplied time of sending (FR-001).
    /// </summary>
    Task AddAsync(AccountId sender, FeedbackTopic topic, FeedbackMessage message, DateTimeOffset sentAt, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0033's cross-sender read, for an administrator only: in one statement, every item in <paramref name="filter"/>,
    /// newest first (time of sending, then identifier, both descending), with the sender's email and no other value of
    /// the sender.
    /// </summary>
    Task<IReadOnlyList<FeedbackRecord>> ListAsync(FeedbackFilter filter, CancellationToken cancellationToken);

    /// <summary>ADR 0033's read of one item, for an administrator only; null when no item has the identifier.</summary>
    Task<FeedbackRecord?> FindAsync(FeedbackId id, CancellationToken cancellationToken);

    /// <summary>The number of Open items in the whole database, for an administrator only (FR-014).</summary>
    Task<int> CountOpenAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Marks an Open item resolved, for an administrator only, in one conditional statement (research R-07). Zero rows
    /// read the item again and give <see cref="FeedbackStateChangeOutcome.NotFound"/> or
    /// <see cref="FeedbackStateChangeOutcome.AlreadyResolved"/>; nothing is written then.
    /// </summary>
    Task<FeedbackStateChangeOutcome> TryResolveAsync(FeedbackId id, CancellationToken cancellationToken);

    /// <summary>
    /// Reopens a Resolved item, for an administrator only, in one conditional statement (research R-07). Zero rows read
    /// the item again and give <see cref="FeedbackStateChangeOutcome.NotFound"/> or
    /// <see cref="FeedbackStateChangeOutcome.AlreadyOpen"/>; nothing is written then.
    /// </summary>
    Task<FeedbackStateChangeOutcome> TryReopenAsync(FeedbackId id, CancellationToken cancellationToken);

    /// <summary>
    /// Saves <paramref name="note"/> on the item, for an administrator only, or removes the note when it is null
    /// (FR-013). False when no item has the identifier.
    /// </summary>
    Task<bool> TrySaveNoteAsync(FeedbackId id, InternalNote? note, CancellationToken cancellationToken);
}
