namespace HT.Domain.Suggestions;

/// <summary>
/// The optional message a registered user sends with a habit suggestion (FR-002): the text trimmed at the ends, 1 to
/// 500 UTF-16 code units; empty after trimming means no message. Line breaks inside the text are kept.
/// </summary>
public readonly record struct SuggestionMessage
{
    public const int MaxLength = 500;

    private SuggestionMessage(string value) => Value = value;

    /// <summary>The trimmed message as entered.</summary>
    public string Value { get; }

    /// <summary>
    /// Trims the text at the ends. Null, empty or only spaces give no message (<paramref name="value"/> null) and
    /// true; more than 500 code units after trimming give false with <paramref name="tooLong"/> set.
    /// </summary>
    public static bool TryCreate(string? text, out SuggestionMessage? value, out bool tooLong)
    {
        value = null;
        tooLong = false;
        var trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return true;
        }

        if (trimmed.Length > MaxLength)
        {
            tooLong = true;
            return false;
        }

        value = new SuggestionMessage(trimmed);
        return true;
    }

    public override string ToString() => Value ?? string.Empty;
}
