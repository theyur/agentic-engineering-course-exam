namespace HT.Application.Operator;

/// <summary>What <see cref="IDemoCommunityStore.CreateDemoCommunityAccountAsync"/> did with one demo community account (slice 9 FR-031).</summary>
public enum CreateDemoCommunityAccountOutcome
{
    /// <summary>The account, its participation and its goals on Published catalog habits with their records exist.</summary>
    Created,

    /// <summary>The email already had an account; nothing was created.</summary>
    EmailTaken,

    /// <summary>Another account already holds the public display name, ignoring case; nothing was created (ADR 0013).</summary>
    DisplayNameTaken,
}
