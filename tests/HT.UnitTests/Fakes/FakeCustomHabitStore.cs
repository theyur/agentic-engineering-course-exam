using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="ICustomHabitStore"/> (ADR 0006), owner-scoped like the real one: every call
/// sees only the given owner's habits. Names are unique per owner on <see cref="HabitName.Key"/>. Shared with
/// HT.UiTests by a link. Safe to call from parallel tasks.
/// </summary>
public sealed class FakeCustomHabitStore : ICustomHabitStore
{
    private readonly object _gate = new();
    private readonly List<CustomHabit> _habits = [];
    private readonly List<AccountId> _readOwners = [];
    private bool _refuseNameOnNextWrite;

    /// <summary>Writes that changed the store: creates, updates and deletes.</summary>
    public int WriteCount { get; private set; }

    /// <summary>Slice 11: calls of <see cref="ListAsync"/>.</summary>
    public int ListReads { get; private set; }

    /// <summary>Slice 11: calls of <see cref="FindAsync"/>.</summary>
    public int FindReads { get; private set; }

    /// <summary>Slice 11: calls of <see cref="NameKeyExistsAsync"/>.</summary>
    public int NameKeyReads { get; private set; }

    /// <summary>Slice 11: calls of <see cref="CreateAsync"/>, <see cref="UpdateAsync"/> and <see cref="DeleteAsync"/>, refused ones included.</summary>
    public int WriteCalls { get; private set; }

    /// <summary>Slice 11: every read call of the port, so a test can prove that no custom habit was read before a refusal.</summary>
    public int Reads => ListReads + FindReads + NameKeyReads;

    /// <summary>
    /// The goal store that reads this store; set by <see cref="FakeGoalStore"/>'s constructor, so there is one
    /// construction order and no cycle. The delete rule for habits that goals use reads it (FR-035).
    /// </summary>
    public FakeGoalStore? Goals { get; set; }

    /// <summary>
    /// The habit suggestion store attached to this store; set by <see cref="FakeHabitSuggestionStore"/>'s constructor.
    /// When set, <see cref="ListAsync"/> and <see cref="FindAsync"/> give each habit its suggestion state, and a delete
    /// removes the habit's waiting suggestion and clears the habit of its decided ones (specs/011 research R-04). When
    /// null, the store behaves exactly as before.
    /// </summary>
    public FakeHabitSuggestionStore? Suggestions { get; set; }

    /// <summary>Every stored habit of every owner, for assertions.</summary>
    public IReadOnlyList<CustomHabit> Habits
    {
        get
        {
            lock (_gate)
            {
                return [.. _habits];
            }
        }
    }

    /// <summary>Adds a habit directly, for arranging a test.</summary>
    public CustomHabit Add(AccountId owner, HabitDefinition definition)
    {
        lock (_gate)
        {
            var habit = new CustomHabit(new HabitId(Guid.NewGuid()), owner, definition);
            _habits.Add(habit);
            return habit;
        }
    }

    /// <summary>The stored habit with this identifier, whoever owns it; for assertions only.</summary>
    public CustomHabit? Get(HabitId id)
    {
        lock (_gate)
        {
            return _habits.FirstOrDefault(h => h.Id == id);
        }
    }

    /// <summary>Makes the next create or update give NameTaken after the service's own check passed (HP-018).</summary>
    public void RefuseNameOnNextWrite()
    {
        lock (_gate)
        {
            _refuseNameOnNextWrite = true;
        }
    }

    /// <summary>
    /// The owners <see cref="ListAsync"/> and <see cref="FindAsync"/> were called with, in call order, so an access test
    /// can prove that a refusal read nothing and that only the acting user's account reached the store.
    /// </summary>
    public IReadOnlyList<AccountId> ReadOwners
    {
        get
        {
            lock (_gate)
            {
                return [.. _readOwners];
            }
        }
    }

