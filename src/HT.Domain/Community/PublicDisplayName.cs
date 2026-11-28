namespace HT.Domain.Community;

/// <summary>
/// The name a participant appears under in Consistency Bands (FR-002, research R-01): the trimmed text, 1 to 30 UTF-16
/// code units, counted as <see cref="Accounts.AccountName"/> counts them, with no '@'. Uniqueness, equality and order
/// use <see cref="Key"/>, the invariant upper-cased text compared ordinally, as catalog habit names do, so no current
/// culture is read (constitution II).
/// </summary>
public readonly record struct PublicDisplayName
{
    public const int MaxLength = 30;

    private PublicDisplayName(string value)
    {
        Value = value;
        Key = value.ToUpperInvariant();
    }

    /// <summary>The trimmed name as entered.</summary>
    public string Value { get; }

    /// <summary>The key that uniqueness, equality and order compare: <c>Value.ToUpperInvariant()</c>.</summary>
    public string Key { get; }

    /// <summary>Name order (FR-009): the keys compared with <see cref="string.CompareOrdinal(string, string)"/>.</summary>
    public static IComparer<PublicDisplayName> Order { get; } = new KeyOrder();

    /// <summary>
    /// Trims the text, then checks in FR-002's order: empty is <see cref="PublicDisplayNameProblem.Missing"/>, more than
    /// 30 code units is <see cref="PublicDisplayNameProblem.TooLong"/>, an '@' is
    /// <see cref="PublicDisplayNameProblem.ContainsAt"/>.
    /// </summary>
    public static bool TryCreate(string? text, out PublicDisplayName name, out PublicDisplayNameProblem problem)
    {
        name = default;
        var trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            problem = PublicDisplayNameProblem.Missing;
            return false;
        }

        if (trimmed.Length > MaxLength)
        {
            problem = PublicDisplayNameProblem.TooLong;
            return false;
        }

        if (trimmed.Contains('@', StringComparison.Ordinal))
        {
            problem = PublicDisplayNameProblem.ContainsAt;
            return false;
        }

        name = new PublicDisplayName(trimmed);
        problem = PublicDisplayNameProblem.None;
        return true;
    }

    /// <summary>The key of a text as a name would have it, for comparing a text with stored keys.</summary>
    public static string KeyOf(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Trim().ToUpperInvariant();
    }

    public bool Equals(PublicDisplayName other) => string.Equals(Key, other.Key, StringComparison.Ordinal);

    public override int GetHashCode() => Key is null ? 0 : StringComparer.Ordinal.GetHashCode(Key);

    public override string ToString() => Value ?? string.Empty;

    private sealed class KeyOrder : IComparer<PublicDisplayName>
    {
        public int Compare(PublicDisplayName x, PublicDisplayName y) => string.CompareOrdinal(x.Key, y.Key);
    }
}
