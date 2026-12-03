namespace HT.Domain.Community;

/// <summary>
/// A community consistency as a fraction (FR-007, FR-014): the Met counted results (<paramref name="Met"/>) of all
/// counted results (<paramref name="Counted"/>), of a participant or of a contributor on one catalog habit. A community
/// figure only, never a percentage and never the personal consistency of one goal. Checked where it is used
/// (<see cref="ConsistencyBands.OfMean"/>).
/// </summary>
public readonly record struct CommunityConsistency(int Met, int Counted);
