namespace HT.Domain.Community;

/// <summary>
/// The catalog habit performance of one catalog habit (FR-014, FR-015, FR-017): with at least
/// <see cref="CommunityRules.MinimumContributors"/> contributors, the band of the mean of their community consistencies
/// and their number; below, <see cref="Insufficient"/>, which has no band and no count. A value below the minimum has no
/// field to live in: <see cref="Band"/> and <see cref="Contributors"/> are set only through <see cref="Sufficient"/>,
/// which checks the minimum.
/// </summary>
public sealed record CatalogHabitPerformance
{
    private CatalogHabitPerformance()
    {
    }

    private CatalogHabitPerformance(ConsistencyBand band, int contributors)
    {
        if (!Enum.IsDefined(band))
        {
            throw new ArgumentOutOfRangeException(nameof(band), "The band is not defined.");
        }

        if (contributors < CommunityRules.MinimumContributors)
        {
            throw new ArgumentOutOfRangeException(nameof(contributors), "A sufficient catalog habit performance needs the minimum number of contributors.");
        }

        IsSufficient = true;
        Band = band;
        Contributors = contributors;
    }

    /// <summary>Fewer than five contributors: "Insufficient community data", with no band and no count.</summary>
    public static CatalogHabitPerformance Insufficient { get; } = new();

    /// <summary>Whether the habit has at least five contributors, so its band and count are shown.</summary>
    public bool IsSufficient { get; }

    /// <summary>The band of the mean of the contributors' community consistencies; null when insufficient.</summary>
    public ConsistencyBand? Band { get; }

    /// <summary>The number of contributors, at least five; null when insufficient.</summary>
    public int? Contributors { get; }

    /// <summary>The performance of a habit with <paramref name="contributors"/> contributors whose mean is in <paramref name="band"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="contributors"/> is below <see cref="CommunityRules.MinimumContributors"/>, or
    /// <paramref name="band"/> is not defined. The messages name no value.
    /// </exception>
    public static CatalogHabitPerformance Sufficient(ConsistencyBand band, int contributors) => new(band, contributors);
}
