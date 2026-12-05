namespace HT.Domain.Feedback;

/// <summary>Why a text is not a <see cref="FeedbackMessage"/> or an <see cref="InternalNote"/> (FR-001, FR-013).</summary>
public enum FeedbackTextProblem
{
    /// <summary>Null, empty or only spaces after trimming, where a text is required (the message only).</summary>
    Missing,

    /// <summary>More than the text's maximum of UTF-16 code units after trimming.</summary>
    TooLong,
}
