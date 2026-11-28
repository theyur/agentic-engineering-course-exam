using System.Reflection;
using HT.Domain.Community;

namespace HT.UnitTests.Domain.Community;

/// <summary>
/// FR-015 and FR-017: a catalog habit performance below the minimum has no field for a band or a count, and nothing can
/// set them without the minimum check.
/// </summary>
public class CatalogHabitPerformanceTests
{
    private const BindingFlags AllInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    [Fact]
    public void Insufficient_has_no_band_and_no_contributors()
    {
        var performance = CatalogHabitPerformance.Insufficient;

        Assert.False(performance.IsSufficient);
        Assert.Null(performance.Band);
        Assert.Null(performance.Contributors);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Sufficient_refuses_fewer_than_5_contributors(int contributors)
    {
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, contributors));

        Assert.Equal("contributors", thrown.ParamName);
    }

    [Fact]
    public void Sufficient_refuses_an_undefined_band()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CatalogHabitPerformance.Sufficient((ConsistencyBand)99, 5));
    }

    [Fact]
    public void Sufficient_with_5_contributors_holds_the_band_and_the_count()
    {
        var performance = CatalogHabitPerformance.Sufficient(ConsistencyBand.FiftyPlus, 5);

        Assert.True(performance.IsSufficient);
        Assert.Equal(ConsistencyBand.FiftyPlus, performance.Band);
        Assert.Equal(5, performance.Contributors);
        Assert.Equal(CommunityRules.MinimumContributors, performance.Contributors);
    }

    [Fact]
    public void Two_insufficient_values_are_equal_and_two_sufficient_ones_by_their_values()
    {
        Assert.Equal(CatalogHabitPerformance.Insufficient, CatalogHabitPerformance.Insufficient with { });
        Assert.Equal(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 6), CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 6));
        Assert.NotEqual(CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 6), CatalogHabitPerformance.Sufficient(ConsistencyBand.NinetyPlus, 5));
        Assert.NotEqual(CatalogHabitPerformance.Insufficient, CatalogHabitPerformance.Sufficient(ConsistencyBand.BelowFifty, 5));
    }

    [Fact]
    public void No_member_can_be_set_from_outside()
    {
        var type = typeof(CatalogHabitPerformance);

        Assert.All(type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static), property => Assert.Null(property.SetMethod));
        Assert.Empty(type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static));
        Assert.Empty(type.GetConstructors(BindingFlags.Public | BindingFlags.Instance));
    }

    [Fact]
    public void Every_constructor_that_takes_a_band_or_a_count_checks_the_minimum()
    {
        var withBandOrCount = typeof(CatalogHabitPerformance).GetConstructors(AllInstance)
            .Where(constructor => constructor.GetParameters().Any(p => p.ParameterType == typeof(ConsistencyBand) || p.ParameterType == typeof(int)))
            .ToList();

        Assert.NotEmpty(withBandOrCount);
        Assert.All(withBandOrCount, constructor =>
        {
            var arguments = constructor.GetParameters()
                .Select(p => p.ParameterType == typeof(int) ? (object)4 : p.ParameterType == typeof(ConsistencyBand) ? ConsistencyBand.NinetyPlus : null)
                .ToArray();
            var thrown = Assert.Throws<TargetInvocationException>(() => constructor.Invoke(arguments));
            Assert.IsType<ArgumentOutOfRangeException>(thrown.InnerException);
        });
    }
}
