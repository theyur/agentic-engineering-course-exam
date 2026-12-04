namespace HT.Application.Operator;

/// <summary>The outcomes of <see cref="DemoSuggestionService.LoadAsync"/>, in FR-030's check order.</summary>
public enum DemoSuggestionLoadingOutcome
{
    NoPassword,
    PasswordRuleNotMet,
    Loaded,
}

/// <summary>
/// The result of demo suggestion loading (slice 10 FR-030, ADR 0032). A refusal has its text and no accounts;
/// <c>Loaded</c> has no text of its own and one entry per email of <see cref="DemoSuggestions.Emails"/>, in that order.
/// </summary>
public sealed class DemoSuggestionLoadingResult
{
    private DemoSuggestionLoadingResult(DemoSuggestionLoadingOutcome outcome, string? message, IReadOnlyList<DemoSuggestionAccountResult> accounts)
    {
        Outcome = outcome;
        Message = message;
        Accounts = accounts;
    }

    public DemoSuggestionLoadingOutcome Outcome { get; }

    /// <summary>The spec's text for a refusal; null for <see cref="DemoSuggestionLoadingOutcome.Loaded"/>.</summary>
    public string? Message { get; }

    /// <summary>Three results, one per demo email, for <see cref="DemoSuggestionLoadingOutcome.Loaded"/>; empty for a refusal.</summary>
    public IReadOnlyList<DemoSuggestionAccountResult> Accounts { get; }

    internal static DemoSuggestionLoadingResult NoPassword { get; } =
        new(DemoSuggestionLoadingOutcome.NoPassword, OperatorTexts.DemoPasswordNotConfigured, []);

    internal static DemoSuggestionLoadingResult PasswordRuleNotMet { get; } =
        new(DemoSuggestionLoadingOutcome.PasswordRuleNotMet, OperatorTexts.DemoPasswordRule, []);

    internal static DemoSuggestionLoadingResult Loaded(IReadOnlyList<DemoSuggestionAccountResult> accounts) =>
        new(DemoSuggestionLoadingOutcome.Loaded, null, accounts);
}
