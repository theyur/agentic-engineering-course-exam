namespace HT.Application.Administration;

/// <summary>The outcomes of <c>AccountAdministrationService.ReactivateAsync</c>, in FR-025's check order.</summary>
public enum AccountReactivateOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    NotFound,
    AlreadyActive,
    Reactivated,
}

/// <summary>
/// The result of reactivating an account (FR-024, FR-025): the outcome and its text, "Account reactivated." on success.
/// Carries no data of the target (ADR 0033). No refusal is an exception (ADR 0005).
/// </summary>
public sealed class AccountReactivateResult
{
    private AccountReactivateResult(AccountReactivateOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public AccountReactivateOutcome Outcome { get; }

    /// <summary>The spec's text, for a refusal and for the success.</summary>
    public string Message { get; }

    internal static AccountReactivateResult Reactivated { get; } =
        new(AccountReactivateOutcome.Reactivated, AdministrationTexts.AccountReactivated);

    internal static AccountReactivateResult Refused(AccountReactivateOutcome outcome, string message) => new(outcome, message);
}
