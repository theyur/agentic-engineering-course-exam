using HT.Domain.Habits;

namespace HT.Application.Suggestions;

/// <summary>
/// The result of <see cref="IHabitSuggestionStore.TryDecideAsync"/>: its <paramref name="Outcome"/> and, for a stored
/// Published or SavedAsDraft decision, the identifier of the new catalog habit (<paramref name="CatalogHabit"/>), for
/// the administrator's link only; null otherwise. Never the custom habit's identifier.
/// </summary>
public sealed record DecideResult(DecideOutcome Outcome, HabitId? CatalogHabit);
