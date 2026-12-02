using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace HT.Persistence.Habits;

/// <summary>
/// The demo community store (slice 9 FR-031, research R-07, ADR 0013, ADR 0029), with the contract of
/// <see cref="DemoHistoryStore"/> plus the account's participation, through the same <see cref="DemoAccountWriter"/>:
/// one transaction for the demo account with its profile, participation, public display name, goals and records; the
/// name's key checked first under UPDLOCK, HOLDLOCK, so a held name gives
/// <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> with nothing written; a goal whose catalog habit is
/// not in one of its accepted states left out with its records; <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>
/// creating nothing; a fault rolling everything back and naming no goal, habit, name or value (HP-011). Logs nothing.
/// </summary>
internal sealed class DemoCommunityStore : IDemoCommunityStore
{
    private readonly DemoAccountWriter _writer;

    public DemoCommunityStore(HtDbContext db, UserManager<HtUser> users)
    {
        _writer = new DemoAccountWriter(db, users, "Demo community account creation failed");
    }

    public Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken) =>
        _writer.CreateParticipantAsync(email, password, profile, publicDisplayName, goals, cancellationToken);
}
