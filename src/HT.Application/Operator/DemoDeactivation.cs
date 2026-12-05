using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// The deactivation a demo administration account is created with (slice 11 FR-050, research R-12): its absolute instant,
/// computed by <see cref="DemoAdministrationService"/> as the run time minus whole days, and its reason. Immutable data;
/// the reason is never logged (HP-010).
/// </summary>
/// <param name="At">The instant of the deactivation.</param>
/// <param name="Reason">The trimmed reason.</param>
public sealed record DemoDeactivation(DateTimeOffset At, DeactivationReason Reason)
{
    public DeactivationReason Reason { get; } = Reason.Value is null
        ? throw new ArgumentException("A demo deactivation has a reason.", nameof(Reason))
        : Reason;
}
