namespace HT.Domain.Community;

/// <summary>
/// An account's stored consent to community comparison and its kept public display name (FR-001 to FR-003, research
/// R-01). <paramref name="Name"/> is null only for an account that never took part; turning participation off keeps
/// it (D-5).
/// </summary>
public sealed record CommunityParticipation(bool TakesPart, PublicDisplayName? Name)
{
    /// <summary>An account that never took part: off, with no name.</summary>
    public static CommunityParticipation None { get; } = new(false, null);
}
