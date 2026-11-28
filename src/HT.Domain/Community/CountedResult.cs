using HT.Domain.Habits;

namespace HT.Domain.Community;

/// <summary>
/// One counted result (FR-006, FR-013): a final result (Met, Failed or Missed) of a goal on the catalog habit
/// <paramref name="Habit"/>, in its window, not exempt, belonging to an attempt; <paramref name="IsMet"/> for Met. It
/// carries no date, value or goal.
/// </summary>
public readonly record struct CountedResult(HabitId Habit, bool IsMet);
