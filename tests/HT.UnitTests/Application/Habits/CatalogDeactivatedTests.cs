using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.UnitTests.Application.Goals;
using HT.UnitTests.Fakes;

namespace HT.UnitTests.Application.Habits;

/// <summary>
/// Slice 11 (FR-031, FR-042, research R-03; plan "Spec discrepancies" 3): the acting-user overloads of
/// <see cref="CatalogService"/> built with the constructor that takes the account store refuse a deactivated signed-in
/// account with "This account is deactivated." before any catalog or goal read; the anonymous visitor, an acting user
/// with no stored account, an active account and a service built with a kept constructor are served as before.
/// </summary>
public sealed class CatalogDeactivatedTests
{
    private static readonly DateTimeOffset DeactivatedAt = new(2026, 11, 17, 9, 0, 0, TimeSpan.Zero);

    private readonly GoalWorld _world = new();
    private readonly CatalogHabit _reading;

    public CatalogDeactivatedTests() => _reading = _world.CatalogHabits.Add(HabitSamples.Reading());

    private CatalogService Service => new(_world.CatalogHabits, _world.Goals, _world.Clock, _world.Accounts);

    private ActingUser Deactivated(Role role = Role.RegisteredUser)
    {
        var user = role == Role.Administrator
            ? GoalInputs.Administrator(_world.Accounts)
            : GoalInputs.RegisteredUser(_world.Accounts);
        _world.Accounts.Deactivate(user.AccountId!.Value, DeactivatedAt, "Spam display name x7");
        return user;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_deactivated_registered_user_browsing_is_refused_with_no_habit_and_no_read(bool onlyTracked)
    {
        var user = Deactivated();

        var result = await Service.BrowseAsync(user, new CatalogFilter(), onlyTracked, CancellationToken.None);

        Assert.Equal(CatalogBrowseOutcome.Deactivated, result.Outcome);
        Assert.Equal("This account is deactivated.", result.Message);
        Assert.Empty(result.Habits);
        Assert.Null(result.TrackedCount);
        Assert.Equal(0, _world.CatalogHabits.Reads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_deactivated_administrator_browsing_is_refused_before_the_administrator_refusal(bool onlyTracked)
    {
        var admin = Deactivated(Role.Administrator);

        var result = await Service.BrowseAsync(admin, new CatalogFilter(), onlyTracked, CancellationToken.None);

        Assert.Equal((CatalogBrowseOutcome.Deactivated, AccountTexts.Deactivated), (result.Outcome, result.Message));
        Assert.Equal(0, _world.CatalogHabits.Reads);
    }

    [Fact]
    public async Task A_deactivated_account_reading_a_habit_is_refused_with_no_details_and_no_read()
    {
        var user = Deactivated();

        var result = await Service.GetDetailsAsync(user, _reading.Id, CancellationToken.None);

        Assert.Equal(CatalogHabitDetailsOutcome.Deactivated, result.Outcome);
        Assert.Equal("This account is deactivated.", result.Message);
        Assert.Null(result.Details);
        Assert.Equal(0, _world.CatalogHabits.Reads);
    }

    [Fact]
    public async Task The_anonymous_visitor_is_served_as_before()
    {
        var browse = await Service.BrowseAsync(ActingUser.Anonymous, new CatalogFilter(), false, CancellationToken.None);
        var tracked = await Service.BrowseAsync(ActingUser.Anonymous, new CatalogFilter(), true, CancellationToken.None);
        var details = await Service.GetDetailsAsync(ActingUser.Anonymous, _reading.Id, CancellationToken.None);

        Assert.Equal((CatalogBrowseOutcome.Found, 1), (browse.Outcome, browse.Count));
        Assert.Equal((CatalogBrowseOutcome.NotSignedIn, AccountTexts.NotSignedIn), (tracked.Outcome, tracked.Message));
        Assert.Equal(CatalogHabitDetailsOutcome.Found, details.Outcome);
    }

    [Fact]
    public async Task An_acting_user_with_no_stored_account_is_served_as_before()
    {
        var unstored = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);

        var browse = await Service.BrowseAsync(unstored, new CatalogFilter(), false, CancellationToken.None);
        var details = await Service.GetDetailsAsync(unstored, _reading.Id, CancellationToken.None);

        Assert.Equal((CatalogBrowseOutcome.Found, 1, (int?)0), (browse.Outcome, browse.Count, browse.TrackedCount));
        Assert.Equal((CatalogHabitDetailsOutcome.Found, (int?)0), (details.Outcome, details.Details!.GoalCount));
    }

    [Fact]
    public async Task An_active_and_a_reactivated_account_are_served_as_before()
    {
        var user = Deactivated();
        _world.Accounts.Reactivate(user.AccountId!.Value);

        var browse = await Service.BrowseAsync(user, new CatalogFilter(), false, CancellationToken.None);
        var details = await Service.GetDetailsAsync(user, _reading.Id, CancellationToken.None);

        Assert.Equal((CatalogBrowseOutcome.Found, 1, (int?)0), (browse.Outcome, browse.Count, browse.TrackedCount));
        Assert.Equal(CatalogHabitDetailsOutcome.Found, details.Outcome);
    }

    [Fact]
    public async Task A_service_built_with_a_kept_constructor_skips_the_check()
    {
        var user = Deactivated();
        CatalogService[] kept = [new(_world.CatalogHabits, _world.Goals), new(_world.CatalogHabits, _world.Goals, _world.Clock)];

        foreach (var service in kept)
        {
            var browse = await service.BrowseAsync(user, new CatalogFilter(), false, CancellationToken.None);
            Assert.Equal(CatalogBrowseOutcome.Found, browse.Outcome);
        }
    }

    [Fact]
    public async Task The_overloads_without_an_acting_user_are_unchanged()
    {
        var browse = await Service.BrowseAsync(new CatalogFilter(), CancellationToken.None);
        var details = await Service.GetDetailsAsync(_reading.Id, CancellationToken.None);

        Assert.Equal((CatalogBrowseOutcome.Found, 1), (browse.Outcome, browse.Count));
        Assert.Equal(CatalogHabitDetailsOutcome.Found, details.Outcome);
    }
}
