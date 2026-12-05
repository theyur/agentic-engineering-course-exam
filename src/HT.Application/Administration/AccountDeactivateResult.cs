namespace HT.Application.Administration;

/// <summary>
/// The outcomes of <c>AccountAdministrationService.DeactivateAsync</c>, in FR-025's check order.
/// <see cref="Deactivated"/> is the acting user's own deactivated account (step 2), as in every other result;
/// <see cref="AccountDeactivated"/> is the success.
/// </summary>
public enum AccountDeactivateOutcome
{
    NotSignedIn,
    Deactivated,
    NotAdministrator,
    NotFound,
    AdministratorAccount,
    AlreadyDeactivated,
    ReasonMissing,
    ReasonTooLong,
    AccountDeactivated,
}

/// <summary>
/// The result of deactivating an account (FR-023, FR-025): the outcome and its text, "Account deactivated." on success.
/// Carries no data of the target (ADR 0033). No refusal is an exception (ADR 0005).
/// </summary>
public sealed class AccountDeactivateResult
{
    private AccountDeactivateResult(AccountDeactivateOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public AccountDeactivateOutcome Outcome { get; }

    /// <summary>The spec's text, for a refusal and for the success.</summary>
    public string Message { get; }

    internal static AccountDeactivateResult AccountDeactivated { get; } =
        new(AccountDeactivateOutcome.AccountDeactivated, AdministrationTexts.AccountDeactivated);

    internal static AccountDeactivateResult Refused(AccountDeactivateOutcome outcome, string message) => new(outcome, message);
}
