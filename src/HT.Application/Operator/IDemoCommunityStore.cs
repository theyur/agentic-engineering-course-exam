using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.Application.Operator;

/// <summary>
/// The demo community port (slice 9 FR-031, research R-07, ADR 0013, ADR 0029): one member, one database transaction,
/// so a demo community account is created with its profile, participation, goals and records as a whole or not at
/// all. It has the contract of <see cref="IDemoHistoryStore"/>, which stays unchanged, with the account's participation
/// and public display name, and is a separate port so that each is fenced to its own service. Its only reads are the
/// state of the named catalog habits, which is public catalog data, and whether a public display name's key is held.
/// Public for the AC reference export; architecture rules keep every HT.Ui type, and every HT.Application type other
/// than <see cref="DemoCommunityService"/>, away from it.
/// </summary>
public interface IDemoCommunityStore
{
    /// <summary>
    /// In one transaction: with a <paramref name="publicDisplayName"/>, the name's key is checked under
    /// <c>UPDLOCK, HOLDLOCK</c> and gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> when any account
    /// holds it; then a registered-user account with this email, password and profile (name, time zone, creation time),
    /// taking part under the name when one is given, or not taking part with no name; then each goal whose catalog
    /// habit, found by name key, is in one of the goal's accepted states, with settings version 1 in the profile's time
    /// zone and attempt 1 from its start date, and its records in list order; a goal whose habit does not qualify is
    /// left out with its records, with no error. An email that already has an account gives
    /// <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>. Both refusals create nothing. Any other failure rolls
    /// everything back, and its exception names no goal, habit, name or value (HP-011).
    /// </summary>
    Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken);
}
