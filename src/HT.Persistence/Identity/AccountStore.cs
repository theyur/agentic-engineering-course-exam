using HT.Application.Accounts;
using HT.Domain.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Identity;

/// <summary>
/// The account store over Identity's user manager and the EF Core context (research R-05). Reads are
/// no-tracking, so they return the database's current state. The calls that need an <see cref="HtUser"/>
/// clear the change tracker before and after their work, so no instance outlives one call.
/// </summary>
internal sealed class AccountStore : IAccountStore
{
    private const string DuplicateUserNameCode = nameof(IdentityErrorDescriber.DuplicateUserName);
    private const string PasswordMismatchCode = nameof(IdentityErrorDescriber.PasswordMismatch);
    private const string ConcurrencyFailureCode = nameof(IdentityErrorDescriber.ConcurrencyFailure);

    private readonly HtDbContext _db;
    private readonly UserManager<HtUser> _users;

    public AccountStore(HtDbContext db, UserManager<HtUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken)
    {
        var user = await _db.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.NormalizedUserName == email.Value, cancellationToken)
            .ConfigureAwait(false);
        return user is null ? null : ToAccount(user);
    }

    public async Task<Account?> FindByIdAsync(AccountId id, CancellationToken cancellationToken)
    {
        var user = await _db.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id.Value, cancellationToken)
            .ConfigureAwait(false);
        return user is null ? null : ToAccount(user);
    }

    public async Task<CreateAccountOutcome> CreateAsync(
        Email email, Role role, string password, NewAccountProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _db.ChangeTracker.Clear();
        try
        {
            var user = new HtUser
            {
                Id = Guid.NewGuid(),
                UserName = email.Value,
                Email = email.Value,
                Role = role,

                // Written at insert only; afterwards only the stores' conditional statements write them (research R-04).
                Name = profile.Name?.Value,
                TimeZone = profile.TimeZone.Id,
                CreatedAt = profile.CreatedAt,
            };

            IdentityResult result;
            try
            {
                result = await _users.CreateAsync(user, password).ConfigureAwait(false);
            }
            catch (DbUpdateException exception) when (IsUniqueIndexViolation(exception))
            {
                return CreateAccountOutcome.EmailTaken;
            }

            if (result.Succeeded)
            {
                return CreateAccountOutcome.Created(ToAccount(user));
            }

            if (result.Errors.Any(e => e.Code == DuplicateUserNameCode))
            {
                return CreateAccountOutcome.EmailTaken;
            }

            throw new InvalidOperationException("Account creation failed: " + ErrorCodes(result));
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    // The password version is the security stamp read with the hash that was checked: every password change
    // renews it, and the session cookie carries it (HP-007).
    public async Task<PasswordVersion?> CheckPasswordAsync(AccountId id, string password, CancellationToken cancellationToken)
    {
        _db.ChangeTracker.Clear();
        try
        {
            var user = await _users.FindByIdAsync(id.Value.ToString()).ConfigureAwait(false);
            if (user is null || !await _users.CheckPasswordAsync(user, password).ConfigureAwait(false))
            {
                return null;
            }

            var stamp = await _users.GetSecurityStampAsync(user).ConfigureAwait(false);
            return string.IsNullOrEmpty(stamp)
                ? throw new InvalidOperationException("A stored account has no security stamp.")
                : new PasswordVersion(stamp);
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    public async Task<bool> ChangePasswordAsync(AccountId id, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        _db.ChangeTracker.Clear();
        try
        {
            var user = await _users.FindByIdAsync(id.Value.ToString()).ConfigureAwait(false);
            if (user is null || user.DeactivatedAt is not null)
            {
                return false;
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            var result = await _users.ChangePasswordAsync(user, currentPassword, newPassword).ConfigureAwait(false);
            if (result.Succeeded)
            {
                // Identity's update holds the account row until commit. Issuance uses that same row, so it is
                // ordered before both changes or after both changes.
                await McpCredentialStore.ClearSlotAsync(_db.Users.Where(u => u.Id == id.Value), cancellationToken)
                    .ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                return true;
            }

            // Slice 11 (research R-02): a deactivation renews the concurrency stamp, so a change that loaded the user before
            // it loses here; the use case reads the account again and tells the two apart.
            if (result.Errors.Any(e => e.Code is PasswordMismatchCode or ConcurrencyFailureCode))
            {
                return false;
            }

            throw new InvalidOperationException("Password change failed: " + ErrorCodes(result));
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    public async Task<bool> TrySaveSignInBlockAsync(
        AccountId id, SignInBlock expected, SignInBlock next, PasswordVersion? passwordVersion, CancellationToken cancellationToken)
    {
        var query = _db.Users.Where(u => u.Id == id.Value && u.FailedSignInCount == expected.FailedCount);
        query = expected.BlockedSince is { } since
            ? query.Where(u => u.SignInBlockedSince == since)
            : query.Where(u => u.SignInBlockedSince == null);
        if (passwordVersion is not null)
        {
            var stamp = passwordVersion.Value;
            query = query.Where(u => u.SecurityStamp == stamp);
        }

        var rows = await query.ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(u => u.FailedSignInCount, next.FailedCount)
                    .SetProperty(u => u.SignInBlockedSince, next.BlockedSince),
                cancellationToken)
            .ConfigureAwait(false);
        return rows == 1;
    }

    // One statement scoped by account: Identity's full-row update never writes Name (research R-04), so a password
    // change with a user loaded before this keeps the new name.
    public async Task<bool> TrySetNameAsync(AccountId id, AccountName? name, CancellationToken cancellationToken)
    {
        var value = name?.Value;
        var rows = await _db.Users.Where(u => u.Id == id.Value)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.Name, value), cancellationToken)
            .ConfigureAwait(false);
        return rows == 1;
    }

    private static Account ToAccount(HtUser user)
    {
        if (!Email.TryParse(user.UserName, out var email))
        {
            throw new InvalidOperationException("A stored account has no valid email.");
        }

        return new Account(
            new AccountId(user.Id),
            email,
            user.Role,
            new SignInBlock(user.FailedSignInCount, user.SignInBlockedSince))
        {
            StoredTimeZone = user.TimeZone,
            Name = user.Name,
            CreatedAt = user.CreatedAt,
            Deactivation = ToDeactivation(user.DeactivatedAt, user.DeactivationReason),
        };
    }

    // Slice 11 (research R-01): both columns null is Active, both set is Deactivated; the check constraint makes a half
    // state impossible, so one here is a fault. The message names no stored value (HP-010). The account administration
    // store's list reads the same two columns through it.
    internal static AccountDeactivation? ToDeactivation(DateTimeOffset? deactivatedAt, string? deactivationReason)
    {
        if (deactivatedAt is null && deactivationReason is null)
        {
            return null;
        }

        if (deactivatedAt is not { } at || !DeactivationReason.TryCreate(deactivationReason, out var reason, out _))
        {
            throw new InvalidOperationException("A stored account has an incomplete or invalid deactivation.");
        }

        return new AccountDeactivation(at, reason);
    }

    private static bool IsUniqueIndexViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };

    private static string ErrorCodes(IdentityResult result) => string.Join(", ", result.Errors.Select(e => e.Code));
}
