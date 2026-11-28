namespace HT.Domain.Community;

/// <summary>
/// A Consistency Band (FR-008, FR-010), in band order: "90%+" from 90% to 100%, "70%+" from 70% to below 90%, "50%+"
/// from 50% to below 70%, "Below 50%" below 50%. A grouping by absolute community consistency, never a position.
/// </summary>
public enum ConsistencyBand
{
    NinetyPlus,
    SeventyPlus,
    FiftyPlus,
    BelowFifty,
}
