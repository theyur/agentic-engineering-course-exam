using HT.Application.Mcp;
using HT.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Identity;

/// <summary>Uses the account row to serialize changes to its single credential slot.</summary>
internal sealed class McpCredentialStore(HtDbContext db) : IMcpCredentialStore
{
    public Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken) =>
        ActiveRegisteredUsers()
            .AsNoTracking()
            .Where(u => u.Id == owner.Value)
            .Select(u => new McpCredentialSlot(u.McpTokenIssuedAt, u.McpTokenExpiresAt))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<bool> ReplaceAsync(
        AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt, CancellationToken cancellationToken)
    {
        var changed = await ActiveRegisteredUsers()
            .Where(u => u.Id == owner.Value)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(u => u.McpTokenVerifier, verifier)
                    .SetProperty(u => u.McpTokenIssuedAt, issuedAt)
                    .SetProperty(u => u.McpTokenExpiresAt, expiresAt),
                cancellationToken)
            .ConfigureAwait(false);
        return changed == 1;
    }

    public async Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken) =>
        await ClearSlotAsync(ActiveRegisteredUsers().Where(u => u.Id == owner.Value), cancellationToken)
            .ConfigureAwait(false) == 1;

    public async Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var id = await ActiveRegisteredUsers()
            .AsNoTracking()
            .Where(u => u.McpTokenVerifier == verifier && u.McpTokenIssuedAt <= now && now < u.McpTokenExpiresAt)
            .Select(u => (Guid?)u.Id)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return id is { } owner ? new AccountId(owner) : null;
    }

    internal static Task<int> ClearSlotAsync(IQueryable<HtUser> users, CancellationToken cancellationToken) =>
        users.ExecuteUpdateAsync(
            setters => setters
                .SetProperty(u => u.McpTokenVerifier, (byte[]?)null)
                .SetProperty(u => u.McpTokenIssuedAt, (DateTimeOffset?)null)
                .SetProperty(u => u.McpTokenExpiresAt, (DateTimeOffset?)null),
            cancellationToken);

    private IQueryable<HtUser> ActiveRegisteredUsers() =>
        db.Users.Where(u => u.Role == Role.RegisteredUser && u.DeactivatedAt == null);
}
