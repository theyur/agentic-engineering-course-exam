using System.Data.Common;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Persistence.Suggestions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Habits;

/// <summary>
/// The custom habit store (research R-08, R-14). Every statement is scoped by owner and identifier together. A
/// taken name never raises a database error: create and edit are single conditional statements that write no row
/// when the owner already has the name key, under key-range locks (UPDLOCK, HOLDLOCK), so a lost race is "name
/// taken" too. Any database fault of a write becomes an exception that names the SQL error number only, never a
/// value, with no inner exception (HP-015).
/// </summary>
internal sealed class CustomHabitStore : ICustomHabitStore
{
    private readonly HtDbContext _db;

    public CustomHabitStore(HtDbContext db) => _db = db;

    /// <summary>
    /// The owner's custom habits, each with its suggestion state (slice 10 FR-006, research R-04): a second statement,
    /// scoped to the owner like the first, reads the owner's own suggestion facts, and
    /// <see cref="HabitSuggestionStatus.Of"/> computes each habit's state from them.
    /// </summary>
    public async Task<IReadOnlyList<CustomHabit>> ListAsync(AccountId owner, CancellationToken cancellationToken)
    {
        var rows = await _db.CustomHabits.AsNoTracking()
            .Where(h => h.OwnerId == owner.Value)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var facts = await SuggestionFactsAsync(owner, null, cancellationToken).ConfigureAwait(false);
        return rows.Select(row => WithSuggestion(row, facts)).ToList();
    }

    /// <summary>
    /// The owner's custom habit with this identifier, with its suggestion state (slice 10 FR-006, research R-04), read by
    /// a second statement scoped to the owner and the habit.
    /// </summary>
    public async Task<CustomHabit?> FindAsync(AccountId owner, HabitId id, CancellationToken cancellationToken)
    {
        var row = await _db.CustomHabits.AsNoTracking()
            .SingleOrDefaultAsync(h => h.OwnerId == owner.Value && h.Id == id.Value, cancellationToken)
            .ConfigureAwait(false);
        if (row is null)
        {
            return null;
        }

        var facts = await SuggestionFactsAsync(owner, id.Value, cancellationToken).ConfigureAwait(false);
        return WithSuggestion(row, facts);
    }

    /// <summary>
    /// The owner's own suggestion facts by custom habit, <c>WHERE OwnerId = @owner</c> (and the habit, when given), so no
    /// other owner's suggestion is read; decided rows of a deleted habit have no habit and are left out.
    /// </summary>
    private async Task<ILookup<Guid, HabitSuggestionFact>> SuggestionFactsAsync(AccountId owner, Guid? habit, CancellationToken cancellationToken)
    {
        var query = _db.HabitSuggestions.AsNoTracking().Where(s => s.OwnerId == owner.Value && s.CustomHabitId != null);
        if (habit is { } only)
        {
            query = query.Where(s => s.CustomHabitId == only);
        }

        var rows = await query
            .Select(s => new { CustomHabitId = s.CustomHabitId!.Value, s.State, s.DecidedAt, s.DecidedOrder, s.Reason })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return rows.ToLookup(
            r => r.CustomHabitId,
            r => HabitSuggestionMapping.ToFact(r.State, r.DecidedAt, r.DecidedOrder, r.Reason));
    }

    private static CustomHabit WithSuggestion(CustomHabitRow row, ILookup<Guid, HabitSuggestionFact> facts)
    {
        var habit = HabitMapping.ToCustomHabit(row);
        return new CustomHabit(habit.Id, habit.Owner, habit.Definition) { Suggestion = HabitSuggestionStatus.Of(facts[row.Id].ToList()) };
    }

    public async Task<CreateCustomHabitOutcome> CreateAsync(AccountId owner, HabitDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var id = Guid.NewGuid();
        var rows = await InsertAsync(_db, id, owner, definition, cancellationToken).ConfigureAwait(false);
        return rows == 1 ? CreateCustomHabitOutcome.Created(new HabitId(id)) : CreateCustomHabitOutcome.NameTaken;
    }

