using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// One Consistency Band of the Community page (FR-008, FR-009, data-model.md "Views"): its label, the public display
/// names of its participants in alphabetical order ignoring case, their number and "1 participant" or "{n}
/// participants". Equal to another band with the same names in the same order (AC-052).
/// </summary>
public sealed record BandView(ConsistencyBand Band, string Label, IReadOnlyList<string> Names, int Count, string CountText)
{
    public bool Equals(BandView? other) =>
        other is not null
        && Band == other.Band
        && string.Equals(Label, other.Label, StringComparison.Ordinal)
        && Names.SequenceEqual(other.Names, StringComparer.Ordinal)
        && Count == other.Count
        && string.Equals(CountText, other.CountText, StringComparison.Ordinal);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Band);
        hash.Add(Label, StringComparer.Ordinal);
        foreach (var name in Names)
        {
            hash.Add(name, StringComparer.Ordinal);
        }

        hash.Add(Count);
        hash.Add(CountText, StringComparer.Ordinal);
        return hash.ToHashCode();
    }
}
