using HT.Application.Administration;
using HT.Domain.Accounts;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IAccountAdministrationStore"/> over a <see cref="FakeAccountStore"/> (ADR 0006): its
/// rows are that store's accounts, so a deactivation here is seen by the account reads and the other way round. The
/// community participation the list shows is kept here per account (<see cref="SetParticipation"/>). Call counts per
/// member and a hook before the next write let a test assert what the use case did and stage a lost race. Safe to call
/// from parallel tasks.
/// </summary>
public sealed class FakeAccountAdministrationStore : IAccountAdministrationStore
{
    private readonly object _gate = new();
    private readonly FakeAccountStore _accounts;
    private readonly Dictionary<AccountId, (bool TakesPart, string? Name)> _participation = [];
    private Action? _beforeNextWrite;
    private int _listCalls;
    private int _findTargetCalls;
    private int _deactivateCalls;
    private int _reactivateCalls;

    public FakeAccountAdministrationStore(FakeAccountStore accounts)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        _accounts = accounts;
    }

    /// <summary>The account store whose accounts are this store's rows.</summary>
    public FakeAccountStore Accounts => _accounts;

    /// <summary>Calls of <see cref="ListRegisteredAsync"/>.</summary>
    public int ListCalls
    {
        get
        {
            lock (_gate)
            {
                return _listCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="FindTargetAsync"/>.</summary>
    public int FindTargetCalls
    {
        get
        {
            lock (_gate)
            {
                return _findTargetCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="TryDeactivateAsync"/>.</summary>
    public int DeactivateCalls
    {
        get
        {
            lock (_gate)
            {
                return _deactivateCalls;
            }
        }
    }

    /// <summary>Calls of <see cref="TryReactivateAsync"/>.</summary>
    public int ReactivateCalls
    {
        get
        {
            lock (_gate)
            {
                return _reactivateCalls;
            }
        }
    }

    /// <summary>Calls of every member.</summary>
    public int Calls
    {
        get
        {
            lock (_gate)
            {
                return _listCalls + _findTargetCalls + _deactivateCalls + _reactivateCalls;
            }
        }
    }

    /// <summary>
    /// Runs once, right before the next <see cref="TryDeactivateAsync"/> or <see cref="TryReactivateAsync"/> decides, so a
    /// test can stage a lost race (for example another administrator's deactivation with
    /// <see cref="FakeAccountStore.Deactivate"/>).
    /// </summary>
    public Action? BeforeNextWrite
    {
        get => Volatile.Read(ref _beforeNextWrite);
        set => Volatile.Write(ref _beforeNextWrite, value);
    }

    /// <summary>Sets an account's community participation and kept public display name, as the community store would.</summary>
    public void SetParticipation(AccountId account, bool takesPart, string? publicDisplayName)
    {
        lock (_gate)
        {
            _participation[account] = (takesPart, publicDisplayName);
        }
    }

    public Task<IReadOnlyList<RegisteredAccountRecord>> ListRegisteredAsync(AccountStateFilter filter, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _listCalls++;
            IReadOnlyList<RegisteredAccountRecord> rows = _accounts.Accounts
                .Where(a => a.Role == Role.RegisteredUser)
                .Where(a => filter switch
                {
                    AccountStateFilter.Active => a.Deactivation is null,
                    AccountStateFilter.Deactivated => a.Deactivation is not null,
                    _ => true,
                })
                .OrderBy(a => a.Email.Value, StringComparer.Ordinal)
                .Select(a =>
                {
                    var (takesPart, name) = _participation.GetValueOrDefault(a.Id);
                    return new RegisteredAccountRecord(a.Id, a.Email, a.CreatedAt, a.StoredTimeZone, a.Deactivation, takesPart, name);
                })
                .ToList();
            return Task.FromResult(rows);
        }
    }

    public Task<AccountTarget?> FindTargetAsync(AccountId account, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _findTargetCalls++;
            return Task.FromResult(Target(account));
        }
    }

    public Task<AccountStateChangeOutcome> TryDeactivateAsync(
        AccountId account, DateTimeOffset at, DeactivationReason reason, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        lock (_gate)
        {
            _deactivateCalls++;
            var outcome = Target(account) switch
            {
                null => AccountStateChangeOutcome.NotFound,
                { Role: Role.Administrator } => AccountStateChangeOutcome.Administrator,
                { IsDeactivated: true } => AccountStateChangeOutcome.AlreadyDeactivated,
                _ => AccountStateChangeOutcome.Changed,
            };
            if (outcome == AccountStateChangeOutcome.Changed)
            {
                _accounts.Deactivate(account, at, reason.Value);
            }

            return Task.FromResult(outcome);
        }
    }

    public Task<AccountStateChangeOutcome> TryReactivateAsync(AccountId account, CancellationToken cancellationToken)
    {
        RunBeforeWrite();
        lock (_gate)
        {
            _reactivateCalls++;
            var outcome = Target(account) switch
            {
                null => AccountStateChangeOutcome.NotFound,
                { Role: Role.Administrator } => AccountStateChangeOutcome.Administrator,
                { IsDeactivated: false } => AccountStateChangeOutcome.AlreadyActive,
                _ => AccountStateChangeOutcome.Changed,
            };
            if (outcome == AccountStateChangeOutcome.Changed)
            {
                _accounts.Reactivate(account);
            }

            return Task.FromResult(outcome);
        }
    }

    private void RunBeforeWrite() => Interlocked.Exchange(ref _beforeNextWrite, null)?.Invoke();

    /// <summary>The stored target from the account store's list (never a synthesized signed-in user).</summary>
    private AccountTarget? Target(AccountId account) =>
        _accounts.Accounts.FirstOrDefault(a => a.Id == account) is { } stored
            ? new AccountTarget(stored.Role, stored.Deactivation is not null)
            : null;
}
