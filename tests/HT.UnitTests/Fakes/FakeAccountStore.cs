using HT.Application.Accounts;
using HT.Domain.Accounts;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IAccountStore"/> (ADR 0006). Accounts are keyed by email, passwords are
/// kept as given. Hooks let a test simulate parallel attempts and registrations; counters let it assert what
/// the use case did. Safe to call from parallel tasks.
/// </summary>
public sealed class FakeAccountStore : IAccountStore
{
    private readonly object _gate = new();
    private readonly Dictionary<Email, Entry> _byEmail = [];
    private int _savesToLose;
    private bool _nextLostSaveIsOne = true;
    private DateTimeOffset? _blockOnNextSave;
    private bool _takeEmailOnNextCreate;
    private string? _passwordAfterNextCheck;
    private Action? _beforeNextFindById;
    private AccountDeactivation? _deactivateOnNextPasswordChange;
    private AccountDeactivation? _deactivateAfterNextCheck;
    private AccountDeactivation? _deactivateBeforeNextCheck;

    /// <summary>Calls of <see cref="TrySaveSignInBlockAsync"/>, lost ones included.</summary>
    public int SaveCount { get; private set; }

    /// <summary>Calls of <see cref="TrySaveSignInBlockAsync"/> that changed the stored state.</summary>
    public int SuccessfulSaveCount { get; private set; }

    /// <summary>Calls of <see cref="CheckPasswordAsync"/>.</summary>
    public int PasswordCheckCount { get; private set; }

    /// <summary>Calls of <see cref="ChangePasswordAsync"/>.</summary>
    public int PasswordChangeCount { get; private set; }

    /// <summary>Calls of <see cref="CreateAsync"/>.</summary>
    public int CreateCount { get; private set; }

    /// <summary>Calls of <see cref="TrySetNameAsync"/>.</summary>
    public int NameWriteCount { get; private set; }

    /// <summary>
    /// Off by default. When on, <see cref="FindByIdAsync"/> of an identifier no account has answers a registered user
    /// with no stored time zone, no name and no creation time, and keeps it, so a later write (a goal's first time
    /// zone) sticks. The bUnit page tests sign in with fresh identifiers that no store holds; unit tests keep it off,
    /// so the rule for a missing account stays tested.
    /// </summary>
    public bool KnowsEverySignedInUser { get; set; }

    public IReadOnlyList<Account> Accounts
    {
        get
        {
            lock (_gate)
            {
                return _byEmail.Values.Select(e => e.Account).ToList();
            }
        }
    }

    /// <summary>
    /// Makes the next <paramref name="count"/> saves lose a race. Before each lost save the stored state moves to
    /// (1, none) or (0, none), alternating, as a parallel failure or success would; then the save returns false.
    /// </summary>
    public void LoseNextSaves(int count)
    {
        lock (_gate)
        {
            _savesToLose = count;
        }
    }

    /// <summary>Makes the next save store (5, <paramref name="at"/>), as a parallel fifth failure would, then return false.</summary>
    public void BlockOnNextSave(DateTimeOffset at)
    {
        lock (_gate)
        {
            _blockOnNextSave = at;
        }
    }

    /// <summary>
    /// Makes the next create store the account, as a parallel registration would, then return EmailTaken.
    /// A lookup before it still finds nothing.
    /// </summary>
    public void TakeEmailOnNextCreate()
    {
        lock (_gate)
        {
            _takeEmailOnNextCreate = true;
        }
    }

    /// <summary>
    /// Makes the next password check return its verdict and then change the password to
    /// <paramref name="newPassword"/>, as a password change in another session right after the check would.
    /// </summary>
    public void ChangePasswordAfterNextCheck(string newPassword)
    {
        lock (_gate)
        {
            _passwordAfterNextCheck = newPassword;
        }
    }

