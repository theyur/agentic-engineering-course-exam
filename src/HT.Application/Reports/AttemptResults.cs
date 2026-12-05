using HT.Application.Accounts;
namespace HT.Application.Reports;

/// <summary>The outcomes of reading a goal's attempts, in FR-014's check order (contracts/application-api.md "AttemptService").</summary>
public enum AttemptListOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// Every attempt of one of the acting user's goals, the latest first (slice 8 FR-014), or the refusal. An unknown
/// identifier and another account's goal give the same <see cref="AttemptListOutcome.NotFound"/> (FR-022).
/// </summary>
public sealed class AttemptListResult
{
    private AttemptListResult(AttemptListOutcome outcome, string? message, IReadOnlyList<AttemptView> attempts)
    {
        Outcome = outcome;
        Message = message;
        Attempts = attempts;
    }

    public AttemptListOutcome Outcome { get; }

    /// <summary>The refusal's text; null for <see cref="AttemptListOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>Every attempt, the latest first; empty for a refusal.</summary>
    public IReadOnlyList<AttemptView> Attempts { get; }

    internal static AttemptListResult Refused(AttemptListOutcome outcome, string message) => new(outcome, message, []);

    internal static AttemptListResult Found(IReadOnlyList<AttemptView> attempts) => new(AttemptListOutcome.Found, null, attempts);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static AttemptListResult Deactivated { get; } =
        Refused(AttemptListOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of reading one attempt, in FR-014's check order (contracts/application-api.md "AttemptService").</summary>
public enum AttemptReadOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    AttemptNotFound,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// One attempt of one of the acting user's goals with its recent results and History (slice 8 FR-014), or the refusal. A
/// number that is not one of the goal's attempts gives <see cref="AttemptReadOutcome.AttemptNotFound"/>, "This attempt
/// does not exist.".
/// </summary>
public sealed class AttemptReadResult
{
    private AttemptReadResult(AttemptReadOutcome outcome, string? message, AttemptDetails? details)
    {
        Outcome = outcome;
        Message = message;
        Details = details;
    }

    public AttemptReadOutcome Outcome { get; }

    /// <summary>The refusal's text; null for <see cref="AttemptReadOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>Set only for <see cref="AttemptReadOutcome.Found"/>.</summary>
    public AttemptDetails? Details { get; }

    internal static AttemptReadResult Refused(AttemptReadOutcome outcome, string message) => new(outcome, message, null);

    internal static AttemptReadResult Found(AttemptDetails details) => new(AttemptReadOutcome.Found, null, details);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static AttemptReadResult Deactivated { get; } =
        Refused(AttemptReadOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of reading the goal history, in FR-023's check order (contracts/application-api.md "AttemptService").</summary>
public enum GoalHistoryListOutcome
{
    NotSignedIn,
    NotForAdministrators,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// Every ended attempt of the acting user's goals (slice 8 FR-015), the latest ending date first, then by name and attempt
/// number, or the refusal. Not a goal's History (slice 5 FR-009).
/// </summary>
public sealed class GoalHistoryListResult
{
    private GoalHistoryListResult(GoalHistoryListOutcome outcome, string? message, IReadOnlyList<EndedAttemptView> entries)
    {
        Outcome = outcome;
        Message = message;
        Entries = entries;
    }

    public GoalHistoryListOutcome Outcome { get; }

    /// <summary>The refusal's text; null for <see cref="GoalHistoryListOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>Every ended attempt in FR-015's order; empty for a refusal.</summary>
    public IReadOnlyList<EndedAttemptView> Entries { get; }

    internal static GoalHistoryListResult Refused(GoalHistoryListOutcome outcome, string message) => new(outcome, message, []);

    internal static GoalHistoryListResult Found(IReadOnlyList<EndedAttemptView> entries) =>
        new(GoalHistoryListOutcome.Found, null, entries);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static GoalHistoryListResult Deactivated { get; } =
        Refused(GoalHistoryListOutcome.Deactivated, AccountTexts.Deactivated);
}
