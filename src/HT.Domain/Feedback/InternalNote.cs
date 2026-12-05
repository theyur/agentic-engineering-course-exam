namespace HT.Domain.Feedback;

/// <summary>
/// An administrator's internal note on a feedback item (FR-013), visible to administrators only: the text trimmed at
/// the ends, 1 to 500 UTF-16 code units; empty after trimming means no note (saving it removes the note). Line breaks
/// inside the text are kept.
/// </summary>
public readonly record struct InternalNote
{
    public const int MaxLength = 500;

    private InternalNote(string value) => Value = value;

    /// <summary>The trimmed note as entered.</summary>
    public string Value { get; }

    /// <summary>
    /// Trims the text at the ends. Null, empty or only spaces give no note (<paramref name="value"/> null) and true;
    /// more than 500 code units after trimming give false with <see cref="FeedbackTextProblem.TooLong"/>; otherwise
    /// true with the trimmed text. <paramref name="problem"/> is null whenever the result is true.
    /// </summary>
    public static bool TryCreate(string? text, out InternalNote? value, out FeedbackTextProblem? problem)
    {
        value = null;
        problem = null;
        var trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return true;
        }

        if (trimmed.Length > MaxLength)
        {
            problem = FeedbackTextProblem.TooLong;
            return false;
        }

        value = new InternalNote(trimmed);
        return true;
    }

    public override string ToString() => Value ?? string.Empty;
}
