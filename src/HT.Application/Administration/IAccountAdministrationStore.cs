using HT.Domain.Accounts;

namespace HT.Application.Administration;

/// <summary>
/// The account administration port (FR-020 to FR-026; research R-02, R-09; ADR 0033). Every member acts across accounts
/// for an administrator only: <c>AccountAdministrationService</c> checks the acting administrator first, and
/// architecture rules keep every other HT.Application type and every HT.Ui type away from the port. Public for the AC
/// reference export (ADR 0010). No member logs, and no fault names a stored value (HP-010).
/// </summary>
public interface IAccountAdministrationStore
{
    /// <summary>
    /// ADR 0033's cross-account read, for an administrator only (research R-09): in one statement, every account with the
    /// registered-user role in <paramref name="filter"/>, in email order, with only the columns of
    /// <see cref="RegisteredAccountRecord"/>. Never an administrator account.
    /// </summary>
    Task<IReadOnlyList<RegisteredAccountRecord>> ListRegisteredAsync(AccountStateFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0033's read of one target account, for an administrator only: its role and whether it is deactivated; null when
    /// no account has the identifier.
    /// </summary>
    Task<AccountTarget?> FindTargetAsync(AccountId account, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0033's deactivation of another account, for an administrator only (research R-02): one conditional statement
    /// that sets <paramref name="at"/> and <paramref name="reason"/> and renews the security and concurrency stamps, only
    /// for an active registered user. Zero rows read the target again and give
    /// <see cref="AccountStateChangeOutcome.NotFound"/>, <see cref="AccountStateChangeOutcome.Administrator"/>,
    /// <see cref="AccountStateChangeOutcome.AlreadyDeactivated"/> or <see cref="AccountStateChangeOutcome.AlreadyActive"/>;
    /// nothing is written then. Writes no other column (FR-026).
    /// </summary>
    Task<AccountStateChangeOutcome> TryDeactivateAsync(
        AccountId account, DateTimeOffset at, DeactivationReason reason, CancellationToken cancellationToken);

    /// <summary>
    /// ADR 0033's reactivation of another account, for an administrator only (research R-02): one conditional statement
    /// that clears the deactivation and renews the concurrency stamp, only for a deactivated registered user. Zero rows
    /// map as in <see cref="TryDeactivateAsync"/>. Writes no other column (FR-026).
    /// </summary>
    Task<AccountStateChangeOutcome> TryReactivateAsync(AccountId account, CancellationToken cancellationToken);
}
