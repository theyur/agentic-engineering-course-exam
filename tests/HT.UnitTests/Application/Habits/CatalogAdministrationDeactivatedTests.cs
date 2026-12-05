using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.UnitTests.Fakes;
using static HT.UnitTests.Application.Habits.CatalogInputs;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Habits;

/// <summary>
/// Slice 11 (FR-031, FR-042, research R-03): every use case of <see cref="CatalogAdministrationService"/> built with the
/// constructor that takes the account store refuses a deactivated acting account with "This account is deactivated."
/// right after "You are not signed in.", before the role check and any catalog or goal call, and changes nothing. An
/// active administrator, an acting user with no stored account and a service built with the kept constructor are served
/// as before.
/// </summary>
public sealed class CatalogAdministrationDeactivatedTests
{
    private static readonly DateTimeOffset DeactivatedAt = new(2026, 11, 17, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeCatalogHabitStore _store = new();
    private readonly FakeAccountStore _accounts = new();
    private readonly FakeGoalStore _goals;
    private readonly CatalogHabit _habit;

    public CatalogAdministrationDeactivatedTests()
    {
        _goals = FakeGoalStore.Over(_store);
        _habit = _store.Add(Catalog("S11 Stretching", CatalogHabitState.Published));
    }

    private CatalogAdministrationService Service => new(_store, _goals, _accounts);

    private ActingUser Stored(Role role, bool deactivated)
    {
        var account = _accounts.Add($"s11.catalog.{Guid.NewGuid():N}@example.com", "walking42", role);
        if (deactivated)
        {
            _accounts.Deactivate(account.Id, DeactivatedAt, "Spam display name x7");
        }

        return ActingUser.ForAccount(account.Id, role);
    }

    /// <summary>Each of the seven use cases as the given user: (outcome name, message).</summary>
    private static async Task<IReadOnlyList<(string Outcome, string? Message)>> AllAsync(CatalogAdministrationService service, ActingUser user, HabitId id)
    {
        var list = await service.ListAsync(user, null, CancellationToken.None);
        var get = await service.GetAsync(user, id, CancellationToken.None);
        var create = await service.CreateAsync(user, Input("S11 New"), CancellationToken.None);
        var edit = await service.EditAsync(user, id, Input("S11 Renamed"), CancellationToken.None);
        var publish = await service.PublishAsync(user, id, CancellationToken.None);
        var unpublish = await service.UnpublishAsync(user, id, CancellationToken.None);
        var confirmed = await service.UnpublishAsync(user, id, true, CancellationToken.None);
        return
        [
            (list.Outcome.ToString(), list.Message), (get.Outcome.ToString(), get.Message),
            (create.Outcome.ToString(), create.Message), (edit.Outcome.ToString(), edit.Message),
            (publish.Outcome.ToString(), publish.Message), (unpublish.Outcome.ToString(), unpublish.Message),
            (confirmed.Outcome.ToString(), confirmed.Message),
        ];
    }

    [Theory]
    [InlineData(Role.Administrator)]
    [InlineData(Role.RegisteredUser)]
    public async Task A_deactivated_account_is_refused_by_every_use_case_before_any_store_call_and_nothing_changes(Role role)
    {
        var user = Stored(role, deactivated: true);

        var results = await AllAsync(Service, user, _habit.Id);

        Assert.All(results, r => Assert.Equal(("Deactivated", (string?)"This account is deactivated."), r));
        Assert.Equal(0, _store.Reads);
        Assert.Equal(0, _store.WriteCount);
        Assert.Equal(0, _store.SwapCount);
        Assert.Equal(0, _goals.Lookups);
        Assert.Equal(CatalogHabitState.Published, _store.Get(_habit.Id)!.State);
        Assert.Equal("S11 Stretching", _store.Get(_habit.Id)!.Definition.Name.Value);
        Assert.Single(_store.Habits);
    }

    [Fact]
    public async Task The_result_types_carry_the_named_outcome()
    {
        var admin = Stored(Role.Administrator, deactivated: true);

        var list = await Service.ListAsync(admin, null, CancellationToken.None);
        var get = await Service.GetAsync(admin, _habit.Id, CancellationToken.None);

        Assert.Equal(CatalogHabitListOutcome.Deactivated, list.Outcome);
        Assert.Empty(list.Habits);
        Assert.Equal(CatalogHabitAdminOutcome.Deactivated, get.Outcome);
        Assert.Null(get.Habit);
    }

    [Fact]
    public async Task An_active_administrator_is_served_as_before()
    {
        var admin = Stored(Role.Administrator, deactivated: false);

        var list = await Service.ListAsync(admin, null, CancellationToken.None);
        var create = await Service.CreateAsync(admin, Input("S11 New"), CancellationToken.None);

        Assert.Equal((CatalogHabitListOutcome.Found, 1), (list.Outcome, list.Total));
        Assert.Equal(CatalogHabitCreateOutcome.Created, create.Outcome);
    }

    [Fact]
    public async Task An_acting_user_with_no_stored_account_is_served_as_before()
    {
        var results = await AllAsync(Service, Administrator, _habit.Id);
        var registered = await Service.ListAsync(RegisteredUser, null, CancellationToken.None);

        Assert.Equal(["Found", "Found", "Created", "Saved", "Published", "Unpublished", "Unpublished"], results.Select(r => r.Outcome));
        Assert.Equal(CatalogHabitListOutcome.NotAdministrator, registered.Outcome);
    }

    [Fact]
    public async Task A_reactivated_administrator_is_served_again()
    {
        var admin = Stored(Role.Administrator, deactivated: true);
        _accounts.Reactivate(admin.AccountId!.Value);

        var list = await Service.ListAsync(admin, null, CancellationToken.None);

        Assert.Equal(CatalogHabitListOutcome.Found, list.Outcome);
    }

    [Fact]
    public async Task A_service_built_with_the_kept_constructor_skips_the_check()
    {
        var admin = Stored(Role.Administrator, deactivated: true);

        var list = await new CatalogAdministrationService(_store, _goals).ListAsync(admin, null, CancellationToken.None);

        Assert.Equal(CatalogHabitListOutcome.Found, list.Outcome);
    }
}
