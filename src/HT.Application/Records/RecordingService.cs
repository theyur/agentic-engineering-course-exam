using System.Diagnostics.CodeAnalysis;
using HT.Application.Accounts;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Records;

namespace HT.Application.Records;

/// <summary>
/// Recording and evaluation for registered users (FR-001 to FR-011, FR-017, FR-018; research R-04). Every use case
/// takes the acting user first and checks in FR-005's order: signed in, not an administrator, the acting user's
/// account, the goal among the acting user's own, then (where they apply) the date, the value, the note and the limit.
/// Every store call passes the acting user's account as the owner and the goal named in the call, so a use case acts
/// only on that user's own records and notes (constitution III). The time is <see cref="TimeProvider.GetUtcNow"/>, read
/// once per call; every state of the call is evaluated at that instant. Results carry texts and views only, and a
/// refusal never carries an input value (HP-006).
/// </summary>
public sealed class RecordingService
{
    /// <summary>
    /// How many days before the current date "what can be recorded now" looks (research R-04): the current week, the
    /// previous week, which is Pending until its Wednesday 00:00, and one day for a gap or overlap (FR-027).
    /// </summary>
    private const int RecordableWindowDays = 9;

    /// <summary>How many notes the recent notes give at most (FR-008).</summary>
    private const int RecentNotesCount = 5;

    private readonly IRecordStore _records;
    private readonly IGoalStore _goals;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;

    public RecordingService(IRecordStore records, IGoalStore goals, IAccountStore accounts, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(goals);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        _records = records;
        _goals = goals;
        _accounts = accounts;
        _clock = clock;
    }

    /// <summary>
    /// Records what happened on <paramref name="date"/> for one of the acting user's goals (FR-001 to FR-007), checking
    /// in contracts/application-api.md's order: access; the date belongs to a commitment or period of the goal
    /// (<see cref="RecordWriteOutcome.NothingScheduled"/>); its day has begun (<see cref="RecordWriteOutcome.DayNotBegun"/>);
    /// slice 7's steps 4a to 4c from the goal's excusals and pauses, read once (<see cref="RecordWriteOutcome.DatePaused"/>,
    /// <see cref="RecordWriteOutcome.WeekPaused"/>, <see cref="RecordWriteOutcome.CommitmentExcused"/>; a store
    /// <see cref="RecordStoreWriteOutcome.Exempt"/> reads them again and gives the matching step); the value for the measurement of the version in effect for the entry (FR-004, FR-015); the note (FR-007); then the
    /// store adds the record, or for a commitment replaces its one record in place, and refuses a period that already has
    /// <see cref="RecordLimits.MaxRecordsPerPeriod"/> records. In the record's transaction, a note with text adds or
    /// replaces the entry's note, an empty one removes it, and none leaves it unchanged (specs/006-note-editing FR-001);
    /// a refusal writes neither. <see cref="RecordWriteOutcome.Recorded"/> carries the record's identifier, the entry after
    /// the write and whether the write was a correction (FR-006).
    /// </summary>
    public async Task<RecordWriteResult> RecordAsync(
        ActingUser actingUser, GoalId goal, DateOnly date, RecordInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(input);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return RecordWriteResult.Deactivated;
            }

