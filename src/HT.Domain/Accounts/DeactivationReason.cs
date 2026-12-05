namespace HT.Domain.Accounts;

/// <summary>
/// The reason an administrator gives when deactivating a registered user's account (FR-023): the text trimmed at the
/// ends, 1 to 500 UTF-16 code units. Unlike a reject reason it is required: empty after trimming is a refusal. Line
/// breaks inside the text are kept. Shown to administrators only (D-7).
/// </summary>
public readonly record struct DeactivationReason
{
    public const int MaxLength = 500;

    private DeactivationReason(string value) => Value = value;

    /// <summary>The trimmed reason as entered.</summary>
    public string Value { get; }

    /// <summary>
    /// Trims the text at the ends. Null, empty or only spaces give false with <see cref="DeactivationReasonProblem.Missing"/>;
    /// more than 500 code units after trimming give false with <see cref="DeactivationReasonProblem.TooLong"/>;
    /// otherwise true with the trimmed text and a null <paramref name="problem"/>.
    /// </summary>
    public static bool TryCreate(string? text, out DeactivationReason value, out DeactivationReasonProblem? problem)
    {
        value = default;
        var trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            problem = DeactivationReasonProblem.Missing;
            return false;
        }

        if (trimmed.Length > MaxLength)
        {
            problem = DeactivationReasonProblem.TooLong;
            return false;
        }

        problem = null;
        value = new DeactivationReason(trimmed);
        return true;
    }

    public override string ToString() => Value ?? string.Empty;
}
