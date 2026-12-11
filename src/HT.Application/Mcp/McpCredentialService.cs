using System.Buffers.Text;
using System.Security.Cryptography;
using HT.Application.Accounts;
using HT.Domain.Accounts;

namespace HT.Application.Mcp;

/// <summary>Manages the acting registered user's token and resolves MCP authentication to an acting user.</summary>
public sealed class McpCredentialService(IAccountStore accounts, IMcpCredentialStore credentials)
{
    private const int SecretBytes = 32;
    private const int EncodedLength = 43;
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

    public async Task<McpTokenIssueResult> IssueAsync(
        ActingUser actingUser, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var access = await CheckAccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Owner is not { } owner)
        {
            return new McpTokenIssueResult(access.Outcome, access.Message, null, null, null);
        }

        var issuedAt = now.ToUniversalTime();
        var expiresAt = issuedAt + Lifetime;
        var (secret, verifier) = CreateCredential();
        if (!await credentials.ReplaceAsync(owner, verifier, issuedAt, expiresAt, cancellationToken).ConfigureAwait(false))
        {
            var refusal = await RefusalAfterAccountChangeAsync(actingUser, cancellationToken).ConfigureAwait(false);
            return new McpTokenIssueResult(refusal.Outcome, refusal.Message, null, null, null);
        }

        return new McpTokenIssueResult(McpCredentialOutcome.Issued, null, secret, issuedAt, expiresAt);
    }

    public async Task<McpTokenStatusResult> GetStatusAsync(
        ActingUser actingUser, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var access = await CheckAccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Owner is not { } owner)
        {
            return new McpTokenStatusResult(access.Outcome, access.Message, null, null);
        }

        var slot = await credentials.ReadAsync(owner, cancellationToken).ConfigureAwait(false);
        if (slot is null)
        {
            var refusal = await RefusalAfterAccountChangeAsync(actingUser, cancellationToken).ConfigureAwait(false);
            return new McpTokenStatusResult(refusal.Outcome, refusal.Message, null, null);
        }

        return slot.IssuedAt <= now && now < slot.ExpiresAt
            ? new McpTokenStatusResult(McpCredentialOutcome.Read, null, slot.IssuedAt, slot.ExpiresAt)
            : new McpTokenStatusResult(McpCredentialOutcome.Read, null, null, null);
    }

    public async Task<McpTokenRevokeResult> RevokeAsync(
        ActingUser actingUser, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var access = await CheckAccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Owner is not { } owner)
        {
            return new McpTokenRevokeResult(access.Outcome, access.Message);
        }

        if (!await credentials.ClearAsync(owner, cancellationToken).ConfigureAwait(false))
        {
            var refusal = await RefusalAfterAccountChangeAsync(actingUser, cancellationToken).ConfigureAwait(false);
            return new McpTokenRevokeResult(refusal.Outcome, refusal.Message);
        }

        return new McpTokenRevokeResult(McpCredentialOutcome.Revoked, null);
    }

    public async Task<ActingUser?> ValidateAsync(string? secret, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (CanonicalVerifier(secret) is not { } verifier)
        {
            return null;
        }

        var owner = await credentials.FindActiveOwnerAsync(verifier, now.ToUniversalTime(), cancellationToken).ConfigureAwait(false);
        return owner is { } id ? ActingUser.ForAccount(id, Role.RegisteredUser) : null;
    }

    private async Task<Access> CheckAccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        var acting = await ActingAccountCheck.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return new Access(null, McpCredentialOutcome.Deactivated, AccountTexts.Deactivated);
        }

        if (acting.Account is not { } account)
        {
            return Access.NotSignedIn;
        }

        return actingUser.Role == Role.RegisteredUser && account.Role == Role.RegisteredUser
            ? new Access(account.Id, default, null)
            : new Access(null, McpCredentialOutcome.NotForAdministrators, "MCP access is for registered users.");
    }

    private async Task<Access> RefusalAfterAccountChangeAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        var access = await CheckAccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        return access.Owner is null ? access : Access.NotSignedIn;
    }

    private static (string Secret, byte[] Verifier) CreateCredential()
    {
        Span<byte> raw = stackalloc byte[SecretBytes];
        try
        {
            RandomNumberGenerator.Fill(raw);
            return (Base64Url.EncodeToString(raw), SHA256.HashData(raw));
        }
        finally
        {
            CryptographicOperations.ZeroMemory(raw);
        }
    }

    private static byte[]? CanonicalVerifier(string? secret)
    {
        if (secret?.Length != EncodedLength || !Base64Url.IsValid(secret))
        {
            return null;
        }

        Span<byte> raw = stackalloc byte[SecretBytes];
        Span<char> canonical = stackalloc char[EncodedLength];
        try
        {
            if (!Base64Url.TryDecodeFromChars(secret, raw, out var written) || written != raw.Length)
            {
                return null;
            }

            Base64Url.EncodeToChars(raw, canonical);
            return secret.AsSpan().SequenceEqual(canonical) ? SHA256.HashData(raw) : null;
        }
        catch (FormatException)
        {
            // The decoder also rejects malformed trailing bits.
            return null;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(raw);
            canonical.Clear();
        }
    }

    private readonly record struct Access(AccountId? Owner, McpCredentialOutcome Outcome, string? Message)
    {
        public static Access NotSignedIn { get; } = new(null, McpCredentialOutcome.NotSignedIn, AccountTexts.NotSignedIn);
    }
}
