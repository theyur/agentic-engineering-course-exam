using System.Data.Common;
using HT.Application.Administration;
using HT.Domain.Accounts;
using HT.Persistence.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Administration;

/// <summary>
/// The account administration store (slice 11 research R-02, R-09; ADR 0033). The list is one no-tracking statement over
/// <c>AspNetUsers</c>, limited to the registered-user role, selecting only the record's columns. Deactivate and reactivate
/// are one conditional <c>UPDATE</c> each, so a race is settled by the <c>WHERE</c>: deactivate writes the reason, its
/// time and new security and concurrency stamps (the security stamp ends the account's sessions, the concurrency stamp
/// makes a password change that loaded the row before lose, R-02); reactivate clears both values and writes a new
/// concurrency stamp. Deactivation also clears the MCP token slot (F014 FR-009). Logs nothing; every database fault becomes an exception that
/// names the SQL error number only, with no inner exception and no value (HP-010).
/// </summary>
internal sealed class AccountAdministrationStore : IAccountAdministrationStore
{
    private const string ReadFailed = "Reading accounts failed";
    private const string SaveFailed = "Saving an account state failed";

    private readonly HtDbContext _db;

    public AccountAdministrationStore(HtDbContext db) => _db = db;

    public Task<IReadOnlyList<RegisteredAccountRecord>> ListRegisteredAsync(AccountStateFilter filter, CancellationToken cancellationToken) =>
        RunAsync<IReadOnlyList<RegisteredAccountRecord>>(async () =>
        {
            var users = _db.Users.AsNoTracking().Where(u => u.Role == Role.RegisteredUser);
            users = filter switch
            {
                AccountStateFilter.All => users,
                AccountStateFilter.Active => users.Where(u => u.DeactivatedAt == null),
                AccountStateFilter.Deactivated => users.Where(u => u.DeactivatedAt != null),
                _ => throw new ArgumentOutOfRangeException(nameof(filter), "The account filter is not defined."),
            };

            // The stored email is its lower-case normal form (slice 1 FR-003), so the normalized column's order is the
            // email order ignoring case; the identifier only makes the order total.
            var rows = await users
                .OrderBy(u => u.NormalizedUserName)
                .ThenBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.CreatedAt,
                    u.TimeZone,
                    u.DeactivatedAt,
                    u.DeactivationReason,
                    u.TakesPartInCommunity,
                    u.PublicDisplayName,
                })
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return rows
                .Select(r => new RegisteredAccountRecord(
                    new AccountId(r.Id),
                    Email.TryParse(r.UserName, out var email)
                        ? email
                        : throw new InvalidOperationException("A stored account has no valid email."),
                    r.CreatedAt,
                    r.TimeZone,
                    AccountStore.ToDeactivation(r.DeactivatedAt, r.DeactivationReason),
                    r.TakesPartInCommunity,
                    r.PublicDisplayName))
                .ToList();
        }, ReadFailed);

    public Task<AccountTarget?> FindTargetAsync(AccountId account, CancellationToken cancellationToken) =>
        RunAsync(() => ReadTargetAsync(account, cancellationToken), ReadFailed);

    public Task<AccountStateChangeOutcome> TryDeactivateAsync(
        AccountId account, DateTimeOffset at, DeactivationReason reason, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var id = account.Value;
            var text = reason.Value;
            var securityStamp = NewStamp();
            var concurrencyStamp = NewStamp();
            var changed = await _db.Users
                .Where(u => u.Id == id && u.Role == Role.RegisteredUser && u.DeactivatedAt == null)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(u => u.DeactivatedAt, at)
                        .SetProperty(u => u.DeactivationReason, text)
                        .SetProperty(u => u.McpTokenVerifier, (byte[]?)null)
                        .SetProperty(u => u.McpTokenIssuedAt, (DateTimeOffset?)null)
                        .SetProperty(u => u.McpTokenExpiresAt, (DateTimeOffset?)null)
                        .SetProperty(u => u.SecurityStamp, securityStamp)
                        .SetProperty(u => u.ConcurrencyStamp, concurrencyStamp),
                    cancellationToken)
                .ConfigureAwait(false);
            return changed == 1 ? AccountStateChangeOutcome.Changed : await UnchangedAsync(account, cancellationToken).ConfigureAwait(false);
        }, SaveFailed);

    public Task<AccountStateChangeOutcome> TryReactivateAsync(AccountId account, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var id = account.Value;
            var concurrencyStamp = NewStamp();
            var changed = await _db.Users
                .Where(u => u.Id == id && u.Role == Role.RegisteredUser && u.DeactivatedAt != null)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(u => u.DeactivatedAt, (DateTimeOffset?)null)
                        .SetProperty(u => u.DeactivationReason, (string?)null)
                        .SetProperty(u => u.ConcurrencyStamp, concurrencyStamp),
                    cancellationToken)
                .ConfigureAwait(false);
            return changed == 1 ? AccountStateChangeOutcome.Changed : await UnchangedAsync(account, cancellationToken).ConfigureAwait(false);
        }, SaveFailed);

    private async Task<AccountTarget?> ReadTargetAsync(AccountId account, CancellationToken cancellationToken)
    {
        var id = account.Value;
        var row = await _db.Users.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new { u.Role, IsDeactivated = u.DeactivatedAt != null })
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return row is null ? null : new AccountTarget(row.Role, row.IsDeactivated);
    }

    /// <summary>Why a conditional statement changed no row, from a second read of the target (research R-02).</summary>
    private async Task<AccountStateChangeOutcome> UnchangedAsync(AccountId account, CancellationToken cancellationToken) =>
        await ReadTargetAsync(account, cancellationToken).ConfigureAwait(false) switch
        {
            null => AccountStateChangeOutcome.NotFound,
            { Role: Role.Administrator } => AccountStateChangeOutcome.Administrator,
            { IsDeactivated: true } => AccountStateChangeOutcome.AlreadyDeactivated,
            _ => AccountStateChangeOutcome.AlreadyActive,
        };

    /// <summary>A new stamp value, as Identity's stamps are opaque random strings.</summary>
    private static string NewStamp() => Guid.NewGuid().ToString("N").ToUpperInvariant();

    /// <summary>Runs a statement; a database fault becomes an exception that names <paramref name="what"/> and the SQL error number only (HP-010).</summary>
    private static async Task<T> RunAsync<T>(Func<Task<T>> action, string what)
    {
        int number;
        try
        {
            return await action().ConfigureAwait(false);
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

        throw new InvalidOperationException($"{what} (SQL error {number}).");
    }
}
