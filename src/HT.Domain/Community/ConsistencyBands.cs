using System.Numerics;

namespace HT.Domain.Community;

/// <summary>
/// The band of a community consistency, compared exactly as a fraction (FR-008, FR-014, research R-03): integer
/// arithmetic for one fraction, <see cref="BigInteger"/> for a mean of fractions, never a floating-point value or a
/// rounded percentage, so 17 of 19 is below 90% and a mean of exactly 90% is "90%+".
/// </summary>
public static class ConsistencyBands
{
    /// <summary>
    /// The band of <paramref name="met"/> / <paramref name="counted"/>: <c>met · 10 ≥ 9 · counted</c> is
    /// <see cref="ConsistencyBand.NinetyPlus"/>, else <c>met · 10 ≥ 7 · counted</c> is
    /// <see cref="ConsistencyBand.SeventyPlus"/>, else <c>met · 2 ≥ counted</c> is <see cref="ConsistencyBand.FiftyPlus"/>,
    /// else <see cref="ConsistencyBand.BelowFifty"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="counted"/> is not positive, or <paramref name="met"/> is negative or greater than it. The messages
    /// name no value.
    /// </exception>
    public static ConsistencyBand Of(int met, int counted)
    {
        if (counted <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(counted), "The counted results must be positive.");
        }

        if (met < 0 || met > counted)
        {
            throw new ArgumentOutOfRangeException(nameof(met), "The Met results must be from 0 to the counted ones.");
        }

        return BandOf(met, counted);
    }

    /// <summary>
    /// The band of the mean of <c>Met / Counted</c> over <paramref name="consistencies"/>, each weighing the same
    /// (FR-014): with <c>L</c> the least common multiple of the counted values and <c>k</c> their number, the sum
    /// <c>S = Σ Met · (L / Counted)</c> over <c>k · L</c> is compared with each limit as <see cref="Of"/> does.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="consistencies"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// The list is empty, or a community consistency has a counted value that is not positive or a Met value outside 0
    /// to it. The messages name no value.
    /// </exception>
    public static ConsistencyBand OfMean(IReadOnlyList<CommunityConsistency> consistencies)
    {
        ArgumentNullException.ThrowIfNull(consistencies);
        if (consistencies.Count == 0)
        {
            throw new ArgumentException("A mean needs at least one community consistency.", nameof(consistencies));
        }

        var common = BigInteger.One;
        foreach (var consistency in consistencies)
        {
            if (consistency.Counted <= 0 || consistency.Met < 0 || consistency.Met > consistency.Counted)
            {
                throw new ArgumentException("A community consistency needs positive counted results and Met results from 0 to them.", nameof(consistencies));
            }

            var counted = new BigInteger(consistency.Counted);
            // Stryker disable once Arithmetic : any common multiple of the counted values gives the same exact mean, and BigInteger cannot overflow, so common * gcd * counted gives the same band
            common =common / BigInteger.GreatestCommonDivisor(common, counted) * counted;
        }

        var sum = BigInteger.Zero;
        foreach (var consistency in consistencies)
        {
            sum += consistency.Met * (common / consistency.Counted);
        }

        return BandOf(sum, common * consistencies.Count);
    }

    /// <summary>The band of <paramref name="met"/> / <paramref name="counted"/>, both already checked.</summary>
    private static ConsistencyBand BandOf(BigInteger met, BigInteger counted) =>
        met * 10 >= counted * 9 ? ConsistencyBand.NinetyPlus
        : met * 10 >= counted * 7 ? ConsistencyBand.SeventyPlus
        : met * 2 >= counted ? ConsistencyBand.FiftyPlus
        : ConsistencyBand.BelowFifty;
}
