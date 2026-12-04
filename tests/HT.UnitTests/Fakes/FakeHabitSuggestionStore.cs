using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IHabitSuggestionStore"/> (ADR 0006) with the stored rules of specs/011 research
/// R-01 and R-04, constructed over a <see cref="FakeCustomHabitStore"/>, whose <see cref="FakeCustomHabitStore.Suggestions"/>
/// it sets to itself, so the custom habit reads give the owner's suggestion states and its delete removes the waiting
/// suggestion and clears the habit of the decided ones.
/// <list type="bullet">
/// <item><see cref="TrySuggestAsync"/> copies the owner's habit as it is at the call: another owner's or an unknown habit
/// gives <see cref="SuggestWriteOutcome.NotFound"/>, a waiting suggestion of the habit
/// <see cref="SuggestWriteOutcome.AlreadyWaiting"/>.</item>
/// <item><see cref="SeedWaiting"/> and <see cref="SeedDecided"/> seed suggestions with any dates, states and orders, and
/// <see cref="SetSender"/> the sender's one value per owner, which the review reads need.</item>
/// <item>The reads use the real store's orders; <see cref="TryDecideAsync"/> gives
/// <see cref="DecideOutcome.NotWaiting"/> for a decided or unknown suggestion, <see cref="DecideOutcome.NameTaken"/> once
/// after <see cref="RefuseNameOnNextDecide"/>, and otherwise <see cref="DecideOutcome.Decided"/> with a new catalog
/// <see cref="HabitId"/> for Published and SavedAsDraft (no catalog habit is written), recording each decision.</item>
/// <item>The call counts and <see cref="SuggestOwners"/> let an access test prove that a refusal made no store call.
/// <see cref="BeforeNextWrite"/> stages "deleted in between" or "decided in between".</item>
/// </list>
/// Safe to call from parallel tasks. Locks are taken in one order: the goal store's, the custom habit store's, then
/// this store's; this store never calls another fake while it holds its own lock.
/// </summary>
public sealed class FakeHabitSuggestionStore : IHabitSuggestionStore
{
    private readonly object _gate = new();
    private readonly FakeCustomHabitStore _customHabits;
    private readonly List<StoredSuggestion> _suggestions = [];
    private readonly Dictionary<AccountId, string> _senders = [];
    private readonly List<AccountId> _suggestOwners = [];
    private readonly List<RecordedDecision> _decisions = [];
    private long _order;
    private int _listWaitingCalls;
    private int _findWaitingCalls;
    private int _listDecidedCalls;
    private int _decideCalls;
    private bool _refuseNameOnNextDecide;
    private Action? _beforeNextWrite;
    private Action? _beforeNextFindWaiting;

    /// <summary>Takes the custom habit fake it copies from, and sets <see cref="FakeCustomHabitStore.Suggestions"/> to itself.</summary>
    public FakeHabitSuggestionStore(FakeCustomHabitStore customHabits)
    {
        ArgumentNullException.ThrowIfNull(customHabits);
        _customHabits = customHabits;
        customHabits.Suggestions = this;
    }

    /// <summary>One stored suggestion, for assertions.</summary>
    public sealed record StoredSuggestion(
        HabitSuggestionId Id,
        AccountId Owner,
        HabitId? CustomHabit,
        HabitDefinition Definition,
        string? Message,
        DateTimeOffset SentAt,
        long SentOrder,
        HabitSuggestionState State,
        DateTimeOffset? DecidedAt,
        long? DecidedOrder,
        string? Reason);

    /// <summary>One call of <see cref="TryDecideAsync"/> that stored its decision.</summary>
    public sealed record RecordedDecision(HabitSuggestionId Suggestion, SuggestionDecisionCommand Command, DateTimeOffset DecidedAt, HabitId? CatalogHabit);

    /// <summary>Every stored suggestion, in the order stored.</summary>
    public IReadOnlyList<StoredSuggestion> Suggestions
    {
        get
        {
            lock (_gate)
            {
                return _suggestions.ToList();
            }
        }
    }

