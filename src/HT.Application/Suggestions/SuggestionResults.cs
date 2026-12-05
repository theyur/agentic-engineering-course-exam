using HT.Application.Accounts;
using HT.Domain.Habits;

namespace HT.Application.Suggestions;

/// <summary>The outcomes of <c>HabitSuggestionService.SuggestAsync</c>, in FR-007's check order.</summary>
public enum SuggestOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    MessageTooLong,
    AlreadyWaiting,
    Sent,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The result of suggesting one of the acting user's own custom habits for the catalog.</summary>
public sealed class SuggestResult
{
    private SuggestResult(SuggestOutcome outcome, string? message)
    {
        Outcome = outcome;
        Message = message;
    }

    public SuggestOutcome Outcome { get; }

    public string? Message { get; }

    internal static SuggestResult Refused(SuggestOutcome outcome, string message) => new(outcome, message);

    internal static SuggestResult Sent { get; } = new(SuggestOutcome.Sent, null);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static SuggestResult Deactivated { get; } =
        Refused(SuggestOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <c>SuggestionReviewService.ListQueueAsync</c>, in FR-016's check order.</summary>
public enum SuggestionQueueOutcome
{
    NotSignedIn,
    NotAdministrator,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The administrator's queue: every waiting habit suggestion, oldest first, and their number (FR-010).</summary>
public sealed class SuggestionQueueResult
{
    private SuggestionQueueResult(SuggestionQueueOutcome outcome, string? message, IReadOnlyList<SuggestionQueueEntry> entries)
    {
        Outcome = outcome;
        Message = message;
        Entries = entries;
    }

    public SuggestionQueueOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>The waiting suggestions, oldest first; empty for a refusal.</summary>
    public IReadOnlyList<SuggestionQueueEntry> Entries { get; }

    /// <summary>The number of waiting suggestions, the Suggestions tab's count; 0 for a refusal.</summary>
    public int Count => Entries.Count;

    internal static SuggestionQueueResult Refused(SuggestionQueueOutcome outcome, string message) => new(outcome, message, []);

    internal static SuggestionQueueResult Found(IReadOnlyList<SuggestionQueueEntry> entries) =>
        new(SuggestionQueueOutcome.Found, null, entries);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static SuggestionQueueResult Deactivated { get; } =
        Refused(SuggestionQueueOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <c>SuggestionReviewService.GetWaitingAsync</c>, in FR-016's check order.</summary>
public enum WaitingSuggestionOutcome
{
    NotSignedIn,
    NotAdministrator,
    NotWaiting,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>One waiting habit suggestion with its sender, for the review (FR-010, FR-011).</summary>
public sealed class WaitingSuggestionResult
{
    private WaitingSuggestionResult(WaitingSuggestionOutcome outcome, string? message, WaitingSuggestion? suggestion)
    {
        Outcome = outcome;
        Message = message;
        Suggestion = suggestion;
    }

    public WaitingSuggestionOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>Set only for <see cref="WaitingSuggestionOutcome.Found"/>.</summary>
    public WaitingSuggestion? Suggestion { get; }

    internal static WaitingSuggestionResult Refused(WaitingSuggestionOutcome outcome, string message) => new(outcome, message, null);

    internal static WaitingSuggestionResult Found(WaitingSuggestion suggestion) =>
        new(WaitingSuggestionOutcome.Found, null, suggestion);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static WaitingSuggestionResult Deactivated { get; } =
        Refused(WaitingSuggestionOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>
/// The outcomes of <c>SuggestionReviewService.ApproveAsync</c> and <c>SaveAsDraftAsync</c>, in FR-016's check order.
/// The field outcomes repeat <see cref="HT.Application.Habits.CatalogHabitCreateOutcome"/>'s by the same names, so a catalog field problem
/// maps to them by name.
/// </summary>
public enum SuggestionDecisionOutcome
{
    NotSignedIn,
    NotAdministrator,
    NotWaiting,
    NameMissing,
    NameTooLong,
    DescriptionTooLong,
    CategoryMissing,
    IntentMissing,
    IconMissing,
    TooManySuggestedStartingGoals,
    SuggestedStartingGoalNotMarked,
    BuildOrReduceMissing,
    MeasurementMissing,
    YesNoHasAmountOrUnit,
    BuildAmountOutOfRange,
    ReduceAmountOutOfRange,
    CountUnitMissing,
    CountUnitTooLong,
    DurationUnitMissing,
    ScheduleMissing,
    DaysMissing,
    TimesOutOfRange,
    PeriodMissing,
    NameTaken,
    Published,
    SavedAsDraft,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// The result of approving a waiting habit suggestion (a Published catalog habit) or saving it as a Draft catalog habit
/// (FR-012, FR-013). The new catalog habit's identifier is for the administrator's link only, never the custom habit's.
/// </summary>
public sealed class SuggestionDecisionResult
{
    private SuggestionDecisionResult(SuggestionDecisionOutcome outcome, string? message, int? position, HabitId? catalogHabitId)
    {
        Outcome = outcome;
        Message = message;
        Position = position;
        CatalogHabitId = catalogHabitId;
    }

    public SuggestionDecisionOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>The position (from 1) of the suggested starting goal a refusal is about; null otherwise.</summary>
    public int? Position { get; }

    /// <summary>
    /// The new catalog habit's identifier; set only for <see cref="SuggestionDecisionOutcome.Published"/> and
    /// <see cref="SuggestionDecisionOutcome.SavedAsDraft"/>.
    /// </summary>
    public HabitId? CatalogHabitId { get; }

    internal static SuggestionDecisionResult Refused(SuggestionDecisionOutcome outcome, string message, int? position = null) =>
        new(outcome, message, position, null);

    internal static SuggestionDecisionResult Published(HabitId catalogHabit) =>
        new(SuggestionDecisionOutcome.Published, null, null, catalogHabit);

    internal static SuggestionDecisionResult SavedAsDraft(HabitId catalogHabit) =>
        new(SuggestionDecisionOutcome.SavedAsDraft, null, null, catalogHabit);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static SuggestionDecisionResult Deactivated { get; } =
        Refused(SuggestionDecisionOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <c>SuggestionReviewService.RejectAsync</c>, in FR-016's check order.</summary>
public enum SuggestionRejectOutcome
{
    NotSignedIn,
    NotAdministrator,
    NotWaiting,
    ReasonTooLong,
    Rejected,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The result of rejecting a waiting habit suggestion with an optional reason (FR-012).</summary>
public sealed class SuggestionRejectResult
{
    private SuggestionRejectResult(SuggestionRejectOutcome outcome, string? message)
    {
        Outcome = outcome;
        Message = message;
    }

    public SuggestionRejectOutcome Outcome { get; }

    public string? Message { get; }

    internal static SuggestionRejectResult Refused(SuggestionRejectOutcome outcome, string message) => new(outcome, message);

    internal static SuggestionRejectResult Rejected { get; } = new(SuggestionRejectOutcome.Rejected, null);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static SuggestionRejectResult Deactivated { get; } =
        Refused(SuggestionRejectOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <c>SuggestionReviewService.ListHistoryAsync</c>, in FR-016's check order.</summary>
public enum SuggestionHistoryOutcome
{
    NotSignedIn,
    NotAdministrator,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The Decided history: every decided habit suggestion, latest decision first (FR-017).</summary>
public sealed class SuggestionHistoryResult
{
    private SuggestionHistoryResult(SuggestionHistoryOutcome outcome, string? message, IReadOnlyList<DecidedSuggestion> entries)
    {
        Outcome = outcome;
        Message = message;
        Entries = entries;
    }

    public SuggestionHistoryOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>The decided suggestions, latest decision first; empty for a refusal.</summary>
    public IReadOnlyList<DecidedSuggestion> Entries { get; }

    internal static SuggestionHistoryResult Refused(SuggestionHistoryOutcome outcome, string message) => new(outcome, message, []);

    internal static SuggestionHistoryResult Found(IReadOnlyList<DecidedSuggestion> entries) =>
        new(SuggestionHistoryOutcome.Found, null, entries);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static SuggestionHistoryResult Deactivated { get; } =
        Refused(SuggestionHistoryOutcome.Deactivated, AccountTexts.Deactivated);
}