    /// <summary>
    /// Adds an account directly, for arranging a test. <paramref name="timeZone"/> is its stored time zone; null is an
    /// account created before slice 4, which has the installation's default. <paramref name="name"/> and
    /// <paramref name="createdAt"/> are its stored name and creation time (null for none).
    /// </summary>
    public Account Add(
        string email,
        string password,
        Role role = Role.RegisteredUser,
        SignInBlock? block = null,
        string? timeZone = null,
        string? name = null,
        DateTimeOffset? createdAt = null)
    {
        if (!Email.TryParse(email, out var parsed))
        {
            throw new ArgumentException("Not a valid email.", nameof(email));
        }

        lock (_gate)
        {
            var account = new Account(new AccountId(Guid.NewGuid()), parsed, role, block ?? SignInBlock.None)
            {
                StoredTimeZone = timeZone,
                Name = name,
                CreatedAt = createdAt,
            };
            _byEmail.Add(parsed, new Entry(account, password));
            return account;
        }
    }

    /// <summary>
    /// Adds an account under a given identifier, for arranging a test that needs the account behind a known acting
    /// user (slice 11: the page services' signed-in administrator, whose stored role the new services check).
    /// </summary>
    public Account AddAt(AccountId id, string email, Role role, string password = "unused-password")
    {
        if (!Email.TryParse(email, out var parsed))
        {
            throw new ArgumentException("Not a valid email.", nameof(email));
        }

        lock (_gate)
        {
            if (FindEntry(id) is not null)
            {
                throw new InvalidOperationException("An account with this identifier exists.");
            }

            var account = new Account(id, parsed, role, SignInBlock.None);
            _byEmail.Add(parsed, new Entry(account, password));
            return account;
        }
    }

    /// <summary>
    /// Slice 11: deactivates a stored account, as the account administration store does: sets
    /// <see cref="Account.Deactivation"/> and renews the password version (the security stamp, research R-02).
    /// </summary>
    public void Deactivate(AccountId id, DateTimeOffset at, string reason)
    {
        var deactivation = new AccountDeactivation(at, ReasonOf(reason));
        lock (_gate)
        {
            var entry = FindEntry(id) ?? throw new InvalidOperationException("No such account.");
            entry.Deactivate(deactivation);
        }
    }

    /// <summary>Slice 11: reactivates a stored account (clears <see cref="Account.Deactivation"/>), as the store does.</summary>
    public void Reactivate(AccountId id)
    {
        lock (_gate)
        {
            var entry = FindEntry(id) ?? throw new InvalidOperationException("No such account.");
            entry.Account = entry.Account with { Deactivation = null };
        }
    }

    /// <summary>
    /// Slice 11: runs <paramref name="action"/> once, right before the next <see cref="FindByIdAsync"/> reads, so a test
    /// can stage a change in between (for example "deactivated in between" with <see cref="Deactivate"/>).
    /// </summary>
    public void BeforeNextFindById(Action action)
    {
        lock (_gate)
        {
            _beforeNextFindById = action;
        }
    }

    /// <summary>
    /// Slice 11 (research R-02): makes the next <see cref="ChangePasswordAsync"/> deactivate the account first and then
    /// return false without changing the password, as a password change that loses to a deactivation does (Identity's
    /// concurrency failure).
    /// </summary>
    public void DeactivateOnNextPasswordChange(DateTimeOffset at, string reason)
    {
        var deactivation = new AccountDeactivation(at, ReasonOf(reason));
        lock (_gate)
        {
            _deactivateOnNextPasswordChange = deactivation;
        }
    }

    /// <summary>
    /// Slice 11 (research R-04): makes the next <see cref="CheckPasswordAsync"/> return its verdict and then deactivate the
    /// account (renewing its password version), as a deactivation right between a sign-in's password check and its save
    /// would.
    /// </summary>
    public void DeactivateAfterNextCheck(DateTimeOffset at, string reason)
    {
        var deactivation = new AccountDeactivation(at, ReasonOf(reason));
        lock (_gate)
        {
            _deactivateAfterNextCheck = deactivation;
        }
    }

