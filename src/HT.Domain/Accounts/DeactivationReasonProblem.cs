namespace HT.Domain.Accounts;

/// <summary>Why a text is not a <see cref="DeactivationReason"/> (FR-023).</summary>
public enum DeactivationReasonProblem
{
    /// <summary>Null, empty or only spaces after trimming.</summary>
    Missing,

    /// <summary>More than <see cref="DeactivationReason.MaxLength"/> UTF-16 code units after trimming.</summary>
    TooLong,
}
