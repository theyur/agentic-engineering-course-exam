using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F012;

/// <summary>A goal a step created: its owner, its identifier and the catalog habit it is based on.</summary>
public sealed record F012Goal(string Owner, GoalId Id, string HabitName);

/// <summary>A custom habit a step created: its owner, its name and its identifier.</summary>
public sealed record F012CustomHabit(string Owner, string Name, HabitId Id);

/// <summary>What the item's When step (or a later step that the Gherkin writes with its result) gave: its use case and result text.</summary>
public sealed record F012Result(string UseCase, string? Message);

/// <summary>Per-scenario state shared by the F012 step definitions (Reqnroll context injection).</summary>
public sealed class F012Context
{
    /// <summary>Acting users from successful sign-ins, by email (emails compare ignoring case).</summary>
    public Dictionary<string, ActingUser> Accounts { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The catalog habits the item named, by name.</summary>
    public Dictionary<string, HabitId> CatalogHabits { get; } = new(StringComparer.Ordinal);

    public List<F012CustomHabit> CustomHabits { get; } = [];

    public List<F012Goal> Goals { get; } = [];

    /// <summary>User Story 5: every step that gives no time runs at T.</summary>
    public DateTimeOffset? DemoTime { get; set; }

    /// <summary>The supplied time of the item's When step (Then steps run at it unless they give a time).</summary>
    public DateTimeOffset? WhenTime { get; set; }

    // ------------------------------------------------------------ what the When step gave

    public F012Result? Result { get; set; }

    public SignInResult? SignIn { get; set; }

    public IReadOnlyList<FeedbackItem>? FeedbackList { get; set; }

    public IReadOnlyList<AccountListEntry>? AccountList { get; set; }

    public int? OpenCount { get; set; }

    public ParticipationSaveResult? ParticipationSave { get; set; }

    public bool? Rejected { get; set; }

    public DemoAdministrationLoadingResult? DemoAdministration { get; set; }

    // ------------------------------------------------------------ what earlier Then steps read (AC-010)

    /// <summary>The feedback entry a Then step checked last.</summary>
    public FeedbackItem? CheckedEntry { get; set; }

    /// <summary>The feedback item a Then step read last.</summary>
    public FeedbackDetails? CheckedDetails { get; set; }

    // ------------------------------------------------------------ community values read in a Given step

    /// <summary>"whose count for B is C": C.</summary>
    public int? BandCountC { get; set; }

    public CommunityBandsView? ValueB { get; set; }

    public BandSummaryView? ValueS { get; set; }

    public IReadOnlyList<CatalogHabitPerformanceView>? ValueP { get; set; }
}