    /// <summary>
    /// Slice 11 (research R-04): makes the next <see cref="CheckPasswordAsync"/> deactivate the account first (renewing its
    /// password version) and then check against the new version, as a deactivation right between a sign-in's email lookup
    /// and its password check would.
    /// </summary>
    public void DeactivateBeforeNextCheck(DateTimeOffset at, string reason)
    {
        var deactivation = new AccountDeactivation(at, ReasonOf(reason));
        lock (_gate)
        {
            _deactivateBeforeNextCheck = deactivation;
        }
    }

    /// <summary>Sets the stored time zone (null for none), for arranging a test and for the goal fake's first goal.</summary>
    public void SetStoredTimeZone(AccountId id, string? timeZone)
    {
        lock (_gate)
        {
            var entry = FindEntry(id) ?? throw new InvalidOperationException("No such account.");
            entry.Account = entry.Account with { StoredTimeZone = timeZone };
        }
    }

    /// <summary>
    /// The stored account with this identifier, or null; with <see cref="KnowsEverySignedInUser"/>, an unknown
    /// identifier gives a new registered user that is kept from then on.
    /// </summary>
    public Account? FindById(AccountId id)
    {
        lock (_gate)
        {
            if (FindEntry(id) is { } entry)
            {
                return entry.Account;
            }

            if (!KnowsEverySignedInUser)
            {
                return null;
            }

            if (!Email.TryParse($"signed-in-{id.Value:N}@example.com", out var email))
            {
                throw new InvalidOperationException("The synthetic email is not valid.");
            }

            var account = new Account(id, email, Role.RegisteredUser, SignInBlock.None);
            _byEmail.Add(email, new Entry(account, Guid.NewGuid().ToString("N")));
            return account;
        }
    }

    /// <summary>Sets the stored block state, for arranging a test.</summary>
    public void SetSignInBlock(AccountId id, SignInBlock block)
    {
        lock (_gate)
        {
            var entry = FindEntry(id) ?? throw new InvalidOperationException("No such account.");
            entry.Account = entry.Account with { SignInBlock = block };
        }
    }

    /// <summary>The stored account with this email, or null.</summary>
    public Account? Find(string email)
    {
        if (!Email.TryParse(email, out var parsed))
        {
            return null;
        }

        lock (_gate)
        {
            return _byEmail.TryGetValue(parsed, out var entry) ? entry.Account : null;
        }
    }

    /// <summary>The stored password of this account, or null.</summary>
    public string? PasswordOf(AccountId id)
    {
        lock (_gate)
        {
            return FindEntry(id)?.Password;
        }
    }

