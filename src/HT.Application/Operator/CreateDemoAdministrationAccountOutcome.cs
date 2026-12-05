namespace HT.Application.Operator;

/// <summary>What <see cref="IDemoAdministrationStore.CreateDemoAdministrationAccountAsync"/> did with one demo account (slice 11 FR-050).</summary>
public enum CreateDemoAdministrationAccountOutcome
{
    /// <summary>The account, its deactivation and its feedback items exist.</summary>
    Created,

    /// <summary>The email already had an account; nothing was created or changed.</summary>
    AlreadyExists,
}
