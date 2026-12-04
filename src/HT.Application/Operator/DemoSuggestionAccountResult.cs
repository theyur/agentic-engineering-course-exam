namespace HT.Application.Operator;

/// <summary>What demo suggestion loading did with one demo email (slice 10 FR-030).</summary>
public enum DemoSuggestionAccountOutcome
{
    Created,
    AlreadyExists,
    CatalogHabitNameTaken,
}

/// <summary>
/// The result of demo suggestion loading for one demo email (slice 10 FR-030); the email is in normal form. Its texts
/// name the email and the result only, never a habit, message, reason or account name (FR-030, HP-013).
/// </summary>
public sealed class DemoSuggestionAccountResult
{
    private DemoSuggestionAccountResult(
        string email, DemoSuggestionAccountOutcome outcome, string message, string? customHabitsMessage, string? suggestionsMessage)
    {
        Email = email;
        Outcome = outcome;
        Message = message;
        CustomHabitsMessage = customHabitsMessage;
        SuggestionsMessage = suggestionsMessage;
    }

    public string Email { get; }

    public DemoSuggestionAccountOutcome Outcome { get; }

    /// <summary>The spec's text, "created", "already exists" or "catalog habit name already taken", written to the operator log.</summary>
    public string Message { get; }

    /// <summary>"demo custom habits added" for <see cref="DemoSuggestionAccountOutcome.Created"/>; null otherwise.</summary>
    public string? CustomHabitsMessage { get; }

    /// <summary>"demo suggestions added" for <see cref="DemoSuggestionAccountOutcome.Created"/>; null otherwise.</summary>
    public string? SuggestionsMessage { get; }

    internal static DemoSuggestionAccountResult Created(string email) =>
        new(email, DemoSuggestionAccountOutcome.Created, OperatorTexts.DemoAccountCreated, OperatorTexts.DemoCustomHabitsAdded, OperatorTexts.DemoSuggestionsAdded);

    internal static DemoSuggestionAccountResult AlreadyExists(string email) =>
        new(email, DemoSuggestionAccountOutcome.AlreadyExists, OperatorTexts.DemoAccountAlreadyExists, null, null);

    internal static DemoSuggestionAccountResult CatalogHabitNameTaken(string email) =>
        new(email, DemoSuggestionAccountOutcome.CatalogHabitNameTaken, OperatorTexts.DemoCatalogHabitNameTaken, null, null);
}
