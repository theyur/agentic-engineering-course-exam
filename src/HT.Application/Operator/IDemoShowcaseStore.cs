using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.Application.Operator;

/// <summary>
/// The demo showcase port (slice 12 FR-002, research R-01, ADR 0013, ADR 0036): one member, one database transaction,
/// so the showcase demo account is created with its profile, participation, public display name, goals, records, notes,
/// excusals and pauses as a whole or not at all. It has the contract of <see cref="IDemoPauseStore"/> with the account's
/// participation and public display name of <see cref="IDemoCommunityStore"/>, both of which stay unchanged, and is a
/// separate port so that each is fenced to its own service. Its only reads are the state of the named catalog habits,
/// which is public catalog data, and whether a public display name's key is held. Public for the AC reference export;
/// architecture rules keep every HT.Ui type, and every HT.Application type other than <see cref="DemoShowcaseService"/>,
/// away from it.
/// </summary>
public interface IDemoShowcaseStore
{
    /// <summary>
    /// In one transaction: the <paramref name="publicDisplayName"/>'s key is checked under <c>UPDLOCK, HOLDLOCK</c> and
    /// gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> when any account holds it; then a
    /// registered-user account with this email, password and profile (name, time zone, creation time), taking part under
    /// the name; then each goal whose catalog habit, found by name key, is in one of the goal's accepted states (Published
    /// for the showcase goals), with settings version 1 in the profile's time zone and attempt 1 from its start date, its
    /// records in list order, its notes, its excusals and its pauses; a goal whose habit does not qualify is left out with
    /// its records, notes, excusals and pauses, with no error. An email that already has an account gives
    /// <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>. Both refusals write nothing. Any other failure rolls
    /// everything back and throws, and its exception names no goal, habit, note, reason, name or value (FR-002, HP-005).
    /// </summary>
    Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName publicDisplayName,
        IReadOnlyList<DemoPauseGoal> goals,
        CancellationToken cancellationToken);
}
