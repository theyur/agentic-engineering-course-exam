using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Records;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="ICommunityStore"/> (ADR 0006) with the stored rules of slice 9 research R-01 and
/// R-04. It keeps its own accounts, each seeded with its role and its participation (<see cref="AddAccount"/>) and with
/// goal facts built from Domain <see cref="Goal"/>s, records and <see cref="GoalExemptions"/> (<see cref="AddGoal"/>), so
/// a unit test can seed past facts the use cases would refuse. Like the real store, the reads give only accounts that
/// take part and are registered users, only goals on catalog habits, only records dated on or after the first record
/// date, and goals with no own name, endings with no note, and excusals and pauses with no reason.
/// <para>
/// The call counts (<see cref="ParticipationReads"/>, <see cref="ParticipationWrites"/>, <see cref="ParticipantReads"/>,
/// <see cref="ParticipantsReads"/>) and the owners each owner member was called with let an access test prove that a
/// refusal made no store call and that only the acting user's identifier reached the store.
/// <see cref="BeforeNextParticipantRead"/> simulates a change between two reads, and <see cref="RemoveAccount"/> an
/// account removed after the use case's access checks (its <see cref="FakeAccountStore"/> still finds it). Safe to call
/// from parallel tasks; it takes no other fake's lock.
/// </para>
/// </summary>
public sealed class FakeCommunityStore : ICommunityStore
{
    private readonly object _gate = new();
    private readonly Dictionary<AccountId, SeededAccount> _accounts = [];
    private readonly List<AccountId> _participationReadOwners = [];
    private readonly List<AccountId> _participationWriteOwners = [];
    private readonly List<AccountId> _participantReadOwners = [];
    private int _participantsReads;
    private Action? _beforeNextParticipantRead;

    /// <summary>Calls of <see cref="ReadParticipationAsync"/>.</summary>
    public int ParticipationReads
    {
        get
        {
            lock (_gate)
            {
                return _participationReadOwners.Count;
            }
        }
    }

    /// <summary>Calls of <see cref="TrySaveParticipationAsync"/>, refused ones included.</summary>
    public int ParticipationWrites
    {
        get
        {
            lock (_gate)
            {
                return _participationWriteOwners.Count;
            }
        }
    }

    /// <summary>Calls of <see cref="ReadParticipantAsync"/>.</summary>
    public int ParticipantReads
    {
        get
        {
            lock (_gate)
            {
                return _participantReadOwners.Count;
            }
        }
    }

    /// <summary>Calls of <see cref="ReadParticipantsAsync"/>.</summary>
    public int ParticipantsReads
    {
        get
        {
            lock (_gate)
            {
                return _participantsReads;
            }
        }
    }

    /// <summary>The owners <see cref="ReadParticipationAsync"/> was called with, in call order.</summary>
    public IReadOnlyList<AccountId> ParticipationReadOwners
    {
        get
        {
            lock (_gate)
            {
                return _participationReadOwners.ToList();
            }
        }
    }

    /// <summary>The owners <see cref="TrySaveParticipationAsync"/> was called with, in call order.</summary>
    public IReadOnlyList<AccountId> ParticipationWriteOwners
    {
        get
        {
            lock (_gate)
            {
                return _participationWriteOwners.ToList();
            }
        }
    }

    /// <summary>The owners <see cref="ReadParticipantAsync"/> was called with, in call order.</summary>
    public IReadOnlyList<AccountId> ParticipantReadOwners
    {
        get
        {
            lock (_gate)
            {
                return _participantReadOwners.ToList();
            }
        }
    }

    /// <summary>
    /// An action run once, at the start of the next <see cref="ReadParticipantAsync"/>, before it reads and outside this
    /// store's lock, and then cleared. A unit test sets it to change participation between a use case's two reads, for
    /// example with <see cref="TrySaveParticipationAsync"/>.
    /// </summary>
    public Action? BeforeNextParticipantRead
    {
        get => Volatile.Read(ref _beforeNextParticipantRead);
        set => Volatile.Write(ref _beforeNextParticipantRead, value);
    }

    /// <summary>
    /// Seeds an account with its role and its stored participation. Its name must not be held by another seeded account,
    /// as the unique index would refuse it.
    /// </summary>
    public void AddAccount(AccountId owner, Role role, CommunityParticipation participation)
    {
        ArgumentNullException.ThrowIfNull(participation);
        if (participation is { TakesPart: true, Name: null })
        {
            throw new ArgumentException("A participant needs a public display name.", nameof(participation));
        }

        lock (_gate)
        {
            if (_accounts.ContainsKey(owner))
            {
                throw new ArgumentException("The account is seeded already.", nameof(owner));
            }

            if (participation.Name is { } name && HolderOf(name) is not null)
            {
                throw new ArgumentException("Another account holds the name.", nameof(participation));
            }

            _accounts[owner] = new SeededAccount(role) { TakesPart = participation.TakesPart, Name = participation.Name };
        }
    }

