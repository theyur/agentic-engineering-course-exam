using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace HT.Persistence.Habits;

/// <summary>
/// The demo showcase store (slice 12 FR-002, research R-01, ADR 0013, ADR 0036), with the contract of
/// <see cref="DemoCommunityStore"/> for the account's participation and public display name and of
/// <see cref="DemoPauseStore"/> for each goal's excusals and pauses, through the same <see cref="DemoAccountWriter"/>:
/// one transaction for the demo account with its profile, participation, public display name, goals, records, notes,
/// excusals and pauses; the name's key checked first under UPDLOCK, HOLDLOCK, so a held name gives
/// <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> with nothing written; a goal whose catalog habit is
/// not in one of its accepted states left out with all of them; <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>
/// creating nothing; a fault rolling everything back and naming no goal, habit, note, reason, name or value (HP-005).
/// Logs nothing.
/// </summary>
internal sealed class DemoShowcaseStore : IDemoShowcaseStore
{
    private readonly DemoAccountWriter _writer;

    public DemoShowcaseStore(HtDbContext db, UserManager<HtUser> users)
    {
        _writer = new DemoAccountWriter(db, users, "Demo showcase loading failed");
    }

    public Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName publicDisplayName,
        IReadOnlyList<DemoPauseGoal> goals,
        CancellationToken cancellationToken) =>
        _writer.CreateParticipantWithExemptionsAsync(email, password, profile, publicDisplayName, goals, cancellationToken);
}
