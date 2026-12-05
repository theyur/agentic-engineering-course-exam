namespace HT.Domain.Feedback;

/// <summary>
/// The message of a feedback item (FR-001): the text trimmed at the ends, 1 to 1000 UTF-16 code units; required, so
/// empty after trimming is a refusal. Line breaks inside the text are kept.
/// </summary>
public readonly record struct FeedbackMessage
{
    public const int MaxLength = 1000;

    private FeedbackMessage(string value) => Value = value;

    /// <summary>The trimmed message as entered.</summary>
    public string Value { get; }

    /// <summary>
    /// Trims the text at the ends. Null, empty or only spaces give false with <see cref="FeedbackTextProblem.Missing"/>;
    /// more than 1000 code units after trimming give false with <see cref="FeedbackTextProblem.TooLong"/>; otherwise
    /// true with the trimmed text and a null <paramref name="problem"/>.
    /// </summary>
    public static bool TryCreate(string? text, out FeedbackMessage value, out FeedbackTextProblem? problem)
    {
        value = default;
        var trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            problem = FeedbackTextProblem.Missing;
            return false;
        }

        if (trimmed.Length > MaxLength)
        {
            problem = FeedbackTextProblem.TooLong;
            return false;
        }

        problem = null;
        value = new FeedbackMessage(trimmed);
        return true;
    }

    public override string ToString() => Value ?? string.Empty;
}
