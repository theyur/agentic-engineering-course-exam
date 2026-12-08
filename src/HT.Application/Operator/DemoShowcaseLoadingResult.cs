namespace HT.Application.Operator;

/// <summary>The outcomes of <see cref="DemoShowcaseService.LoadAsync"/>, in FR-001's check order (slice 12, research R-02).</summary>
public enum DemoShowcaseLoadingOutcome
{
    NoPassword,
    PasswordRuleNotMet,
    Loaded,
}

/// <summary>
/// The result of demo showcase loading (slice 12 FR-001, research R-02, ADR 0036). A refusal has its text and no
/// accounts; <c>Loaded</c> has no text of its own and one entry, for <see cref="DemoShowcaseService.DemoEmail"/>.
/// </summary>
public sealed class DemoShowcaseLoadingResult
{
    private DemoShowcaseLoadingResult(DemoShowcaseLoadingOutcome outcome, string? message, IReadOnlyList<DemoShowcaseAccountResult> accounts)
    {
        Outcome = outcome;
        Message = message;
        Accounts = accounts;
    }

    public DemoShowcaseLoadingOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="DemoShowcaseLoadingOutcome.Loaded"/>.</summary>
    public string? Message { get; }

    /// <summary>One result, for the demo email, for <see cref="DemoShowcaseLoadingOutcome.Loaded"/>; empty for a refusal.</summary>
    public IReadOnlyList<DemoShowcaseAccountResult> Accounts { get; }

    internal static DemoShowcaseLoadingResult NoPassword { get; } =
        new(DemoShowcaseLoadingOutcome.NoPassword, OperatorTexts.DemoPasswordNotConfigured, []);

    internal static DemoShowcaseLoadingResult PasswordRuleNotMet { get; } =
        new(DemoShowcaseLoadingOutcome.PasswordRuleNotMet, OperatorTexts.DemoPasswordRule, []);

    internal static DemoShowcaseLoadingResult Loaded(DemoShowcaseAccountResult account) =>
        new(DemoShowcaseLoadingOutcome.Loaded, null, [account]);
}
