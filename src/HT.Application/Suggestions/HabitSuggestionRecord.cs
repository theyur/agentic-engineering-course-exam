using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// One stored habit suggestion as the port's reads return it (data-model.md "Store contract types", research R-07): the
/// copied fields, the message, the instant sent, the sender's one value (null from
/// <see cref="IHabitSuggestionStore.ListWaitingAsync"/>), the stored state and, for a decided one, the instant decided
/// and the rejection's reason. It has no identifier of a custom habit or an account (FR-022, ADR 0031), and never leaves
/// <c>SuggestionReviewService</c>, which maps it to the review views.
/// </summary>
public sealed record HabitSuggestionRecord(
    HabitSuggestionId Id,
    string Name,
    string? Description,
    Category Category,
    Intent Intent,
    string Icon,
    string? Message,
    DateTimeOffset SentAt,
    string? Sender,
    HabitSuggestionState State,
    DateTimeOffset? DecidedAt,
    string? Reason);
