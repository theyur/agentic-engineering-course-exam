using HT.Application.Suggestions;
using HT.Domain.Suggestions;

namespace HT.Application.Habits;

/// <summary>
/// The suggestion state of one of the owner's own custom habits (FR-006, research R-05, R-07): its
/// <paramref name="Kind"/>, its word <paramref name="Text"/> ("Suggested", "Published in catalog", "Accepted" or "Not
/// accepted") and, for "Not accepted", the rejection's optional <paramref name="Reason"/>. Only on the owner's own
/// <see cref="CustomHabitView"/>; no other use case returns it (FR-021).
/// </summary>
public sealed record HabitSuggestionStatusView(HabitSuggestionStatusKind Kind, string Text, string? Reason)
{
    /// <summary>The view of a Domain state, the word from <see cref="SuggestionTexts.StatusText"/>; null for no state.</summary>
    internal static HabitSuggestionStatusView? From(HabitSuggestionStatus? status) =>
        status is null ? null : new HabitSuggestionStatusView(status.Kind, SuggestionTexts.StatusText(status.Kind), status.Reason);
}
