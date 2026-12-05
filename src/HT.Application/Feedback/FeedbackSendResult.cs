using HT.Application.Accounts;

namespace HT.Application.Feedback;

/// <summary>The outcomes of <c>FeedbackService.SendAsync</c>, in FR-002's check order.</summary>
public enum FeedbackSendOutcome
{
    NotSignedIn,
    Deactivated,
    NotRegisteredUser,
    TopicMissing,
    MessageMissing,
    MessageTooLong,
    Sent,
}

/// <summary>
/// The result of sending feedback (FR-002): the outcome and its text, "Thank you, your feedback was sent." on success.
/// Carries no data: no use case gives a sender their feedback (FR-004). No refusal is an exception (ADR 0005).
/// </summary>
public sealed class FeedbackSendResult
{
    private FeedbackSendResult(FeedbackSendOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public FeedbackSendOutcome Outcome { get; }

    /// <summary>The spec's text, for a refusal and for the success.</summary>
    public string Message { get; }

    internal static FeedbackSendResult NotSignedIn { get; } = new(FeedbackSendOutcome.NotSignedIn, AccountTexts.NotSignedIn);

    internal static FeedbackSendResult Deactivated { get; } = new(FeedbackSendOutcome.Deactivated, AccountTexts.Deactivated);

    internal static FeedbackSendResult NotRegisteredUser { get; } =
        new(FeedbackSendOutcome.NotRegisteredUser, FeedbackTexts.NotRegisteredUser);

    internal static FeedbackSendResult TopicMissing { get; } = new(FeedbackSendOutcome.TopicMissing, FeedbackTexts.TopicMissing);

    internal static FeedbackSendResult MessageMissing { get; } = new(FeedbackSendOutcome.MessageMissing, FeedbackTexts.MessageMissing);

    internal static FeedbackSendResult MessageTooLong { get; } = new(FeedbackSendOutcome.MessageTooLong, FeedbackTexts.MessageTooLong);

    internal static FeedbackSendResult Sent { get; } = new(FeedbackSendOutcome.Sent, FeedbackTexts.Sent);
}
