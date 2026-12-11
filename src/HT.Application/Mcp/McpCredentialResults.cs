namespace HT.Application.Mcp;

public enum McpCredentialOutcome
{
    Issued,
    Read,
    Revoked,
    NotSignedIn,
    NotForAdministrators,
    Deactivated,
}

/// <summary>The one-time result of generating or replacing a token.</summary>
public sealed class McpTokenIssueResult
{
    internal McpTokenIssueResult(
        McpCredentialOutcome outcome, string? message, string? secret, DateTimeOffset? issuedAt, DateTimeOffset? expiresAt)
    {
        Outcome = outcome;
        Message = message;
        Secret = secret;
        IssuedAt = issuedAt;
        ExpiresAt = expiresAt;
    }

    public McpCredentialOutcome Outcome { get; }
    public string? Message { get; }
    public string? Secret { get; }
    public DateTimeOffset? IssuedAt { get; }
    public DateTimeOffset? ExpiresAt { get; }
}

/// <summary>Metadata of the acting user's valid token, when one exists.</summary>
public sealed record McpTokenStatusResult(
    McpCredentialOutcome Outcome, string? Message, DateTimeOffset? IssuedAt, DateTimeOffset? ExpiresAt)
{
    public bool HasValidToken => IssuedAt.HasValue;
}

public sealed record McpTokenRevokeResult(McpCredentialOutcome Outcome, string? Message);
