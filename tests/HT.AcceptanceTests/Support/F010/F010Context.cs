using HT.Application.Community;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F010;

/// <summary>A goal a step created: its owner, its name (if a step gave one), its identifier and its habit.</summary>
public sealed record F010Goal(string OwnerEmail, string? Name, GoalId Id, HabitId HabitId, string HabitName);

/// <summary>What one audience read in AC-052's When step.</summary>
public sealed record F010AudienceRead(
    string Audience,
    CommunityBandsView Bands,
    BandSummaryView Summary,
    IReadOnlyList<CatalogHabitPerformanceView> List,
    CatalogHabitPerformanceView? Performance);

/// <summary>Per-scenario state shared by the F010 step definitions (Reqnroll context injection).</summary>
public sealed class F010Context
{
    /// <summary>Acting users from successful sign-ins, by email.</summary>
    public Dictionary<string, ActingUser> Accounts { get; } = new(StringComparer.Ordinal);

    /// <summary>The catalog habits the item's administrator created (or the steps looked up), by name.</summary>
    public Dictionary<string, HabitId> CatalogHabits { get; } = new(StringComparer.Ordinal);

    /// <summary>The custom habits steps created, by owner and name.</summary>
    public Dictionary<(string Owner, string Habit), HabitId> CustomHabits { get; } = new();

    /// <summary>Every goal a step created, in that order.</summary>
    public List<F010Goal> Goals { get; } = [];

    // ------------------------------------------------------------ time

    /// <summary>The earliest time the item has given so far (or its known earliest time).</summary>
    public DateTimeOffset? SetupTime { get; set; }

    /// <summary>The time the When step ran at.</summary>
    public DateTimeOffset? WhenTime { get; set; }

    // ------------------------------------------------------------ what the When step did

    /// <summary>The result text of the use case the When step called.</summary>
    public string? Message { get; set; }

    public bool MessageSet { get; set; }

    public ParticipationView? Participation { get; set; }

    /// <summary>AC-066: the participation each account read in the When step.</summary>
    public List<(string Email, ParticipationReadResult Result)> Participations { get; } = [];

    public CommunityBandsView? Bands { get; set; }

    public BandSummaryView? Summary { get; set; }

    public IReadOnlyList<CatalogHabitPerformanceView>? List { get; set; }

    /// <summary>The performances the When step read, by the habit it named.</summary>
    public Dictionary<string, CatalogHabitPerformanceResult> Performances { get; } = new(StringComparer.Ordinal);

    /// <summary>AC-052: the reads of each audience.</summary>
    public List<F010AudienceRead> AudienceReads { get; } = [];

    /// <summary>The result of the demo community loading run of the When step.</summary>
    public DemoCommunityLoadingResult? DemoCommunity { get; set; }

    /// <summary>AC-058: the count C a Given step read.</summary>
    public int? RememberedCount { get; set; }
}
