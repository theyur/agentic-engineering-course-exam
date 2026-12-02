using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// Community comparison (slice 9 FR-001 to FR-017; research R-04, R-05; ADR 0030). The participation members take the
/// acting user first and check, in this order, before any name check or store call: signed in, a registered user, the
/// acting user's stored account (<see cref="IAccountStore.FindByIdAsync"/>, the only <see cref="IAccountStore"/> call
/// here). They pass only the acting user's account to <see cref="ICommunityStore"/>, and no member takes an
/// <c>AccountId</c> (FR-005). The clock is read once per call. Nothing is logged, and no result names an input value
/// (HP-011).
/// </summary>
public sealed class CommunityService
{
    private readonly ICommunityStore _community;
    private readonly ICatalogHabitStore _catalog;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;

    public CommunityService(ICommunityStore community, ICatalogHabitStore catalog, IAccountStore accounts, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(community);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        _community = community;
        _catalog = catalog;
        _accounts = accounts;
        _clock = clock;
    }

    /// <summary>
    /// The acting user's own participation (FR-001): consent, the kept public display name and, while taking part, the
    /// band now or <see cref="CommunityTexts.NotInABandYet"/>. The band is computed from the acting user's own facts
    /// only (<see cref="ICommunityStore.ReadParticipantAsync"/>); no other account is read. If participation was turned
    /// off between the two reads, the view is "not taking part" with the first read's name.
    /// </summary>
    public async Task<ParticipationReadResult> GetParticipationAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            return refusal == AccessRefusal.NotSignedIn
                ? ParticipationReadResult.NotSignedIn
                : ParticipationReadResult.NotForAdministrators;
        }

        var owner = access.Owner;
        var participation = await _community.ReadParticipationAsync(owner, cancellationToken).ConfigureAwait(false);
        if (participation is null)
        {
            return ParticipationReadResult.NotSignedIn;
        }

        var name = participation.Name?.Value;
        if (!participation.TakesPart)
        {
            return ParticipationReadResult.Found(NotTakingPart(name));
        }

        var now = _clock.GetUtcNow();
        var recordsFrom = Rolling30DayWindow.RecordsFrom(DateOnly.FromDateTime(now.UtcDateTime));
        var facts = await _community.ReadParticipantAsync(owner, recordsFrom, cancellationToken).ConfigureAwait(false);
        if (facts is null)
        {
            return ParticipationReadResult.Found(NotTakingPart(name));
        }

        var results = facts.Goals
            .SelectMany(goal => CountedResults.Of(goal.Goal, goal.Records, goal.Exemptions, now))
            .ToList();
        var band = CommunityFigures.BandOf(new CommunityParticipant(facts.Name, results));
        return ParticipationReadResult.Found(new ParticipationView(
            true,
            facts.Name.Value,
            band,
            band is { } inBand ? CommunityTexts.BandLabel(inBand) : CommunityTexts.NotInABandYet));
    }

    /// <summary>
    /// Saves the acting user's own participation (FR-002, FR-003). On: the name is trimmed and checked (missing, more
    /// than 30 characters, "@", in that order), then saved unless another account holds it, ignoring case. Off: the name
    /// is ignored and the kept name stays. A refusal changes nothing; an account removed after the access checks gives
    /// "You are not signed in.".
    /// </summary>
    public async Task<ParticipationSaveResult> SaveParticipationAsync(
        ActingUser actingUser, bool takesPart, string? publicDisplayName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            return refusal == AccessRefusal.NotSignedIn
                ? ParticipationSaveResult.NotSignedIn
                : ParticipationSaveResult.NotForAdministrators;
        }

        PublicDisplayName? name = null;
        if (takesPart)
        {
            if (!PublicDisplayName.TryCreate(publicDisplayName, out var created, out var problem))
            {
                return ParticipationSaveResult.NameRefused(problem);
            }

            name = created;
        }

        var outcome = await _community.TrySaveParticipationAsync(access.Owner, takesPart, name, cancellationToken).ConfigureAwait(false);
        return outcome switch
        {
            ParticipationWriteOutcome.Saved => ParticipationSaveResult.Saved(takesPart),
            ParticipationWriteOutcome.NameTaken => ParticipationSaveResult.NameTaken,
            _ => ParticipationSaveResult.NotSignedIn,
        };
    }

    private static ParticipationView NotTakingPart(string? name) => new(false, name, null, null);

    /// <summary>The access checks of FR-002 steps 1 and 2 and FR-005, in order (as <c>GoalService</c> checks them).</summary>
    private async Task<Access> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        if (actingUser.AccountId is not { } owner)
        {
            return new Access(default, AccessRefusal.NotSignedIn);
        }

        if (actingUser.Role != Role.RegisteredUser)
        {
            return new Access(default, AccessRefusal.NotForAdministrators);
        }

        var account = await _accounts.FindByIdAsync(owner, cancellationToken).ConfigureAwait(false);
        return account is null ? new Access(default, AccessRefusal.NotSignedIn) : new Access(owner, null);
    }

    private enum AccessRefusal
    {
        NotSignedIn,
        NotForAdministrators,
    }

    private readonly record struct Access(AccountId Owner, AccessRefusal? Refusal);
}
