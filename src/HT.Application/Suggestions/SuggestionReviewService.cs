using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Suggestions;
using HT.Domain.Time;

namespace HT.Application.Suggestions;

/// <summary>
/// The administrator's review of habit suggestions (FR-010, FR-011, FR-016, FR-017; research R-06, R-07, R-11; ADR
/// 0031). Every member checks, in FR-016's order, a signed-in acting user, then the administrator role, before any store
/// call. The list and read members then read the acting administrator's own account, and only it, for its time zone,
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
        if (Refusal(actingUser) is { } refusal)
        {
            return SuggestionQueueResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionQueueOutcome.NotSignedIn : SuggestionQueueOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (await ZoneOfActingAccountAsync(actingUser, cancellationToken).ConfigureAwait(false) is not { } zone)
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
        if (Refusal(actingUser) is { } refusal)
        {
            return WaitingSuggestionResult.Refused(
                refusal == Access.NotSignedIn ? WaitingSuggestionOutcome.NotSignedIn : WaitingSuggestionOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (await ZoneOfActingAccountAsync(actingUser, cancellationToken).ConfigureAwait(false) is not { } zone)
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
    /// The Decided history (FR-017): every decided habit suggestion, latest decision first (by the time decided, then the
    /// order stored, both descending), also those whose custom habit was deleted later, with the fields as sent, the
    /// sender, the message, the dates sent and decided in the acting administrator's zone, the decision with its word
    /// and the rejection's reason.
    /// </summary>
    public async Task<SuggestionHistoryResult> ListHistoryAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        if (Refusal(actingUser) is { } refusal)
        {
            return SuggestionHistoryResult.Refused(
                refusal == Access.NotSignedIn ? SuggestionHistoryOutcome.NotSignedIn : SuggestionHistoryOutcome.NotAdministrator,
                MessageOf(refusal));
        }

        if (await ZoneOfActingAccountAsync(actingUser, cancellationToken).ConfigureAwait(false) is not { } zone)
        {
            return SuggestionHistoryResult.Refused(SuggestionHistoryOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        var decided = await _suggestions.ListDecidedAsync(cancellationToken).ConfigureAwait(false);
        return SuggestionHistoryResult.Found(decided.Select(r => Decided(r, zone)).ToList());
    }

    private enum Access
    {
        NotSignedIn,
        NotAdministrator,
    }

    /// <summary>FR-016 steps 1 and 2, before any store call.</summary>
    private static Access? Refusal(ActingUser actingUser) =>
        actingUser.AccountId is null ? Access.NotSignedIn
        : actingUser.Role != Role.Administrator ? Access.NotAdministrator
        : null;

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
    /// The acting administrator's own zone: the stored named time zone, or the installation's default for an account that
    /// has none stored (research R-11); null when the account is not stored.
    /// </summary>
    private async Task<NamedTimeZone?> ZoneOfActingAccountAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindByIdAsync(actingUser.AccountId!.Value, cancellationToken).ConfigureAwait(false);
        if (account is null)
        {
            return null;
        }

        return NamedTimeZone.TryParse(account.StoredTimeZone, out var zone) ? zone : _defaultZone.Value;
    }
}
