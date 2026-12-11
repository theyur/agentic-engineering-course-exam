using HT.Domain.Accounts;
using Microsoft.AspNetCore.Identity;

namespace HT.Persistence.Identity;

/// <summary>
/// The Identity user type of an account (ADR 0004). <c>UserName</c>, <c>Email</c> and their normalized columns
/// all hold the domain normal form of the email. Only HT.Persistence and the host's composition code and
/// account endpoints use this type.
/// </summary>
public sealed class HtUser : IdentityUser<Guid>
{
    /// <summary>The account's role (FR-009).</summary>
    public Role Role { get; set; }

    /// <summary>The count of failed sign-ins (<see cref="SignInBlock.FailedCount"/>).</summary>
    public int FailedSignInCount { get; set; }

    /// <summary>The instant the current block began (<see cref="SignInBlock.BlockedSince"/>).</summary>
    public DateTimeOffset? SignInBlockedSince { get; set; }

    /// <summary>
    /// The named time zone identifier (FR-024); null only for accounts created before slice 4 (research R-04). Written
    /// at insert and afterwards only by the stores' conditional statements, never by Identity's full-row update.
    /// </summary>
    public string? TimeZone { get; set; }

    /// <summary>The account's own name (FR-028); null when it has none. Written at insert and by the store only.</summary>
    public string? Name { get; set; }

    /// <summary>When the account was created (FR-030); null for accounts created before slice 4. Written at insert only.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>
    /// Incremented by every goal creation and time-zone change, so the two serialize (research R-08). Written only by
    /// the goal store.
    /// </summary>
    public int GoalsRevision { get; set; }

    /// <summary>
    /// Slice 9 (FR-001, research R-01): the consent to community comparison; false by default, also for every account
    /// created before slice 9. Written at insert and afterwards only by the community store's conditional statement,
    /// never by Identity's full-row update.
    /// </summary>
    public bool TakesPartInCommunity { get; set; }

    /// <summary>
    /// Slice 9 (FR-002, FR-003): the kept public display name, trimmed, as entered; null until the first opt-in, and kept
    /// when participation is turned off. Written at insert and by the community store only.
    /// </summary>
    public string? PublicDisplayName { get; set; }

    /// <summary>
    /// Slice 9 (research R-01): the name's key, upper-cased with the invariant culture, under a filtered unique index;
    /// null exactly when <see cref="PublicDisplayName"/> is null. Written at insert and by the community store only.
    /// </summary>
    public string? PublicDisplayNameKey { get; set; }

    /// <summary>
    /// Slice 11 (FR-023, research R-01, R-02): when an administrator deactivated the account; null while Active. Set and
    /// cleared only by the account administration store's conditional statements and demo administration loading's
    /// insert, never by Identity's full-row update. Set exactly when <see cref="DeactivationReason"/> is set.
    /// </summary>
    public DateTimeOffset? DeactivatedAt { get; set; }

    /// <summary>
    /// Slice 11 (FR-023, research R-01): the trimmed reason of the deactivation, 1 to 500 characters; null while Active.
    /// Same writers as <see cref="DeactivatedAt"/>.
    /// </summary>
    public string? DeactivationReason { get; set; }

    /// <summary>The one-way verifier of the current MCP access token, or null when the slot is empty.</summary>
    public byte[]? McpTokenVerifier { get; set; }

    public DateTimeOffset? McpTokenIssuedAt { get; set; }

    public DateTimeOffset? McpTokenExpiresAt { get; set; }
}
