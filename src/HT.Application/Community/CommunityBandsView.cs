namespace HT.Application.Community;

/// <summary>
/// The four Consistency Bands in band order (FR-008 to FR-010, data-model.md "Views"), with
/// <see cref="Participants"/>, the number of participants in a band, and its text "{n} participants · names in
/// alphabetical order" (HP-002). Equal to another with equal bands in the same order (AC-052).
/// </summary>
public sealed record CommunityBandsView(IReadOnlyList<BandView> Bands, int Participants, string ParticipantsText)
{
    public bool Equals(CommunityBandsView? other) =>
        other is not null
        && Bands.SequenceEqual(other.Bands)
        && Participants == other.Participants
        && string.Equals(ParticipantsText, other.ParticipantsText, StringComparison.Ordinal);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var band in Bands)
        {
            hash.Add(band);
        }

        hash.Add(Participants);
        hash.Add(ParticipantsText, StringComparer.Ordinal);
        return hash.ToHashCode();
    }
}
