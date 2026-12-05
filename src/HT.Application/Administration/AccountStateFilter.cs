namespace HT.Application.Administration;

/// <summary>The account list's filter (FR-020): <see cref="All"/> is the caller's default.</summary>
public enum AccountStateFilter
{
    /// <summary>Every registered user.</summary>
    All,

    /// <summary>Only active registered users.</summary>
    Active,

    /// <summary>Only deactivated registered users.</summary>
    Deactivated,
}
