using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.Application.Operator;

/// <summary>
/// The community figures smoke check 10 expects on a host where every startup task ran (slice 12 HP-004, research R-04,
/// ADR 0036): slice 9's <see cref="DemoCommunity.ExpectedPerformance"/> merged with
/// <see cref="DemoShowcase.CommunityContributions"/>, because the showcase account is one more contributor to the habits
/// listed there. <see cref="DemoCommunity"/> and its figures stay unchanged: they describe demo community loading run on
/// its own. Check 10's bands stay <see cref="DemoCommunity.ExpectedBands"/>. Pure: a constant list, independent of the
/// run date, so the smoke check takes it from here and no expected figure is typed twice.
/// </summary>
public static class DemoCommunityExpectations
{
    /// <summary>
    /// Each row of <see cref="DemoCommunity.ExpectedPerformance"/>, in its order; for a habit of
    /// <see cref="DemoShowcase.CommunityContributions"/>, one contributor more and that habit's band on the whole demo
    /// data, other rows unchanged: "Yoga" 90%+ with 6 contributors, "Reading" 50%+ with 6, "Walking" with neither.
    /// </summary>
    public static IReadOnlyList<(HabitName Habit, ConsistencyBand? Band, int? Contributors)> WholeDemoDataPerformance { get; } =
    [
        .. DemoCommunity.ExpectedPerformance.Select(row =>
            DemoShowcase.CommunityContributions.Where(c => c.Habit == row.Habit).Select(c => c.Band).ToList() is [var band]
                ? (row.Habit, (ConsistencyBand?)band, row.Contributors + 1)
                : row),
    ];
}
