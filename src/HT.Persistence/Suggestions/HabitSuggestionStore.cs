using System.Data.Common;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Persistence.Habits;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Suggestions;

/// <summary>
/// The habit suggestion store (research R-01, R-04, R-07; ADR 0031). Every race of HP-010 is settled by a lock or an
/// index in one transaction:
/// <list type="bullet">
/// <item>a suggestion is one conditional insert that copies the owner's custom habit row under UPDLOCK, HOLDLOCK, and
/// the filtered unique index allows one waiting suggestion per habit;</item>
/// <item>a decision locks the custom habit row first and the suggestion row second, in the order the custom habit's
/// delete takes them, so a decision racing a delete waits instead of deadlocking, and a second decision waits on the
/// suggestion's lock and then finds it decided.</item>
/// </list>
/// The reads select only the record's columns and the sender's one value <c>COALESCE(NULLIF(Name, ''), UserName)</c>;
/// no owner, custom habit or other account column leaves the store. Logs nothing. Every database fault becomes an
/// exception that names the SQL error number only, with no inner exception (HP-013); a stored row that fails a check is
/// a fault that names no value.
/// </summary>
internal sealed class HabitSuggestionStore : IHabitSuggestionStore
{
    private const string SaveFailed = "Saving a habit suggestion failed";
    private const string ReadFailed = "Reading habit suggestions failed";

    private readonly HtDbContext _db;

    public HabitSuggestionStore(HtDbContext db) => _db = db;

