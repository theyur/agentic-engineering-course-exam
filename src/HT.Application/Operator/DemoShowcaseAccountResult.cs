namespace HT.Application.Operator;

/// <summary>What demo showcase loading did with the showcase demo email (slice 12 FR-001, research R-02).</summary>
public enum DemoShowcaseAccountOutcome
{
    Created,
    AlreadyExists,
    DisplayNameTaken,
}

/// <summary>
/// The result of demo showcase loading for <see cref="DemoShowcaseService.DemoEmail"/> (slice 12 FR-001, research
/// R-02); the email is in normal form. Its texts name the email and the result only, never a goal, habit, note, reason, unit,
/// amount, band or public display name (FR-003).
/// </summary>
public sealed class DemoShowcaseAccountResult
{
    private DemoShowcaseAccountResult(
        string email, DemoShowcaseAccountOutcome outcome, string message, DemoGoalsResult? goals, DemoRecordsResult? records)
    {
        Email = email;
        Outcome = outcome;
        Message = message;
        Goals = goals;
        Records = records;
    }

    public string Email { get; }

    public DemoShowcaseAccountOutcome Outcome { get; }

    /// <summary>The spec's text, "created", "already exists" or "public display name already taken", written to the operator log.</summary>
    public string Message { get; }

    /// <summary>"demo goals added" for <see cref="DemoShowcaseAccountOutcome.Created"/>, also when goals were left out; null otherwise.</summary>
    public DemoGoalsResult? Goals { get; }

    /// <summary>"demo records added" for <see cref="DemoShowcaseAccountOutcome.Created"/>, also when goals were left out; null otherwise.</summary>
    public DemoRecordsResult? Records { get; }

    internal static DemoShowcaseAccountResult Created(string email) =>
        new(email, DemoShowcaseAccountOutcome.Created, OperatorTexts.DemoAccountCreated, DemoGoalsResult.Added, DemoRecordsResult.Added);

    internal static DemoShowcaseAccountResult AlreadyExists(string email) =>
        new(email, DemoShowcaseAccountOutcome.AlreadyExists, OperatorTexts.DemoAccountAlreadyExists, null, null);

    internal static DemoShowcaseAccountResult DisplayNameTaken(string email) =>
        new(email, DemoShowcaseAccountOutcome.DisplayNameTaken, OperatorTexts.DemoDisplayNameTaken, null, null);
}
