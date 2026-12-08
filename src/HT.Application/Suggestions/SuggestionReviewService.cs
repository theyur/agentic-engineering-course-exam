using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Suggestions;
using HT.Domain.Time;

namespace HT.Application.Suggestions;

/// <summary>
/// The administrator's review of habit suggestions (FR-010, FR-011, FR-016, FR-017; research R-06, R-07, R-11; ADR
/// 0031). Every member checks, in FR-016's order, a signed-in acting user, then (slice 11, FR-031) an account that is not
/// deactivated, then the administrator role, before any other store call. The one read of the acting administrator's
/// own account, and only it, also gives the list and read members its time zone,
/// which gives the views' <c>SentOn</c> and <c>DecidedOn</c> (the stored zone, else the installation's default, as
/// <see cref="ProfileService"/> does); an acting administrator whose account is not stored is not signed in. No member
/// takes an account identifier or reads a sender's account; the sender's one value comes from the store. Logs nothing
/// (HP-013).
/// </summary>
public sealed class SuggestionReviewService
{
    private readonly IHabitSuggestionStore _suggestions;
    private readonly ICatalogHabitStore _catalog;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;
    private readonly InstallationTimeZone _defaultZone;

    public SuggestionReviewService(
        IHabitSuggestionStore suggestions, ICatalogHabitStore catalog, IAccountStore accounts,
        TimeProvider clock, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(suggestions);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _suggestions = suggestions;
        _catalog = catalog;
        _accounts = accounts;
        _clock = clock;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// The queue (FR-010): every waiting habit suggestion, oldest first (by the time sent, then the order stored), with
    /// its copied fields, message, time sent and date sent in the acting administrator's zone, and their number. No
    /// sender in the list.
    /// </summary>
    public async Task<SuggestionQueueResult> ListQueueAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == Access.Deactivated)
            {
                return SuggestionQueueResult.Deactivated;
            }

            return SuggestionQueueResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionQueueOutcome.NotSignedIn : SuggestionQueueOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (ZoneOf(access.Account) is not { } zone)
        {
            return SuggestionQueueResult.Refused(SuggestionQueueOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        var waiting = await _suggestions.ListWaitingAsync(cancellationToken).ConfigureAwait(false);
        return SuggestionQueueResult.Found(waiting
            .Select(r => new SuggestionQueueEntry(
                r.Id, r.Name, r.Description, r.Category, r.Intent, r.Icon, r.Message, r.SentAt, zone.DateAt(r.SentAt)))
            .ToList());
    }

    /// <summary>
    /// One waiting habit suggestion for the review (FR-010, FR-011), with the sender's account name at the read or else
    /// its email (ADR 0031). A decided, deleted or unknown suggestion is <see cref="WaitingSuggestionOutcome.NotWaiting"/>.
    /// </summary>
    public async Task<WaitingSuggestionResult> GetWaitingAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == Access.Deactivated)
            {
                return WaitingSuggestionResult.Deactivated;
            }

            return WaitingSuggestionResult.Refused(
                refusal == Access.NotSignedIn ? WaitingSuggestionOutcome.NotSignedIn : WaitingSuggestionOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (ZoneOf(access.Account) is not { } zone)
        {
            return WaitingSuggestionResult.Refused(WaitingSuggestionOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        if (await _suggestions.FindWaitingAsync(suggestion, cancellationToken).ConfigureAwait(false) is not { } r)
        {
            return WaitingSuggestionResult.Refused(WaitingSuggestionOutcome.NotWaiting, SuggestionTexts.NotWaiting);
        }

        return WaitingSuggestionResult.Found(new WaitingSuggestion(
            r.Id, r.Name, r.Description, r.Category, r.Intent, r.Icon, r.Message, r.SentAt, zone.DateAt(r.SentAt), SenderOf(r)));
    }

    /// <summary>
    /// Approve and publish (FR-012, FR-013): a new independent Published catalog habit from the administrator's
    /// <paramref name="input"/>, with no link to the suggester (FR-014), and the suggestion decided. FR-016's order:
    /// access, a waiting suggestion, the fields, a free name; a lost race in the store maps as those steps.
    /// </summary>
    public Task<SuggestionDecisionResult> ApproveAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input, CancellationToken cancellationToken) =>
        DecideWithHabitAsync(actingUser, suggestion, input, publish: true, cancellationToken);

    /// <summary>
    /// Save as draft (FR-012, FR-013): as <see cref="ApproveAsync"/>, but the new catalog habit is a Draft, not in the
    /// public catalog.
    /// </summary>
    public Task<SuggestionDecisionResult> SaveAsDraftAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input, CancellationToken cancellationToken) =>
        DecideWithHabitAsync(actingUser, suggestion, input, publish: false, cancellationToken);

