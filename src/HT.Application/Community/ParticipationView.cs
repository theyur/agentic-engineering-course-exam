using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// The acting user's own participation (FR-001, data-model.md "Views"). <see cref="PublicDisplayName"/> is the kept name,
/// also while not taking part. While taking part, <see cref="BandText"/> is <see cref="CommunityTexts.BandLabel"/> of
/// the band or <see cref="CommunityTexts.NotInABandYet"/>, and <see cref="Band"/> is set only in a band; while not
/// taking part, both are null.
/// </summary>
public sealed record ParticipationView(bool TakesPart, string? PublicDisplayName, ConsistencyBand? Band, string? BandText);
