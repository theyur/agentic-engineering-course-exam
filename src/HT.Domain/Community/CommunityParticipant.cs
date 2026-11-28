namespace HT.Domain.Community;

/// <summary>
/// One account that takes part in community comparison at the read time (FR-007, FR-008), under its public display
/// name, with the counted results of all its goals. It holds no account identifier.
/// </summary>
/// <exception cref="ArgumentNullException"><paramref name="Results"/> is null.</exception>
public sealed record CommunityParticipant(PublicDisplayName Name, IReadOnlyList<CountedResult> Results)
{
    /// <summary>The counted results of all the participant's goals, in no particular order.</summary>
    public IReadOnlyList<CountedResult> Results { get; } = Results ?? throw new ArgumentNullException(nameof(Results));
}
