using HT.Domain.Accounts;
using HT.Domain.Time;

namespace HT.Application.Accounts;

/// <summary>
/// The account use cases for anonymous visitors and signed-in users (ADR 0005). Each use case for a signed-in
/// user takes the acting user first and acts only on its account.
/// </summary>
public sealed class AccountService
{
    /// <summary>Save attempts per sign-in; after this many lost races the sign-in fails closed (research R-05).</summary>
    private const int MaxSignInSaves = 10;

    private readonly IAccountStore _store;
    private readonly TimeProvider _timeProvider;
    private readonly InstallationTimeZone _defaultTimeZone;

    public AccountService(IAccountStore store, TimeProvider timeProvider, InstallationTimeZone defaultTimeZone)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(defaultTimeZone);
        _store = store;
        _timeProvider = timeProvider;
        _defaultTimeZone = defaultTimeZone;
    }

    /// <summary>
    /// Registers an anonymous visitor (FR-001 to FR-004) with no time zone and no name: the same as
    /// <see cref="RegisterAsync(string?, string?, string?, string?, CancellationToken)"/> with both null, so slice 1's
    /// outcomes are unchanged (FR-019).
    /// </summary>
    public Task<RegistrationResult> RegisterAsync(string? email, string? password, CancellationToken cancellationToken) =>
        RegisterAsync(email, password, null, null, cancellationToken);

    /// <summary>
    /// Registers an anonymous visitor (FR-001 to FR-004, FR-024, FR-025, FR-028). Checks, in order: a valid email, the
    /// password rule, the email not taken, then the name at most 60 characters after trimming. A registration that
    /// loses a race for the email gives <see cref="RegistrationOutcome.EmailTaken"/>. A time zone that is not a named
    /// time zone is not refused: the account gets the installation's default (FR-025). The account records the
    /// supplied current time as its creation time (FR-030).
    /// </summary>
    public async Task<RegistrationResult> RegisterAsync(
        string? email, string? password, string? timeZone, string? name, CancellationToken cancellationToken)
    {
        if (!Email.TryParse(email, out var parsed))
        {
            return RegistrationResult.InvalidEmail;
        }

        if (!PasswordRule.IsMet(password))
        {
            return RegistrationResult.PasswordRuleNotMet;
        }

        if (await _store.FindByEmailAsync(parsed, cancellationToken) is not null)
        {
            return RegistrationResult.EmailTaken;
        }

        if (!AccountName.TryCreate(name, out var accountName, out _))
        {
            return RegistrationResult.NameTooLong;
        }

        var zone = NamedTimeZone.TryParse(timeZone, out var chosen) ? chosen : _defaultTimeZone.Value;
        var profile = new NewAccountProfile(accountName, zone, _timeProvider.GetUtcNow());
        var created = await _store.CreateAsync(parsed, Role.RegisteredUser, password!, profile, cancellationToken);
        return created.Account is { } account
            ? RegistrationResult.Registered(account.Id)
            : RegistrationResult.EmailTaken;
    }

    /// <summary>
    /// Signs an account in by email and password (FR-005 to FR-008), following research R-05: one time per
    /// attempt, a blocked account is refused without a password check, the password is checked once, and the
    /// next block state is saved with compare-and-swap, re-reading after a lost race. A correct check is bound to
    /// the password version it was made against: after a password change every save loses, so the attempt fails
    /// closed (HP-007). Every failure gives the same result.
    /// </summary>
    public async Task<SignInResult> SignInAsync(string? email, string? password, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();

        if (!Email.TryParse(email, out var parsed)
            || await _store.FindByEmailAsync(parsed, cancellationToken) is not { } account)
        {
            return SignInResult.Failed;
        }

        var state = account.SignInBlock.SettledAt(now);
        if (state.IsBlockedAt(now))
        {
            return SignInResult.Failed;
        }

        var candidate = password ?? string.Empty;
        var passwordVersion = await _store.CheckPasswordAsync(account.Id, candidate, cancellationToken);
        var checkedAfterDeactivation = false;

        for (var save = 0; save < MaxSignInSaves; save++)
        {
            var next = passwordVersion is not null ? SignInBlock.AfterSuccess() : state.AfterFailureAt(now);
            if (await _store.TrySaveSignInBlockAsync(account.Id, account.SignInBlock, next, passwordVersion, cancellationToken))
            {
                // Slice 11 (FR-030): a correct password resets the count as for a success, then a deactivated account
                // gets its notice and no acting user.
                if (passwordVersion is null)
                {
                    return SignInResult.Failed;
                }

                if (account.Deactivation is not null)
                {
                    return SignInResult.Deactivated;
                }

                // A deactivation between the email lookup and the password check renewed the version before the check,
                // so the save above won with it while this account still reads active: read it once more before a
                // session is issued (research R-04).
                return await _store.FindByIdAsync(account.Id, cancellationToken) switch
                {
                    null => SignInResult.Failed,
                    { Deactivation: not null } => SignInResult.Deactivated,
                    { } current => SignInResult.SignedIn(current, passwordVersion),
                };
            }

            if (await _store.FindByIdAsync(account.Id, cancellationToken) is not { } reread)
            {
                return SignInResult.Failed;
            }

            account = reread;
            state = account.SignInBlock.SettledAt(now);
            if (state.IsBlockedAt(now))
            {
                return SignInResult.Failed;
            }

            // Slice 11 (research R-04): a deactivation between the check and the save renewed the password version, so
            // the save lost. Deactivation does not change the password, so it is checked once more against the new
            // version: correct resets the count and gives the notice, wrong counts a failure. A re-read active account
            // keeps slice 1's rule: a changed version is never checked again, so the attempt fails closed (HP-007).
            if (account.Deactivation is not null && passwordVersion is not null && !checkedAfterDeactivation)
            {
                checkedAfterDeactivation = true;
                passwordVersion = await _store.CheckPasswordAsync(account.Id, candidate, cancellationToken);
            }
        }

        // Ten lost races in a row, or a password changed after the check: fail closed, nothing saved.
        return SignInResult.Failed;
    }

    /// <summary>
    /// Reads the acting user's own email and role (FR-009 to FR-012, FR-015). It reads only the account of
    /// <paramref name="actingUser"/>, whatever its role. An anonymous visitor, or an account that no longer
    /// exists, is not signed in; a deactivated account is refused (slice 11, FR-031).
    /// </summary>
    public async Task<AccountDetailsResult> GetAccountDetailsAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var acting = await ActingAccountCheck.CheckAsync(_store, actingUser, cancellationToken);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return AccountDetailsResult.Deactivated;
        }

        if (acting.Account is not { } account)
        {
            return AccountDetailsResult.NotSignedIn;
        }

        return AccountDetailsResult.Found(new AccountDetails(account.Email.Value, account.Role));
    }

    /// <summary>
    /// Changes the acting user's own password (FR-010, FR-011, FR-013). Checks, in order: a signed-in account
    /// that still exists, an account that is not deactivated (slice 11, FR-031), the current password, the password
    /// rule. Only the account of <paramref name="actingUser"/> is changed; the store renews its security stamp, so its
    /// other sessions end.
    /// </summary>
    public async Task<PasswordChangeResult> ChangePasswordAsync(
        ActingUser actingUser, string? currentPassword, string? newPassword, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var acting = await ActingAccountCheck.CheckAsync(_store, actingUser, cancellationToken);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return PasswordChangeResult.Deactivated;
        }

        if (acting.Account is not { } account)
        {
            return PasswordChangeResult.NotSignedIn;
        }

        var current = currentPassword ?? string.Empty;
        if (await _store.CheckPasswordAsync(account.Id, current, cancellationToken) is null)
        {
            return PasswordChangeResult.CurrentPasswordWrong;
        }

        if (!PasswordRule.IsMet(newPassword))
        {
            return PasswordChangeResult.PasswordRuleNotMet;
        }

        if (await _store.ChangePasswordAsync(account.Id, current, newPassword!, cancellationToken))
        {
            return PasswordChangeResult.Changed;
        }

        // False when the password changed between the check and the change, for example in another session, or (slice 11,
        // research R-02) when a deactivation renewed the account's stamps meanwhile: the account is read again to tell
        // the two apart.
        var again = await ActingAccountCheck.CheckAsync(_store, actingUser, cancellationToken);
        return again.State == ActingAccountState.Deactivated
            ? PasswordChangeResult.Deactivated
            : PasswordChangeResult.CurrentPasswordWrong;
    }
}
