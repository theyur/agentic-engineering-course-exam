using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Exemptions;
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
/// Slice 9 T050 (FR-004, US2-AS10, AS11, AS15, D-6): the Consistency Bands through <see cref="CommunityService"/> over
/// the real stores on SQL Server, from facts made only through the use cases. Each test builds its own provider with its
/// own <see cref="FakeTimeProvider"/> over the fixture's connection string and moves only that clock: goals are created
/// on their start date at 08:00Z, each date is recorded, excused or paused at 12:00Z that day, and the bands are read at
/// Monday 30 November 2026, 12:00Z, when daily results of 27 November and earlier are final and 28 and 29 November
/// Pending. The catalog habit is created and published through <see cref="CatalogAdministrationService"/>. Shared
/// database: emails start with "it-cbw-", public display names and habit names with "Icb" and a fresh suffix, and the
/// tests check only the band of their own names, never totals.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class CommunityBandsWorkflowTests(DatabaseFixture database)
{
    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Wed2DecNoon = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Mon26Oct = new(2026, 10, 26);
    private static readonly DateOnly Fri30Oct = new(2026, 10, 30);
    private static readonly DateOnly Sat31Oct = new(2026, 10, 31);
    private static readonly DateOnly Tue17 = new(2026, 11, 17);
    private static readonly DateOnly Wed18 = new(2026, 11, 18);
    private static readonly DateOnly Thu19 = new(2026, 11, 19);
    private static readonly DateOnly Fri20 = new(2026, 11, 20);
    private static readonly DateOnly Thu26 = new(2026, 11, 26);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static GoalTargetFields YesNoPerDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
    };

    private static GoalTargetFields YesNoEveryDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    private static GoalTargetFields YesNoThreeTimesAWeek => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 3, Period = SchedulePeriod.Week,
    };

    private static RecordInput Yes => new() { Answer = YesNoAnswer.Yes };

    private static RecordInput No => new() { Answer = YesNoAnswer.No };

    [Fact]
    public async Task US2_AS10_a_correction_of_19_November_to_No_moves_Anna_K_from_90_plus_to_70_plus_on_the_next_read()
    {
        await using var world = await AnnaAsync();
        Assert.Equal("90%+", await BandOfAsync(world.Services, world.Name));

        var changed = await WithAsync<RecordingService, RecordWriteResult>(world.Services,
            s => s.ChangeRecordAsync(world.User, world.Goal, world.Records[Thu19], No, None));
        Assert.Equal(RecordWriteOutcome.Changed, changed.Outcome);

        Assert.Equal("70%+", await BandOfAsync(world.Services, world.Name));
    }

    [Fact]
    public async Task US2_AS11_and_AS15_turning_off_removes_Anna_K_turning_on_brings_her_back_and_two_days_later_she_is_in_70_plus()
    {
        await using var world = await AnnaAsync();
        Assert.Equal("90%+", await BandOfAsync(world.Services, world.Name));

        await SaveAsync(world.Services, world.User, false, null);
        Assert.Null(await BandOfAsync(world.Services, world.Name));

        await SaveAsync(world.Services, world.User, true, world.Name);
        Assert.Equal("90%+", await BandOfAsync(world.Services, world.Name));

        // The window is now 2 November to 1 December: 27, 28 and 29 November are final and Missed, 9 of 12.
        world.Clock.SetUtcNow(Wed2DecNoon);
        Assert.Equal("70%+", await BandOfAsync(world.Services, world.Name));
    }

    [Fact]
    public async Task A_non_participant_with_the_same_goal_is_in_no_band()
    {
        var clock = new FakeTimeProvider(At(Wed18).AddHours(-4));
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var habit = await CatalogHabitAsync(services, suffix);
        var user = await RegisterAsync(services, $"it-cbw-off-{suffix}@example.com");
        var goal = await CreateGoalAsync(services, user, habit, YesNoPerDay, Wed18);
        await RecordYesAsync(services, clock, user, goal, Wed18, Thu26);
        clock.SetUtcNow(ReadTime);

        var names = (await BandsAsync(services)).Bands.SelectMany(band => band.Names);

        Assert.DoesNotContain(names, name => name.Contains(suffix, StringComparison.Ordinal));
    }

    [Fact]
    public async Task An_excusal_and_a_pause_made_through_the_use_cases_are_not_counted_and_a_week_counts_by_its_Sunday()
    {
        var clock = new FakeTimeProvider(At(Mon26Oct).AddHours(-4));
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var habit = await CatalogHabitAsync(services, suffix);

        // US2-AS5: a commitment on every day from 18 November, Yes on 18 to 27 November except Friday 20, which is
        // Excused: 9 counted results, in no band. Counted as Missed it would be 10, in "90%+".
        var excused = await ParticipantAsync(services, $"it-cbw-excused-{suffix}@example.com", $"Icb-{suffix} Dmytro");
        // US2-AS6: a daily goal from Friday 30 October, No on 30 October, paused from 31 October to 17 November, Yes on
        // 18 to 26 November: 9 of 10, "90%+". Counted as Missed, the paused days would give 9 of 28, "Below 50%".
        var paused = await ParticipantAsync(services, $"it-cbw-paused-{suffix}@example.com", $"Icb-{suffix} Lena M.");
        // T021: a daily goal from 18 November with Yes on 18 to 26 November (9 of 10), and a goal of 3 times a week from
        // Monday 26 October with 3 Yes in its first week only. The weeks whose Sunday is in the window (31 October to 29
        // November) are those of 1, 8, 15 and 22 November, the first one from before the window; the week of 29 November
        // is Pending. So 10 of 14, "70%+": without that first week 9 of 13 ("50%+"), without the weeks 9 of 10 ("90%+").
        var weekly = await ParticipantAsync(services, $"it-cbw-weekly-{suffix}@example.com", $"Icb-{suffix} Marco R.");

        var weekGoal = await CreateGoalAsync(services, weekly.User, habit, YesNoThreeTimesAWeek, Mon26Oct);
        await RecordYesAsync(services, clock, weekly.User, weekGoal, Mon26Oct, Mon26Oct.AddDays(2));

        clock.SetUtcNow(At(Fri30Oct).AddHours(-4));
        var pausedGoal = await CreateGoalAsync(services, paused.User, habit, YesNoPerDay, Fri30Oct);
        clock.SetUtcNow(At(Fri30Oct));
        await RecordAsync(services, paused.User, pausedGoal, Fri30Oct, No);
        clock.SetUtcNow(At(Sat31Oct));
        var pause = await WithAsync<PauseService, PauseResult>(services,
            s => s.PauseAsync(paused.User, pausedGoal, Sat31Oct, Tue17, $"Icb pause {suffix}", None));
        Assert.Equal(PauseOutcome.Paused, pause.Outcome);

        clock.SetUtcNow(At(Wed18).AddHours(-4));
        var excusedGoal = await CreateGoalAsync(services, excused.User, habit, YesNoEveryDay, Wed18);
        var weeklyDaily = await CreateGoalAsync(services, weekly.User, habit, YesNoPerDay, Wed18);
        for (var date = Wed18; date <= Fri27; date = date.AddDays(1))
        {
            clock.SetUtcNow(At(date));
            if (date == Fri20)
            {
                var excusal = await WithAsync<ExcusalService, ExcuseResult>(services,
                    s => s.ExcuseAsync(excused.User, excusedGoal, Fri20, $"Icb excusal {suffix}", None));
                Assert.Equal(ExcuseOutcome.Excused, excusal.Outcome);
            }
            else
            {
                await RecordAsync(services, excused.User, excusedGoal, date, Yes);
            }

            if (date <= Thu26)
            {
                await RecordAsync(services, paused.User, pausedGoal, date, Yes);
                await RecordAsync(services, weekly.User, weeklyDaily, date, Yes);
            }
        }

        clock.SetUtcNow(ReadTime);
        var bands = await BandsAsync(services);

        Assert.Null(BandOf(bands, excused.Name));
        Assert.Equal("90%+", BandOf(bands, paused.Name));
        Assert.Equal("70%+", BandOf(bands, weekly.Name));
    }

    /// <summary>
    /// US2-AS1's participant through the use cases: "Icb-{suffix} Anna K." with a daily yes/no goal on a published
    /// catalog habit from Wednesday 18 November, created at 08:00Z that day, and Yes recorded on each date from 18 to 26
    /// November at 12:00Z; the clock is left at the read time.
    /// </summary>
    private async Task<AnnaWorld> AnnaAsync()
    {
        var clock = new FakeTimeProvider(At(Wed18).AddHours(-4));
        var services = BuildServices(clock);
        var suffix = Suffix();
        var habit = await CatalogHabitAsync(services, suffix);
        var anna = await ParticipantAsync(services, $"it-cbw-anna-{suffix}@example.com", $"Icb-{suffix} Anna K.");
        var goal = await CreateGoalAsync(services, anna.User, habit, YesNoPerDay, Wed18);
        var records = await RecordYesAsync(services, clock, anna.User, goal, Wed18, Thu26);
        clock.SetUtcNow(ReadTime);
        return new AnnaWorld(services, clock, anna.User, anna.Name, goal, records);
    }

    private static DateTimeOffset At(DateOnly date) => new(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

    private static string? BandOf(CommunityBandsView bands, string name) =>
        bands.Bands.SingleOrDefault(band => band.Names.Contains(name, StringComparer.Ordinal))?.Label;

    private static async Task<string?> BandOfAsync(IServiceProvider services, string name) => BandOf(await BandsAsync(services), name);

    private static async Task<CommunityBandsView> BandsAsync(IServiceProvider services)
    {
        var result = await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None));
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        return result.Bands;
    }

    private static async Task<HabitId> CatalogHabitAsync(IServiceProvider services, string suffix)
    {
        var created = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(Administrator,
            new CatalogHabitInput
            {
                Name = $"Icb Reading {suffix}", Category = Category.Mind, Intent = Intent.Build, Icon = "book-open", SuggestedStartingGoals = [],
            },
            None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        var habit = created.HabitId!.Value;
        var published = await WithAsync<CatalogAdministrationService, CatalogHabitPublishResult>(services, s => s.PublishAsync(Administrator, habit, None));
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        return habit;
    }

    private async Task<(ActingUser User, string Name)> ParticipantAsync(IServiceProvider services, string email, string name)
    {
        var user = await RegisterAsync(services, email);
        await SaveAsync(services, user, true, name);
        return (user, name);
    }

    private static async Task SaveAsync(IServiceProvider services, ActingUser user, bool takesPart, string? name)
    {
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, takesPart, name, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
    }

    /// <summary>Registers through <see cref="AccountService"/> (deleting an earlier account with this email).</summary>
    private async Task<ActingUser> RegisterAsync(IServiceProvider services, string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, HabitAccounts.Password, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider services, ActingUser user, HabitId habit, GoalTargetFields target, DateOnly start)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(services, s => s.CreateAsync(user,
            new GoalInput { Habit = new GoalHabit(habit, HabitKind.Catalog), Target = target, StartDate = start }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static async Task<RecordId> RecordAsync(IServiceProvider services, ActingUser user, GoalId goal, DateOnly date, RecordInput input)
    {
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(services, s => s.RecordAsync(user, goal, date, input, None));
        Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);
        return recorded.RecordId!.Value;
    }

    /// <summary>Records Yes on each date from <paramref name="first"/> to <paramref name="last"/>, at 12:00Z that day.</summary>
    private static async Task<IReadOnlyDictionary<DateOnly, RecordId>> RecordYesAsync(
        IServiceProvider services, FakeTimeProvider clock, ActingUser user, GoalId goal, DateOnly first, DateOnly last)
    {
        var records = new Dictionary<DateOnly, RecordId>();
        for (var date = first; date <= last; date = date.AddDays(1))
        {
            clock.SetUtcNow(At(date));
            records[date] = await RecordAsync(services, user, goal, date, Yes);
        }

        return records;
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

    /// <summary>US2-AS1's participant and the test's own provider and clock; disposing it disposes the provider.</summary>
    private sealed record AnnaWorld(
        ServiceProvider Services,
        FakeTimeProvider Clock,
        ActingUser User,
        string Name,
        GoalId Goal,
        IReadOnlyDictionary<DateOnly, RecordId> Records) : IAsyncDisposable
    {
        public ValueTask DisposeAsync() => Services.DisposeAsync();
    }
}
