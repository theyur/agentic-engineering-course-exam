using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Domain.Accounts;
using HT.Domain.Habits;

namespace HT.Application.Habits;

/// <summary>
/// Private custom habits for registered users (FR-020 to FR-025). Every use case takes the acting user first,
/// checks in FR-016's order — signed in, not deactivated (slice 11, FR-031), not an administrator, the identifier, the fields, name uniqueness — and
/// passes the acting user's account as the owner of every store call, so it acts only on that user's own custom
/// habits (constitution III). Every refusal changes nothing. Slice 4 (FR-035): a habit that goals use cannot be
/// deleted, and reading one gives the number of the user's goals on it; the goal store is asked only with the acting
/// user as the owner.
/// </summary>
public sealed class CustomHabitService
{
    private readonly ICustomHabitStore _store;
    private readonly IGoalStore _goals;
    private readonly IAccountStore? _accounts;

    /// <summary>
    /// The slice 3 constructor, kept for compatibility (slice 11). A service built with it skips the deactivated check
    /// (FR-031; ADR 0034, plan Complexity Tracking): it has no account store, so a deactivated account is served as an
    /// active one. The host uses the <see cref="CustomHabitService(ICustomHabitStore, IGoalStore, IAccountStore)"/>
    /// constructor.
    /// </summary>
    public CustomHabitService(ICustomHabitStore store, IGoalStore goals)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(goals);
        _store = store;
        _goals = goals;
    }

    /// <summary>
    /// Slice 11 (FR-031, research R-03): the constructor the host registers. Every use case refuses a deactivated acting
    /// account with "This account is deactivated." right after "You are not signed in.", before the role check and any
    /// custom habit or goal call.
    /// </summary>
    public CustomHabitService(ICustomHabitStore store, IGoalStore goals, IAccountStore accounts)
        : this(store, goals)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        _accounts = accounts;
    }

    /// <summary>The acting user's custom habits in name order (FR-020).</summary>
    public async Task<CustomHabitListResult> ListAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            // Stryker disable once Conditional : equivalent, the Deactivated result is Refused(Deactivated, AccountTexts.Deactivated), which the other branch builds from the refusal
            return refusal.IsDeactivated ? CustomHabitListResult.Deactivated : CustomHabitListResult.Refused(refusal.As<CustomHabitListOutcome>(), refusal.Message);
        }

        var owner = access.Owner;

        var habits = await _store.ListAsync(owner, cancellationToken).ConfigureAwait(false);
        return CustomHabitListResult.Found(habits.OrderBy(h => h.Definition.Name, HabitName.Order).Select(View).ToList());
    }

    /// <summary>
    /// One of the acting user's custom habits, with the number of the user's goals on it in
    /// <see cref="CustomHabitView.GoalCount"/> (FR-035); anything else does not exist (FR-022).
    /// </summary>
    public async Task<CustomHabitResult> GetAsync(ActingUser actingUser, HabitId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            // Stryker disable once Conditional : equivalent, the Deactivated result is Refused(Deactivated, AccountTexts.Deactivated), which the other branch builds from the refusal
            return refusal.IsDeactivated ? CustomHabitResult.Deactivated : CustomHabitResult.Refused(refusal.As<CustomHabitOutcome>(), refusal.Message);
        }

        var owner = access.Owner;

        if (await _store.FindAsync(owner, id, cancellationToken).ConfigureAwait(false) is not { } habit)
        {
            return CustomHabitResult.Refused(CustomHabitOutcome.NotFound, CustomHabitTexts.NotFound);
        }

        var goalCount = await _goals.CountUsingCustomHabitAsync(owner, id, cancellationToken).ConfigureAwait(false);
        return CustomHabitResult.Found(View(habit) with { GoalCount = goalCount });
    }

    /// <summary>Creates a custom habit of the acting user (FR-004, FR-005, FR-020).</summary>
    public async Task<CustomHabitCreateResult> CreateAsync(ActingUser actingUser, HabitInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(input);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            // Stryker disable once Conditional : equivalent, the Deactivated result is Refused(Deactivated, AccountTexts.Deactivated), which the other branch builds from the refusal
            return refusal.IsDeactivated ? CustomHabitCreateResult.Deactivated : CustomHabitCreateResult.Refused(refusal.As<CustomHabitCreateOutcome>(), refusal.Message);
        }

        var owner = access.Owner;

        if (!HabitDefinition.TryCreate(input.Name, input.Description, input.Category, input.Intent, input.Icon, out var definition, out var problem))
        {
            return CustomHabitCreateResult.Refused(Enum.Parse<CustomHabitCreateOutcome>(problem.ToString()), CatalogHabitInputCheck.TextOf(problem));
        }

        if (await _store.NameKeyExistsAsync(owner, definition.Name.Key, null, cancellationToken).ConfigureAwait(false))
        {
            return CustomHabitCreateResult.Refused(CustomHabitCreateOutcome.NameTaken, CustomHabitTexts.NameTaken);
        }

        var created = await _store.CreateAsync(owner, definition, cancellationToken).ConfigureAwait(false);
        return created.Id is { } id
            ? CustomHabitCreateResult.Created(id)
            : CustomHabitCreateResult.Refused(CustomHabitCreateOutcome.NameTaken, CustomHabitTexts.NameTaken);
    }

    /// <summary>Replaces every field of one of the acting user's custom habits (FR-020 to FR-022).</summary>
    public async Task<CustomHabitEditResult> EditAsync(ActingUser actingUser, HabitId id, HabitInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(input);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            // Stryker disable once Conditional : equivalent, the Deactivated result is Refused(Deactivated, AccountTexts.Deactivated), which the other branch builds from the refusal
            return refusal.IsDeactivated ? CustomHabitEditResult.Deactivated : CustomHabitEditResult.Refused(refusal.As<CustomHabitEditOutcome>(), refusal.Message);
        }

        var owner = access.Owner;

        if (await _store.FindAsync(owner, id, cancellationToken).ConfigureAwait(false) is null)
        {
            return CustomHabitEditResult.Refused(CustomHabitEditOutcome.NotFound, CustomHabitTexts.NotFound);
        }

        if (!HabitDefinition.TryCreate(input.Name, input.Description, input.Category, input.Intent, input.Icon, out var definition, out var problem))
        {
            return CustomHabitEditResult.Refused(Enum.Parse<CustomHabitEditOutcome>(problem.ToString()), CatalogHabitInputCheck.TextOf(problem));
        }

        if (await _store.NameKeyExistsAsync(owner, definition.Name.Key, id, cancellationToken).ConfigureAwait(false))
        {
            return CustomHabitEditResult.Refused(CustomHabitEditOutcome.NameTaken, CustomHabitTexts.NameTaken);
        }

        return await _store.UpdateAsync(owner, id, definition, cancellationToken).ConfigureAwait(false) switch
        {
            UpdateCustomHabitOutcome.Saved => CustomHabitEditResult.Saved,
            UpdateCustomHabitOutcome.NameTaken => CustomHabitEditResult.Refused(CustomHabitEditOutcome.NameTaken, CustomHabitTexts.NameTaken),
            _ => CustomHabitEditResult.Refused(CustomHabitEditOutcome.NotFound, CustomHabitTexts.NotFound),
        };
    }

    /// <summary>
    /// Deletes one of the acting user's custom habits for good (FR-020), unless a goal uses it: then
    /// <see cref="CustomHabitDeleteOutcome.UsedByGoals"/> and nothing changes (FR-035). Another user's or an unknown
    /// habit is <see cref="CustomHabitDeleteOutcome.NotFound"/> first. The store decides both in one transaction
    /// (research R-08), so a goal created at the same time is never left on a deleted habit.
    /// </summary>
    public async Task<CustomHabitDeleteResult> DeleteAsync(ActingUser actingUser, HabitId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var access = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (access.Refusal is { } refusal)
        {
            // Stryker disable once Conditional : equivalent, the Deactivated result is Refused(Deactivated, AccountTexts.Deactivated), which the other branch builds from the refusal
            return refusal.IsDeactivated ? CustomHabitDeleteResult.Deactivated : CustomHabitDeleteResult.Refused(refusal.As<CustomHabitDeleteOutcome>(), refusal.Message);
        }

        var owner = access.Owner;

        return await _store.DeleteAsync(owner, id, cancellationToken).ConfigureAwait(false) switch
        {
            DeleteCustomHabitOutcome.Deleted => CustomHabitDeleteResult.Deleted,
            DeleteCustomHabitOutcome.UsedByGoals => CustomHabitDeleteResult.Refused(CustomHabitDeleteOutcome.UsedByGoals, CustomHabitTexts.UsedByGoals),
            _ => CustomHabitDeleteResult.Refused(CustomHabitDeleteOutcome.NotFound, CustomHabitTexts.NotFound),
        };
    }

    private static CustomHabitView View(CustomHabit habit) => new(
        habit.Id,
        habit.Definition.Name.Value,
        habit.Definition.Description,
        habit.Definition.Category,
        habit.Definition.Intent,
        habit.Definition.Icon.Name)
    {
        Suggestion = HabitSuggestionStatusView.From(habit.Suggestion),
    };

    /// <summary>
    /// FR-016 steps 1 and 2: signed in, then not an administrator (FR-025); no refusal and the owner when both hold.
    /// Slice 11 (FR-031): with the account store, a deactivated stored account is refused between the two; an acting user
    /// with no stored account is checked as today (FR-042).
    /// </summary>
    private async Task<Access> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        if (actingUser.AccountId is not { } account)
        {
            return new Access(new AccessRefusal("NotSignedIn", AccountTexts.NotSignedIn), default);
        }

        if (_accounts is not null
            && (await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false)).State
                == ActingAccountState.Deactivated)
        {
            return new Access(new AccessRefusal("Deactivated", AccountTexts.Deactivated), default);
        }

        if (actingUser.Role != Role.RegisteredUser)
        {
            return new Access(new AccessRefusal("NotForAdministrators", CustomHabitTexts.NotForAdministrators), default);
        }

        return new Access(null, account);
    }

    private readonly record struct Access(AccessRefusal? Refusal, AccountId Owner);

    private sealed record AccessRefusal(string Outcome, string Message)
    {
        // Stryker disable once String : equivalent, a refusal read as not deactivated takes the branch that builds the same result (see the Conditional comments)
        public bool IsDeactivated => Outcome == "Deactivated";

        public TOutcome As<TOutcome>()
            where TOutcome : struct, Enum => Enum.Parse<TOutcome>(Outcome);
    }
}