            return RecordWriteResult.Refused(WriteOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var stored = access.Goal!;
        var found = stored.Goal;
        if (GoalTimeline.EntryOf(found, date) is not { } entry)
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.NothingScheduled, RecordTexts.NothingScheduled);
        }

        if (!GoalTimeline.HasBegun(found, date, now))
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.DayNotBegun, RecordTexts.DayNotBegun);
        }

        var target = EntryViews.TargetOf(found, entry);
        var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
        if (ExemptRefusal(exemptions, entry, target.ScheduleKindOf, date) is { } exempt)
        {
            return exempt;
        }

        if (!RecordValue.TryCreate(target.Measurement, input.Answer, input.Amount, out var value, out var problem))
        {
            return ValueRefused(problem);
        }

        if (!TryNoteWriteOf(input.Note, out var note))
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.NoteTooLong, RecordTexts.NoteTooLong);
        }

        var write = await _records.AddAsync(
            access.Owner,
            goal,
            SpanOf(entry),
            target.ScheduleKindOf == GoalScheduleKind.CommitmentBased,
            date,
            value,
            note,
            RecordLimits.MaxRecordsPerPeriod,
            cancellationToken).ConfigureAwait(false);
        switch (write.Outcome)
        {
            case RecordStoreWriteOutcome.Written:
                var view = EntryViews.Of(stored, entry, write.Entry!.Records, write.Entry.Note, exemptions, now);
                return RecordWriteResult.Recorded(write.RecordId!.Value, view, view.IsCorrection);
            case RecordStoreWriteOutcome.LimitReached:
                return RecordWriteResult.Refused(RecordWriteOutcome.RecordLimitReached, RecordTexts.RecordLimitReached);
            case RecordStoreWriteOutcome.Exempt:
                // An excusal or a pause was added between the checks above and the write (research R-04, R-06).
                var again = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
                return ExemptRefusal(again, entry, target.ScheduleKindOf, date) ?? ExemptFallback(target.ScheduleKindOf);
            case RecordStoreWriteOutcome.GoalNotFound:
                // The goal was removed between the lookup and the write.
                return RecordWriteResult.Refused(RecordWriteOutcome.NotFound, GoalTexts.NotFound);
            default:
                throw new InvalidOperationException("The record store gave an outcome that adding a record does not have.");
        }
    }

    /// <summary>
    /// Changes the value of one record of one of the acting user's goals (FR-003 to FR-007), at any time, also after the
    /// entry is final (US3), checking in contracts/application-api.md's order: access; the record among that goal's
    /// records (<see cref="RecordWriteOutcome.RecordNotFound"/> for a record of another goal, of another account or of
    /// nothing); the record's date in an entry of one of the goal's attempts (slice 8 FR-009, FR-014, plan "Spec
    /// discrepancies" 4: a record kept outside every attempt gives <see cref="RecordWriteOutcome.NothingScheduled"/> and
    /// nothing changes); the value for the measurement of the version in effect for the record's entry (FR-004, FR-015);
    /// then the note (FR-007). The record's date never changes (FR-003). The record keeps its
    /// identifier, date and place in the stored order. In the record's transaction, a note with text adds or replaces
    /// the entry's note, an empty one removes it, and none leaves it unchanged (specs/006-note-editing FR-001); a
    /// refusal writes neither. <see cref="RecordWriteOutcome.Changed"/> carries the record's identifier, the entry after the write
    /// and whether the change was a correction (FR-006).
    /// </summary>
    public async Task<RecordWriteResult> ChangeRecordAsync(
        ActingUser actingUser, GoalId goal, RecordId record, RecordInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(input);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return RecordWriteResult.Deactivated;
            }

            return RecordWriteResult.Refused(WriteOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var stored = access.Goal!;
        var found = stored.Goal;
        if (await _records.FindRecordDateAsync(access.Owner, goal, record, cancellationToken).ConfigureAwait(false) is not { } date)
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.RecordNotFound, RecordTexts.RecordNotFound);
        }

        if (GoalTimeline.EntryOf(found, date) is not { } entry)
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.NothingScheduled, RecordTexts.NothingScheduled);
        }

        var target = EntryViews.TargetOf(found, entry);
        if (!RecordValue.TryCreate(target.Measurement, input.Answer, input.Amount, out var value, out var problem))
        {
            return ValueRefused(problem);
        }

        if (!TryNoteWriteOf(input.Note, out var note))
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.NoteTooLong, RecordTexts.NoteTooLong);
        }

        var write = await _records.ChangeAsync(access.Owner, goal, record, SpanOf(entry), value, note, cancellationToken)
            .ConfigureAwait(false);
        switch (write.Outcome)
        {
            case RecordStoreWriteOutcome.Written:
                var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
                var view = EntryViews.Of(stored, entry, write.Entry!.Records, write.Entry.Note, exemptions, now);
                return RecordWriteResult.Changed(write.RecordId!.Value, view, view.IsCorrection);
            case RecordStoreWriteOutcome.RecordNotFound:
                // The record was deleted between the lookup and the write.
                return RecordWriteResult.Refused(RecordWriteOutcome.RecordNotFound, RecordTexts.RecordNotFound);
            case RecordStoreWriteOutcome.GoalNotFound:
                // The goal was removed between the lookup and the write.
                return RecordWriteResult.Refused(RecordWriteOutcome.NotFound, GoalTexts.NotFound);
            default:
                throw new InvalidOperationException("The record store gave an outcome that changing a record does not have.");
        }
    }

    /// <summary>
    /// Deletes one record of one of the acting user's goals (FR-003, FR-006), at any time, also after the entry is final
    /// (US3-AS3), checking in contracts/application-api.md's order: access, then the record among that goal's records
    /// (<see cref="RecordWriteOutcome.RecordNotFound"/>), then (slice 8 FR-009, FR-014) the record's date in an entry of
    /// one of the goal's attempts (<see cref="RecordWriteOutcome.NothingScheduled"/> for a record kept outside every
    /// attempt, which stays stored); nothing after that. Deleting the only record of a final
    /// entry makes it Missed. <see cref="RecordWriteOutcome.Deleted"/> carries the entry after the write and whether the
    /// deletion was a correction (FR-006): deleting the only record of a Due or Pending entry is not one.
    /// </summary>
    public async Task<RecordWriteResult> DeleteRecordAsync(ActingUser actingUser, GoalId goal, RecordId record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return RecordWriteResult.Deactivated;
            }

            return RecordWriteResult.Refused(WriteOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var stored = access.Goal!;
        if (await _records.FindRecordDateAsync(access.Owner, goal, record, cancellationToken).ConfigureAwait(false) is not { } date)
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.RecordNotFound, RecordTexts.RecordNotFound);
        }

        if (GoalTimeline.EntryOf(stored.Goal, date) is not { } entry)
        {
            return RecordWriteResult.Refused(RecordWriteOutcome.NothingScheduled, RecordTexts.NothingScheduled);
        }

        var write = await _records.DeleteAsync(access.Owner, goal, record, SpanOf(entry), cancellationToken).ConfigureAwait(false);
        switch (write.Outcome)
        {
            case RecordStoreWriteOutcome.Written:
                var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
                var view = EntryViews.Of(stored, entry, write.Entry!.Records, write.Entry.Note, exemptions, now);
                return RecordWriteResult.Deleted(view, view.IsCorrection);
            case RecordStoreWriteOutcome.RecordNotFound:
                // The record was deleted between the lookup and the write.
                return RecordWriteResult.Refused(RecordWriteOutcome.RecordNotFound, RecordTexts.RecordNotFound);
            case RecordStoreWriteOutcome.GoalNotFound:
                // The goal was removed between the lookup and the write.
                return RecordWriteResult.Refused(RecordWriteOutcome.NotFound, GoalTexts.NotFound);
            default:
                throw new InvalidOperationException("The record store gave an outcome that deleting a record does not have.");
        }
    }

    /// <summary>
    /// Saves the note of the entry of <paramref name="date"/> on its own, for one of the acting user's goals (FR-007),
    /// checking in contracts/application-api.md's order: access; the date belongs to a commitment or period of the goal
    /// (<see cref="NoteSaveOutcome.NothingScheduled"/>); its day has begun (<see cref="NoteSaveOutcome.DayNotBegun"/>);
    /// then the note (<see cref="NoteSaveOutcome.NoteTooLong"/>). Any begun date of a week names that week. A note with
    /// text adds or replaces the entry's note, and one that is empty after trimming removes it, whatever the entry's
    /// state, final included. The note never changes the state. <see cref="NoteSaveOutcome.Saved"/> carries the entry
    /// after the write.
    /// </summary>
    public async Task<NoteSaveResult> SaveNoteAsync(
        ActingUser actingUser, GoalId goal, DateOnly date, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return NoteSaveResult.Deactivated;
            }

            return NoteSaveResult.Refused(NoteOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var stored = access.Goal!;
        var found = stored.Goal;
        if (GoalTimeline.EntryOf(found, date) is not { } entry)
        {
            return NoteSaveResult.Refused(NoteSaveOutcome.NothingScheduled, RecordTexts.NothingScheduled);
        }

        if (!GoalTimeline.HasBegun(found, date, now))
        {
            return NoteSaveResult.Refused(NoteSaveOutcome.DayNotBegun, RecordTexts.DayNotBegun);
        }

        if (!NoteText.TryCreate(note, out var text, out _))
        {
            return NoteSaveResult.Refused(NoteSaveOutcome.NoteTooLong, RecordTexts.NoteTooLong);
        }

        var write = await _records.SaveNoteAsync(access.Owner, goal, SpanOf(entry), text, cancellationToken).ConfigureAwait(false);
        switch (write.Outcome)
        {
            case RecordStoreWriteOutcome.Written:
                var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
                return NoteSaveResult.Saved(EntryViews.Of(stored, entry, write.Entry!.Records, write.Entry.Note, exemptions, now));
            case RecordStoreWriteOutcome.GoalNotFound:
                // The goal was removed between the lookup and the write.
                return NoteSaveResult.Refused(NoteSaveOutcome.NotFound, GoalTexts.NotFound);
            default:
                throw new InvalidOperationException("The record store gave an outcome that saving a note does not have.");
        }
    }

    /// <summary>
    /// The recent notes of one of the acting user's goals (FR-008; research R-04): the notes of the
    /// <see cref="RecentNotesCount"/> entries with the latest first dates (a per-week period: its Monday), newest first,
    /// each with its entry's first and last date, the note and the entry's state at the supplied time. The store gives the
    /// latest note keys; then one read per key, over that entry's dates only, gives its records and note, so the call
    /// makes at most 6 store reads and none spans the dates between two notes. A note removed between the two reads is
    /// left out.
    /// <para>
    /// Slice 8 (FR-016, FR-027, research R-07): only the notes inside the latest attempt's entries, read through the
    /// bounded <see cref="IRecordStore.ReadRecentNoteKeysAsync(AccountId, GoalId, DateOnly, DateOnly?, int, CancellationToken)"/>
    /// from its first entry's first date and, once it is ended, through its last entry's last date. A latest attempt
    /// with no date gives no note and reads nothing. A key with no entry is skipped. An ending note is never a note.
    /// </para>
    /// </summary>
    public async Task<RecentNotesResult> GetRecentNotesAsync(ActingUser actingUser, GoalId goal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return RecentNotesResult.Deactivated;
            }

            return RecentNotesResult.Refused(RecentNotesOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var found = access.Goal!;
        var bounds = AttemptEntries.BoundsOf(found.Goal, found.Goal.Attempt.Number);
        if (bounds.Count == 0)
        {
            return RecentNotesResult.Found([]);
        }

        DateOnly? through = found.Goal.IsEnded ? bounds[^1].LastDate : null;
        var keys = await _records.ReadRecentNoteKeysAsync(access.Owner, goal, bounds[0].FirstDate, through, RecentNotesCount, cancellationToken)
            .ConfigureAwait(false);
        var notes = new List<RecentNote>(keys.Count);
        var exemptions = keys.Count == 0
            ? GoalExemptions.None
            : await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
        foreach (var key in keys)
        {
            if (GoalTimeline.EntryOf(found.Goal, key) is not { } entry)
            {
                continue;
            }

            var stored = await _records.ReadAsync(access.Owner, goal, entry.FirstDate, entry.LastDate, cancellationToken)
                .ConfigureAwait(false);
            if (stored.Notes.GetValueOrDefault(entry.Key) is not { } note)
            {
                continue;
            }

            var view = EntryViews.Of(found, entry, EntryViews.RecordsIn(stored, entry), note, exemptions, now);
            notes.Add(new RecentNote { FirstDate = view.FirstDate, LastDate = view.LastDate, Note = note.Value, State = view.State });
        }

        return RecentNotesResult.Found(notes);
    }

    /// <summary>
    /// The history of one of the acting user's goals from <paramref name="first"/> to <paramref name="last"/>, both
    /// included (FR-009, FR-010, FR-014; research R-07): every commitment or period of the goal's evaluation calendar in
    /// the range, in date order, each as <see cref="EntryViews.Of"/> gives it at the supplied time. The range is checked after the
    /// goal (FR-018): 1 to 366 days, otherwise <see cref="HistoryOutcome.RangeOutOfBounds"/>. A per-week period that
    /// overlaps the range is given whole, with all its records, also those dated outside the range, so one store read
    /// covers the first entry's first date to the last entry's last date. A range with no entry (unscheduled days only,
    /// days before the start date, or a per-week goal's days before its first week) gives no entries, and then no
    /// record is read. <see cref="GoalHistory.CurrentDate"/> is the goal's current date at the supplied time.
    /// <para>
    /// Slice 8 (FR-016, research R-07): only the latest attempt's entries within the range, each with its own settings;
    /// the goal-level settings are the latest attempt's settings in effect
    /// (<see cref="GoalTimeline.VersionInEffect(Goal, DateTimeOffset)"/>).
    /// </para>
    /// </summary>
    public async Task<HistoryResult> GetHistoryAsync(
        ActingUser actingUser, GoalId goal, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return HistoryResult.Deactivated;
            }

            return HistoryResult.Refused(HistoryOutcomeOf(refusal), access.Message!);
        }

        var found = access.Goal!;
        if (!GoalTimeline.TryEntries(found.Goal, first, last, out var inRange))
        {
            return HistoryResult.Refused(HistoryOutcome.RangeOutOfBounds, GoalTexts.RangeOutOfBounds);
        }

        var now = _clock.GetUtcNow();
        var current = GoalTimeline.CurrentDate(found.Goal, now);
        var version = GoalTimeline.VersionInEffect(found.Goal, now);
        var entries = LatestAttemptOnly(found.Goal, inRange);
        if (entries.Count == 0)
        {
            return HistoryResult.Found(EntryViews.HistoryOf(found.Goal, version, current, [], now));
        }

        var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
        var stored = await _records.ReadAsync(access.Owner, goal, entries[0].FirstDate, entries[^1].LastDate, cancellationToken)
            .ConfigureAwait(false);
        var views = entries
            .Select(entry => EntryViews.Of(found, entry, EntryViews.RecordsIn(stored, entry), stored.Notes.GetValueOrDefault(entry.Key), exemptions, now))
            .ToList();
        return HistoryResult.Found(EntryViews.HistoryOf(found.Goal, version, current, views, now));
    }

    /// <summary>
    /// What can be recorded now for one of the acting user's goals (FR-011, research R-04): the entries of the goal's
    /// calendar from 9 days before its current date to the current date that are Due or Pending at the supplied time,
    /// newest first by first date, each as the history gives it. A goal with no current date, or with no entry in that
    /// window (a per-week goal before its first week), has none, and then no record is read.
    /// <see cref="GoalHistory.CurrentDate"/> is the goal's current date at the supplied time.
    /// <para>
    /// Slice 8 (FR-016, research R-07): the window's entries of the latest attempt that are Due or Pending, plus the
    /// Pending entries of earlier ended attempts whose grace period is open (the overview's <c>EarlierPending</c>), each
    /// with its attempt's number, name and settings, from one record read over the range they span. The goal-level
    /// settings are the latest attempt's settings in effect.
    /// </para>
    /// </summary>
    public async Task<RecordableResult> GetRecordableAsync(ActingUser actingUser, GoalId goal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await CheckAccessAsync(actingUser, goal, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            if (refusal == AccessRefusal.Deactivated)
            {
                return RecordableResult.Deactivated;
            }

            return RecordableResult.Refused(RecordableOutcomeOf(refusal), access.Message!);
        }

        var now = _clock.GetUtcNow();
        var found = access.Goal!;
        var version = GoalTimeline.VersionInEffect(found.Goal, now);
        if (GoalTimeline.CurrentDate(found.Goal, now) is not { } current)
        {
            return RecordableResult.Found(EntryViews.HistoryOf(found.Goal, version, null, [], now));
        }

        var entries = GoalTimeline.TryEntries(found.Goal, current.AddDays(-RecordableWindowDays), current, out var window)
            ? LatestAttemptOnly(found.Goal, window)
            : [];
        var earlier = AttemptEntries.EarlierOpenOf(found.Goal, now);
        if (entries.Count == 0 && earlier.Count == 0)
        {
            return RecordableResult.Found(EntryViews.HistoryOf(found.Goal, version, current, [], now));
        }

        var exemptions = await _records.ReadExemptionsAsync(access.Owner, goal, cancellationToken).ConfigureAwait(false);
        var stored = await _records.ReadAsync(
                access.Owner,
                goal,
                earlier.Count > 0 ? earlier[0].Entry.FirstDate : entries[0].FirstDate,
                entries.Count > 0 ? entries[^1].LastDate : earlier[^1].Entry.LastDate,
                cancellationToken)
            .ConfigureAwait(false);
        var earlierPending = earlier
            .Select(open => EntryViews.Of(found, open.Entry, EntryViews.RecordsIn(stored, open.Entry), stored.Notes.GetValueOrDefault(open.Entry.Key), exemptions, now))
            .Where(view => view.State == EvaluationState.Pending);
        var recordable = entries
            .Select(entry => EntryViews.Of(found, entry, EntryViews.RecordsIn(stored, entry), stored.Notes.GetValueOrDefault(entry.Key), exemptions, now))
            .Where(view => view.State is EvaluationState.Due or EvaluationState.Pending)
            .Concat(earlierPending)
            .OrderByDescending(view => view.FirstDate)
            .ToList();
        return RecordableResult.Found(EntryViews.HistoryOf(found.Goal, version, current, recordable, now));
    }

    /// <summary>
    /// FR-005 steps 1 to 3: not signed in, an administrator, an account that is not stored (deleted after sign-in, or a
    /// stale cookie, which also gives "You are not signed in." and reveals nothing), then the goal through the
    /// owner-scoped <see cref="IGoalStore.FindAsync"/>, so another account's goal and no goal look the same (FR-017).
    /// </summary>
    private async Task<Access> CheckAccessAsync(ActingUser actingUser, GoalId goal, CancellationToken cancellationToken)
    {
        if (actingUser.AccountId is not { } owner)
        {
            return Access.Refused(AccessRefusal.NotSignedIn, AccountTexts.NotSignedIn);
        }

        // Slice 11 (FR-031, research R-03): the one read of the acting account, right after "You are not signed in.";
        // a deactivated account is refused before the role check. An acting user with no stored account keeps today's
        // results (FR-042).
        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return Access.Refused(AccessRefusal.Deactivated, AccountTexts.Deactivated);
        }

        if (actingUser.Role != Role.RegisteredUser)
        {
            return Access.Refused(AccessRefusal.NotForAdministrators, GoalTexts.NotForAdministrators);
        }

        if (acting.Account is null)
        {
            return Access.Refused(AccessRefusal.NotSignedIn, AccountTexts.NotSignedIn);
        }

        return await _goals.FindAsync(owner, goal, cancellationToken).ConfigureAwait(false) is { } stored
            ? new Access(owner, stored, null, null)
            : Access.Refused(AccessRefusal.NotFound, GoalTexts.NotFound);
    }

    /// <summary>
    /// The entries of <paramref name="entries"/> that belong to the goal's latest attempt (slice 8 FR-016): those from its
    /// timing date on, since every earlier attempt ends before the latest one starts.
    /// </summary>
    private static List<CalendarEntry> LatestAttemptOnly(Goal goal, IReadOnlyList<CalendarEntry> entries)
    {
        var timing = AttemptEntries.TimingDateOf(goal, goal.Attempt.Number);
        return entries.Where(entry => entry.FirstDate >= timing).ToList();
    }

    /// <summary>
    /// What a record's write does to its entry's note (specs/006-note-editing FR-001, D-1; research R-02): null keeps
    /// the note, and <see cref="NoteText.TryCreate"/> is not called; a text empty after trimming removes it; any other
    /// text, trimmed, replaces it. False, with nothing to write, for more than 500 characters after trimming.
    /// </summary>
    private static bool TryNoteWriteOf(string? input, [NotNullWhen(true)] out NoteWrite? write)
    {
        if (input is null)
        {
            write = NoteWrite.Keep;
            return true;
        }

        if (!NoteText.TryCreate(input, out var text, out _))
        {
            write = null;
            return false;
        }

        write = text is null ? NoteWrite.Remove : NoteWrite.Replace(text);
        return true;
    }

    /// <summary>
    /// Slice 7 FR-005 steps 4a to 4c, in that order, for recording on <paramref name="date"/> of <paramref name="entry"/>:
    /// a date in a pause (4a), a date of a Paused week that is not itself in a pause (4b), an excused commitment (4c); null
    /// when the entry has no exemption. A date that is both excused and paused gives 4a, as the pause wins (FR-007).
    /// </summary>
    private static RecordWriteResult? ExemptRefusal(GoalExemptions exemptions, CalendarEntry entry, GoalScheduleKind kind, DateOnly date) =>
        exemptions.ExemptionOf(entry, kind) switch
        {
            EvaluationState.Paused when exemptions.IsPaused(date) =>
                RecordWriteResult.Refused(RecordWriteOutcome.DatePaused, PauseTexts.DatePaused),
            EvaluationState.Paused => RecordWriteResult.Refused(RecordWriteOutcome.WeekPaused, PauseTexts.WeekPaused),
            EvaluationState.Excused => RecordWriteResult.Refused(RecordWriteOutcome.CommitmentExcused, ExcusalTexts.CommitmentExcused),
            _ => null,
        };

    /// <summary>
    /// The refusal for a store <see cref="RecordStoreWriteOutcome.Exempt"/> whose exemption is gone again at the second
    /// read (a concurrent excusal or pause, then its removal): the excusal's step (4c) for a commitment, the pause's (4a)
    /// otherwise, since only a commitment can be excused. Nothing was written either way.
    /// </summary>
    private static RecordWriteResult ExemptFallback(GoalScheduleKind kind) =>
        kind == GoalScheduleKind.CommitmentBased
            ? RecordWriteResult.Refused(RecordWriteOutcome.CommitmentExcused, ExcusalTexts.CommitmentExcused)
            : RecordWriteResult.Refused(RecordWriteOutcome.DatePaused, PauseTexts.DatePaused);

    /// <summary>The entry as the record store sees it: its note key and its first and last date (research R-05).</summary>
    private static EntrySpan SpanOf(CalendarEntry entry) => new(entry.Key, entry.FirstDate, entry.LastDate);

    private static RecordWriteResult ValueRefused(RecordProblem problem) => problem switch
    {
        RecordProblem.AnswerMissing => RecordWriteResult.Refused(RecordWriteOutcome.AnswerMissing, RecordTexts.AnswerMissing),
        RecordProblem.CountOutOfRange => RecordWriteResult.Refused(RecordWriteOutcome.CountOutOfRange, RecordTexts.CountOutOfRange),
        RecordProblem.DurationOutOfRange => RecordWriteResult.Refused(RecordWriteOutcome.DurationOutOfRange, RecordTexts.DurationOutOfRange),
        _ => throw new ArgumentOutOfRangeException(nameof(problem), "Not a value refusal."),
    };

    private static RecordWriteOutcome WriteOutcomeOf(AccessRefusal refusal) => refusal switch
    {
        AccessRefusal.NotSignedIn => RecordWriteOutcome.NotSignedIn,
        AccessRefusal.NotForAdministrators => RecordWriteOutcome.NotForAdministrators,
        _ => RecordWriteOutcome.NotFound,
    };

    private static HistoryOutcome HistoryOutcomeOf(AccessRefusal refusal) => refusal switch
    {
        AccessRefusal.NotSignedIn => HistoryOutcome.NotSignedIn,
        AccessRefusal.NotForAdministrators => HistoryOutcome.NotForAdministrators,
        _ => HistoryOutcome.NotFound,
    };

    private static NoteSaveOutcome NoteOutcomeOf(AccessRefusal refusal) => refusal switch
    {
        AccessRefusal.NotSignedIn => NoteSaveOutcome.NotSignedIn,
        AccessRefusal.NotForAdministrators => NoteSaveOutcome.NotForAdministrators,
        _ => NoteSaveOutcome.NotFound,
    };

    private static RecentNotesOutcome RecentNotesOutcomeOf(AccessRefusal refusal) => refusal switch
    {
        AccessRefusal.NotSignedIn => RecentNotesOutcome.NotSignedIn,
        AccessRefusal.NotForAdministrators => RecentNotesOutcome.NotForAdministrators,
        _ => RecentNotesOutcome.NotFound,
    };

    private static RecordableOutcome RecordableOutcomeOf(AccessRefusal refusal) => refusal switch
    {
        AccessRefusal.NotSignedIn => RecordableOutcome.NotSignedIn,
        AccessRefusal.NotForAdministrators => RecordableOutcome.NotForAdministrators,
        _ => RecordableOutcome.NotFound,
    };

    private enum AccessRefusal
    {
        NotSignedIn,
        NotForAdministrators,
        NotFound,
        Deactivated,
    }

    /// <summary>The acting user's account and goal, or why the use case refuses before anything else is looked at.</summary>
    private sealed record Access(AccountId Owner, StoredGoal? Goal, AccessRefusal? Refusal, string? Message)
    {
        public static Access Refused(AccessRefusal refusal, string message) => new(default, null, refusal, message);
    }
}
