namespace HT.Application.Feedback;

/// <summary>The outcomes of <c>FeedbackReviewService.ListAsync</c>, in FR-015's check order.</summary>
public enum FeedbackListOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    Found,
}

/// <summary>The administrator's feedback list (FR-010, FR-011). No refusal is an exception (ADR 0005).</summary>
public sealed class FeedbackListResult
{
    private FeedbackListResult(FeedbackListOutcome outcome, string? message, IReadOnlyList<FeedbackItem> items)
    {
        Outcome = outcome;
        Message = message;
        Items = items;
    }

    public FeedbackListOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="FeedbackListOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>The items in the filter and search, newest first; empty for a refusal.</summary>
    public IReadOnlyList<FeedbackItem> Items { get; }

    internal static FeedbackListResult Refused(FeedbackListOutcome outcome, string message) => new(outcome, message, []);

    internal static FeedbackListResult Found(IReadOnlyList<FeedbackItem> items) => new(FeedbackListOutcome.Found, null, items);
}

/// <summary>The outcomes of <c>FeedbackReviewService.GetAsync</c>, in FR-015's check order.</summary>
public enum FeedbackReadOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    NotFound,
    Found,
}

/// <summary>One feedback item for the administrator's detail card (FR-011, FR-013). No refusal is an exception (ADR 0005).</summary>
public sealed class FeedbackReadResult
{
    private FeedbackReadResult(FeedbackReadOutcome outcome, string? message, FeedbackDetails? feedback)
    {
        Outcome = outcome;
        Message = message;
        Feedback = feedback;
    }

    public FeedbackReadOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="FeedbackReadOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>Set only for <see cref="FeedbackReadOutcome.Found"/>.</summary>
    public FeedbackDetails? Feedback { get; }

    internal static FeedbackReadResult Refused(FeedbackReadOutcome outcome, string message) => new(outcome, message, null);

    internal static FeedbackReadResult Found(FeedbackDetails feedback) => new(FeedbackReadOutcome.Found, null, feedback);
}

/// <summary>The outcomes of <c>FeedbackReviewService.ResolveAsync</c> and <c>ReopenAsync</c>, in FR-015's check order.</summary>
public enum FeedbackStateOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    NotFound,
    AlreadyResolved,
    AlreadyOpen,
    Resolved,
    Reopened,
}

/// <summary>
/// The result of marking a feedback item resolved or reopening it (FR-012): the outcome and its text, "Feedback
/// resolved." or "Feedback reopened." on success. No data. No refusal is an exception (ADR 0005).
/// </summary>
public sealed class FeedbackStateResult
{
    private FeedbackStateResult(FeedbackStateOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public FeedbackStateOutcome Outcome { get; }

    /// <summary>The spec's text, for a refusal and for the success.</summary>
    public string Message { get; }

    internal static FeedbackStateResult Of(FeedbackStateOutcome outcome, string message) => new(outcome, message);
}

/// <summary>The outcomes of <c>FeedbackReviewService.SaveNoteAsync</c>, in FR-015's check order.</summary>
public enum FeedbackNoteOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    NotFound,
    NoteTooLong,
    Saved,
}

/// <summary>
/// The result of saving or removing a feedback item's internal note (FR-013): the outcome and its text, "Note saved." on
/// success. No data. No refusal is an exception (ADR 0005).
/// </summary>
public sealed class FeedbackNoteResult
{
    private FeedbackNoteResult(FeedbackNoteOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public FeedbackNoteOutcome Outcome { get; }

    /// <summary>The spec's text, for a refusal and for the success.</summary>
    public string Message { get; }

    internal static FeedbackNoteResult Of(FeedbackNoteOutcome outcome, string message) => new(outcome, message);
}

/// <summary>The outcomes of <c>FeedbackReviewService.CountOpenAsync</c>, in FR-015's check order.</summary>
public enum FeedbackCountOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    Found,
}

/// <summary>The number of Open feedback items of the whole database (FR-014, HP-002). No refusal is an exception (ADR 0005).</summary>
public sealed class FeedbackCountResult
{
    private FeedbackCountResult(FeedbackCountOutcome outcome, string? message, int count)
    {
        Outcome = outcome;
        Message = message;
        Count = count;
    }

    public FeedbackCountOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="FeedbackCountOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>The number of Open items; 0 for a refusal.</summary>
    public int Count { get; }

    internal static FeedbackCountResult Refused(FeedbackCountOutcome outcome, string message) => new(outcome, message, 0);

    internal static FeedbackCountResult Found(int count) => new(FeedbackCountOutcome.Found, null, count);
}
