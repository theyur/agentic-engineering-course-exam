namespace HT.Domain.Community;

/// <summary>
/// The rolling 30-day window of one goal (FR-006, research R-02): the 30 dates before the goal's current date, the
/// current date not included, from <paramref name="First"/> to <paramref name="Last"/>, both included, on the goal's own
/// timeline. A pure value of dates: the current date is a parameter.
/// </summary>
public readonly record struct Rolling30DayWindow(DateOnly First, DateOnly Last)
{
    /// <summary>
    /// How far before the UTC date of the read the records reach: the window (30), the six earlier dates of a week whose
    /// Sunday is in it, one date for a goal whose current date is a day behind the UTC date, and one date of margin.
    /// </summary>
    private const int RecordsLookBackDays = CommunityRules.WindowDays + 8;

    /// <summary>The window of a goal whose current date is <paramref name="currentDate"/>: <c>currentDate − 30</c> to <c>currentDate − 1</c>.</summary>
    public static Rolling30DayWindow Of(DateOnly currentDate) =>
        new(currentDate.AddDays(-CommunityRules.WindowDays), currentDate.AddDays(-1));

    /// <summary>Whether <paramref name="date"/> is from <see cref="First"/> to <see cref="Last"/>, both included.</summary>
    public bool Contains(DateOnly date) => First <= date && date <= Last;

    /// <summary>
    /// The first record date any goal's window can need at a read whose UTC date is <paramref name="utcDate"/>:
    /// <c>utcDate − 38</c>. A goal's current date is at most one day before the UTC date, and a counted week can start
    /// six days before its Sunday (research R-02).
    /// </summary>
    public static DateOnly RecordsFrom(DateOnly utcDate) => utcDate.AddDays(-RecordsLookBackDays);
}
