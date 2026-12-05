using System.Data.Common;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Feedback;

/// <summary>
/// The feedback store (slice 11 research R-07; ADR 0033). The list is one no-tracking statement over <c>Feedback</c>
/// joined to <c>AspNetUsers</c> for the sender's email only, newest first by time of sending, then by identifier; no
/// sender identifier leaves the store, and no member reads by sender (FR-004). Resolve and reopen are one conditional
/// <c>UPDATE</c> each, so a race is settled by the <c>WHERE</c>; zero rows read the item again for the outcome. Saving the
/// note is one <c>UPDATE</c> by identifier. Logs nothing; every database fault becomes an exception that names the SQL
/// error number only, with no inner exception and no value (HP-010).
/// </summary>
internal sealed class FeedbackStore : IFeedbackStore
{
    private const string ReadFailed = "Reading feedback failed";
    private const string SaveFailed = "Saving feedback failed";

    private readonly HtDbContext _db;

    public FeedbackStore(HtDbContext db) => _db = db;

    public Task AddAsync(AccountId sender, FeedbackTopic topic, FeedbackMessage message, DateTimeOffset sentAt, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            _db.Feedback.Add(new FeedbackRow
            {
                Id = Guid.NewGuid(),
                SenderId = sender.Value,
                Topic = topic,
                Message = message.Value,
                SentAt = sentAt,
                IsResolved = false,
                InternalNote = null,
            });
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _db.ChangeTracker.Clear();
            return true;
        }, SaveFailed);

    public Task<IReadOnlyList<FeedbackRecord>> ListAsync(FeedbackFilter filter, CancellationToken cancellationToken) =>
        RunAsync<IReadOnlyList<FeedbackRecord>>(async () =>
        {
            var items = _db.Feedback.AsNoTracking();
            items = filter switch
            {
                FeedbackFilter.Open => items.Where(f => !f.IsResolved),
                FeedbackFilter.Resolved => items.Where(f => f.IsResolved),
                FeedbackFilter.All => items,
                _ => throw new ArgumentOutOfRangeException(nameof(filter), "The feedback filter is not defined."),
            };

            var rows = await Records(items)
                .OrderByDescending(r => r.SentAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return rows.Select(ToRecord).ToList();
        }, ReadFailed);

    public Task<FeedbackRecord?> FindAsync(FeedbackId id, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var key = id.Value;
            var row = await Records(_db.Feedback.AsNoTracking().Where(f => f.Id == key))
                .SingleOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);
            return row is null ? null : ToRecord(row);
        }, ReadFailed);

    public Task<int> CountOpenAsync(CancellationToken cancellationToken) =>
        RunAsync(() => _db.Feedback.AsNoTracking().CountAsync(f => !f.IsResolved, cancellationToken), ReadFailed);

    public Task<FeedbackStateChangeOutcome> TryResolveAsync(FeedbackId id, CancellationToken cancellationToken) =>
        RunAsync(() => ChangeStateAsync(id, resolved: true, cancellationToken), SaveFailed);

    public Task<FeedbackStateChangeOutcome> TryReopenAsync(FeedbackId id, CancellationToken cancellationToken) =>
        RunAsync(() => ChangeStateAsync(id, resolved: false, cancellationToken), SaveFailed);

    public Task<bool> TrySaveNoteAsync(FeedbackId id, InternalNote? note, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var key = id.Value;
            var text = note?.Value;
            var changed = await _db.Feedback
                .Where(f => f.Id == key)
                .ExecuteUpdateAsync(setters => setters.SetProperty(f => f.InternalNote, text), cancellationToken)
                .ConfigureAwait(false);
            return changed == 1;
        }, SaveFailed);

    /// <summary>
    /// One conditional statement that sets the state to <paramref name="resolved"/> only when it is the other state;
    /// zero rows read the item again (research R-07).
    /// </summary>
    private async Task<FeedbackStateChangeOutcome> ChangeStateAsync(FeedbackId id, bool resolved, CancellationToken cancellationToken)
    {
        var key = id.Value;
        var changed = await _db.Feedback
            .Where(f => f.Id == key && f.IsResolved != resolved)
            .ExecuteUpdateAsync(setters => setters.SetProperty(f => f.IsResolved, resolved), cancellationToken)
            .ConfigureAwait(false);
        if (changed == 1)
        {
            return FeedbackStateChangeOutcome.Changed;
        }

        var stored = await _db.Feedback.AsNoTracking()
            .Where(f => f.Id == key)
            .Select(f => (bool?)f.IsResolved)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return stored switch
        {
            null => FeedbackStateChangeOutcome.NotFound,
            true => FeedbackStateChangeOutcome.AlreadyResolved,
            false => FeedbackStateChangeOutcome.AlreadyOpen,
        };
    }

    /// <summary>The record's columns of <paramref name="items"/> with the sender's email; no sender identifier is selected.</summary>
    private IQueryable<FeedbackReadRow> Records(IQueryable<FeedbackRow> items) =>
        items.Join(
            _db.Users.AsNoTracking(),
            f => f.SenderId,
            u => u.Id,
            (f, u) => new FeedbackReadRow
            {
                Id = f.Id,
                SenderEmail = u.UserName,
                Topic = f.Topic,
                Message = f.Message,
                SentAt = f.SentAt,
                IsResolved = f.IsResolved,
                InternalNote = f.InternalNote,
            });

    private static FeedbackRecord ToRecord(FeedbackReadRow row)
    {
        if (!Email.TryParse(row.SenderEmail, out var email))
        {
            throw new InvalidOperationException("A stored feedback sender has no valid email.");
        }

        if (!Enum.IsDefined(row.Topic))
        {
            throw new InvalidOperationException("A stored feedback item has an undefined topic.");
        }

        return new FeedbackRecord(
            new FeedbackId(row.Id),
            email,
            row.Topic,
            row.Message,
            row.SentAt,
            row.IsResolved ? FeedbackState.Resolved : FeedbackState.Open,
            row.InternalNote);
    }

    /// <summary>Runs a statement; a database fault becomes an exception that names <paramref name="what"/> and the SQL error number only (HP-010).</summary>
    private static async Task<T> RunAsync<T>(Func<Task<T>> action, string what)
    {
        int number;
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (SqlException exception)
        {
            number = exception.Number;
        }
        catch (DbUpdateException exception)
        {
            number = exception.InnerException is SqlException sql ? sql.Number : 0;
        }
        catch (DbException)
        {
            number = 0;
        }

        throw new InvalidOperationException($"{what} (SQL error {number}).");
    }

    /// <summary>The columns one list or find statement selects.</summary>
    private sealed class FeedbackReadRow
    {
        public Guid Id { get; set; }

        public string? SenderEmail { get; set; }

        public FeedbackTopic Topic { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTimeOffset SentAt { get; set; }

        public bool IsResolved { get; set; }

        public string? InternalNote { get; set; }
    }
}
