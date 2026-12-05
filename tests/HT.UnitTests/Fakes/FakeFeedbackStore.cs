using System.Data.SqlTypes;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IFeedbackStore"/> (ADR 0006). Items are seeded with any dates, senders and states
/// (<see cref="Seed"/>) or stored by <see cref="AddAsync"/>, whose sender's email comes from the optional
/// <see cref="FakeAccountStore"/>. Lists are in the store's order: newest first by time of sending, then by identifier
/// descending as SQL Server orders a <c>uniqueidentifier</c>. Call counts per member and a hook before the next write let
/// a test assert what the use case did and stage a lost race or a deleted item. Safe to call from parallel tasks.
/// </summary>
public sealed class FakeFeedbackStore : IFeedbackStore
{
    private readonly object _gate = new();
    private readonly FakeAccountStore? _accounts;
    private readonly List<Item> _items = [];
    private Action? _beforeNextWrite;
    private int _addCalls;
    private int _listCalls;
    private int _findCalls;
    private int _countOpenCalls;
    private int _resolveCalls;
    private int _reopenCalls;
    private int _saveNoteCalls;

    public FakeFeedbackStore(FakeAccountStore? accounts = null) => _accounts = accounts;

    /// <summary>What <see cref="AddAsync"/> received, in call order.</summary>
    public IReadOnlyList<AddedFeedback> Added
    {
        get
        {
            lock (_gate)
            {
                return _items.Where(i => i.Sender is not null)
                    .Select(i => new AddedFeedback(i.Id, i.Sender!.Value, i.Topic, i.Message, i.SentAt))
                    .ToList();
            }
        }
    }

    /// <summary>Every stored item, in the store's order.</summary>
    public IReadOnlyList<FeedbackRecord> Items
    {
        get
        {
            lock (_gate)
            {
                return Ordered(_items).Select(ToRecord).ToList();
            }
        }
    }

    /// <summary>Calls of <see cref="AddAsync"/>.</summary>
    public int AddCalls => Read(ref _addCalls);

    /// <summary>Calls of <see cref="ListAsync"/>.</summary>
    public int ListCalls => Read(ref _listCalls);

    /// <summary>Calls of <see cref="FindAsync"/>.</summary>
    public int FindCalls => Read(ref _findCalls);

    /// <summary>Calls of <see cref="CountOpenAsync"/>.</summary>
    public int CountOpenCalls => Read(ref _countOpenCalls);

    /// <summary>Calls of <see cref="TryResolveAsync"/>.</summary>
    public int ResolveCalls => Read(ref _resolveCalls);

    /// <summary>Calls of <see cref="TryReopenAsync"/>.</summary>
    public int ReopenCalls => Read(ref _reopenCalls);

    /// <summary>Calls of <see cref="TrySaveNoteAsync"/>.</summary>
    public int SaveNoteCalls => Read(ref _saveNoteCalls);

    /// <summary>Calls of every member.</summary>
    public int Calls
    {
        get
        {
            lock (_gate)
            {
                return _addCalls + _listCalls + _findCalls + _countOpenCalls + _resolveCalls + _reopenCalls + _saveNoteCalls;
            }
        }
    }

    /// <summary>
    /// Runs once, right before the next write (<see cref="AddAsync"/>, <see cref="TryResolveAsync"/>,
    /// <see cref="TryReopenAsync"/> or <see cref="TrySaveNoteAsync"/>) decides, so a test can stage a lost race (for
    /// example with <see cref="SetState"/>) or a deleted item (<see cref="Remove"/>).
    /// </summary>
    public Action? BeforeNextWrite
    {
        get => Volatile.Read(ref _beforeNextWrite);
        set => Volatile.Write(ref _beforeNextWrite, value);
    }

    /// <summary>Stores an item as if it had been sent; gives its identifier.</summary>
    public FeedbackId Seed(
        string senderEmail,
        FeedbackTopic topic,
        string message,
        DateTimeOffset sentAt,
        FeedbackState state = FeedbackState.Open,
        string? internalNote = null,
        FeedbackId? id = null)
    {
        if (!Email.TryParse(senderEmail, out var email))
        {
            throw new ArgumentException("Not a valid email.", nameof(senderEmail));
        }

        var item = new Item(id ?? new FeedbackId(Guid.NewGuid()), null, email, topic, message, sentAt)
        {
            IsResolved = state == FeedbackState.Resolved,
            InternalNote = internalNote,
        };
        lock (_gate)
        {
            _items.Add(item);
        }

        return item.Id;
    }

    /// <summary>Sets an item's state directly (for example to stage another administrator's resolve).</summary>
    public void SetState(FeedbackId id, FeedbackState state)
    {
        lock (_gate)
        {
            _items.Single(i => i.Id == id).IsResolved = state == FeedbackState.Resolved;
        }
    }

