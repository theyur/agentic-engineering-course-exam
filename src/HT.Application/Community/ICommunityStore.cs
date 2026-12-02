using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// The community port (slice 9 FR-001 to FR-005, FR-013, FR-017; research R-01, R-04; ADR 0030). Three members act
/// only on the given owner's account row; <see cref="ReadParticipantsAsync"/> is the one consent-scoped read across
/// accounts. Public for the AC reference export (ADR 0010); architecture rules keep every HT.Ui type, and every
/// HT.Application type other than <c>CommunityService</c>, away from it. No member logs, and no fault names a stored
/// value (HP-011).
/// </summary>
public interface ICommunityStore
{
    /// <summary>
    /// The owner's stored consent and kept public display name, read from the owner's row only; null when there is no
    /// such account. A stored row whose name and key are not both set or both null, or whose key is not the name's key,
    /// is a fault that names no value.
    /// </summary>
    Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken);

    /// <summary>
    /// One conditional statement on the owner's row only (research R-01). With <paramref name="takesPart"/> it stores
    /// consent, <paramref name="name"/> (required) and its key, and the unique index on the key decides
    /// <see cref="ParticipationWriteOutcome.NameTaken"/> when another account, also a former participant, holds the key
    /// (HP-010); nothing changes then. Without it only consent is turned off, <paramref name="name"/> is ignored and the
    /// stored name and key stay (D-5). No such account gives <see cref="ParticipationWriteOutcome.NoAccount"/>.
    /// </summary>
    Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
        AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken);

    /// <summary>
    /// The owner's own facts, read from the owner's rows only and built as <see cref="ReadParticipantsAsync"/> builds
    /// them, while the owner takes part and is a registered user; null otherwise (no such account included). Used only
    /// for the owner's own band.
    /// </summary>
    Task<CommunityParticipantFacts?> ReadParticipantAsync(
        AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken);

    /// <summary>
    /// The consent-scoped read of ADR 0030, in three statements whatever the number of participants: every account that
    /// takes part and has the registered-user role, in no particular order, with its goals on catalog habits (every
    /// attempt, ending and settings version), their records dated on or after <paramref name="recordsFrom"/>, and their
    /// excusals and pauses.
    /// <para>
    /// Carried: each participant's public display name; each catalog-habit goal as a Domain <c>Goal</c> with its
    /// <c>GoalId</c> and its owner's <c>AccountId</c> (the Domain constructors require both), its attempts, endings
    /// (outcome and date) and settings versions; the records' dates and values; the excusals' commitments and the
    /// pauses' intervals.
    /// </para>
    /// <para>
    /// Not carried: no email, account name, role, goal own name, note, ending note, excusal or pause reason, habit name,
    /// non-participant, administrator or goal on a custom habit. None of the facts leaves <c>CommunityService</c>
    /// (research R-04).
    /// </para>
    /// </summary>
    Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(
        DateOnly recordsFrom, CancellationToken cancellationToken);
}