    public Task<IReadOnlyList<CustomHabit>> ListAsync(AccountId owner, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            ListReads++;
            _readOwners.Add(owner);
            return Task.FromResult<IReadOnlyList<CustomHabit>>(_habits.Where(h => h.Owner == owner).Select(WithSuggestion).ToList());
        }
    }

    public Task<CustomHabit?> FindAsync(AccountId owner, HabitId id, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            FindReads++;
            _readOwners.Add(owner);
            var habit = _habits.FirstOrDefault(h => h.Owner == owner && h.Id == id);
            return Task.FromResult(habit is null ? null : WithSuggestion(habit));
        }
    }

    /// <summary>
    /// Runs <paramref name="action"/> under this store's lock with the owner's habit, or null when the owner has none
    /// with this identifier, so <see cref="FakeHabitSuggestionStore"/> copies and writes in one step, as the real
    /// store's insert-select does. The suggestion store takes its own lock inside this one.
    /// </summary>
    internal T WithHabit<T>(AccountId owner, HabitId id, Func<CustomHabit?, T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        lock (_gate)
        {
            return action(_habits.FirstOrDefault(h => h.Owner == owner && h.Id == id));
        }
    }

    /// <summary>The habit with its suggestion state from <see cref="Suggestions"/>; the habit itself when none is attached.</summary>
    private CustomHabit WithSuggestion(CustomHabit habit) =>
        Suggestions is { } suggestions
            ? new CustomHabit(habit.Id, habit.Owner, habit.Definition) { Suggestion = HabitSuggestionStatus.Of(suggestions.FactsOf(habit.Id)) }
            : habit;

    public Task<CreateCustomHabitOutcome> CreateAsync(AccountId owner, HabitDefinition definition, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            WriteCalls++;
            if (TakeRefusal() || KeyTaken(owner, definition.Name.Key, null))
            {
                return Task.FromResult(CreateCustomHabitOutcome.NameTaken);
            }

            var habit = new CustomHabit(new HabitId(Guid.NewGuid()), owner, definition);
            _habits.Add(habit);
            WriteCount++;
            return Task.FromResult(CreateCustomHabitOutcome.Created(habit.Id));
        }
    }

    public Task<UpdateCustomHabitOutcome> UpdateAsync(AccountId owner, HabitId id, HabitDefinition definition, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            WriteCalls++;
            var index = _habits.FindIndex(h => h.Owner == owner && h.Id == id);
            if (index < 0)
            {
                return Task.FromResult(UpdateCustomHabitOutcome.NotFound);
            }

            if (TakeRefusal() || KeyTaken(owner, definition.Name.Key, id))
            {
                return Task.FromResult(UpdateCustomHabitOutcome.NameTaken);
            }

            _habits[index] = new CustomHabit(id, owner, definition);
            WriteCount++;
            return Task.FromResult(UpdateCustomHabitOutcome.Saved);
        }
    }

    /// <summary>
    /// The conditional delete of research R-08: <see cref="DeleteCustomHabitOutcome.NotFound"/> when the owner has no
    /// such habit, <see cref="DeleteCustomHabitOutcome.UsedByGoals"/> when a goal of <see cref="Goals"/> is based on it,
    /// and otherwise a delete. The goal store's lock is taken first and this store's lock inside it, never the other way
    /// round, so no goal is created on the habit between the check and the delete.
    /// </summary>
    public Task<DeleteCustomHabitOutcome> DeleteAsync(AccountId owner, HabitId id, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            WriteCalls++;
        }

        return Task.FromResult(Goals is { } goals
            ? goals.WithGoalsOnCustomHabit(id, used => Delete(owner, id, used))
            : Delete(owner, id, used: false));
    }

    private DeleteCustomHabitOutcome Delete(AccountId owner, HabitId id, bool used)
    {
        lock (_gate)
        {
            var index = _habits.FindIndex(h => h.Owner == owner && h.Id == id);
            if (index < 0)
            {
                return DeleteCustomHabitOutcome.NotFound;
            }

            if (used)
            {
                return DeleteCustomHabitOutcome.UsedByGoals;
            }

            _habits.RemoveAt(index);
            Suggestions?.HabitDeleted(id);
            WriteCount++;
            return DeleteCustomHabitOutcome.Deleted;
        }
    }

    public Task<bool> NameKeyExistsAsync(AccountId owner, string key, HabitId? except, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            NameKeyReads++;
            return Task.FromResult(KeyTaken(owner, key, except));
        }
    }

    private bool KeyTaken(AccountId owner, string key, HabitId? except) =>
        _habits.Any(h => h.Owner == owner && h.Id != except && string.Equals(h.Definition.Name.Key, key, StringComparison.Ordinal));

    private bool TakeRefusal()
    {
        if (!_refuseNameOnNextWrite)
        {
            return false;
        }

        _refuseNameOnNextWrite = false;
        return true;
    }
}
