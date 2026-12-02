using System.Diagnostics;
using System.Globalization;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Xunit.Abstractions;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 9 T059 (SC-007, plan "Performance Goals"): <see cref="CommunityService.GetCommunityAsync"/> reads in under 2
/// seconds on SQL Server with 100 participants of 3 catalog-habit goals each over 37 days of records. The goals are
/// past-dated, which the use cases refuse (a start date cannot be in the past), so each account is written with its
/// goals and "Yes" records in one transaction through <see cref="IDemoHistoryStore.CreateDemoHistoryAccountAsync"/>,
/// resolved from the test's provider as <c>Records/DemoHistoryLoadingTests</c> does, and then opted in through
/// <see cref="CommunityService.SaveParticipationAsync"/>. The three catalog habits are published through
/// <see cref="CatalogAdministrationService"/>. The test resets <c>HT-IT-SEED</c> first and builds its own provider with
/// its own <see cref="FakeTimeProvider"/> at Monday 30 November 2026, 12:00Z; the fixture's shared clock is never moved.
/// Only the read is timed, with a <see cref="Stopwatch"/> around the call, as in <c>Reports/ReportTimingTests</c>; the
/// setup's duration is written to the test output. Names start with "it-ctm-" and "Ictm". A failure is reported as it
/// is, never retried.
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class CommunityTimingTests(SeedDatabaseFixture database, ITestOutputHelper output)
{
    private const int Participants = 100;
    private const int RecordedDays = 37;

    /// <summary>The longest the read may take (SC-007).</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);

    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    /// <summary>The read time (spec "What acceptance tests can reach"): 18 to 27 November are final, 28 and 29 Pending.</summary>
    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Saturday 24 October 2026: the goals start here and 24 October to 29 November are the 37 recorded days.</summary>
    private static readonly DateOnly Start = new(2026, 10, 24);

    private static readonly string[] HabitNames = ["Ictm Reading", "Ictm Walking", "Ictm Yoga"];

    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task SC_007_the_Community_page_read_returns_in_under_2_seconds_with_100_participants_of_3_goals_over_37_days()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var clock = new FakeTimeProvider(ReadTime);
        await using var services = BuildServices(clock);

        var setup = Stopwatch.StartNew();
        foreach (var name in HabitNames)
        {
            await PublishAsync(services, name);
        }

        var goals = HabitNames.Select(GoalOn).ToList();
        for (var i = 1; i <= Participants; i++)
        {
            await ParticipantAsync(services, i, goals);
        }

        setup.Stop();

        var (community, readTime) = await TimeAsync(services);
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Setup {setup.Elapsed.TotalSeconds:0.0} s, community read {readTime.TotalMilliseconds:0} ms"));

        // The read did the work: every participant has 3 × 28 final "Yes" results in the window (31 October to 27
        // November), so all 100 are in "90%+", and each habit has 100 contributors.
        Assert.Equal(CommunityViewOutcome.Found, community.Outcome);
        Assert.Equal(Participants, community.Community.Bands.Participants);
        Assert.Equal(Participants, community.Community.Bands.Bands[0].Count);
        Assert.Equal(ConsistencyBand.NinetyPlus, community.Community.Bands.Bands[0].Band);
        Assert.Equal(HabitNames, community.Community.Performance.Select(entry => entry.HabitName));
        Assert.All(community.Community.Performance, entry =>
        {
            Assert.Equal(ConsistencyBand.NinetyPlus, entry.Band);
            Assert.Equal(Participants, entry.Contributors);
        });

        Assert.True(readTime < Limit, $"The community read took {readTime.TotalMilliseconds:0} ms.");
    }

    /// <summary>A daily yes/no goal on the catalog habit <paramref name="habitName"/> from <see cref="Start"/>, "Yes" on each of the 37 days.</summary>
    private static DemoHistoryGoal GoalOn(string habitName)
    {
        var fields = new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1,
            Period = SchedulePeriod.Day,
        };
        Assert.True(GoalTarget.TryCreate(fields, out var target, out _));
        Assert.True(RecordValue.TryCreate(Measurement.YesNo, YesNoAnswer.Yes, null, out var yes, out _));
        var records = Enumerable.Range(0, RecordedDays).Select(day => new DemoRecord(Start.AddDays(day), yes)).ToList();
        return new DemoHistoryGoal(
            DemoGoal.OnCatalogHabit(habitName, [CatalogHabitState.Published], target, null, Start), records, []);
    }

    private static async Task PublishAsync(IServiceProvider services, string name)
    {
        await using var scope = services.CreateAsyncScope();
        var catalog = scope.ServiceProvider.GetRequiredService<CatalogAdministrationService>();
        var created = await catalog.CreateAsync(Administrator,
            new CatalogHabitInput { Name = name, Category = Category.Mind, Intent = Intent.Build, Icon = "book-open", SuggestedStartingGoals = [] },
            None);
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
        var published = await catalog.PublishAsync(Administrator, created.HabitId!.Value, None);
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
    }

    /// <summary>One account with its goals and records in one transaction, then opted in under "Ictm Participant {i}".</summary>
    private static async Task ParticipantAsync(IServiceProvider services, int i, IReadOnlyList<DemoHistoryGoal> goals)
    {
        Assert.True(Email.TryParse(string.Create(CultureInfo.InvariantCulture, $"it-ctm-{i}@example.com"), out var email));
        await using var scope = services.CreateAsyncScope();
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        var created = await scope.ServiceProvider.GetRequiredService<IDemoHistoryStore>().CreateDemoHistoryAccountAsync(
            email, HabitAccounts.Password, new DemoAccountProfile(null, NamedTimeZone.Utc, clock.GetUtcNow()), goals, None);
        Assert.Equal(CreateDemoAccountOutcome.Created, created);

        var account = await scope.ServiceProvider.GetRequiredService<IAccountStore>().FindByEmailAsync(email, None);
        Assert.NotNull(account);
        var saved = await scope.ServiceProvider.GetRequiredService<CommunityService>().SaveParticipationAsync(
            ActingUser.ForAccount(account.Id, Role.RegisteredUser),
            true,
            string.Create(CultureInfo.InvariantCulture, $"Ictm Participant {i}"),
            None);
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
    }

    /// <summary>Runs the read in its own scope and measures only the call.</summary>
    private static async Task<(CommunityResult Result, TimeSpan Elapsed)> TimeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<CommunityService>();
        var stopwatch = Stopwatch.StartNew();
        var result = await service.GetCommunityAsync(None);
        stopwatch.Stop();
        return (result, stopwatch.Elapsed);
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
