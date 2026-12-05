using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Time;

namespace HT.Application.Feedback;

/// <summary>
/// The administrator's feedback review (FR-010 to FR-015; research R-07, R-08, R-11; ADR 0033). Every member checks, in
/// FR-015's order, a signed-in acting user with a stored account, an active acting account, then the stored administrator
/// role, before any feedback store call; the acting account comes from one read of its own identifier
/// (<see cref="ActingAccountCheck"/>), whose stored zone gives the dates of sending. The members that take a
/// <see cref="FeedbackId"/> then read the item (<see cref="FeedbackTexts.NotFound"/>) before their own checks; the list
/// and the Open count take none (plan "Spec discrepancies" 1). No member takes an account identifier, and no view carries
/// a value of the sender but the email. Logs nothing (HP-010).
/// </summary>
public sealed class FeedbackReviewService
{
    private readonly IFeedbackStore _feedback;
    private readonly IAccountStore _accounts;
    private readonly InstallationTimeZone _defaultZone;

    public FeedbackReviewService(IFeedbackStore feedback, IAccountStore accounts, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(feedback);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _feedback = feedback;
        _accounts = accounts;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// The feedback items in <paramref name="filter"/> (FR-010, FR-011; <see cref="FeedbackFilter.Open"/> is the caller's
    /// default), newest first as the store gives them (time of sending, then identifier, both descending), those matching
    /// <paramref name="search"/>: trimmed, ignoring case, contained in the message, the topic's text or the sender email; a
    /// search of only spaces is ignored. Each item's date and time of sending are in the acting administrator's zone.
    /// </summary>
    public async Task<FeedbackListResult> ListAsync(
        ActingUser actingUser, FeedbackFilter filter, string? search, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, zone) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return FeedbackListResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => FeedbackListOutcome.NotSignedIn,
                    Access.Deactivated => FeedbackListOutcome.Deactivated,
                    _ => FeedbackListOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        var rows = await _feedback.ListAsync(filter, cancellationToken).ConfigureAwait(false);
        var text = search?.Trim();
        return FeedbackListResult.Found(rows
            .Where(r => string.IsNullOrEmpty(text) || Matches(r, text))
            .Select(r => Item(r, zone))
            .ToList());
    }

