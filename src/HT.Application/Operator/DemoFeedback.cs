using HT.Domain.Feedback;

namespace HT.Application.Operator;

/// <summary>
/// One feedback item a demo administration account is created with (slice 11 FR-050, research R-12): its topic, message,
/// absolute time of sending (the run time minus whole days, computed by <see cref="DemoAdministrationService"/>), state
/// and internal note. Stored directly as a fact. Immutable data; its message and note are never logged (HP-010).
/// </summary>
/// <param name="Topic">One of the four topics.</param>
/// <param name="Message">The trimmed message.</param>
/// <param name="SentAt">The instant the item was sent.</param>
/// <param name="Resolved">True for a Resolved item, false for an Open one.</param>
/// <param name="Note">The trimmed internal note; null for none.</param>
public sealed record DemoFeedback(FeedbackTopic Topic, FeedbackMessage Message, DateTimeOffset SentAt, bool Resolved, InternalNote? Note)
{
    public FeedbackTopic Topic { get; } = Enum.IsDefined(Topic)
        ? Topic
        : throw new ArgumentOutOfRangeException(nameof(Topic), "A demo feedback item has one of the four topics.");

    public FeedbackMessage Message { get; } = Message.Value is null
        ? throw new ArgumentException("A demo feedback item has a message.", nameof(Message))
        : Message;
}
