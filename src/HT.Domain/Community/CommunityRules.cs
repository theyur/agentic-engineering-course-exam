namespace HT.Domain.Community;

/// <summary>The fixed numbers of community comparison (SPEC §7.2, §7.3; FR-006, FR-008, FR-015).</summary>
public static class CommunityRules
{
    /// <summary>The window's length in dates: the dates before a goal's current date (FR-006).</summary>
    public const int WindowDays = 30;

    /// <summary>The counted results a participant needs to be qualified, and so in a band (FR-008).</summary>
    public const int MinimumCountedResults = 10;

    /// <summary>The contributors a catalog habit needs before its band and count are shown (FR-015).</summary>
    public const int MinimumContributors = 5;
}