    /// <summary>
    /// The conditional insert of research R-14, in the context's current transaction if it has one: one row, or none
    /// when the owner already has the name key. A database fault names the SQL error number only (HP-015). Shared with
    /// the demo data store (research R-09).
    /// </summary>
    internal static Task<int> InsertAsync(HtDbContext db, Guid id, AccountId owner, HabitDefinition definition, CancellationToken cancellationToken) =>
        WriteAsync(() => db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO [CustomHabits] ([Id], [OwnerId], [Name], [NameKey], [Description], [Category], [Intent], [Icon])
            SELECT {id}, {owner.Value}, {definition.Name.Value}, {definition.Name.Key}, {definition.Description},
                   {definition.Category.ToString()}, {definition.Intent.ToString()}, {definition.Icon.Name}
            WHERE NOT EXISTS (SELECT 1 FROM [CustomHabits] WITH (UPDLOCK, HOLDLOCK)
                              WHERE [OwnerId] = {owner.Value} AND [NameKey] = {definition.Name.Key})
            """,
            cancellationToken));

    public async Task<UpdateCustomHabitOutcome> UpdateAsync(AccountId owner, HabitId id, HabitDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var rows = await WriteAsync(() => _db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            UPDATE [CustomHabits]
            SET [Name] = {definition.Name.Value}, [NameKey] = {definition.Name.Key}, [Description] = {definition.Description},
                [Category] = {definition.Category.ToString()}, [Intent] = {definition.Intent.ToString()}, [Icon] = {definition.Icon.Name}
            WHERE [Id] = {id.Value} AND [OwnerId] = {owner.Value}
              AND NOT EXISTS (SELECT 1 FROM [CustomHabits] WITH (UPDLOCK, HOLDLOCK)
                              WHERE [OwnerId] = {owner.Value} AND [NameKey] = {definition.Name.Key} AND [Id] <> {id.Value})
            """,
            cancellationToken)).ConfigureAwait(false);
        if (rows == 1)
        {
            return UpdateCustomHabitOutcome.Saved;
        }

        var exists = await _db.CustomHabits.AsNoTracking()
            .AnyAsync(h => h.OwnerId == owner.Value && h.Id == id.Value, cancellationToken)
            .ConfigureAwait(false);
        return exists ? UpdateCustomHabitOutcome.NameTaken : UpdateCustomHabitOutcome.NotFound;
    }

    /// <summary>
    /// The conditional delete of research R-08, with slice 10's suggestion statements (research R-04), in one
    /// transaction:
    /// <list type="number">
    /// <item>The habit row is locked first (UPDLOCK, HOLDLOCK), in the order goal creation, a suggestion's insert and a
    /// suggestion's decision lock it, so none of them deadlocks with the delete. No such row of the owner is
    /// <see cref="DeleteCustomHabitOutcome.NotFound"/>.</item>
    /// <item>The goal check reads the goals on the habit under key-range locks, so a goal is either committed before and
    /// refuses the delete, or created after and finds no habit. A goal gives
    /// <see cref="DeleteCustomHabitOutcome.UsedByGoals"/>, rolled back with every suggestion as it was.</item>
    /// <item>The habit's waiting suggestion is deleted (it never reaches the history), and its decided ones lose their
    /// reference to the habit and stay in the history with their copied fields (FR-005). Both statements are scoped to
    /// the owner, so they seek the owner's index.</item>
    /// <item>The habit is deleted, with the goal check repeated as a backstop that, with the habit row and the goals'
    /// range still locked, is never reached; the foreign key from the goals is a further backstop.</item>
    /// </list>
    /// </summary>
    public Task<DeleteCustomHabitOutcome> DeleteAsync(AccountId owner, HabitId id, CancellationToken cancellationToken) =>
        WriteAsync(async () =>
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            var exists = (await _db.Database.SqlQuery<int>(
                    $"SELECT 1 AS [Value] FROM [CustomHabits] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id.Value} AND [OwnerId] = {owner.Value}")
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false)).Count == 1;
            if (!exists)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return DeleteCustomHabitOutcome.NotFound;
            }

            var used = (await _db.Database.SqlQuery<int>(
                    $"SELECT TOP (1) 1 AS [Value] FROM [Goals] WITH (UPDLOCK, HOLDLOCK) WHERE [CustomHabitId] = {id.Value}")
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false)).Count == 1;
            if (used)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return DeleteCustomHabitOutcome.UsedByGoals;
            }

            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                DELETE FROM [HabitSuggestions]
                WHERE [OwnerId] = {owner.Value} AND [CustomHabitId] = {id.Value} AND [State] = 'Waiting';
                UPDATE [HabitSuggestions] SET [CustomHabitId] = NULL
                WHERE [OwnerId] = {owner.Value} AND [CustomHabitId] = {id.Value};
                """,
                cancellationToken).ConfigureAwait(false);

            var rows = await _db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                DELETE FROM [CustomHabits]
                WHERE [Id] = {id.Value} AND [OwnerId] = {owner.Value}
                  AND NOT EXISTS (SELECT 1 FROM [Goals] WITH (UPDLOCK, HOLDLOCK) WHERE [CustomHabitId] = {id.Value})
                """,
                cancellationToken).ConfigureAwait(false);
            if (rows != 1)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return DeleteCustomHabitOutcome.UsedByGoals;
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return DeleteCustomHabitOutcome.Deleted;
        });

    public Task<bool> NameKeyExistsAsync(AccountId owner, string key, HabitId? except, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        var query = _db.CustomHabits.AsNoTracking().Where(h => h.OwnerId == owner.Value && h.NameKey == key);
        if (except is { } excluded)
        {
            query = query.Where(h => h.Id != excluded.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    /// <summary>Runs a write; a database fault becomes an exception with the SQL error number only (HP-015).</summary>
    private static async Task<T> WriteAsync<T>(Func<Task<T>> write)
    {
        int number;
        try
        {
            return await write().ConfigureAwait(false);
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

        throw new InvalidOperationException($"Saving a custom habit failed (SQL error {number}).");
    }
}
