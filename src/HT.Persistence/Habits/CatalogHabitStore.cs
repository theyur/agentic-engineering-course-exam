using HT.Application.Habits;
using HT.Domain.Habits;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Habits;

/// <summary>
/// The catalog habit store (research R-08). Reads are no-tracking. Writes clear the change tracker before and
/// after, as slice 1's account store does. Catalog names are public, so a unique-index violation is mapped to
/// "name taken" (research R-14).
/// </summary>
internal sealed class CatalogHabitStore : ICatalogHabitStore
{
    private readonly HtDbContext _db;

    public CatalogHabitStore(HtDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogHabit>> ListPublishedAsync(CancellationToken cancellationToken)
    {
        var rows = await _db.CatalogHabits.AsNoTracking()
            .Where(h => h.State == CatalogHabitState.Published)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return rows.Select(HabitMapping.ToCatalogHabit).ToList();
    }

    public async Task<IReadOnlyList<CatalogHabit>> ListAllAsync(CancellationToken cancellationToken)
    {
        var rows = await _db.CatalogHabits.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows.Select(HabitMapping.ToCatalogHabit).ToList();
    }

    public async Task<CatalogHabit?> FindAsync(HabitId id, CancellationToken cancellationToken)
    {
        var row = await _db.CatalogHabits.AsNoTracking()
            .SingleOrDefaultAsync(h => h.Id == id.Value, cancellationToken)
            .ConfigureAwait(false);
        return row is null ? null : HabitMapping.ToCatalogHabit(row);
    }

    public async Task<CatalogHabit?> FindPublishedAsync(HabitId id, CancellationToken cancellationToken)
    {
        var row = await _db.CatalogHabits.AsNoTracking()
            .SingleOrDefaultAsync(h => h.Id == id.Value && h.State == CatalogHabitState.Published, cancellationToken)
            .ConfigureAwait(false);
        return row is null ? null : HabitMapping.ToCatalogHabit(row);
    }

    public async Task<CreateCatalogHabitOutcome> CreateAsync(
        HabitDefinition definition, SuggestedStartingGoals suggestedStartingGoals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(suggestedStartingGoals);
        _db.ChangeTracker.Clear();
        try
        {
            var id = new HabitId(Guid.NewGuid());
            await InsertAsync(_db, id, definition, suggestedStartingGoals, CatalogHabitState.Draft, cancellationToken).ConfigureAwait(false);
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return CreateCatalogHabitOutcome.Created(id);
        }
        catch (DbUpdateException exception) when (HabitMapping.IsUniqueIndexViolation(exception))
        {
            return CreateCatalogHabitOutcome.NameTaken;
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    /// <summary>
    /// Slice 10 (research R-04, R-09): adds the catalog habit row with its name key and its suggested starting goals, in
    /// <paramref name="state"/>, to <paramref name="db"/>'s change tracker, without saving and without opening a
    /// transaction, so the caller's save, in the caller's transaction if it has one, writes it. A taken name key is the
    /// caller's to map, from the unique index's violation at the save. Shared by <see cref="CreateAsync"/> (Draft), the
    /// habit suggestion store's decisions and demo suggestion loading.
    /// </summary>
    internal static async Task InsertAsync(
        HtDbContext db,
        HabitId id,
        HabitDefinition definition,
        SuggestedStartingGoals goals,
        CatalogHabitState state,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(goals);
        var row = new CatalogHabitRow
        {
            Id = id.Value,
            State = state,
            SuggestedStartingGoals = HabitMapping.ToRows(goals),
        };
        HabitMapping.CopyDefinition(definition, row);
        await db.CatalogHabits.AddAsync(row, cancellationToken).ConfigureAwait(false);
    }

    public async Task<UpdateCatalogHabitOutcome> UpdateAsync(
        HabitId id, HabitDefinition definition, SuggestedStartingGoals suggestedStartingGoals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(suggestedStartingGoals);
        _db.ChangeTracker.Clear();
        try
        {
            var row = await _db.CatalogHabits
                .SingleOrDefaultAsync(h => h.Id == id.Value, cancellationToken)
                .ConfigureAwait(false);
            if (row is null)
            {
                return UpdateCatalogHabitOutcome.NotFound;
            }

            HabitMapping.CopyDefinition(definition, row);
            ReplaceList(row, HabitMapping.ToRows(suggestedStartingGoals));
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return UpdateCatalogHabitOutcome.Saved;
        }
        catch (DbUpdateException exception) when (HabitMapping.IsUniqueIndexViolation(exception))
        {
            return UpdateCatalogHabitOutcome.NameTaken;
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    public async Task<bool> TrySetStateAsync(HabitId id, CatalogHabitState expected, CatalogHabitState next, CancellationToken cancellationToken)
    {
        var rows = await _db.CatalogHabits
            .Where(h => h.Id == id.Value && h.State == expected)
            .ExecuteUpdateAsync(setters => setters.SetProperty(h => h.State, next), cancellationToken)
            .ConfigureAwait(false);
        return rows == 1;
    }

    public Task<bool> NameKeyExistsAsync(string key, HabitId? except, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        var query = _db.CatalogHabits.AsNoTracking().Where(h => h.NameKey == key);
        if (except is { } excluded)
        {
            query = query.Where(h => h.Id != excluded.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    /// <summary>
    /// Replaces the owned list in place, position by position, so each (habit, position) key keeps one tracked row:
    /// existing positions are updated, missing ones added, surplus ones removed; one save writes it all.
    /// </summary>
    private static void ReplaceList(CatalogHabitRow row, List<SuggestedStartingGoalRow> replacement)
    {
        var existing = row.SuggestedStartingGoals.OrderBy(g => g.Position).ToList();
        for (var i = 0; i < existing.Count; i++)
        {
            if (existing[i].Position != i + 1)
            {
                throw new InvalidOperationException("A stored catalog habit has suggested starting goals out of position.");
            }
        }

        for (var i = 0; i < replacement.Count; i++)
        {
            if (i < existing.Count)
            {
                HabitMapping.CopyValues(replacement[i], existing[i]);
            }
            else
            {
                row.SuggestedStartingGoals.Add(replacement[i]);
            }
        }

        foreach (var surplus in existing.Skip(replacement.Count))
        {
            row.SuggestedStartingGoals.Remove(surplus);
        }
    }
}
