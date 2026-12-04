namespace HT.Domain.Suggestions;

/// <summary>
/// The optional reason an administrator gives when rejecting a habit suggestion (FR-012): the text trimmed at the ends, 1
/// to 500 UTF-16 code units; empty after trimming means no reason. Line breaks inside the text are kept.
/// </summary>
public readonly record struct RejectReason
{
    public const int MaxLength = 500;

    private RejectReason(string value) => Value = value;

    /// <summary>The trimmed reason as entered.</summary>
    public string Value { get; }

    /// <summary>
    /// Trims the text at the ends. Null, empty or only spaces give no reason (<paramref name="value"/> null) and
    /// true; more than 500 code units after trimming give false with <paramref name="tooLong"/> set.
    /// </summary>
    public static bool TryCreate(string? text, out RejectReason? value, out bool tooLong)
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

        value = new RejectReason(trimmed);
        return true;
    }

    public override string ToString() => Value ?? string.Empty;
}
