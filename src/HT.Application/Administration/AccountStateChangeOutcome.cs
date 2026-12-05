namespace HT.Application.Administration;

/// <summary>
/// The outcomes of <see cref="IAccountAdministrationStore.TryDeactivateAsync"/> and
/// <see cref="IAccountAdministrationStore.TryReactivateAsync"/>.
/// </summary>
public enum AccountStateChangeOutcome
{
    /// <summary>The state changed.</summary>
    Changed,

    /// <summary>No account has the identifier.</summary>
    NotFound,

    /// <summary>The target is an administrator account, which is never deactivated (D-3).</summary>
    Administrator,

    /// <summary>The target is already deactivated.</summary>
    AlreadyDeactivated,

    /// <summary>The target is already active.</summary>
    AlreadyActive,
}