    /// <summary>
    /// Reject (FR-012): no catalog habit; the optional reason is trimmed, empty means none, at most 500 characters.
    /// FR-016's order: access, a waiting suggestion, the reason; a lost race in the store is not waiting.
    /// </summary>
    public async Task<SuggestionRejectResult> RejectAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == Access.Deactivated)
            {
                return SuggestionRejectResult.Deactivated;
            }

            return SuggestionRejectResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionRejectOutcome.NotSignedIn : SuggestionRejectOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (await _suggestions.FindWaitingAsync(suggestion, cancellationToken).ConfigureAwait(false) is null)
        {
            return SuggestionRejectResult.Refused(SuggestionRejectOutcome.NotWaiting, SuggestionTexts.NotWaiting);
        }

        if (!RejectReason.TryCreate(reason, out var checkedReason, out _))
        {
            return SuggestionRejectResult.Refused(SuggestionRejectOutcome.ReasonTooLong, SuggestionTexts.ReasonTooLong);
        }

        var decided = await _suggestions.TryDecideAsync(
            suggestion, SuggestionDecisionCommand.Reject(checkedReason), _clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);
        return decided.Outcome == DecideOutcome.Decided
            ? SuggestionRejectResult.Rejected
            : SuggestionRejectResult.Refused(SuggestionRejectOutcome.NotWaiting, SuggestionTexts.NotWaiting);
    }

    /// <summary>
    /// The Decided history (FR-017): every decided habit suggestion, latest decision first (by the time decided, then the
    /// order stored, both descending), also those whose custom habit was deleted later, with the fields as sent, the
    /// sender, the message, the dates sent and decided in the acting administrator's zone, the decision with its word
    /// and the rejection's reason.
    /// </summary>
    public async Task<SuggestionHistoryResult> ListHistoryAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == Access.Deactivated)
            {
                return SuggestionHistoryResult.Deactivated;
            }

            return SuggestionHistoryResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionHistoryOutcome.NotSignedIn : SuggestionHistoryOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (ZoneOf(access.Account) is not { } zone)
        {
            return SuggestionHistoryResult.Refused(SuggestionHistoryOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        var decided = await _suggestions.ListDecidedAsync(cancellationToken).ConfigureAwait(false);
        return SuggestionHistoryResult.Found(decided.Select(r => Decided(r, zone)).ToList());
    }

    private async Task<SuggestionDecisionResult> DecideWithHabitAsync(
        ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input, bool publish, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(input);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == Access.Deactivated)
            {
                return SuggestionDecisionResult.Deactivated;
            }

            return SuggestionDecisionResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionDecisionOutcome.NotSignedIn : SuggestionDecisionOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (await _suggestions.FindWaitingAsync(suggestion, cancellationToken).ConfigureAwait(false) is null)
        {
            return NotWaitingDecision();
        }

        if (!CatalogHabitInputCheck.TryCheck(input, out var definition, out var goals, out var problem))
        {
            return SuggestionDecisionResult.Refused(problem!.As<SuggestionDecisionOutcome>(), problem.Message, problem.Position);
        }

        if (await _catalog.NameKeyExistsAsync(definition.Name.Key, null, cancellationToken).ConfigureAwait(false))
        {
            // A rival decision that committed after the waiting read above stores its catalog habit and decides this
            // suggestion together, so the name read can see its name. Reading the suggestion again keeps FR-016's order:
            // no longer waiting is refused as not waiting (HP-010), not as a taken name.
            return await _suggestions.FindWaitingAsync(suggestion, cancellationToken).ConfigureAwait(false) is null
                ? NotWaitingDecision()
                : NameTakenDecision();
        }

        var command = publish
            ? SuggestionDecisionCommand.Publish(definition, goals)
            : SuggestionDecisionCommand.SaveAsDraft(definition, goals);
        var decided = await _suggestions.TryDecideAsync(suggestion, command, _clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);
        return decided.Outcome switch
        {
            DecideOutcome.Decided => Created(decided, publish),
            DecideOutcome.NameTaken => NameTakenDecision(),
            _ => NotWaitingDecision(),
        };
    }

    private static SuggestionDecisionResult NotWaitingDecision() =>
        SuggestionDecisionResult.Refused(SuggestionDecisionOutcome.NotWaiting, SuggestionTexts.NotWaiting);

    private static SuggestionDecisionResult NameTakenDecision() =>
        SuggestionDecisionResult.Refused(SuggestionDecisionOutcome.NameTaken, CatalogTexts.NameTaken);

    private static SuggestionDecisionResult Created(DecideResult decided, bool publish)
    {
        var id = decided.CatalogHabit ?? throw new InvalidOperationException("A stored decision gave no catalog habit.");
        return publish ? SuggestionDecisionResult.Published(id) : SuggestionDecisionResult.SavedAsDraft(id);
    }

    private enum Access
    {
        NotSignedIn,
        NotAdministrator,
        Deactivated,
    }

    /// <summary>
    /// FR-016 steps 1 and 2, before any store call but the acting account's own read. Slice 11 (FR-031, research R-03):
    /// that one read comes right after "You are not signed in." and refuses a deactivated account before the role check;
    /// it also gives the stored account whose zone the list and read members use. An acting administrator with no stored
    /// account passes, as before (FR-042): the decisions go on, the list and read members say "You are not signed in.".
    /// </summary>
    private async Task<Checked> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        if (actingUser.AccountId is null)
        {
            return new Checked(Access.NotSignedIn, null);
        }

        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return new Checked(Access.Deactivated, null);
        }

        return actingUser.Role != Role.Administrator
            ? new Checked(Access.NotAdministrator, null)
            : new Checked(null, acting.Account);
    }

    private static string MessageOf(Access refusal) =>
        refusal == Access.NotSignedIn ? AccountTexts.NotSignedIn : CatalogTexts.NotAdministrator;

    private static DecidedSuggestion Decided(HabitSuggestionRecord r, NamedTimeZone zone)
    {
        var decision = DecisionOf(r.State);
        var decidedAt = r.DecidedAt ?? throw new InvalidOperationException("A decided suggestion has no time decided.");
        return new DecidedSuggestion(
            r.Id, r.Name, r.Description, r.Category, r.Intent, r.Icon, SenderOf(r), r.Message, r.SentAt, zone.DateAt(r.SentAt),
            decision, SuggestionTexts.DecisionText(decision), decidedAt, zone.DateAt(decidedAt), r.Reason);
    }

    private static HabitSuggestionDecision DecisionOf(HabitSuggestionState state) => state switch
    {
        HabitSuggestionState.Published => HabitSuggestionDecision.Published,
        HabitSuggestionState.SavedAsDraft => HabitSuggestionDecision.SavedAsDraft,
        HabitSuggestionState.Rejected => HabitSuggestionDecision.Rejected,
        _ => throw new InvalidOperationException("A suggestion in the history is not decided."),
    };

    private static string SenderOf(HabitSuggestionRecord r) =>
        r.Sender ?? throw new InvalidOperationException("The suggestion's read gave no sender.");

    /// <summary>
    /// The acting administrator's own zone, from the account <see cref="AccessAsync"/> read: the stored named time zone,
    /// or the installation's default for an account that has none stored (research R-11); null when the account is not
    /// stored.
    /// </summary>
    private NamedTimeZone? ZoneOf(Account? account)
    {
        if (account is null)
        {
            return null;
        }

        return NamedTimeZone.TryParse(account.StoredTimeZone, out var zone) ? zone : _defaultZone.Value;
    }

    /// <summary>The refusal of steps 1 and 2 (or the deactivated one), else none and the acting account as stored (null when not stored).</summary>
    private readonly record struct Checked(Access? Refusal, Account? Account);
}
