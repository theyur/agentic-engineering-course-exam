using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// The demo administration port (slice 11 FR-050, research R-12, ADR 0013, ADR 0035): one member, one database
/// transaction, so a demo administration account is created with its profile, its deactivation and its feedback items as a
/// whole or not at all. It reads nothing but whether the email is taken. Public for the AC reference export; architecture
/// rules keep every HT.Ui type, and every HT.Application type other than <see cref="DemoAdministrationService"/>, away
/// from it.
/// </summary>
public interface IDemoAdministrationStore
{
    /// <summary>
    /// In one transaction: a registered-user account with this email, password and profile (no name, time zone, creation
    /// time), not taking part in the community and with no public display name; the instant and reason of
    /// <paramref name="deactivation"/> when given; then each feedback item with its topic, message, time of sending, state
    /// and internal note. An email that already has an account gives
    /// <see cref="CreateDemoAdministrationAccountOutcome.AlreadyExists"/> and creates nothing. Any other failure rolls
    /// everything back, and its exception names no message, note or reason (HP-010).
    /// </summary>
    Task<CreateDemoAdministrationAccountOutcome> CreateDemoAdministrationAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        DemoDeactivation? deactivation,
        IReadOnlyList<DemoFeedback> feedback,
        CancellationToken cancellationToken);
}
