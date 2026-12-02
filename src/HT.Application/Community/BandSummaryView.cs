namespace HT.Application.Community;

/// <summary>
/// The band summary of the visitor Home (FR-010, data-model.md "Views"): four <see cref="BandCount"/>s in band order,
/// counting only participants in a band. Equal to another with equal counts in the same order (AC-052).
/// </summary>
public sealed record BandSummaryView(IReadOnlyList<BandCount> Bands)
{
    public bool Equals(BandSummaryView? other) => other is not null && Bands.SequenceEqual(other.Bands);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var band in Bands)
        {
            hash.Add(band);
        }

        return hash.ToHashCode();
    }
}
