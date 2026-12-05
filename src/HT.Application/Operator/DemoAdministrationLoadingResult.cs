namespace HT.Application.Operator;

/// <summary>The outcomes of <see cref="DemoAdministrationService.LoadAsync"/>, in FR-050's check order.</summary>
public enum DemoAdministrationLoadingOutcome
{
    NoPassword,
    PasswordRuleNotMet,
    Loaded,
}

/// <summary>
/// The result of demo administration loading (slice 11 FR-050, ADR 0035). A refusal has its text and no accounts;
/// <c>Loaded</c> has no text of its own and one entry per email of <see cref="DemoAdministration.Emails"/>, in that order.
/// </summary>
public sealed class DemoAdministrationLoadingResult
{
    private DemoAdministrationLoadingResult(
        DemoAdministrationLoadingOutcome outcome, string? message, IReadOnlyList<DemoAdministrationAccountResult> accounts)
    {
        Outcome = outcome;
        Message = message;
        Accounts = accounts;
    }

    public DemoAdministrationLoadingOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="DemoAdministrationLoadingOutcome.Loaded"/>.</summary>
    public string? Message { get; }

    /// <summary>Four results, one per demo email, for <see cref="DemoAdministrationLoadingOutcome.Loaded"/>; empty for a refusal.</summary>
    public IReadOnlyList<DemoAdministrationAccountResult> Accounts { get; }

    internal static DemoAdministrationLoadingResult NoPassword { get; } =
        new(DemoAdministrationLoadingOutcome.NoPassword, OperatorTexts.DemoPasswordNotConfigured, []);

    internal static DemoAdministrationLoadingResult PasswordRuleNotMet { get; } =
        new(DemoAdministrationLoadingOutcome.PasswordRuleNotMet, OperatorTexts.DemoPasswordRule, []);

    internal static DemoAdministrationLoadingResult Loaded(IReadOnlyList<DemoAdministrationAccountResult> accounts) =>
        new(DemoAdministrationLoadingOutcome.Loaded, null, accounts);
}
