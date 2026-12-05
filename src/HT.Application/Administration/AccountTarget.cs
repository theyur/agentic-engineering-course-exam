using HT.Domain.Accounts;

namespace HT.Application.Administration;

/// <summary>
/// The target of a deactivation or a reactivation as <see cref="IAccountAdministrationStore.FindTargetAsync"/> reads it:
/// its role and whether it is deactivated, nothing else (data-model.md "Store records").
/// </summary>
/// <param name="Role">The target's role.</param>
/// <param name="IsDeactivated">True when the target is deactivated.</param>
public sealed record AccountTarget(Role Role, bool IsDeactivated);