    /// <summary>
    /// Research R-04: one transaction with the conditional insert-select from the owner's custom habit row, so the copy
    /// is the habit's fields at the instant of the insert and a delete or edit is either fully before or fully after it.
    /// No row of the owner gives <see cref="SuggestWriteOutcome.NotFound"/>; the waiting index's violation gives
    /// <see cref="SuggestWriteOutcome.AlreadyWaiting"/>.
    /// </summary>
    public Task<SuggestWriteOutcome> TrySuggestAsync(
        AccountId owner, HabitId customHabit, SuggestionMessage? message, DateTimeOffset sentAt, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var id = Guid.NewGuid();
            var text = message?.Value;
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            int rows;
            try
            {
                rows = await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    INSERT INTO [HabitSuggestions] ([Id], [OwnerId], [CustomHabitId], [Name], [Description], [Category], [Intent], [Icon],
                        [Message], [SentAt], [SentOrder], [State], [DecidedAt], [DecidedOrder], [Reason])
                    SELECT {id}, [OwnerId], [Id], [Name], [Description], [Category], [Intent], [Icon],
                        {text}, {sentAt}, NEXT VALUE FOR [HabitSuggestionOrder], 'Waiting', NULL, NULL, NULL
                    FROM [CustomHabits] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [Id] = {customHabit.Value} AND [OwnerId] = {owner.Value}
                    """,
                    cancellationToken).ConfigureAwait(false);
            }
            catch (SqlException exception) when (HabitMapping.IsUniqueIndexViolation(exception, HtDbContext.HabitSuggestionWaitingIndex))
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return SuggestWriteOutcome.AlreadyWaiting;
            }

            if (rows != 1)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return SuggestWriteOutcome.NotFound;
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return SuggestWriteOutcome.Sent;
        }, SaveFailed);

    /// <summary>One statement: every waiting suggestion, by the time sent and then the order stored; no sender.</summary>
    public Task<IReadOnlyList<HabitSuggestionRecord>> ListWaitingAsync(CancellationToken cancellationToken) =>
        RunAsync<IReadOnlyList<HabitSuggestionRecord>>(async () =>
        {
            var rows = await _db.Database.SqlQuery<HabitSuggestionReadRow>(
                    $"""
                    SELECT s.[Id], s.[Name], s.[Description], s.[Category], s.[Intent], s.[Icon], s.[Message], s.[SentAt],
                        CAST(NULL AS nvarchar(256)) AS [Sender], s.[State], s.[DecidedAt], s.[DecidedOrder], s.[Reason]
                    FROM [HabitSuggestions] s
                    WHERE s.[State] = 'Waiting'
                    ORDER BY s.[SentAt], s.[SentOrder]
                    """)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return ToRecords(rows);
        }, ReadFailed);

    /// <summary>One statement: the waiting suggestion with this identifier and its sender's one value; null when none waits.</summary>
    public Task<HabitSuggestionRecord?> FindWaitingAsync(HabitSuggestionId suggestion, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var rows = await _db.Database.SqlQuery<HabitSuggestionReadRow>(
                    $"""
                    SELECT s.[Id], s.[Name], s.[Description], s.[Category], s.[Intent], s.[Icon], s.[Message], s.[SentAt],
                        COALESCE(NULLIF(u.[Name], N''), u.[UserName]) AS [Sender], s.[State], s.[DecidedAt], s.[DecidedOrder], s.[Reason]
                    FROM [HabitSuggestions] s
                    JOIN [AspNetUsers] u ON u.[Id] = s.[OwnerId]
                    WHERE s.[Id] = {suggestion.Value} AND s.[State] = 'Waiting'
                    """)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return rows.Count == 0 ? null : HabitSuggestionMapping.ToRecord(rows[0]);
        }, ReadFailed);

    /// <summary>One statement: every decided suggestion with its sender's one value, latest decision first.</summary>
    public Task<IReadOnlyList<HabitSuggestionRecord>> ListDecidedAsync(CancellationToken cancellationToken) =>
        RunAsync<IReadOnlyList<HabitSuggestionRecord>>(async () =>
        {
            var rows = await _db.Database.SqlQuery<HabitSuggestionReadRow>(
                    $"""
                    SELECT s.[Id], s.[Name], s.[Description], s.[Category], s.[Intent], s.[Icon], s.[Message], s.[SentAt],
                        COALESCE(NULLIF(u.[Name], N''), u.[UserName]) AS [Sender], s.[State], s.[DecidedAt], s.[DecidedOrder], s.[Reason]
                    FROM [HabitSuggestions] s
                    JOIN [AspNetUsers] u ON u.[Id] = s.[OwnerId]
                    WHERE s.[State] <> 'Waiting'
                    ORDER BY s.[DecidedAt] DESC, s.[DecidedOrder] DESC
                    """)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return ToRecords(rows);
        }, ReadFailed);

    /// <summary>
    /// Research R-04, in one transaction, its locks in the custom habit delete's order (custom habit row first):
    /// <list type="number">
    /// <item>the suggestion's reference to its custom habit is read without a lock; no row is
    /// <see cref="DecideOutcome.NotWaiting"/>;</item>
    /// <item>while it has one, the custom habit row is locked (UPDLOCK, HOLDLOCK);</item>
    /// <item>the waiting suggestion is read under UPDLOCK, HOLDLOCK; none is <see cref="DecideOutcome.NotWaiting"/>,
    /// also when a delete removed it meanwhile; a reference changed since the first read starts again, once;</item>
    /// <item>for Published and SavedAsDraft the catalog habit is added in that state with its suggested starting goals
    /// and saved; a violation of the catalog name key's index is <see cref="DecideOutcome.NameTaken"/>, rolled
    /// back;</item>
    /// <item>the suggestion's state, instant, order and reason are stored, and the transaction commits.</item>
    /// </list>
    /// </summary>
    public Task<DecideResult> TryDecideAsync(
        HabitSuggestionId suggestion, SuggestionDecisionCommand command, DateTimeOffset decidedAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return RunAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            try
            {
                for (var attempt = 0; ; attempt++)
                {
                    var (result, startAgain) = await TryDecideOnceAsync(suggestion, command, decidedAt, cancellationToken).ConfigureAwait(false);
                    if (!startAgain)
                    {
                        return result;
                    }

                    if (attempt == 1)
                    {
                        return new DecideResult(DecideOutcome.NotWaiting, null);
                    }
                }
            }
            finally
            {
                _db.ChangeTracker.Clear();
            }
        }, SaveFailed);
    }

    private async Task<(DecideResult Result, bool StartAgain)> TryDecideOnceAsync(
        HabitSuggestionId suggestion, SuggestionDecisionCommand command, DateTimeOffset decidedAt, CancellationToken cancellationToken)
    {
        var notWaiting = new DecideResult(DecideOutcome.NotWaiting, null);
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        var first = await _db.Database.SqlQuery<HabitSuggestionHabitRow>(
                $"SELECT [CustomHabitId] FROM [HabitSuggestions] WHERE [Id] = {suggestion.Value}")
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        if (first.Count == 0)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (notWaiting, false);
        }

        var habit = first[0].CustomHabitId;
        if (habit is { } locked)
        {
            await _db.Database.SqlQuery<int>(
                    $"SELECT 1 AS [Value] FROM [CustomHabits] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {locked}")
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        var waiting = await _db.Database.SqlQuery<HabitSuggestionHabitRow>(
                $"SELECT [CustomHabitId] FROM [HabitSuggestions] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {suggestion.Value} AND [State] = 'Waiting'")
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        if (waiting.Count == 0)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (notWaiting, false);
        }

        if (waiting[0].CustomHabitId != habit)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (notWaiting, true);
        }

        HabitId? catalogHabit = null;
        if (command.Decision is HabitSuggestionDecision.Published or HabitSuggestionDecision.SavedAsDraft)
        {
            var id = new HabitId(Guid.NewGuid());
            var state = command.Decision == HabitSuggestionDecision.Published ? CatalogHabitState.Published : CatalogHabitState.Draft;
            await CatalogHabitStore.InsertAsync(_db, id, command.Definition!, command.SuggestedStartingGoals!, state, cancellationToken)
                .ConfigureAwait(false);
            try
            {
                await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqlException sql && HabitMapping.IsUniqueIndexViolation(sql, HtDbContext.CatalogHabitNameKeyIndex))
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return (new DecideResult(DecideOutcome.NameTaken, null), false);
            }

            catalogHabit = id;
        }

        var stateText = HabitSuggestionMapping.StateText(command.Decision);
        var reason = command.Reason?.Value;
        var rows = await _db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            UPDATE [HabitSuggestions]
            SET [State] = {stateText}, [DecidedAt] = {decidedAt}, [DecidedOrder] = NEXT VALUE FOR [HabitSuggestionOrder], [Reason] = {reason}
            WHERE [Id] = {suggestion.Value} AND [State] = 'Waiting'
            """,
            cancellationToken).ConfigureAwait(false);
        if (rows != 1)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (notWaiting, false);
        }

        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return (new DecideResult(DecideOutcome.Decided, catalogHabit), false);
    }

    private static List<HabitSuggestionRecord> ToRecords(List<HabitSuggestionReadRow> rows) =>
        rows.Select(HabitSuggestionMapping.ToRecord).ToList();

    /// <summary>Runs a statement; a database fault becomes an exception with the SQL error number only (HP-013).</summary>
    private static async Task<T> RunAsync<T>(Func<Task<T>> run, string failed)
    {
        int number;
        try
        {
            return await run().ConfigureAwait(false);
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

        throw new InvalidOperationException($"{failed} (SQL error {number}).");
    }
}
