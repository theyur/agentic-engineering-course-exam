namespace HT.Application.Operator;

/// <summary>What demo administration loading did with one demo email (slice 11 FR-050).</summary>
public enum DemoAdministrationAccountOutcome
{
    Created,
    AlreadyExists,
}

/// <summary>
/// The result of demo administration loading for one demo email (slice 11 FR-050); the email is in normal form. Its text
/// names the result only, never a message, note or reason (HP-010).
/// </summary>
public sealed class DemoAdministrationAccountResult
{
    private DemoAdministrationAccountResult(string email, DemoAdministrationAccountOutcome outcome, string message)
    {
        Email = email;
        Outcome = outcome;
        Message = message;
    }

    public string Email { get; }

    public DemoAdministrationAccountOutcome Outcome { get; }

    /// <summary>The spec's text, "created" or "already exists", written to the operator log.</summary>
    public string Message { get; }

    internal static DemoAdministrationAccountResult Created(string email) =>
        new(email, DemoAdministrationAccountOutcome.Created, OperatorTexts.DemoAccountCreated);

    internal static DemoAdministrationAccountResult AlreadyExists(string email) =>
        new(email, DemoAdministrationAccountOutcome.AlreadyExists, OperatorTexts.DemoAccountAlreadyExists);
}
