using HT.Domain.Accounts;
using HT.Domain.Feedback;

namespace HT.Application.Feedback;

/// <summary>
/// One feedback item as <see cref="IFeedbackStore"/> reads it (data-model.md "Store records"): the sender's email and no
/// other value of the sender, never the sender's account identifier (ADR 0033, FR-040). Used only by the feedback
/// services.
/// </summary>
public sealed record FeedbackRecord(
    FeedbackId Id,
    Email SenderEmail,
    FeedbackTopic Topic,
    string Message,
    DateTimeOffset SentAt,
    FeedbackState State,
    string? InternalNote);
