using System.Globalization;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 9 T068 (HP-011): every <see cref="CommunityService"/> member runs on SQL Server with every log entry captured at
/// <see cref="LogLevel.Trace"/> (<see cref="LogCapture"/>), successes, refusals and faults included, and no captured
/// message or exception text, no thrown exception and no result text contains a note, a custom habit name, a recorded
/// amount or a public display name. Each value carries a unique marker. The fault is a corrupted participation row
/// written with plain SQL: the participant's stored key is not the key of the stored name (and itself holds the marker),
/// which every read of that row must refuse with the mapping's exception, naming no value. The row is restored
/// afterwards, so the other tests of the collection, which run one at a time, never see it.
/// <para>
/// The test builds its own provider with its own <see cref="FakeTimeProvider"/> over the fixture's connection string, as
/// <c>Goals/GoalChangeLogTests</c> does; the goals are in UTC, created on Monday 16 November 2026 at 08:00Z, starting
/// that day, recorded on each date from 16 to 27 November at 12:00Z, and read at Monday 30 November 2026, 12:00Z.
/// Shared database: emails start with "it-cml-", catalog habit names with "It-Cml".
/// </para>
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class CommunityLogTests(DatabaseFixture database)
{
    private const string NameMarker = "Zqcmnamemark";
    private const string OtherNameMarker = "Zqcmothermark";
    private const string NoteMarker = "Zqcmnotemark";
    private const string CustomHabitMarker = "Zqcmcustommark";

    /// <summary>The recorded count, on the catalog-habit goal and on the custom-habit goal.</summary>
    private const int Recorded = 8641;

    private const string KeyIsNotTheNamesKey = "A stored public display name key is not the key of its name.";

    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly DateOnly Mon16 = new(2026, 11, 16);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);

    private static readonly DateTimeOffset CreatedAt = new(2026, 11, 16, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private static CancellationToken None => CancellationToken.None;

    private static GoalTargetFields FiveEveryDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Count, Amount = 5, CountUnit = "pages", ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    [Fact]
    public async Task HP_011_no_log_line_exception_or_result_text_of_any_community_member_holds_a_note_a_custom_habit_name_an_amount_or_a_name()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var name = $"{NameMarker} {suffix}";
        var otherName = $"{OtherNameMarker} {suffix}";
        var markers = new[] { NameMarker, OtherNameMarker, NoteMarker, CustomHabitMarker, Recorded.ToString(CultureInfo.InvariantCulture) };
        var capture = new LogCapture();
        var clock = new FakeTimeProvider(CreatedAt);
        await using var services = BuildServices(capture, clock);

        var habit = await CatalogHabitAsync(services, $"It-Cml Reading {suffix}");
        var user = await RegisterAsync(services, $"it-cml-user-{suffix}@example.com");
        var other = await RegisterAsync(services, $"it-cml-other-{suffix}@example.com");
        var custom = await WithAsync<CustomHabitService, CustomHabitCreateResult>(services, s => s.CreateAsync(user,
            new HabitInput { Name = $"{CustomHabitMarker} {suffix}", Category = Category.Body, Intent = Intent.Build, Icon = "book-open" }, None));
        Assert.Equal(CustomHabitCreateOutcome.Created, custom.Outcome);
        var goals = new[]
        {
            await CreateGoalAsync(services, user, new GoalHabit(habit, HabitKind.Catalog)),
            await CreateGoalAsync(services, user, new GoalHabit(custom.HabitId!.Value, HabitKind.Custom)),
        };
        for (var date = Mon16; date <= Fri27; date = date.AddDays(1))
        {
            clock.SetUtcNow(new DateTimeOffset(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));
            foreach (var goal in goals)
            {
                var recorded = await WithAsync<RecordingService, RecordWriteResult>(services, s => s.RecordAsync(user, goal, date,
                    new RecordInput { Amount = Recorded, Note = $"{NoteMarker} {date:yyyy-MM-dd}" }, None));
                Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);
            }
        }

        clock.SetUtcNow(ReadTime);
        var texts = new List<string?>();

        // Every member's successes and refusals; each refusal is given a marked name.
        texts.AddRange(await SaveAsync(services, user, true, name, ParticipationSaveOutcome.Saved));
        texts.AddRange(await SaveAsync(services, other, true, otherName, ParticipationSaveOutcome.Saved));
        texts.AddRange(await SaveAsync(services, other, true, name.ToUpperInvariant(), ParticipationSaveOutcome.NameTaken));
        texts.AddRange(await SaveAsync(services, other, true, $"{OtherNameMarker} {new string('x', 30)}", ParticipationSaveOutcome.NameTooLong));
        texts.AddRange(await SaveAsync(services, other, true, $"{OtherNameMarker}@x", ParticipationSaveOutcome.NameContainsAt));
        texts.AddRange(await SaveAsync(services, Administrator, true, otherName, ParticipationSaveOutcome.NotForAdministrators));
        texts.AddRange(await SaveAsync(services, ActingUser.Anonymous, true, otherName, ParticipationSaveOutcome.NotSignedIn));
        var participation = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(user, None));
        Assert.Equal(ParticipationReadOutcome.Found, participation.Outcome);
        Assert.Equal(name, participation.Participation!.PublicDisplayName);
        texts.Add(participation.Message);
        texts.Add(participation.Participation.BandText);
        foreach (var refused in new[] { Administrator, ActingUser.Anonymous })
        {
            var result = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(refused, None));
            Assert.NotEqual(ParticipationReadOutcome.Found, result.Outcome);
            texts.Add(result.Message);
        }

        // The views name the participants (public by design); their other values and the performance texts carry none.
        var community = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));
        Assert.Contains(community.Community.Bands.Bands, band => band.Names.Contains(name));
        await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None));
        await WithAsync<CommunityService, BandSummaryResult>(services, s => s.GetBandSummaryAsync(None));
        var list = await WithAsync<CommunityService, CatalogHabitPerformanceListResult>(services, s => s.GetCatalogHabitPerformanceListAsync(None));
        texts.AddRange(list.Performance.SelectMany(entry => new[] { entry.HabitName, entry.BandText, entry.ContributorsText }));
        var found = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(habit, None));
        Assert.Equal(CatalogHabitPerformanceOutcome.Found, found.Outcome);
        texts.Add(found.Performance!.BandText);
        texts.Add(found.Performance.ContributorsText);
        var notFound = await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services,
            s => s.GetCatalogHabitPerformanceAsync(custom.HabitId!.Value, None));
        Assert.Equal(CatalogHabitPerformanceOutcome.NotFound, notFound.Outcome);
        texts.Add(notFound.Message);

        var exceptions = await CorruptedRowAsync(services, user, name);

        Assert.All(texts.OfType<string>(), text => Assert.DoesNotContain(markers, marker => text.Contains(marker, StringComparison.OrdinalIgnoreCase)));
        Assert.All(exceptions, exception =>
            Assert.DoesNotContain(markers, marker => exception.ToString().Contains(marker, StringComparison.OrdinalIgnoreCase)));
        Assert.NotEmpty(capture.Entries);
        capture.AssertContainsNone(markers);
    }

    /// <summary>
    /// The participant's stored key replaced by one that is not the key of the stored name (and holds the name marker):
    /// <see cref="CommunityService.GetParticipationAsync"/> and every view read fail with the mapping's exception, which
    /// names no value. The key is restored afterwards and the views read again.
    /// </summary>
    private async Task<IReadOnlyList<Exception>> CorruptedRowAsync(IServiceProvider services, ActingUser user, string name)
    {
        var account = user.AccountId!.Value;
        var exceptions = new List<Exception>();
        var corrupted = await Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [AspNetUsers] SET [PublicDisplayNameKey] = @key WHERE [Id] = @id AND [TakesPartInCommunity] = 1",
            ("@key", "X" + PublicDisplayName.KeyOf(name)), ("@id", account.Value));
        Assert.Equal(1, corrupted);
        try
        {
            var reads = new Func<IServiceProvider, Task>[]
            {
                p => WithAsync<CommunityService, ParticipationReadResult>(p, s => s.GetParticipationAsync(user, None)),
                p => WithAsync<CommunityService, CommunityResult>(p, s => s.GetCommunityAsync(None)),
                p => WithAsync<CommunityService, CommunityBandsResult>(p, s => s.GetBandsAsync(None)),
                p => WithAsync<CommunityService, BandSummaryResult>(p, s => s.GetBandSummaryAsync(None)),
                p => WithAsync<CommunityService, CatalogHabitPerformanceListResult>(p, s => s.GetCatalogHabitPerformanceListAsync(None)),
            };
            foreach (var read in reads)
            {
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => read(services));
                Assert.Equal(KeyIsNotTheNamesKey, exception.Message);
                exceptions.Add(exception);
            }
        }
        finally
        {
            await Sql.ExecuteAsync(database.ConnectionString,
                "UPDATE [AspNetUsers] SET [PublicDisplayNameKey] = @key WHERE [Id] = @id",
                ("@key", PublicDisplayName.KeyOf(name)), ("@id", account.Value));
        }

        var restored = await WithAsync<CommunityService, ParticipationReadResult>(services, s => s.GetParticipationAsync(user, None));
        Assert.Equal(ParticipationReadOutcome.Found, restored.Outcome);
        Assert.Equal(CommunityViewOutcome.Found, (await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None))).Outcome);
        return exceptions;
    }

    private static async Task<string?[]> SaveAsync(IServiceProvider services, ActingUser user, bool takesPart, string? name, ParticipationSaveOutcome expected)
    {
        var result = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, takesPart, name, None));
        Assert.Equal(expected, result.Outcome);
        return [result.Message];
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

    /// <summary>Registers through <see cref="AccountService"/> (deleting an earlier account with this email).</summary>
    private async Task<ActingUser> RegisterAsync(IServiceProvider services, string email)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, HabitAccounts.Password, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider services, ActingUser user, GoalHabit habit)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(services, s => s.CreateAsync(user,
            new GoalInput { Habit = habit, Target = FiveEveryDay, StartDate = Mon16 }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>The application as the integration tests build it, with <paramref name="clock"/> and only <paramref name="capture"/> as its logger.</summary>
    private ServiceProvider BuildServices(LogCapture capture, FakeTimeProvider clock)
    {
        var services = new ServiceCollection()
            .AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.SetMinimumLevel(LogLevel.Trace);
                logging.AddProvider(capture);
            })
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(clock);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
