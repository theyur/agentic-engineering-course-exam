namespace HT.Application.Feedback;

/// <summary>The outcome of <see cref="IFeedbackStore.TryResolveAsync"/> and <see cref="IFeedbackStore.TryReopenAsync"/>.</summary>
public enum FeedbackStateChangeOutcome
{
    /// <summary>The state changed.</summary>
    Changed,

    /// <summary>No item has the identifier.</summary>
    NotFound,

    /// <summary>The item is already Resolved.</summary>
    AlreadyResolved,

    /// <summary>The item is already Open.</summary>
    AlreadyOpen,
}