    /// <summary>
    /// Seeds a goal of a seeded account with its records and exemptions, any dates included. Goals on custom habits,
    /// records before the first record date, own names, ending notes and reasons are kept here and left out by the reads,
    /// as the real store leaves them out.
    /// </summary>
    public void AddGoal(AccountId owner, Goal goal, IReadOnlyList<GoalRecord>? records = null, GoalExemptions? exemptions = null)
    {
        ArgumentNullException.ThrowIfNull(goal);
        if (goal.Owner != owner)
        {
            throw new ArgumentException("The goal belongs to another owner.", nameof(goal));
        }

        lock (_gate)
        {
            if (!_accounts.TryGetValue(owner, out var account))
            {
                throw new ArgumentException("The account is not seeded.", nameof(owner));
            }

            account.Goals.Add(new CommunityGoalFacts(goal, records?.ToList() ?? [], exemptions ?? GoalExemptions.None));
        }
    }

    /// <summary>Removes a seeded account with its goals, as an account deleted in another session would be.</summary>
    public void RemoveAccount(AccountId owner)
    {
        lock (_gate)
        {
            _accounts.Remove(owner);
        }
    }

    /// <summary>The stored participation of a seeded account, or null when there is none; for assertions only.</summary>
    public CommunityParticipation? ParticipationOf(AccountId owner)
    {
        lock (_gate)
        {
            return _accounts.TryGetValue(owner, out var account) ? new CommunityParticipation(account.TakesPart, account.Name) : null;
        }
    }

    public Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _participationReadOwners.Add(owner);
            return Task.FromResult(
                _accounts.TryGetValue(owner, out var account) ? new CommunityParticipation(account.TakesPart, account.Name) : null);
        }
    }

    /// <summary>
    /// The stored rules of research R-01: on replaces the name and its key, and gives
    /// <see cref="ParticipationWriteOutcome.NameTaken"/> with nothing changed when another account, also a former
    /// participant, holds the key; off changes only consent and keeps the name; no account gives
    /// <see cref="ParticipationWriteOutcome.NoAccount"/>.
    /// </summary>
    public Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
        AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _participationWriteOwners.Add(owner);
            if (takesPart && name is null)
            {
                throw new ArgumentException("Taking part needs a public display name.", nameof(name));
            }

            if (!_accounts.TryGetValue(owner, out var account))
            {
                return Task.FromResult(ParticipationWriteOutcome.NoAccount);
            }

            if (takesPart)
            {
                var holder = HolderOf(name!.Value);
                if (holder is { } other && other != owner)
                {
                    return Task.FromResult(ParticipationWriteOutcome.NameTaken);
                }

                account.Name = name;
            }

            account.TakesPart = takesPart;
            return Task.FromResult(ParticipationWriteOutcome.Saved);
        }
    }

    public Task<CommunityParticipantFacts?> ReadParticipantAsync(AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken)
    {
        Interlocked.Exchange(ref _beforeNextParticipantRead, null)?.Invoke();
        lock (_gate)
        {
            _participantReadOwners.Add(owner);
            return Task.FromResult(
                _accounts.TryGetValue(owner, out var account) && IsParticipant(account) ? FactsOf(account, recordsFrom) : null);
        }
    }

    public Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(DateOnly recordsFrom, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _participantsReads++;
            IReadOnlyList<CommunityParticipantFacts> facts = _accounts.Values
                .Where(IsParticipant)
                .Select(account => FactsOf(account, recordsFrom))
                .ToList();
            return Task.FromResult(facts);
        }
    }

    private static bool IsParticipant(SeededAccount account) => account is { TakesPart: true, Role: Role.RegisteredUser, Name: not null };

    /// <summary>The facts as the real store reads them: catalog-habit goals only, records from the first date, nothing private.</summary>
    private static CommunityParticipantFacts FactsOf(SeededAccount account, DateOnly recordsFrom) =>
        new(
            account.Name!.Value,
            account.Goals
                .Where(g => g.Goal.Habit.Kind == HabitKind.Catalog)
                .Select(g => new CommunityGoalFacts(
                    WithoutPrivateTexts(g.Goal),
                    g.Records.Where(r => r.Date >= recordsFrom).ToList(),
                    WithoutReasons(g.Exemptions)))
                .ToList());

    /// <summary>The goal with no own name and its endings with no note.</summary>
    private static Goal WithoutPrivateTexts(Goal goal) =>
        new(
            goal.Id,
            goal.Owner,
            goal.Habit,
            null,
            goal.Attempts
                .Select(a => a.Attempt.Ending is { } ending
                    ? a with { Attempt = a.Attempt with { Ending = new GoalEnding(ending.Date, ending.Outcome, null) } }
                    : a)
                .ToList());

    /// <summary>The excusals and pauses with no reason.</summary>
    private static GoalExemptions WithoutReasons(GoalExemptions exemptions) =>
        new(exemptions.Excusals.Select(e => e with { Reason = null }), exemptions.Pauses.Select(p => p with { Reason = null }));

    /// <summary>The seeded account that holds the name's key, or null; called under the lock.</summary>
    private AccountId? HolderOf(PublicDisplayName name)
    {
        foreach (var (id, account) in _accounts)
        {
            if (account.Name is { } held && string.Equals(held.Key, name.Key, StringComparison.Ordinal))
            {
                return id;
            }
        }

        return null;
    }

    private sealed class SeededAccount(Role role)
    {
        public Role Role { get; } = role;

        public bool TakesPart { get; set; }

        public PublicDisplayName? Name { get; set; }

        public List<CommunityGoalFacts> Goals { get; } = [];
    }
}
