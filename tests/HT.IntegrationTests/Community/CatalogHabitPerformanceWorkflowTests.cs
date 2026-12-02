using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 9 T054 (FR-012, FR-013, D-2, US3-AS10): the catalog habit performance through <see cref="CommunityService"/>
/// over the real stores on SQL Server, from facts made only through the use cases. The test builds its own provider
/// with its own <see cref="FakeTimeProvider"/> over the fixture's connection string and moves only that clock: goals are
/// created on Wednesday 18 November at 08:00Z, each date from 18 to 27 November is recorded at 12:00Z that day, and the
/// performance is read at Monday 30 November 2026, 12:00Z, when those 10 daily results are final. The catalog habits
/// are created, published and unpublished through <see cref="CatalogAdministrationService"/>. Shared database: emails
/// start with "it-chp-", public display names and habit names with "Ich" and a fresh suffix, and the tests check only
/// their own habits and names, never totals.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class CatalogHabitPerformanceWorkflowTests(DatabaseFixture database)
{
    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Wed18 = new(2026, 11, 18);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static GoalTargetFields YesNoPerDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
    };

    [Fact]
    public async Task US3_AS10_five_contributors_give_90_plus_unpublished_the_habit_has_no_entry_but_its_goals_still_count_published_again_it_shows()
    {
        var clock = new FakeTimeProvider(At(Wed18).AddHours(-4));
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var habit = await CatalogHabitAsync(services, $"Ich Yoga {suffix}");

        var contributors = new List<(ActingUser User, string Name, GoalId Goal)>();
        for (var i = 1; i <= 5; i++)
        {
            var name = $"Ich-{suffix} Contributor {i}";
            var user = await ParticipantAsync(services, $"it-chp-{i}-{suffix}@example.com", name);
            contributors.Add((user, name, await CreateGoalAsync(services, user, habit)));
        }

        for (var date = Wed18; date <= Fri27; date = date.AddDays(1))
        {
            clock.SetUtcNow(At(date));
            foreach (var (user, _, goal) in contributors)
            {
                await RecordYesAsync(services, user, goal, date);
            }
        }

        clock.SetUtcNow(ReadTime);

        var entry = await FoundAsync(services, habit);
        Assert.Equal($"Ich Yoga {suffix}", entry.HabitName);
        Assert.True(entry.IsSufficient);
        Assert.Equal("90%+", entry.BandText);
        Assert.Equal("5 contributors", entry.ContributorsText);
        Assert.Equal(entry, Assert.Single(await ListAsync(services), e => e.Habit == habit));

        var unpublished = await WithAsync<CatalogAdministrationService, CatalogHabitUnpublishResult>(services,
            s => s.UnpublishAsync(Administrator, habit, confirmed: true, None));
        Assert.Equal(CatalogHabitUnpublishOutcome.Unpublished, unpublished.Outcome);

        Assert.DoesNotContain(await ListAsync(services), e => e.Habit == habit);
        await AssertNotFoundAsync(services, habit);
        var bands = await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None));
        Assert.All(contributors, contributor =>
            Assert.Contains(contributor.Name, bands.Bands.Bands.Single(band => band.Label == "90%+").Names));

        var published = await WithAsync<CatalogAdministrationService, CatalogHabitPublishResult>(services, s => s.PublishAsync(Administrator, habit, None));
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);

        Assert.Equal(entry, await FoundAsync(services, habit));
        Assert.Equal(entry, Assert.Single(await ListAsync(services), e => e.Habit == habit));
    }

    [Fact]
    public async Task A_Draft_habit_and_a_custom_habits_identifier_give_NotFound_and_have_no_entry()
    {
        var clock = new FakeTimeProvider(ReadTime);
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var draft = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(Administrator,
            new CatalogHabitInput { Name = $"Ich Draft {suffix}", Category = Category.Body, Intent = Intent.Build, Icon = "book-open", SuggestedStartingGoals = [] },
            None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, draft.Outcome);
        var owner = await RegisterAsync(services, $"it-chp-custom-{suffix}@example.com");
        var custom = await WithAsync<CustomHabitService, CustomHabitCreateResult>(services, s => s.CreateAsync(owner,
            new HabitInput { Name = $"Ich Custom {suffix}", Category = Category.Body, Intent = Intent.Build, Icon = "book-open" }, None));
        Assert.Equal(CustomHabitCreateOutcome.Created, custom.Outcome);

        await AssertNotFoundAsync(services, draft.HabitId!.Value);
        await AssertNotFoundAsync(services, custom.HabitId!.Value);
        var list = await ListAsync(services);
        Assert.DoesNotContain(list, e => e.Habit == draft.HabitId || e.Habit == custom.HabitId);
    }

    private static DateTimeOffset At(DateOnly date) => new(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

    private static async Task<CatalogHabitPerformanceView> FoundAsync(IServiceProvider services, HabitId habit)
    {
        var result = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(habit, None));
        Assert.Equal(CatalogHabitPerformanceOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return Assert.IsType<CatalogHabitPerformanceView>(result.Performance);
    }

    private static async Task AssertNotFoundAsync(IServiceProvider services, HabitId habit)
    {
        var result = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(habit, None));
        Assert.Equal(CatalogHabitPerformanceOutcome.NotFound, result.Outcome);
        Assert.Equal("This catalog habit does not exist.", result.Message);
        Assert.Null(result.Performance);
    }

    private static async Task<IReadOnlyList<CatalogHabitPerformanceView>> ListAsync(IServiceProvider services)
    {
        var result = await WithAsync<CommunityService, CatalogHabitPerformanceListResult>(services, s => s.GetCatalogHabitPerformanceListAsync(None));
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Performance;
    }

    private static async Task<HabitId> CatalogHabitAsync(IServiceProvider services, string name)
    {
        var created = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(Administrator,
            new CatalogHabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "book-open", SuggestedStartingGoals = [] },
            None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        var habit = created.HabitId!.Value;
        var published = await WithAsync<CatalogAdministrationService, CatalogHabitPublishResult>(services, s => s.PublishAsync(Administrator, habit, None));
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        return habit;
    }

    private async Task<ActingUser> ParticipantAsync(IServiceProvider services, string email, string name)
    {
        var user = await RegisterAsync(services, email);
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, true, name, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
        return user;
    }

    /// <summary>Registers through <see cref="AccountService"/> (deleting an earlier account with this email).</summary>
    private async Task<ActingUser> RegisterAsync(IServiceProvider services, string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, HabitAccounts.Password, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider services, ActingUser user, HabitId habit)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(services, s => s.CreateAsync(user,
            new GoalInput { Habit = new GoalHabit(habit, HabitKind.Catalog), Target = YesNoPerDay, StartDate = Wed18 }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static async Task RecordYesAsync(IServiceProvider services, ActingUser user, GoalId goal, DateOnly date)
    {
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(services,
            s => s.RecordAsync(user, goal, date, new RecordInput { Answer = YesNoAnswer.Yes }, None));
        Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);
    }

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>The application as the integration tests build it, with the test's own clock.</summary>
    private ServiceProvider BuildServices(FakeTimeProvider clock)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(clock);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
