namespace HT.Domain.Community;

/// <summary>Why a text is not a <see cref="PublicDisplayName"/> (FR-002 steps 3 to 5), in check order.</summary>
public enum PublicDisplayNameProblem
{
    None,
    Missing,
    TooLong,
    ContainsAt,
}
