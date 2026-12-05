namespace HT.Application.Administration;

/// <summary>The outcomes of <c>AccountAdministrationService.ListAsync</c>, in FR-025's check order.</summary>
public enum AccountListOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    Found,
}

/// <summary>The administrator's account list (FR-020, FR-021). No refusal is an exception (ADR 0005).</summary>
public sealed class AccountListResult
{
    private AccountListResult(AccountListOutcome outcome, string? message, IReadOnlyList<AccountListEntry> accounts)
    {
        Outcome = outcome;
        Message = message;
        Accounts = accounts;
    }

    public AccountListOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="AccountListOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>The registered users in the filter and search, in email order; empty for a refusal.</summary>
    public IReadOnlyList<AccountListEntry> Accounts { get; }

    internal static AccountListResult Refused(AccountListOutcome outcome, string message) => new(outcome, message, []);

    internal static AccountListResult Found(IReadOnlyList<AccountListEntry> accounts) =>
        new(AccountListOutcome.Found, null, accounts);
}
