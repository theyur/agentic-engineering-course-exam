using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// A waiting habit suggestion in the administrator's queue (FR-010, research R-07): the copied fields, the message, the
/// instant sent and its date in the acting administrator's own time zone. No sender, and no identifier of a custom
/// habit or an account (FR-022).
/// </summary>
public sealed record SuggestionQueueEntry(
    HabitSuggestionId Id,
    string Name,
    string? Description,
    Category Category,
    Intent Intent,
    string Icon,
    string? Message,
    DateTimeOffset SentAt,
    DateOnly SentOn);

/// <summary>
/// The current waiting habit suggestion under review (FR-010, FR-011, research R-07): the queue entry's members and the
/// sender's one value, the account's name at the read or else its email (ADR 0031). No identifier of a custom habit or
/// an account (FR-022).
/// </summary>
public sealed record WaitingSuggestion(
    HabitSuggestionId Id,
    string Name,
    string? Description,
    Category Category,
    Intent Intent,
    string Icon,
    string? Message,
    DateTimeOffset SentAt,
    DateOnly SentOn,
    string Sender);

/// <summary>
/// A decided habit suggestion in the Decided history (FR-017, research R-07): the copied fields, the sender, the
/// message, when it was sent, the decision with its word, when it was decided and the rejection's optional reason.
/// Dates are in the acting administrator's own time zone. No identifier of a custom habit, an account or the catalog
/// habit created (FR-022).
/// </summary>
public sealed record DecidedSuggestion(
    HabitSuggestionId Id,
    string Name,
    string? Description,
    Category Category,
    Intent Intent,
    string Icon,
    string Sender,
    string? Message,
    DateTimeOffset SentAt,
    DateOnly SentOn,
    HabitSuggestionDecision Decision,
    string DecisionText,
    DateTimeOffset DecidedAt,
    DateOnly DecidedOn,
    string? Reason);
