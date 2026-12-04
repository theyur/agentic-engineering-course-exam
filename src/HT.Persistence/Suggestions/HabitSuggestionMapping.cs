using HT.Application.Suggestions;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Persistence.Suggestions;

/// <summary>
/// The only mapping from stored habit suggestions to Domain facts (data-model.md "Tables"). A stored row whose
/// <c>State</c>, <c>DecidedAt</c>, <c>DecidedOrder</c> and <c>Reason</c> disagree is a fault whose message names no
/// value (HP-013).
/// </summary>
internal static class HabitSuggestionMapping
{
    /// <summary>
    /// The fact of a stored suggestion: a waiting one has no decision instant, order or reason; a decided one has both
    /// the instant and the order; only a rejected one may have a reason.
    /// </summary>
    public static HabitSuggestionFact ToFact(HabitSuggestionState state, DateTimeOffset? decidedAt, long? decidedOrder, string? reason)
    {
        if (!Agrees(state, decidedAt, decidedOrder, reason))
        {
            throw new InvalidOperationException("A stored habit suggestion has a state that disagrees with its decision.");
        }

        return new HabitSuggestionFact(state, decidedAt, decidedOrder, reason);
    }

    /// <summary>
    /// The record of a read row. Text enum columns that name no defined value, or state and decision columns that
    /// disagree, are a fault that names no value.
    /// </summary>
    public static HabitSuggestionRecord ToRecord(HabitSuggestionReadRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!TryParse<Category>(row.Category, out var category)
            || !TryParse<Intent>(row.Intent, out var intent)
            || !TryParse<HabitSuggestionState>(row.State, out var state))
        {
            throw new InvalidOperationException("A stored habit suggestion has a value that fails its checks.");
        }

        var fact = ToFact(state, row.DecidedAt, row.DecidedOrder, row.Reason);
        return new HabitSuggestionRecord(
            new HabitSuggestionId(row.Id), row.Name, row.Description, category, intent, row.Icon, row.Message, row.SentAt,
            row.Sender, fact.State, fact.DecidedAt, fact.Reason);
    }

    /// <summary>The stored text of a decision's state.</summary>
    public static string StateText(HabitSuggestionDecision decision) => decision switch
    {
        HabitSuggestionDecision.Published => nameof(HabitSuggestionState.Published),
        HabitSuggestionDecision.SavedAsDraft => nameof(HabitSuggestionState.SavedAsDraft),
        HabitSuggestionDecision.Rejected => nameof(HabitSuggestionState.Rejected),
        _ => throw new ArgumentOutOfRangeException(nameof(decision), "Not a habit suggestion decision."),
    };

    /// <summary>Exactly a defined name of <typeparamref name="T"/>, case-sensitive; no number.</summary>
    private static bool TryParse<T>(string text, out T value)
        where T : struct, Enum =>
        Enum.TryParse(text, ignoreCase: false, out value) && Enum.IsDefined(value) && string.Equals(value.ToString(), text, StringComparison.Ordinal);

    /// <summary>True when the stored state and decision columns agree (data-model.md "Tables").</summary>
    public static bool Agrees(HabitSuggestionState state, DateTimeOffset? decidedAt, long? decidedOrder, string? reason)
    {
        if (!Enum.IsDefined(state))
        {
            return false;
        }

        var decided = state != HabitSuggestionState.Waiting;
        return decided == decidedAt.HasValue
            && decided == decidedOrder.HasValue
            && (reason is null || state == HabitSuggestionState.Rejected);
    }
}
