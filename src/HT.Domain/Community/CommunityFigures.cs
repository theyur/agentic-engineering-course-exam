using HT.Domain.Habits;

namespace HT.Domain.Community;

/// <summary>
/// The community figures of the participants at one read (FR-007 to FR-010, FR-014, FR-015, FR-017; research R-03):
/// the Consistency Bands and the catalog habit performance. Qualification and the 5-contributor minimum are applied
/// here, so no figure of an unqualified participant or of a habit below the minimum leaves this type. Nothing is stored;
/// every read computes the figures again.
/// </summary>
public sealed class CommunityFigures
{
    private static readonly ConsistencyBand[] BandOrder =
        [ConsistencyBand.NinetyPlus, ConsistencyBand.SeventyPlus, ConsistencyBand.FiftyPlus, ConsistencyBand.BelowFifty];

    private readonly CommunityParticipant[] _qualified;

    private CommunityFigures(CommunityParticipant[] qualified, IReadOnlyList<BandMembers> bands)
    {
        _qualified = qualified;
        Bands = bands;
    }

    /// <summary>The four bands in band order, each with its qualified participants' names in name order (FR-009, FR-010).</summary>
    public IReadOnlyList<BandMembers> Bands { get; }

    /// <summary>The number of qualified participants: the sum of the band counts.</summary>
    public int InABand => _qualified.Length;

    /// <summary>
    /// The figures of <paramref name="participants"/>, every one taking part at the read time. A participant with at
    /// least <see cref="CommunityRules.MinimumCountedResults"/> counted results is qualified and is in the band of all
    /// their counted results together (FR-007, FR-008); the others are in no band.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="participants"/> is null.</exception>
    /// <exception cref="ArgumentException">A participant is null.</exception>
    public static CommunityFigures Of(IReadOnlyList<CommunityParticipant> participants)
    {
        ArgumentNullException.ThrowIfNull(participants);
        if (participants.Any(participant => participant is null))
        {
            throw new ArgumentException("A participant cannot be null.", nameof(participants));
        }

        var qualified = participants.Where(IsQualified).ToArray();
        var bands = BandOrder
            .Select(band => new BandMembers(
                band,
                qualified.Where(participant => BandOf(participant) == band)
                    .Select(participant => participant.Name)
                    .OrderBy(name => name, PublicDisplayName.Order)
                    .ToArray()))
            .ToArray();
        return new CommunityFigures(qualified, bands);
    }

    /// <summary>
    /// The band of one participant now (FR-001): the band of all their counted results together, or null with fewer than
    /// <see cref="CommunityRules.MinimumCountedResults"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="participant"/> is null.</exception>
    public static ConsistencyBand? BandOf(CommunityParticipant participant)
    {
        ArgumentNullException.ThrowIfNull(participant);
        return IsQualified(participant)
            ? ConsistencyBands.Of(participant.Results.Count(result => result.IsMet), participant.Results.Count)
            : null;
    }

    /// <summary>
    /// The catalog habit performance of <paramref name="habit"/> (FR-014, FR-015): the contributors are the qualified
    /// participants with at least one counted result on it; each contributor's community consistency on it covers all
    /// their counted results on it together. With at least <see cref="CommunityRules.MinimumContributors"/>
    /// contributors, the band of the mean of those community consistencies and their number; otherwise
    /// <see cref="CatalogHabitPerformance.Insufficient"/>.
    /// </summary>
    public CatalogHabitPerformance PerformanceOf(HabitId habit)
    {
        var consistencies = new List<CommunityConsistency>();
        foreach (var participant in _qualified)
        {
            var onHabit = participant.Results.Where(result => result.Habit == habit).ToList();
            if (onHabit.Count > 0)
            {
                consistencies.Add(new CommunityConsistency(onHabit.Count(result => result.IsMet), onHabit.Count));
            }
        }

        return consistencies.Count < CommunityRules.MinimumContributors
            ? CatalogHabitPerformance.Insufficient
            : CatalogHabitPerformance.Sufficient(ConsistencyBands.OfMean(consistencies), consistencies.Count);
    }

    private static bool IsQualified(CommunityParticipant participant) =>
        participant.Results.Count >= CommunityRules.MinimumCountedResults;
}
