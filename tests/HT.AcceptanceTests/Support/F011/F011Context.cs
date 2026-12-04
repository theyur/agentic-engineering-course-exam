using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F011;

/// <summary>A custom habit a step created: its owner, its identifier and its fields as the steps last set them.</summary>
public sealed class F011CustomHabit(string owner, HabitId id, string name, Category category, Intent intent, string icon, string? description)
{
    public string Owner { get; } = owner;

    public HabitId Id { get; } = id;

    public string Name { get; set; } = name;

    public Category Category { get; set; } = category;

    public Intent Intent { get; set; } = intent;

    public string Icon { get; set; } = icon;

    public string? Description { get; set; } = description;
}

/// <summary>A goal a step created: its owner, its identifier and the custom habit it is based on.</summary>
public sealed record F011Goal(string Owner, GoalId Id, HabitId HabitId);

/// <summary>
/// What the item's When step gave: which use case ran, whether it succeeded, its result text and, for a suggested
/// starting goal refusal, the position.
/// </summary>
public sealed record F011Outcome(string UseCase, bool Succeeded, string? Message, int? Position = null);

/// <summary>Per-scenario state shared by the F011 step definitions (Reqnroll context injection).</summary>
public sealed class F011Context
{
    /// <summary>Acting users from successful sign-ins, by email.</summary>
    public Dictionary<string, ActingUser> Accounts { get; } = new(StringComparer.Ordinal);

    /// <summary>The custom habits steps created, in that order.</summary>
    public List<F011CustomHabit> CustomHabits { get; } = [];

    /// <summary>The catalog habits steps created or a decision created, by name.</summary>
    public Dictionary<string, HabitId> CatalogHabits { get; } = new(StringComparer.Ordinal);

    /// <summary>The catalog habits a Given step created before the suggestion or the demo run.</summary>
    public HashSet<HabitId> CatalogHabitsCreatedBefore { get; } = [];

    /// <summary>Every goal a step created, in that order.</summary>
    public List<F011Goal> Goals { get; } = [];

    /// <summary>"takes the identifier of the queue entry `C`": the entry, with its identifier and its copied fields.</summary>
    public SuggestionQueueEntry? TakenEntry { get; set; }

    // ------------------------------------------------------------ what the When step did (or a Then step read last)

    public F011Outcome? Outcome { get; set; }

    /// <summary>The queue the When step or the last Then step read.</summary>
    public SuggestionQueueResult? Queue { get; set; }

    /// <summary>The history the When step or the last Then step read.</summary>
    public SuggestionHistoryResult? History { get; set; }

    /// <summary>Which list the When step read: "queue" or "history" (for "`A` comes before `B`").</summary>
    public string? WhenList { get; set; }

    /// <summary>What "it" names: the waiting suggestion read or the history entry named last.</summary>
    public object? Subject { get; set; }

    /// <summary>The custom habits the When step listed.</summary>
    public CustomHabitListResult? CustomHabitList { get; set; }

    /// <summary>The custom habits each account listed in the When step, by email.</summary>
    public Dictionary<string, IReadOnlyList<CustomHabitView>> HabitLists { get; } = new(StringComparer.Ordinal);

    /// <summary>The public catalog the When step browsed.</summary>
    public IReadOnlyList<CatalogHabitSummary>? Browsed { get; set; }

    /// <summary>The public catalog search of the When step.</summary>
    public IReadOnlyList<CatalogHabitSummary>? Searched { get; set; }

    /// <summary>The unpublishing result of the When step.</summary>
    public CatalogHabitUnpublishResult? Unpublish { get; set; }

    /// <summary>The demo suggestion loading run of the When step.</summary>
    public DemoSuggestionLoadingResult? DemoSuggestions { get; set; }

    /// <summary>AC-046: the results a step expected, for "its results contain no other result".</summary>
    public List<(string Email, string Text)> ExpectedLines { get; } = [];
}
