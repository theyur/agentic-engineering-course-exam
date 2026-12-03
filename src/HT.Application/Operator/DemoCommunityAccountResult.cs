namespace HT.Application.Operator;

/// <summary>What demo community loading did with one demo email (slice 9 FR-031).</summary>
public enum DemoCommunityAccountOutcome
{
    Created,
    AlreadyExists,
    DisplayNameTaken,
}

/// <summary>
/// The result of demo community loading for one demo email (slice 9 FR-031); the email is in normal form. Its texts
/// name the email and the result only, never a goal, habit, record, band or public display name (FR-031, HP-011).
/// </summary>
public sealed class DemoCommunityAccountResult
{
    private DemoCommunityAccountResult(
        string email, DemoCommunityAccountOutcome outcome, string message, DemoGoalsResult? goals, DemoRecordsResult? records)
    {
        Email = email;
        Outcome = outcome;
        Message = message;
        Goals = goals;
        Records = records;
    }

    public string Email { get; }

    public DemoCommunityAccountOutcome Outcome { get; }

    /// <summary>The spec's text, "created", "already exists" or "public display name already taken", written to the operator log.</summary>
    public string Message { get; }

    /// <summary>"demo goals added" for <see cref="DemoCommunityAccountOutcome.Created"/>, also when goals were left out; null otherwise.</summary>
    public DemoGoalsResult? Goals { get; }

    /// <summary>"demo records added" for <see cref="DemoCommunityAccountOutcome.Created"/>, also when goals were left out; null otherwise.</summary>
    public DemoRecordsResult? Records { get; }

    internal static DemoCommunityAccountResult Created(string email) =>
        new(email, DemoCommunityAccountOutcome.Created, OperatorTexts.DemoAccountCreated, DemoGoalsResult.Added, DemoRecordsResult.Added);

    internal static DemoCommunityAccountResult AlreadyExists(string email) =>
        new(email, DemoCommunityAccountOutcome.AlreadyExists, OperatorTexts.DemoAccountAlreadyExists, null, null);

    internal static DemoCommunityAccountResult DisplayNameTaken(string email) =>
        new(email, DemoCommunityAccountOutcome.DisplayNameTaken, OperatorTexts.DemoDisplayNameTaken, null, null);
}
