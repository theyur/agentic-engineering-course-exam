namespace HT.Domain.Accounts;

/// <summary>
/// The deactivated state of a registered user's account (FR-023, research R-01): when an administrator deactivated it
/// and why. It has no history: reactivating clears it (FR-024). Not the temporary <see cref="SignInBlock"/>.
/// </summary>
/// <param name="At">The supplied time of the deactivation.</param>
/// <param name="Reason">The administrator's trimmed reason.</param>
public sealed record AccountDeactivation(DateTimeOffset At, DeactivationReason Reason);
