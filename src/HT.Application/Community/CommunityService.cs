using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.Application.Community;

/// <summary>
/// Community comparison (slice 9 FR-001 to FR-017; research R-04, R-05; ADR 0030). The participation members take the
/// acting user first and check, in this order, before any name check or store call: signed in, not deactivated (slice 11,
/// FR-031), a registered user, the acting user's stored account, all from one <see cref="IAccountStore.FindByIdAsync"/>
/// (the only <see cref="IAccountStore"/> call here). They pass only the acting user's account to <see cref="ICommunityStore"/>, and no member takes an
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
            return refusal switch
            {
                AccessRefusal.NotSignedIn => ParticipationReadResult.NotSignedIn,
                AccessRefusal.Deactivated => ParticipationReadResult.Deactivated,
                _ => ParticipationReadResult.NotForAdministrators,
            };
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
            return refusal switch
            {
                AccessRefusal.NotSignedIn => ParticipationSaveResult.NotSignedIn,
                AccessRefusal.Deactivated => ParticipationSaveResult.Deactivated,
                _ => ParticipationSaveResult.NotForAdministrators,
            };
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

    /// <summary>
    /// The four Consistency Bands (FR-006 to FR-009), the same for every audience (FR-011): in band order, each with its
    /// label, its participants' public display names in alphabetical order ignoring case, their number and its text, and
    /// the number of participants in a band with "{n} participants · names in alphabetical order". A participant with
    /// fewer than 10 counted results, and an account that does not take part, appear nowhere.
    /// </summary>
    public async Task<CommunityBandsResult> GetBandsAsync(CancellationToken cancellationToken)
    {
        var figures = await ReadFiguresAsync(cancellationToken).ConfigureAwait(false);
        return CommunityBandsResult.Found(BandsOf(figures));
    }

    /// <summary>
    /// The band summary (FR-010), the same for every audience (FR-011): four counts in the order 90%+, 70%+, 50%+,
    /// Below 50%, each with "1 participant" or "{n} participants", counting only participants in a band.
    /// </summary>
    public async Task<BandSummaryResult> GetBandSummaryAsync(CancellationToken cancellationToken)
    {
        var figures = await ReadFiguresAsync(cancellationToken).ConfigureAwait(false);
        return BandSummaryResult.Found(SummaryOf(figures));
    }

    /// <summary>
    /// The catalog habit performance list (FR-012 to FR-015), the same for every audience (FR-011): one entry per
    /// Published catalog habit in name order (<see cref="HabitName.Order"/>), from the same computation as the bands.
    /// With at least five contributors, the band label and "{n} contributors"; below, "Insufficient community data" and
    /// "fewer than 5" with no band and no count, so a habit with no contributor and one with 1 to 4 give equal entries
    /// (D-7). Goals on a catalog habit that is not Published still count in their owners' bands, but that habit has no
    /// entry.
    /// </summary>
    public async Task<CatalogHabitPerformanceListResult> GetCatalogHabitPerformanceListAsync(CancellationToken cancellationToken)
    {
        var figures = await ReadFiguresAsync(cancellationToken).ConfigureAwait(false);
        var habits = await _catalog.ListPublishedAsync(cancellationToken).ConfigureAwait(false);
        return CatalogHabitPerformanceListResult.Found(PerformanceListOf(figures, habits));
    }

    /// <summary>
    /// One catalog habit's performance (FR-012), the same for every audience (FR-011): for a Published catalog habit
    /// its entry exactly as in <see cref="GetCatalogHabitPerformanceListAsync"/>; for a Draft, Unpublished, custom or
    /// unknown identifier "This catalog habit does not exist.", before any participant is read.
    /// </summary>
    public async Task<CatalogHabitPerformanceResult> GetCatalogHabitPerformanceAsync(HabitId habit, CancellationToken cancellationToken)
    {
        var published = await _catalog.FindPublishedAsync(habit, cancellationToken).ConfigureAwait(false);
        if (published is null)
        {
            return CatalogHabitPerformanceResult.NotFound;
        }

        var figures = await ReadFiguresAsync(cancellationToken).ConfigureAwait(false);
        return CatalogHabitPerformanceResult.Found(PerformanceOf(figures, published));
    }

    /// <summary>
    /// Everything the Community page shows of the community (HP-002), the same for every audience (FR-011): the bands,
    /// the band summary and the catalog habit performance list from one <see cref="ICommunityStore.ReadParticipantsAsync"/>
    /// and one <see cref="ICatalogHabitStore.ListPublishedAsync"/>. Each part equals what
    /// <see cref="GetBandsAsync"/>, <see cref="GetBandSummaryAsync"/> and <see cref="GetCatalogHabitPerformanceListAsync"/>
    /// give at the same time.
    /// </summary>
    public async Task<CommunityResult> GetCommunityAsync(CancellationToken cancellationToken)
    {
        var figures = await ReadFiguresAsync(cancellationToken).ConfigureAwait(false);
        var habits = await _catalog.ListPublishedAsync(cancellationToken).ConfigureAwait(false);
        return CommunityResult.Found(new CommunityView(
            BandsOf(figures), SummaryOf(figures), PerformanceListOf(figures, habits)));
    }

    /// <summary>
    /// The one computation of every community view (research R-05): the clock read once, one
    /// <see cref="ICommunityStore.ReadParticipantsAsync"/> from <see cref="Rolling30DayWindow.RecordsFrom"/> of the
    /// read's UTC date, every participant's goals through <see cref="CountedResults.Of"/> into one
    /// <see cref="CommunityParticipant"/> each, and <see cref="CommunityFigures.Of"/> over them. The facts do not leave
    /// this method; only the figures do.
    /// </summary>
    private async Task<CommunityFigures> ReadFiguresAsync(CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow();
        var recordsFrom = Rolling30DayWindow.RecordsFrom(DateOnly.FromDateTime(now.UtcDateTime));
        var facts = await _community.ReadParticipantsAsync(recordsFrom, cancellationToken).ConfigureAwait(false);
        var participants = facts
            .Select(participant => new CommunityParticipant(
                participant.Name,
                participant.Goals
                    .SelectMany(goal => CountedResults.Of(goal.Goal, goal.Records, goal.Exemptions, now))
                    .ToList()))
            .ToList();
        return CommunityFigures.Of(participants);
    }

    private static CommunityBandsView BandsOf(CommunityFigures figures) =>
        new(
            figures.Bands
                .Select(members => new BandView(
                    members.Band,
                    CommunityTexts.BandLabel(members.Band),
                    members.Names.Select(name => name.Value).ToList(),
                    members.Names.Count,
                    CommunityTexts.Participants(members.Names.Count)))
                .ToList(),
            figures.InABand,
            CommunityTexts.ParticipantsInAlphabeticalOrder(figures.InABand));

    private static BandSummaryView SummaryOf(CommunityFigures figures) =>
        new(
            figures.Bands
                .Select(members => new BandCount(
                    members.Band,
                    CommunityTexts.BandLabel(members.Band),
                    members.Names.Count,
                    CommunityTexts.Participants(members.Names.Count)))
                .ToList());

    private static List<CatalogHabitPerformanceView> PerformanceListOf(
        CommunityFigures figures, IReadOnlyList<CatalogHabit> habits) =>
        habits
            .OrderBy(habit => habit.Definition.Name, HabitName.Order)
            .Select(habit => PerformanceOf(figures, habit))
            .ToList();

    /// <summary>
    /// One habit's entry: the Domain's <see cref="CommunityFigures.PerformanceOf"/>, which applies the 5-contributor
    /// minimum, mapped to its texts.
    /// </summary>
    private static CatalogHabitPerformanceView PerformanceOf(CommunityFigures figures, CatalogHabit habit)
    {
        var performance = figures.PerformanceOf(habit.Id);
        return performance is { Band: { } band, Contributors: { } contributors }
            ? new CatalogHabitPerformanceView(
                habit.Id,
                habit.Definition.Name.Value,
                true,
                band,
                contributors,
                CommunityTexts.BandLabel(band),
                CommunityTexts.Contributors(contributors))
            : new CatalogHabitPerformanceView(
                habit.Id,
                habit.Definition.Name.Value,
                false,
                null,
                null,
                CommunityTexts.InsufficientCommunityData,
                CommunityTexts.FewerThanFive);
    }

    private static ParticipationView NotTakingPart(string? name) => new(false, name, null, null);

    /// <summary>The access checks of FR-002 steps 1 and 2 and FR-005, in order (as <c>GoalService</c> checks them).</summary>
    private async Task<Access> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        // Slice 11 (FR-031): the one read of the acting account comes right after "You are not signed in." and gives the
        // deactivated refusal before the role check. An acting user with no stored account keeps today's results: an
        // administrator "not for administrators", a registered user "You are not signed in.".
        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Anonymous)
        {
            return new Access(default, AccessRefusal.NotSignedIn);
        }

        if (acting.State == ActingAccountState.Deactivated)
        {
            return new Access(default, AccessRefusal.Deactivated);
        }

        if (actingUser.Role != Role.RegisteredUser)
        {
            return new Access(default, AccessRefusal.NotForAdministrators);
        }

        return acting.Account is { } account ? new Access(account.Id, null) : new Access(default, AccessRefusal.NotSignedIn);
    }

    private enum AccessRefusal
    {
        NotSignedIn,
        NotForAdministrators,
        Deactivated,
    }

    private readonly record struct Access(AccountId Owner, AccessRefusal? Refusal);
}