    /// <summary>Removes an item (as a deleted sender's cascade would).</summary>
    public void Remove(FeedbackId id)
    {
        lock (_gate)
        {
            _items.RemoveAll(i => i.Id == id);
        }
    }

    public Task AddAsync(AccountId sender, FeedbackTopic topic, FeedbackMessage message, DateTimeOffset sentAt, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        var email = _accounts?.FindById(sender)?.Email
            ?? (Email.TryParse($"sender-{sender.Value:N}@example.com", out var synthetic)
                ? synthetic
                : throw new InvalidOperationException("The synthetic email is not valid."));
        lock (_gate)
        {
            _addCalls++;
            _items.Add(new Item(new FeedbackId(Guid.NewGuid()), sender, email, topic, message.Value, sentAt));
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<FeedbackRecord>> ListAsync(FeedbackFilter filter, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _listCalls++;
            IReadOnlyList<FeedbackRecord> rows = Ordered(_items.Where(i => filter switch
                {
                    FeedbackFilter.Open => !i.IsResolved,
                    FeedbackFilter.Resolved => i.IsResolved,
                    FeedbackFilter.All => true,
                    _ => throw new ArgumentOutOfRangeException(nameof(filter), "The feedback filter is not defined."),
                }))
                .Select(ToRecord)
                .ToList();
            return Task.FromResult(rows);
        }
    }

    public Task<FeedbackRecord?> FindAsync(FeedbackId id, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _findCalls++;
            var item = _items.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(item is null ? null : ToRecord(item));
        }
    }

    public Task<int> CountOpenAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _countOpenCalls++;
            return Task.FromResult(_items.Count(i => !i.IsResolved));
        }
    }

    public Task<FeedbackStateChangeOutcome> TryResolveAsync(FeedbackId id, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        lock (_gate)
        {
            _resolveCalls++;
            return Task.FromResult(ChangeState(id, resolved: true));
        }
    }

    public Task<FeedbackStateChangeOutcome> TryReopenAsync(FeedbackId id, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        lock (_gate)
        {
            _reopenCalls++;
            return Task.FromResult(ChangeState(id, resolved: false));
        }
    }

    public Task<bool> TrySaveNoteAsync(FeedbackId id, InternalNote? note, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        lock (_gate)
        {
            _saveNoteCalls++;
            if (_items.FirstOrDefault(i => i.Id == id) is not { } item)
            {
                return Task.FromResult(false);
            }

            item.InternalNote = note?.Value;
            return Task.FromResult(true);
        }
    }

    private FeedbackStateChangeOutcome ChangeState(FeedbackId id, bool resolved)
    {
        if (_items.FirstOrDefault(i => i.Id == id) is not { } item)
        {
            return FeedbackStateChangeOutcome.NotFound;
        }

        if (item.IsResolved == resolved)
        {
            return resolved ? FeedbackStateChangeOutcome.AlreadyResolved : FeedbackStateChangeOutcome.AlreadyOpen;
        }

        item.IsResolved = resolved;
        return FeedbackStateChangeOutcome.Changed;
    }

    private int Read(ref int counter)
    {
        lock (_gate)
        {
            return counter;
        }
    }

    private void RunBeforeWrite() => Interlocked.Exchange(ref _beforeNextWrite, null)?.Invoke();

    /// <summary>Newest first, then by identifier descending in SQL Server's <c>uniqueidentifier</c> order.</summary>
    private static IEnumerable<Item> Ordered(IEnumerable<Item> items) =>
        items.OrderByDescending(i => i.SentAt).ThenByDescending(i => new SqlGuid(i.Id.Value));

    private static FeedbackRecord ToRecord(Item item) => new(
        item.Id,
        item.SenderEmail,
        item.Topic,
        item.Message,
        item.SentAt,
        item.IsResolved ? FeedbackState.Resolved : FeedbackState.Open,
        item.InternalNote);

    /// <summary>One stored item; <see cref="Sender"/> is set only for an item stored by <see cref="AddAsync"/>.</summary>
    private sealed class Item(FeedbackId id, AccountId? sender, Email senderEmail, FeedbackTopic topic, string message, DateTimeOffset sentAt)
    {
        public FeedbackId Id { get; } = id;

        public AccountId? Sender { get; } = sender;

        public Email SenderEmail { get; } = senderEmail;

        public FeedbackTopic Topic { get; } = topic;

        public string Message { get; } = message;

        public DateTimeOffset SentAt { get; } = sentAt;

        public bool IsResolved { get; set; }

        public string? InternalNote { get; set; }
    }
}

/// <summary>What <see cref="FakeFeedbackStore.AddAsync"/> received for one item.</summary>
public sealed record AddedFeedback(FeedbackId Id, AccountId Sender, FeedbackTopic Topic, string Message, DateTimeOffset SentAt);
