namespace HT.Application.Operator;

/// <summary>The outcomes of <see cref="DemoCommunityService.LoadAsync"/>, in FR-031's check order.</summary>
public enum DemoCommunityLoadingOutcome
{
    NoPassword,
    PasswordRuleNotMet,
    Loaded,
}

/// <summary>
/// The result of demo community loading (slice 9 FR-031, ADR 0029). A refusal has its text and no accounts;
/// <c>Loaded</c> has no text of its own and one entry per email of <see cref="DemoCommunity.Emails"/>, in that order.
/// </summary>
public sealed class DemoCommunityLoadingResult
{
    private DemoCommunityLoadingResult(DemoCommunityLoadingOutcome outcome, string? message, IReadOnlyList<DemoCommunityAccountResult> accounts)
    {
        Outcome = outcome;
        Message = message;
        Accounts = accounts;
    }

    public DemoCommunityLoadingOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="DemoCommunityLoadingOutcome.Loaded"/>.</summary>
    public string? Message { get; }

    /// <summary>Eight results, one per demo email, for <see cref="DemoCommunityLoadingOutcome.Loaded"/>; empty for a refusal.</summary>
    public IReadOnlyList<DemoCommunityAccountResult> Accounts { get; }

    internal static DemoCommunityLoadingResult NoPassword { get; } =
        new(DemoCommunityLoadingOutcome.NoPassword, OperatorTexts.DemoPasswordNotConfigured, []);

    internal static DemoCommunityLoadingResult PasswordRuleNotMet { get; } =
        new(DemoCommunityLoadingOutcome.PasswordRuleNotMet, OperatorTexts.DemoPasswordRule, []);

    internal static DemoCommunityLoadingResult Loaded(IReadOnlyList<DemoCommunityAccountResult> accounts) =>
        new(DemoCommunityLoadingOutcome.Loaded, null, accounts);
}
