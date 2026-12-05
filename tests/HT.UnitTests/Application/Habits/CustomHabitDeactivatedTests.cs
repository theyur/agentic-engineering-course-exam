using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.UnitTests.Fakes;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Habits;

/// <summary>
/// Slice 11 (FR-031, FR-042, research R-03): every use case of <see cref="CustomHabitService"/> built with the constructor
/// that takes the account store refuses a deactivated acting account with "This account is deactivated." right after
/// "You are not signed in.", before the role check and any custom habit or goal call, and changes nothing. An active
/// account, an acting user with no stored account and a service built with the kept constructor are served as before.
/// </summary>
public sealed class CustomHabitDeactivatedTests
{
    private static readonly DateTimeOffset DeactivatedAt = new(2026, 11, 17, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeCustomHabitStore _store = new();
    private readonly FakeGoalStore _goals;

    public CustomHabitDeactivatedTests() => _goals = new FakeGoalStore(_accounts, new FakeCatalogHabitStore(), _store);

    private CustomHabitService Service => new(_store, _goals, _accounts);

    private static HabitInput Input(string name) =>
        new() { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" };

    private ActingUser Stored(Role role = Role.RegisteredUser, bool deactivated = false)
    {
        var account = _accounts.Add($"s11.custom.{Guid.NewGuid():N}@example.com", "walking42", role);
        if (deactivated)
        {
            _accounts.Deactivate(account.Id, DeactivatedAt, "Spam display name x7");
        }

        return ActingUser.ForAccount(account.Id, role);
    }

    private CustomHabit Own(ActingUser user, string name) => _store.Add(user.AccountId!.Value, Definition(name, Category.Body, Intent.Build, "droplet"));

    /// <summary>Each of the five use cases as the given user: (outcome name, message).</summary>
    private static async Task<IReadOnlyList<(string Outcome, string? Message)>> AllAsync(CustomHabitService service, ActingUser user, HabitId id)
    {
        var list = await service.ListAsync(user, CancellationToken.None);
        var get = await service.GetAsync(user, id, CancellationToken.None);
        var create = await service.CreateAsync(user, Input("S11 Stretching"), CancellationToken.None);
        var edit = await service.EditAsync(user, id, Input("S11 Renamed"), CancellationToken.None);
        var delete = await service.DeleteAsync(user, id, CancellationToken.None);
        return
        [
            (list.Outcome.ToString(), list.Message), (get.Outcome.ToString(), get.Message),
            (create.Outcome.ToString(), create.Message), (edit.Outcome.ToString(), edit.Message),
            (delete.Outcome.ToString(), delete.Message),
        ];
    }

    [Theory]
    [InlineData(Role.RegisteredUser)]
    [InlineData(Role.Administrator)]
    public async Task A_deactivated_account_is_refused_by_every_use_case_before_any_store_call_and_nothing_changes(Role role)
    {
        var user = Stored(role, deactivated: true);
        var habit = Own(user, "S11 Cold shower");

        var results = await AllAsync(Service, user, habit.Id);

        Assert.All(results, r => Assert.Equal(("Deactivated", (string?)"This account is deactivated."), r));
        Assert.Equal(0, _store.Reads);
        Assert.Equal(0, _store.WriteCalls);
        Assert.Equal(0, _store.WriteCount);
        Assert.Equal("S11 Cold shower", Assert.Single(_store.Habits).Definition.Name.Value);
    }

    [Fact]
    public async Task The_result_types_carry_the_named_outcome_and_no_data()
    {
        var user = Stored(deactivated: true);
        var habit = Own(user, "S11 Cold shower");

        var list = await Service.ListAsync(user, CancellationToken.None);
        var get = await Service.GetAsync(user, habit.Id, CancellationToken.None);
        var create = await Service.CreateAsync(user, Input("S11 Stretching"), CancellationToken.None);

        Assert.Equal(CustomHabitListOutcome.Deactivated, list.Outcome);
        Assert.Empty(list.Habits);
        Assert.Equal(CustomHabitOutcome.Deactivated, get.Outcome);
        Assert.Null(get.Habit);
        Assert.Equal(CustomHabitCreateOutcome.Deactivated, create.Outcome);
        Assert.Null(create.HabitId);
    }

    [Fact]
    public async Task An_active_account_is_served_as_before()
    {
        var user = Stored();
        var habit = Own(user, "S11 Cold shower");

        var results = await AllAsync(Service, user, habit.Id);

        Assert.Equal(["Found", "Found", "Created", "Saved", "Deleted"], results.Select(r => r.Outcome));
    }

    [Fact]
    public async Task An_acting_user_with_no_stored_account_is_served_as_before()
    {
        var unstored = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
        var admin = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);
        var habit = Own(unstored, "S11 Cold shower");

        var results = await AllAsync(Service, unstored, habit.Id);
        var adminList = await Service.ListAsync(admin, CancellationToken.None);

        Assert.Equal(["Found", "Found", "Created", "Saved", "Deleted"], results.Select(r => r.Outcome));
        Assert.Equal(CustomHabitListOutcome.NotForAdministrators, adminList.Outcome);
    }

    [Fact]
    public async Task A_reactivated_account_is_served_again()
    {
        var user = Stored(deactivated: true);
        Own(user, "S11 Cold shower");
        _accounts.Reactivate(user.AccountId!.Value);

        var list = await Service.ListAsync(user, CancellationToken.None);

        Assert.Equal(CustomHabitListOutcome.Found, list.Outcome);
        Assert.Equal("S11 Cold shower", Assert.Single(list.Habits).Name);
    }

    [Fact]
    public async Task A_service_built_with_the_kept_constructor_skips_the_check()
    {
        var user = Stored(deactivated: true);
        Own(user, "S11 Cold shower");

        var list = await new CustomHabitService(_store, _goals).ListAsync(user, CancellationToken.None);

        Assert.Equal(CustomHabitListOutcome.Found, list.Outcome);
    }
}
