using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>An account of the item: its short name, its email (acceptance.md, "Names in the database") and its sign-in.</summary>
public sealed class F014Account(string shortName, string email, bool administrator)
{
    public string Short { get; } = shortName;

    public string Email { get; } = email;

    public bool Administrator { get; } = administrator;

    public string Password { get; set; } = administrator ? F014Text.AdministratorPassword : F014Text.RegisteredUserPassword;

    /// <summary>The acting user of its sign-in (set when the setup has run).</summary>
    public ActingUser? User { get; set; }

    public ActingUser ActingUser => User ?? throw new InvalidOperationException($"`{Short}` has not signed in yet.");

    public AccountId Id => ActingUser.AccountId ?? throw new InvalidOperationException($"`{Short}` has no account identifier.");
}

/// <summary>A goal of the item: its owner, the name steps use for it, its habit and its settings.</summary>
public sealed class F014Goal(string owner, string name, string habitName, string? ownName, F014Text.SettingsSpec settings)
{
    public string Owner { get; } = owner;

    /// <summary>The name the steps use: its own name, or its habit's name when it has none.</summary>
    public string Name { get; } = name;

    public string HabitName { get; } = habitName;

    public string? OwnName { get; } = ownName;

    public F014Text.SettingsSpec Settings { get; set; } = settings;

    public bool OnCatalogHabit { get; init; }

    public GoalId? CreatedId { get; set; }

    /// <summary>The date its latest arranged ending happens on (a restart is made on it).</summary>
    public DateOnly? EndedOn { get; set; }

    public GoalId Id => CreatedId ?? throw new InvalidOperationException($"The goal \"{Name}\" of `{Owner}` has not been created yet.");
}

/// <summary>An arranging action and the instant it runs at (none: setup that runs before every other step).</summary>
public sealed record F014Scheduled(DateTimeOffset? At, int Sequence, string Description, Func<Task> Action);

/// <summary>What one personal read gave: its outcome, its message and its value (a list or one view).</summary>
public sealed record F014Read(string Phrase, McpReadOutcome Outcome, string? Message, object? Value);

/// <summary>Where a results read looks (FR-014): the acting user's own goals, a goal, or an attempt of a goal.</summary>
public sealed record F014Scope(McpScopeKind Kind, GoalId? Goal, int? Attempt)
{
    public McpEvaluationScope ToScope() => new(Kind, Goal, Attempt);
}

/// <summary>Per-scenario state shared by the F014 step definitions (Reqnroll context injection).</summary>
public sealed class F014Context
{
    /// <summary>The start of every email of this scenario: "f14.ac014" or, in an Examples row, "f14.ac017.r3".</summary>
    public string Prefix { get; set; } = "f14";

    public Dictionary<string, F014Account> Accounts { get; } = new(StringComparer.Ordinal);

    /// <summary>The goals of the item, by owner and name.</summary>
    public Dictionary<(string Owner, string Name), F014Goal> Goals { get; } = new();

    public Dictionary<(string Owner, string Habit), HabitId> CustomHabits { get; } = new();

    public Dictionary<string, HabitId> CatalogHabits { get; } = new(StringComparer.Ordinal);

    /// <summary>The secrets S1, S2, … the steps name.</summary>
    public Dictionary<string, string> Secrets { get; } = new(StringComparer.Ordinal);

    // ------------------------------------------------------------ arranging (acceptance.md, "Time")

    public List<F014Scheduled> Queue { get; } = [];

    public int Sequence { get; set; }

    /// <summary>The goal the last arranging step named ("the goal", "it", "attempt 1").</summary>
    public F014Goal? CurrentGoal { get; set; }

    /// <summary>"the supplied time of the reads is T" / "with reads at T": the instant of the item's reads.</summary>
    public DateTimeOffset? ReadTime { get; set; }

    // ------------------------------------------------------------ what the When steps did

    public DateTimeOffset? WhenTime { get; set; }

    public string? WhenActor { get; set; }

    public McpTokenIssueResult? Issue { get; set; }

    public McpTokenStatusResult? Status { get; set; }

    public List<McpTokenRevokeResult> Revocations { get; } = [];

    /// <summary>The token management operation of the latest When step: "generation", "status", "regeneration", "revocation".</summary>
    public string? TokenOperation { get; set; }

    /// <summary>Whether a validation ran in the latest When step, and what it gave.</summary>
    public bool Validated { get; set; }

    public ActingUser? Validation { get; set; }

    /// <summary>The validations of "S1 and S5 are validated", by secret name.</summary>
    public Dictionary<string, ActingUser?> Validations { get; } = new(StringComparer.Ordinal);

    /// <summary>The latest personal read.</summary>
    public F014Read? Read { get; set; }

    public McpReadResult<IReadOnlyList<McpEvaluationResult>>? Evaluations { get; set; }

    public McpReadResult<McpRangeConsistency>? RangeConsistency { get; set; }

    /// <summary>The scope, range and filter of the latest results read ("the same range").</summary>
    public (F014Scope Scope, DateOnly From, DateOnly Through)? LastResultsQuery { get; set; }

    public EvaluationState? LastFilter { get; set; }

    public HistoryResult? WebHistory { get; set; }
}