    /// <summary>Every stored decision of <see cref="TryDecideAsync"/>, in call order.</summary>
    public IReadOnlyList<RecordedDecision> Decisions
    {
        get
        {
            lock (_gate)
            {
                return _decisions.ToList();
            }
        }
    }

    /// <summary>The owners <see cref="TrySuggestAsync"/> was called with, in call order.</summary>
    public IReadOnlyList<AccountId> SuggestOwners
    {
        get
        {
            lock (_gate)
            {
                return _suggestOwners.ToList();
            }
        }
    }

    /// <summary>Calls of <see cref="TrySuggestAsync"/>, refused ones included.</summary>
    public int SuggestCalls
    {
        get
        {
            lock (_gate)
            {
                return _suggestOwners.Count;
            }
        }
    }

    /// <summary>Calls of <see cref="ListWaitingAsync"/>.</summary>
    public int ListWaitingCalls
    {
        get
        {
            lock (_gate)
            {
                return _listWaitingCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="FindWaitingAsync"/>.</summary>
    public int FindWaitingCalls
    {
        get
        {
            lock (_gate)
            {
                return _findWaitingCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="ListDecidedAsync"/>.</summary>
    public int ListDecidedCalls
    {
        get
        {
            lock (_gate)
            {
                return _listDecidedCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="TryDecideAsync"/>, refused ones included.</summary>
    public int DecideCalls
    {
        get
        {
            lock (_gate)
            {
                return _decideCalls;
            }
        }
    }

    /// <summary>Calls of every member together.</summary>
    public int Calls
    {
        get
        {
            lock (_gate)
            {
                return _suggestOwners.Count + _listWaitingCalls + _findWaitingCalls + _listDecidedCalls + _decideCalls;
            }
        }
    }

    /// <summary>
    /// An action run once, at the start of the next <see cref="TrySuggestAsync"/> or <see cref="TryDecideAsync"/>, before
    /// it reads and outside every lock, and then cleared. A unit test sets it to delete the habit or decide the
    /// suggestion between a use case's check and its write.
    /// </summary>
    public Action? BeforeNextWrite
    {
        get => Volatile.Read(ref _beforeNextWrite);
        set => Volatile.Write(ref _beforeNextWrite, value);
    }

    /// <summary>
    /// An action run once, at the start of the next <see cref="FindWaitingAsync"/>, outside every lock, and then cleared.
    /// A UI test sets it to decide the suggestion between the page's queue read and its read of the current entry.
    /// </summary>
    public Action? BeforeNextFindWaiting
    {
        get => Volatile.Read(ref _beforeNextFindWaiting);
        set => Volatile.Write(ref _beforeNextFindWaiting, value);
    }

    /// <summary>The sender's one value for the review reads of the owner's suggestions: the account's name or email.</summary>
    public void SetSender(AccountId owner, string sender)
    {
        ArgumentException.ThrowIfNullOrEmpty(sender);
        lock (_gate)
        {
            _senders[owner] = sender;
        }
    }

    /// <summary>
    /// Makes the next <see cref="TryDecideAsync"/> that would create a catalog habit (Published or SavedAsDraft) give
    /// <see cref="DecideOutcome.NameTaken"/>, with nothing changed, as the catalog name key's index would.
    /// </summary>
    public void RefuseNameOnNextDecide()
    {
        lock (_gate)
        {
            _refuseNameOnNextDecide = true;
        }
    }

    /// <summary>
    /// Seeds a waiting suggestion with any time sent and, when given, any order sent (by default the next number). The
    /// custom habit may be null (no reference) or any identifier, but a habit has at most one waiting suggestion.
    /// </summary>
    public HabitSuggestionId SeedWaiting(
        AccountId owner, HabitId? customHabit, HabitDefinition definition, DateTimeOffset sentAt, string? message = null, long? sentOrder = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        lock (_gate)
        {
            if (customHabit is { } habit && WaitingFor(habit) is not null)
            {
                throw new ArgumentException("A suggestion of the habit is waiting already.", nameof(customHabit));
            }

            var stored = new StoredSuggestion(
                new HabitSuggestionId(Guid.NewGuid()), owner, customHabit, definition, message, sentAt, OrderOrNext(sentOrder),
                HabitSuggestionState.Waiting, null, null, null);
            _suggestions.Add(stored);
            return stored.Id;
        }
    }

    /// <summary>
    /// Seeds a decided suggestion with any times and, when given, any orders (by default the next numbers). A reason is
    /// only for <see cref="HabitSuggestionDecision.Rejected"/>.
    /// </summary>
    public HabitSuggestionId SeedDecided(
        AccountId owner,
        HabitId? customHabit,
        HabitDefinition definition,
        DateTimeOffset sentAt,
        HabitSuggestionDecision decision,
        DateTimeOffset decidedAt,
        string? reason = null,
        string? message = null,
        long? sentOrder = null,
        long? decidedOrder = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (reason is not null && decision != HabitSuggestionDecision.Rejected)
        {
            throw new ArgumentException("Only a rejected suggestion has a reason.", nameof(reason));
        }

        lock (_gate)
        {
            var sent = OrderOrNext(sentOrder);
            var stored = new StoredSuggestion(
                new HabitSuggestionId(Guid.NewGuid()), owner, customHabit, definition, message, sentAt, sent,
                StateOf(decision), decidedAt, OrderOrNext(decidedOrder), reason);
            _suggestions.Add(stored);
            return stored.Id;
        }
    }

    public Task<SuggestWriteOutcome> TrySuggestAsync(
        AccountId owner, HabitId customHabit, SuggestionMessage? message, DateTimeOffset sentAt, CancellationToken cancellationToken)
    {
        Interlocked.Exchange(ref _beforeNextWrite, null)?.Invoke();
        lock (_gate)
        {
            _suggestOwners.Add(owner);
        }

        // The custom habit store's lock first, then this store's: the copy and the write are one step, as the real
        // store's insert-select is.
        return Task.FromResult(_customHabits.WithHabit(owner, customHabit, habit =>
        {
            lock (_gate)
            {
                if (habit is null)
                {
                    return SuggestWriteOutcome.NotFound;
                }

                if (WaitingFor(habit.Id) is not null)
                {
                    return SuggestWriteOutcome.AlreadyWaiting;
                }

                _suggestions.Add(new StoredSuggestion(
                    new HabitSuggestionId(Guid.NewGuid()), owner, habit.Id, habit.Definition, message?.Value, sentAt, NextOrder(),
                    HabitSuggestionState.Waiting, null, null, null));
                return SuggestWriteOutcome.Sent;
            }
        }));
    }

    public Task<IReadOnlyList<HabitSuggestionRecord>> ListWaitingAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _listWaitingCalls++;
            IReadOnlyList<HabitSuggestionRecord> records = _suggestions
                .Where(s => s.State == HabitSuggestionState.Waiting)
                .OrderBy(s => s.SentAt)
                .ThenBy(s => s.SentOrder)
                .Select(s => ToRecord(s, null))
                .ToList();
            return Task.FromResult(records);
        }
    }

    public Task<HabitSuggestionRecord?> FindWaitingAsync(HabitSuggestionId suggestion, CancellationToken cancellationToken)
    {
        Interlocked.Exchange(ref _beforeNextFindWaiting, null)?.Invoke();
        lock (_gate)
        {
            _findWaitingCalls++;
            var stored = _suggestions.FirstOrDefault(s => s.Id == suggestion && s.State == HabitSuggestionState.Waiting);
            return Task.FromResult(stored is null ? null : ToRecord(stored, SenderOf(stored.Owner)));
        }
    }

    public Task<DecideResult> TryDecideAsync(
        HabitSuggestionId suggestion, SuggestionDecisionCommand command, DateTimeOffset decidedAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        Interlocked.Exchange(ref _beforeNextWrite, null)?.Invoke();
        lock (_gate)
        {
            _decideCalls++;
            var index = _suggestions.FindIndex(s => s.Id == suggestion && s.State == HabitSuggestionState.Waiting);
            if (index < 0)
            {
                return Task.FromResult(new DecideResult(DecideOutcome.NotWaiting, null));
            }

            HabitId? catalogHabit = null;
            if (command.Decision != HabitSuggestionDecision.Rejected)
            {
                if (_refuseNameOnNextDecide)
                {
                    _refuseNameOnNextDecide = false;
                    return Task.FromResult(new DecideResult(DecideOutcome.NameTaken, null));
                }

                catalogHabit = new HabitId(Guid.NewGuid());
            }

            _suggestions[index] = _suggestions[index] with
            {
                State = StateOf(command.Decision),
                DecidedAt = decidedAt,
                DecidedOrder = NextOrder(),
                Reason = command.Reason?.Value,
            };
            _decisions.Add(new RecordedDecision(suggestion, command, decidedAt, catalogHabit));
            return Task.FromResult(new DecideResult(DecideOutcome.Decided, catalogHabit));
        }
    }

    public Task<IReadOnlyList<HabitSuggestionRecord>> ListDecidedAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _listDecidedCalls++;
            IReadOnlyList<HabitSuggestionRecord> records = _suggestions
                .Where(s => s.State != HabitSuggestionState.Waiting)
                .OrderByDescending(s => s.DecidedAt)
                .ThenByDescending(s => s.DecidedOrder)
                .Select(s => ToRecord(s, SenderOf(s.Owner)))
                .ToList();
            return Task.FromResult(records);
        }
    }

    /// <summary>The facts of every suggestion of the habit, for <see cref="FakeCustomHabitStore"/>'s owner-scoped reads.</summary>
    internal IReadOnlyList<HabitSuggestionFact> FactsOf(HabitId customHabit)
    {
        lock (_gate)
        {
            return _suggestions
                .Where(s => s.CustomHabit == customHabit)
                .Select(s => new HabitSuggestionFact(s.State, s.DecidedAt, s.DecidedOrder, s.Reason))
                .ToList();
        }
    }

    /// <summary>
    /// The custom habit's delete (research R-04), called by <see cref="FakeCustomHabitStore"/> under its lock: the waiting
    /// suggestion is removed, and the decided ones lose their reference to the habit and stay.
    /// </summary>
    internal void HabitDeleted(HabitId customHabit)
    {
        lock (_gate)
        {
            _suggestions.RemoveAll(s => s.CustomHabit == customHabit && s.State == HabitSuggestionState.Waiting);
            for (var i = 0; i < _suggestions.Count; i++)
            {
                if (_suggestions[i].CustomHabit == customHabit)
                {
                    _suggestions[i] = _suggestions[i] with { CustomHabit = null };
                }
            }
        }
    }

    private static HabitSuggestionState StateOf(HabitSuggestionDecision decision) => decision switch
    {
        HabitSuggestionDecision.Published => HabitSuggestionState.Published,
        HabitSuggestionDecision.SavedAsDraft => HabitSuggestionState.SavedAsDraft,
        HabitSuggestionDecision.Rejected => HabitSuggestionState.Rejected,
        _ => throw new ArgumentOutOfRangeException(nameof(decision)),
    };

    private static HabitSuggestionRecord ToRecord(StoredSuggestion s, string? sender) =>
        new(
            s.Id, s.Definition.Name.Value, s.Definition.Description, s.Definition.Category, s.Definition.Intent, s.Definition.Icon.Name,
            s.Message, s.SentAt, sender, s.State, s.DecidedAt, s.Reason);

    /// <summary>Called under the lock.</summary>
    private StoredSuggestion? WaitingFor(HabitId customHabit) =>
        _suggestions.FirstOrDefault(s => s.CustomHabit == customHabit && s.State == HabitSuggestionState.Waiting);

    /// <summary>Called under the lock.</summary>
    private string SenderOf(AccountId owner) =>
        _senders.TryGetValue(owner, out var sender)
            ? sender
            : throw new InvalidOperationException("No sender is seeded for the suggestion's owner; call SetSender.");

    /// <summary>Called under the lock.</summary>
    private long NextOrder() => ++_order;

    /// <summary>A seeded order, kept below the next number so every later write gets a larger one; called under the lock.</summary>
    private long OrderOrNext(long? seeded)
    {
        if (seeded is not { } order)
        {
            return NextOrder();
        }

        _order = Math.Max(_order, order);
        return order;
    }
}
