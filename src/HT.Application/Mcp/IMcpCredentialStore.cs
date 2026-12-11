using HT.Domain.Accounts;

namespace HT.Application.Mcp;

/// <summary>Account-owned credential persistence. The verifier is one-way and is never the issued secret.</summary>
public interface IMcpCredentialStore
{
    /// <summary>Returns the active registered owner's slot, or null if the account cannot manage credentials.</summary>
    Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken);

    /// <summary>Atomically replaces the active registered owner's slot.</summary>
    Task<bool> ReplaceAsync(
        AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt, CancellationToken cancellationToken);

    /// <summary>Idempotently clears the active registered owner's slot.</summary>
    Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken);

    /// <summary>Resolves a valid verifier to its active registered owner at the supplied instant.</summary>
    Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken);
}

/// <summary>Metadata of an active registered owner's slot. An empty slot has neither timestamp.</summary>
public sealed record McpCredentialSlot(DateTimeOffset? IssuedAt, DateTimeOffset? ExpiresAt);
