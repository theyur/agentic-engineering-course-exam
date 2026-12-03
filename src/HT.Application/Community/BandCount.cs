using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// One band of the band summary (FR-010, data-model.md "Views"): its label, the number of participants in it and "1
/// participant" or "{n} participants". It carries no name.
/// </summary>
public sealed record BandCount(ConsistencyBand Band, string Label, int Count, string CountText);
