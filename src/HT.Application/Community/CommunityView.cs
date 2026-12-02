namespace HT.Application.Community;

/// <summary>
/// Everything the Community page shows of the community (HP-002, data-model.md "Views"): the bands, the band summary and
/// the catalog habit performance list, from one read. Equal to another with equal parts and an equal list in the same
/// order (AC-052).
/// </summary>
public sealed record CommunityView(
    CommunityBandsView Bands, BandSummaryView Summary, IReadOnlyList<CatalogHabitPerformanceView> Performance)
{
    public bool Equals(CommunityView? other) =>
        other is not null
        && Bands.Equals(other.Bands)
        && Summary.Equals(other.Summary)
        && Performance.SequenceEqual(other.Performance);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Bands);
        hash.Add(Summary);
        foreach (var entry in Performance)
        {
            hash.Add(entry);
        }

        return hash.ToHashCode();
    }
}
