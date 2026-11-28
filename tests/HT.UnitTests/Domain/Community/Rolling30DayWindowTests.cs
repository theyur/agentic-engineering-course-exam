using HT.Domain.Community;
using static HT.UnitTests.Domain.Goals.GoalSamples;

namespace HT.UnitTests.Domain.Community;

/// <summary>FR-006 and research R-02: the 30 dates before the current date, and the first record date a read can need.</summary>
public class Rolling30DayWindowTests
{
    [Fact]
    public void The_window_of_Monday_30_November_is_31_October_to_29_November()
    {
        var window = Rolling30DayWindow.Of(Date(2026, 11, 30));

        Assert.Equal(new Rolling30DayWindow(Date(2026, 10, 31), Date(2026, 11, 29)), window);
        Assert.Equal(30, window.Last.DayNumber - window.First.DayNumber + 1);
        Assert.Equal(CommunityRules.WindowDays, window.Last.DayNumber - window.First.DayNumber + 1);
    }

    [Fact]
    public void The_window_of_Wednesday_2_December_is_2_November_to_1_December()
    {
        Assert.Equal(new Rolling30DayWindow(Date(2026, 11, 2), Date(2026, 12, 1)), Rolling30DayWindow.Of(Date(2026, 12, 2)));
    }

    [Theory]
    [InlineData(2026, 10, 30, false)]
    [InlineData(2026, 10, 31, true)]
    [InlineData(2026, 11, 15, true)]
    [InlineData(2026, 11, 29, true)]
    [InlineData(2026, 11, 30, false)]
    public void Contains_holds_both_edges_and_nothing_outside(int year, int month, int day, bool expected)
    {
        Assert.Equal(expected, Rolling30DayWindow.Of(Date(2026, 11, 30)).Contains(Date(year, month, day)));
    }

    [Fact]
    public void Records_from_30_November_start_on_23_October()
    {
        Assert.Equal(Date(2026, 10, 23), Rolling30DayWindow.RecordsFrom(Date(2026, 11, 30)));
    }

    [Fact]
    public void The_records_reach_a_week_before_the_window_of_a_goal_one_day_behind_the_utc_date()
    {
        // A goal at UTC−12 has the current date 29 November when the UTC date is 30 November; its window starts on
        // 30 October, and a week whose Sunday is 1 November starts on Monday 26 October.
        var utcDate = Date(2026, 11, 30);
        var window = Rolling30DayWindow.Of(utcDate.AddDays(-1));

        Assert.True(Rolling30DayWindow.RecordsFrom(utcDate) < window.First.AddDays(-6));
    }
}
