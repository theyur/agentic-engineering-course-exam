namespace HT.Domain.Community;

/// <summary>
/// The qualified participants of one Consistency Band (FR-008, FR-009): their public display names, sorted by
/// <see cref="PublicDisplayName.Order"/>. The band's count is the number of names (FR-010).
/// </summary>
public sealed record BandMembers(ConsistencyBand Band, IReadOnlyList<PublicDisplayName> Names);