    /// <summary>One feedback item with its internal note (FR-011, FR-013): after the access checks, an unknown item.</summary>
    public async Task<FeedbackReadResult> GetAsync(ActingUser actingUser, FeedbackId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, zone) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return FeedbackReadResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => FeedbackReadOutcome.NotSignedIn,
                    Access.Deactivated => FeedbackReadOutcome.Deactivated,
                    _ => FeedbackReadOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        var row = await _feedback.FindAsync(id, cancellationToken).ConfigureAwait(false);
        return row is null
            ? FeedbackReadResult.Refused(FeedbackReadOutcome.NotFound, FeedbackTexts.NotFound)
            : FeedbackReadResult.Found(Details(row, zone));
    }

    /// <summary>
    /// Marks an Open item resolved (FR-012): after the access checks, an unknown item, then an already Resolved item; a
    /// lost race maps through the store's outcome to the same refusals.
    /// </summary>
    public async Task<FeedbackStateResult> ResolveAsync(ActingUser actingUser, FeedbackId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return StateRefused(refused);
        }

        var row = await _feedback.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (row?.State is not { } state)
        {
            return NotFoundState();
        }

        if (state == FeedbackState.Resolved)
        {
            return AlreadyResolved();
        }

        var changed = await _feedback.TryResolveAsync(id, cancellationToken).ConfigureAwait(false);
        return MapChange(changed, FeedbackStateResult.Of(FeedbackStateOutcome.Resolved, FeedbackTexts.Resolved));
    }

    /// <summary>
    /// Reopens a Resolved item (FR-012): after the access checks, an unknown item, then an already Open item; a lost race
    /// maps through the store's outcome to the same refusals.
    /// </summary>
    public async Task<FeedbackStateResult> ReopenAsync(ActingUser actingUser, FeedbackId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return StateRefused(refused);
        }

        var row = await _feedback.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (row?.State is not { } state)
        {
            return NotFoundState();
        }

        if (state == FeedbackState.Open)
        {
            return AlreadyOpen();
        }

        var changed = await _feedback.TryReopenAsync(id, cancellationToken).ConfigureAwait(false);
        return MapChange(changed, FeedbackStateResult.Of(FeedbackStateOutcome.Reopened, FeedbackTexts.Reopened));
    }

    /// <summary>
    /// Saves the internal note (FR-013): after the access checks, an unknown item (so it wins over a long note), then a note
    /// of more than 500 characters after trimming; an empty note removes it. An item gone between the read and the write
    /// gives the unknown item's refusal.
    /// </summary>
    public async Task<FeedbackNoteResult> SaveNoteAsync(
        ActingUser actingUser, FeedbackId id, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return FeedbackNoteResult.Of(
                refused switch
                {
                    Access.NotSignedIn => FeedbackNoteOutcome.NotSignedIn,
                    Access.Deactivated => FeedbackNoteOutcome.Deactivated,
                    _ => FeedbackNoteOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        if (await _feedback.FindAsync(id, cancellationToken).ConfigureAwait(false) is null)
        {
            return NotFoundNote();
        }

        if (!InternalNote.TryCreate(note, out var checkedNote, out _))
        {
            return FeedbackNoteResult.Of(FeedbackNoteOutcome.NoteTooLong, FeedbackTexts.NoteTooLong);
        }

        var saved = await _feedback.TrySaveNoteAsync(id, checkedNote, cancellationToken).ConfigureAwait(false);
        return saved ? FeedbackNoteResult.Of(FeedbackNoteOutcome.Saved, FeedbackTexts.NoteSaved) : NotFoundNote();
    }

    /// <summary>The number of Open items of the whole database (FR-014, HP-002), after the access checks.</summary>
    public async Task<FeedbackCountResult> CountOpenAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return FeedbackCountResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => FeedbackCountOutcome.NotSignedIn,
                    Access.Deactivated => FeedbackCountOutcome.Deactivated,
                    _ => FeedbackCountOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        return FeedbackCountResult.Found(await _feedback.CountOpenAsync(cancellationToken).ConfigureAwait(false));
    }

    private enum Access
    {
        NotSignedIn,
        Deactivated,
        NotAdministrator,
    }

    /// <summary>
    /// FR-015 steps 1 to 3 from one read of the acting user's own account: no account identifier or no stored account is
    /// not signed in, a deactivated account is refused, and the stored role must be Administrator. Gives the acting
    /// administrator's zone (its stored zone, else the installation's default) when every check passes; the default value otherwise.
    /// </summary>
    private async Task<(Access? Refusal, NamedTimeZone Zone)> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        return acting.State switch
        {
            ActingAccountState.Active when acting.Account!.Role == Role.Administrator => (null, ZoneOf(acting.Account.StoredTimeZone)),
            ActingAccountState.Active => (Access.NotAdministrator, default),
            ActingAccountState.Deactivated => (Access.Deactivated, default),
            _ => (Access.NotSignedIn, default),
        };
    }

    /// <summary>The access refusal of resolve and reopen.</summary>
    private static FeedbackStateResult StateRefused(Access refused) => FeedbackStateResult.Of(
        refused switch
        {
            Access.NotSignedIn => FeedbackStateOutcome.NotSignedIn,
            Access.Deactivated => FeedbackStateOutcome.Deactivated,
            _ => FeedbackStateOutcome.NotAdministrator,
        },
        MessageOf(refused));

    private static string MessageOf(Access refusal) => refusal switch
    {
        Access.NotSignedIn => AccountTexts.NotSignedIn,
        Access.Deactivated => AccountTexts.Deactivated,
        _ => FeedbackTexts.NotAdministrator,
    };

    /// <summary>The store's outcome of a conditional state change: a lost race gives the same refusals as the first read.</summary>
    private static FeedbackStateResult MapChange(FeedbackStateChangeOutcome changed, FeedbackStateResult success) => changed switch
    {
        FeedbackStateChangeOutcome.Changed => success,
        FeedbackStateChangeOutcome.NotFound => NotFoundState(),
        FeedbackStateChangeOutcome.AlreadyResolved => AlreadyResolved(),
        _ => AlreadyOpen(),
    };

    private static FeedbackStateResult NotFoundState() => FeedbackStateResult.Of(FeedbackStateOutcome.NotFound, FeedbackTexts.NotFound);

    private static FeedbackStateResult AlreadyResolved() =>
        FeedbackStateResult.Of(FeedbackStateOutcome.AlreadyResolved, FeedbackTexts.AlreadyResolved);

    private static FeedbackStateResult AlreadyOpen() => FeedbackStateResult.Of(FeedbackStateOutcome.AlreadyOpen, FeedbackTexts.AlreadyOpen);

    private static FeedbackNoteResult NotFoundNote() => FeedbackNoteResult.Of(FeedbackNoteOutcome.NotFound, FeedbackTexts.NotFound);

    /// <summary>FR-011's search: the message, the topic's text or the sender email.</summary>
    private static bool Matches(FeedbackRecord row, string text) =>
        row.Message.Contains(text, StringComparison.OrdinalIgnoreCase)
        || FeedbackTexts.TopicText(row.Topic).Contains(text, StringComparison.OrdinalIgnoreCase)
        || row.SenderEmail.Value.Contains(text, StringComparison.OrdinalIgnoreCase);

    private static FeedbackItem Item(FeedbackRecord row, NamedTimeZone zone) => new(
        row.Id,
        zone.DateAt(row.SentAt),
        zone.TimeAt(row.SentAt),
        row.SentAt,
        row.Topic,
        FeedbackTexts.TopicText(row.Topic),
        row.SenderEmail.Value,
        row.Message,
        row.State,
        FeedbackTexts.StateText(row.State));

    private static FeedbackDetails Details(FeedbackRecord row, NamedTimeZone zone) => new(
        row.Id,
        zone.DateAt(row.SentAt),
        zone.TimeAt(row.SentAt),
        row.SentAt,
        row.Topic,
        FeedbackTexts.TopicText(row.Topic),
        row.SenderEmail.Value,
        row.Message,
        row.State,
        FeedbackTexts.StateText(row.State),
        row.InternalNote);

    /// <summary>A stored named time zone, or the installation's default for none.</summary>
    private NamedTimeZone ZoneOf(string? storedTimeZone) =>
        NamedTimeZone.TryParse(storedTimeZone, out var zone) ? zone : _defaultZone.Value;
}
