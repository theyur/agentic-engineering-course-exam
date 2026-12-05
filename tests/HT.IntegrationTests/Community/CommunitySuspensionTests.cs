using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 11 T048 (specs/012 FR-032 to FR-034, US4-AS1 to AS4, SC-003, research R-06): deactivation suspends community
/// participation. The test resets <c>HT-IT-SEED</c> (it checks the 70%+ count) and builds its own provider with its own
/// <see cref="FakeTimeProvider"/>: goals are created on Wednesday 18 November at 08:00Z, each date is recorded at 12:00Z
/// that day, and the views are read at Monday 30 November 2026, 12:00Z, when the daily results of 18 to 27 November are
/// final. "Spammy1" records Yes on 18 to 25 November only: 8 of 10, band 70%+. Four other participants record Yes on
/// every day: 10 of 10, band 90%+. All five track one catalog habit, which so has exactly five contributors. The
/// account is deactivated and reactivated through <see cref="AccountAdministrationService"/>.
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class CommunitySuspensionTests(SeedDatabaseFixture database)
{
    private const string Spammy = "Spammy1";

    private static readonly ActingUser CatalogAdministrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Wed18 = new(2026, 11, 18);
    private static readonly DateOnly Wed25 = new(2026, 11, 25);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);

    private static CancellationToken None => CancellationToken.None;

    private static GoalTargetFields YesNoPerDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
    };

    [Fact]
    public async Task US4_AS1_to_AS4_a_deactivated_participant_leaves_the_bands_and_the_performance_keeps_its_name_and_is_back_after_reactivation()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var clock = new FakeTimeProvider(At(Wed18).AddHours(-4));
        await using var services = BuildServices(clock);
        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, "it-cs-admin@example.com");
        var habit = await CatalogHabitAsync(services, "Ics Yoga");

        var spammy = await ParticipantAsync(services, "it-cs-spammy@example.com", Spammy);
        var spammyGoal = await CreateGoalAsync(services, spammy, habit);
        var others = new List<(ActingUser User, GoalId Goal)>();
        for (var i = 1; i <= 4; i++)
        {
            var user = await ParticipantAsync(services, $"it-cs-other{i}@example.com", $"Ics Other {i}");
            others.Add((user, await CreateGoalAsync(services, user, habit)));
        }

        for (var date = Wed18; date <= Fri27; date = date.AddDays(1))
        {
            clock.SetUtcNow(At(date));
            if (date <= Wed25)
            {
                await RecordYesAsync(services, spammy, spammyGoal, date);
            }

            foreach (var (user, goal) in others)
            {
                await RecordYesAsync(services, user, goal, date);
            }
        }

        clock.SetUtcNow(ReadTime);
        var bandsBefore = await BandsAsync(services);
        var summaryBefore = await SummaryCountAsync(services, ConsistencyBand.SeventyPlus);
        var performanceBefore = await PerformanceAsync(services, habit);

        var deactivated = await WithAsync<AccountAdministrationService, AccountDeactivateResult>(services,
            s => s.DeactivateAsync(admin, spammy.AccountId!.Value, "Spam display name x7", None));
        var bandsWhileDeactivated = await BandsAsync(services);
        var summaryWhileDeactivated = await SummaryCountAsync(services, ConsistencyBand.SeventyPlus);
        var performanceWhileDeactivated = await PerformanceAsync(services, habit);
        var taker = await RegisterAsync(services, "it-cs-taker@example.com");
        var nameTaken = await WithAsync<CommunityService, ParticipationSaveResult>(services,
            s => s.SaveParticipationAsync(taker, true, "spammy1", None));
        var stored = await Sql.ReadUserAsync(database.ConnectionString, "it-cs-spammy@example.com");

        var reactivated = await WithAsync<AccountAdministrationService, AccountReactivateResult>(services,
            s => s.ReactivateAsync(admin, spammy.AccountId!.Value, None));
        var bandsAfter = await BandsAsync(services);
        var participationAfter = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(spammy, None));

        // US4-AS1 before: "Spammy1" is in 70%+, the habit has five contributors.
        var seventyBefore = Band(bandsBefore, ConsistencyBand.SeventyPlus);
        Assert.Contains(Spammy, seventyBefore.Names);
        Assert.Equal(1, seventyBefore.Count);
        Assert.Equal(1, summaryBefore);
        Assert.True(performanceBefore.IsSufficient);
        Assert.Equal(5, performanceBefore.Contributors);

        // US4-AS1: the next read lists no "Spammy1" and the 70%+ count is one lower, in the bands and the summary.
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        Assert.DoesNotContain(bandsWhileDeactivated.Bands, band => band.Names.Contains(Spammy, StringComparer.Ordinal));
        Assert.Equal(seventyBefore.Count - 1, Band(bandsWhileDeactivated, ConsistencyBand.SeventyPlus).Count);
        Assert.Equal(summaryBefore - 1, summaryWhileDeactivated);
        Assert.Equal(bandsBefore.Participants - 1, bandsWhileDeactivated.Participants);
        Assert.Equal(others.Count, Band(bandsWhileDeactivated, ConsistencyBand.NinetyPlus).Count);

        // US4-AS2: four contributors left, so no value is shown.
        Assert.False(performanceWhileDeactivated.IsSufficient);
        Assert.Null(performanceWhileDeactivated.Band);
        Assert.Null(performanceWhileDeactivated.Contributors);
        Assert.Equal("Insufficient community data", performanceWhileDeactivated.BandText);

        // US4-AS4: the name stays reserved; the consent and the name are kept while deactivated.
        Assert.Equal((ParticipationSaveOutcome.NameTaken, "This public display name is already taken."), (nameTaken.Outcome, nameTaken.Message));
        Assert.Equal(true, stored!["TakesPartInCommunity"]);
        Assert.Equal(Spammy, stored["PublicDisplayName"]);

        // US4-AS3: after reactivation the next read lists "Spammy1" in its band again, participation still on.
        Assert.Equal(AccountReactivateOutcome.Reactivated, reactivated.Outcome);
        Assert.Contains(Spammy, Band(bandsAfter, ConsistencyBand.SeventyPlus).Names);
        Assert.Equal(seventyBefore.Count, Band(bandsAfter, ConsistencyBand.SeventyPlus).Count);
        Assert.Equal(performanceBefore, await PerformanceAsync(services, habit));
        Assert.Equal(ParticipationReadOutcome.Found, participationAfter.Outcome);
        Assert.True(participationAfter.Participation!.TakesPart);
        Assert.Equal(Spammy, participationAfter.Participation.PublicDisplayName);
    }

    private static DateTimeOffset At(DateOnly date) => new(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

    private static BandView Band(CommunityBandsView bands, ConsistencyBand band) => bands.Bands.Single(b => b.Band == band);

    private static async Task<CommunityBandsView> BandsAsync(IServiceProvider services) =>
        (await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None))).Bands;

    private static async Task<int> SummaryCountAsync(IServiceProvider services, ConsistencyBand band) =>
        (await WithAsync<CommunityService, BandSummaryResult>(services, s => s.GetBandSummaryAsync(None))).Summary.Bands.Single(b => b.Band == band).Count;

    private static async Task<CatalogHabitPerformanceView> PerformanceAsync(IServiceProvider services, HabitId habit)
    {
        var result = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(habit, None));
        Assert.Equal(CatalogHabitPerformanceOutcome.Found, result.Outcome);
        return result.Performance!;
    }

    private static async Task<HabitId> CatalogHabitAsync(IServiceProvider services, string name)
    {
        var created = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(CatalogAdministrator,
            new CatalogHabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "book-open", SuggestedStartingGoals = [] },
            None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        var habit = created.HabitId!.Value;
        var published = await WithAsync<CatalogAdministrationService, CatalogHabitPublishResult>(services, s => s.PublishAsync(CatalogAdministrator, habit, None));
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
