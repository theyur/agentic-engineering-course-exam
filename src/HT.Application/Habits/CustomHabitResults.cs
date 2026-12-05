using HT.Application.Accounts;
using HT.Domain.Habits;

namespace HT.Application.Habits;

/// <summary>A custom habit as its owner reads it. It carries no owner (contract, "View types").</summary>
public sealed record CustomHabitView(HabitId Id, string Name, string? Description, Category Category, Intent Intent, string Icon)
{
    /// <summary>
    /// How many of the owner's goals use this habit (FR-035), so a page can leave out "Delete". Filled by
    /// <see cref="CustomHabitService.GetAsync"/>; 0 in the list, and for a habit no goal uses, as in slice 2.
    /// </summary>
    public int GoalCount { get; init; }

    /// <summary>
    /// The habit's suggestion state (FR-006): null with no habit suggestion, otherwise its kind, word and, for "Not
    /// accepted", the optional reason. Filled by <see cref="CustomHabitService.ListAsync"/> and
    /// <see cref="CustomHabitService.GetAsync"/>.
    /// </summary>
    public HabitSuggestionStatusView? Suggestion { get; init; }
}

/// <summary>The outcomes of <see cref="CustomHabitService.ListAsync"/>, in FR-016's check order.</summary>
public enum CustomHabitListOutcome
{
    NotSignedIn,
    NotForAdministrators,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The acting user's own custom habits in name order.</summary>
public sealed class CustomHabitListResult
{
    private CustomHabitListResult(CustomHabitListOutcome outcome, string? message, IReadOnlyList<CustomHabitView> habits)
    {
        Outcome = outcome;
        Message = message;
        Habits = habits;
    }

    public CustomHabitListOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>The habits; empty for a refusal.</summary>
    public IReadOnlyList<CustomHabitView> Habits { get; }

    internal static CustomHabitListResult Refused(CustomHabitListOutcome outcome, string message) => new(outcome, message, []);

    internal static CustomHabitListResult Found(IReadOnlyList<CustomHabitView> habits) => new(CustomHabitListOutcome.Found, null, habits);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static CustomHabitListResult Deactivated { get; } =
        Refused(CustomHabitListOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <see cref="CustomHabitService.GetAsync"/>, in FR-016's check order.</summary>
public enum CustomHabitOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>One of the acting user's own custom habits.</summary>
public sealed class CustomHabitResult
{
    private CustomHabitResult(CustomHabitOutcome outcome, string? message, CustomHabitView? habit)
    {
        Outcome = outcome;
        Message = message;
        Habit = habit;
    }

    public CustomHabitOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>Set only for <see cref="CustomHabitOutcome.Found"/>.</summary>
    public CustomHabitView? Habit { get; }

    internal static CustomHabitResult Refused(CustomHabitOutcome outcome, string message) => new(outcome, message, null);

    internal static CustomHabitResult Found(CustomHabitView habit) => new(CustomHabitOutcome.Found, null, habit);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static CustomHabitResult Deactivated { get; } =
        Refused(CustomHabitOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <see cref="CustomHabitService.CreateAsync"/>, in FR-016's check order.</summary>
public enum CustomHabitCreateOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NameMissing,
    NameTooLong,
    DescriptionTooLong,
    CategoryMissing,
    IntentMissing,
    IconMissing,
    NameTaken,
    Created,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The result of creating a custom habit.</summary>
public sealed class CustomHabitCreateResult
{
    private CustomHabitCreateResult(CustomHabitCreateOutcome outcome, string? message, HabitId? habitId)
    {
        Outcome = outcome;
        Message = message;
        HabitId = habitId;
    }

    public CustomHabitCreateOutcome Outcome { get; }

    public string? Message { get; }

    /// <summary>Set only for <see cref="CustomHabitCreateOutcome.Created"/>.</summary>
    public HabitId? HabitId { get; }

    internal static CustomHabitCreateResult Refused(CustomHabitCreateOutcome outcome, string message) => new(outcome, message, null);

    internal static CustomHabitCreateResult Created(HabitId id) => new(CustomHabitCreateOutcome.Created, null, id);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static CustomHabitCreateResult Deactivated { get; } =
        Refused(CustomHabitCreateOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <see cref="CustomHabitService.EditAsync"/>, in FR-016's check order.</summary>
public enum CustomHabitEditOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    NameMissing,
    NameTooLong,
    DescriptionTooLong,
    CategoryMissing,
    IntentMissing,
    IconMissing,
    NameTaken,
    Saved,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The result of editing a custom habit.</summary>
public sealed class CustomHabitEditResult
{
    private CustomHabitEditResult(CustomHabitEditOutcome outcome, string? message)
    {
        Outcome = outcome;
        Message = message;
    }

    public CustomHabitEditOutcome Outcome { get; }

    public string? Message { get; }

    internal static CustomHabitEditResult Refused(CustomHabitEditOutcome outcome, string message) => new(outcome, message);

    internal static CustomHabitEditResult Saved { get; } = new(CustomHabitEditOutcome.Saved, null);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static CustomHabitEditResult Deactivated { get; } =
        Refused(CustomHabitEditOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <see cref="CustomHabitService.DeleteAsync"/>, in FR-016's check order.</summary>
public enum CustomHabitDeleteOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NotFound,
    Deleted,

    /// <summary>At least one of the user's goals uses the habit, so it was not deleted (FR-035). Appended after slice 2's members.</summary>
    UsedByGoals,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>The result of deleting a custom habit for good.</summary>
public sealed class CustomHabitDeleteResult
{
    private CustomHabitDeleteResult(CustomHabitDeleteOutcome outcome, string? message)
    {
        Outcome = outcome;
        Message = message;
    }

    public CustomHabitDeleteOutcome Outcome { get; }

    public string? Message { get; }

    internal static CustomHabitDeleteResult Refused(CustomHabitDeleteOutcome outcome, string message) => new(outcome, message);

    internal static CustomHabitDeleteResult Deleted { get; } = new(CustomHabitDeleteOutcome.Deleted, null);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static CustomHabitDeleteResult Deactivated { get; } =
        Refused(CustomHabitDeleteOutcome.Deactivated, AccountTexts.Deactivated);
}
