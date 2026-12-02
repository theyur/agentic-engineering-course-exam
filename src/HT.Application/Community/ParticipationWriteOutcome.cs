namespace HT.Application.Community;

/// <summary>
/// The outcome of <see cref="ICommunityStore.TrySaveParticipationAsync"/> (research R-01): the store's outcome, not a
/// use-case outcome.
/// </summary>
public enum ParticipationWriteOutcome
{
    /// <summary>The owner's row was written.</summary>
    Saved,

    /// <summary>Another account holds the name's key; nothing was written.</summary>
    NameTaken,

    /// <summary>There is no such account; nothing was written.</summary>
    NoAccount,
}
