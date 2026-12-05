namespace HT.Domain.Feedback;

/// <summary>The state of a feedback item (FR-012): Open when sent, Resolved after an administrator resolves it.</summary>
public enum FeedbackState
{
    Open,
    Resolved,
}