    public Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            return Task.FromResult(_byEmail.TryGetValue(email, out var entry) ? entry.Account : null);
        }
    }

    public Task<Account?> FindByIdAsync(AccountId id, CancellationToken cancellationToken)
    {
        Action? before;
        lock (_gate)
        {
            before = _beforeNextFindById;
            _beforeNextFindById = null;
        }

        before?.Invoke();
        return Task.FromResult(FindById(id));
    }

    public Task<CreateAccountOutcome> CreateAsync(
        Email email, Role role, string password, NewAccountProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        lock (_gate)
        {
            CreateCount++;
            if (_byEmail.ContainsKey(email))
            {
                return Task.FromResult(CreateAccountOutcome.EmailTaken);
            }

            var account = new Account(new AccountId(Guid.NewGuid()), email, role, SignInBlock.None)
            {
                StoredTimeZone = profile.TimeZone.Id,
                Name = profile.Name?.Value,
                CreatedAt = profile.CreatedAt,
            };
            _byEmail.Add(email, new Entry(account, password));

            if (_takeEmailOnNextCreate)
            {
                _takeEmailOnNextCreate = false;
                return Task.FromResult(CreateAccountOutcome.EmailTaken);
            }

            return Task.FromResult(CreateAccountOutcome.Created(account));
        }
    }

    public Task<PasswordVersion?> CheckPasswordAsync(AccountId id, string password, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            PasswordCheckCount++;
            var entry = FindEntry(id);
            if (entry is not null && _deactivateBeforeNextCheck is { } before)
            {
                _deactivateBeforeNextCheck = null;
                entry.Deactivate(before);
            }

            var version = entry is not null && string.Equals(entry.Password, password, StringComparison.Ordinal)
                ? entry.PasswordVersion
                : null;

            if (entry is not null && _passwordAfterNextCheck is { } changed)
            {
                _passwordAfterNextCheck = null;
                entry.ChangePassword(changed);
            }

            if (entry is not null && _deactivateAfterNextCheck is { } deactivation)
            {
                _deactivateAfterNextCheck = null;
                entry.Deactivate(deactivation);
            }

            return Task.FromResult(version);
        }
    }

    public Task<bool> ChangePasswordAsync(AccountId id, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            PasswordChangeCount++;
            var entry = FindEntry(id);
            if (entry is not null && _deactivateOnNextPasswordChange is { } deactivation)
            {
                _deactivateOnNextPasswordChange = null;
                entry.Deactivate(deactivation);
                return Task.FromResult(false);
            }

            if (entry is null || !string.Equals(entry.Password, currentPassword, StringComparison.Ordinal))
            {
                return Task.FromResult(false);
            }

            entry.ChangePassword(newPassword);
            return Task.FromResult(true);
        }
    }

    public Task<bool> TrySaveSignInBlockAsync(
        AccountId id, SignInBlock expected, SignInBlock next, PasswordVersion? passwordVersion, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            SaveCount++;
            var entry = FindEntry(id);
            if (entry is null)
            {
                return Task.FromResult(false);
            }

            if (_blockOnNextSave is { } at)
            {
                _blockOnNextSave = null;
                entry.Account = entry.Account with { SignInBlock = new SignInBlock(SignInBlock.FailuresToBlock, at) };
                return Task.FromResult(false);
            }

            if (_savesToLose > 0)
            {
                _savesToLose--;
                var moved = _nextLostSaveIsOne ? new SignInBlock(1, null) : SignInBlock.None;
                _nextLostSaveIsOne = !_nextLostSaveIsOne;
                entry.Account = entry.Account with { SignInBlock = moved };
                return Task.FromResult(false);
            }

            if (entry.Account.SignInBlock != expected
                || (passwordVersion is not null && passwordVersion != entry.PasswordVersion))
            {
                return Task.FromResult(false);
            }

            entry.Account = entry.Account with { SignInBlock = next };
            SuccessfulSaveCount++;
            return Task.FromResult(true);
        }
    }

    public Task<bool> TrySetNameAsync(AccountId id, AccountName? name, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            NameWriteCount++;
            var entry = FindEntry(id);
            if (entry is null)
            {
                return Task.FromResult(false);
            }

            entry.Account = entry.Account with { Name = name?.Value };
            return Task.FromResult(true);
        }
    }

    private Entry? FindEntry(AccountId id) => _byEmail.Values.FirstOrDefault(e => e.Account.Id == id);

    private static DeactivationReason ReasonOf(string reason) =>
        DeactivationReason.TryCreate(reason, out var value, out _)
            ? value
            : throw new ArgumentException("Not a valid deactivation reason.", nameof(reason));

    private sealed class Entry(Account account, string password)
    {
        private int _stampRenewals;

        public Account Account { get; set; } = account;

        public string Password { get; private set; } = password;

        /// <summary>Renewed by every password change and every deactivation, like the security stamp.</summary>
        public PasswordVersion PasswordVersion => new($"{Account.Id.Value:N}-{_stampRenewals}");

        public void ChangePassword(string newPassword)
        {
            Password = newPassword;
            _stampRenewals++;
        }

        public void Deactivate(AccountDeactivation deactivation)
        {
            Account = Account with { Deactivation = deactivation };
            _stampRenewals++;
        }
    }
}
