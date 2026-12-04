using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// What <see cref="IHabitSuggestionStore.TryDecideAsync"/> stores (data-model.md "Store contract types"): the decision,
/// with the new catalog habit's definition and suggested starting goals for
/// <see cref="HabitSuggestionDecision.Published"/> and <see cref="HabitSuggestionDecision.SavedAsDraft"/> only, and the
/// optional reason for <see cref="HabitSuggestionDecision.Rejected"/> only. Built only by <see cref="Publish"/>,
/// <see cref="SaveAsDraft"/> and <see cref="Reject"/>, and its members are get-only, so an inconsistent command cannot
/// be written.
/// </summary>
public sealed record SuggestionDecisionCommand
{
    private SuggestionDecisionCommand(
        HabitSuggestionDecision decision, HabitDefinition? definition, SuggestedStartingGoals? suggestedStartingGoals, RejectReason? reason)
    {
        Decision = decision;
        Definition = definition;
        SuggestedStartingGoals = suggestedStartingGoals;
        Reason = reason;
    }

    /// <summary>The decision.</summary>
    public HabitSuggestionDecision Decision { get; }

    /// <summary>The new catalog habit's fields; set for Published and SavedAsDraft only.</summary>
    public HabitDefinition? Definition { get; }

    /// <summary>The new catalog habit's suggested starting goals; set for Published and SavedAsDraft only.</summary>
    public SuggestedStartingGoals? SuggestedStartingGoals { get; }

    /// <summary>The rejection's optional reason; only for Rejected.</summary>
    public RejectReason? Reason { get; }

    /// <summary>Approve and publish: a new Published catalog habit with these fields and suggested starting goals.</summary>
    public static SuggestionDecisionCommand Publish(HabitDefinition definition, SuggestedStartingGoals suggestedStartingGoals)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(suggestedStartingGoals);
        return new SuggestionDecisionCommand(HabitSuggestionDecision.Published, definition, suggestedStartingGoals, null);
    }

    /// <summary>Save as draft: a new Draft catalog habit with these fields and suggested starting goals.</summary>
    public static SuggestionDecisionCommand SaveAsDraft(HabitDefinition definition, SuggestedStartingGoals suggestedStartingGoals)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(suggestedStartingGoals);
        return new SuggestionDecisionCommand(HabitSuggestionDecision.SavedAsDraft, definition, suggestedStartingGoals, null);
    }

    /// <summary>Reject, with an optional reason; no catalog habit.</summary>
    public static SuggestionDecisionCommand Reject(RejectReason? reason) =>
        new(HabitSuggestionDecision.Rejected, null, null, reason);
}
