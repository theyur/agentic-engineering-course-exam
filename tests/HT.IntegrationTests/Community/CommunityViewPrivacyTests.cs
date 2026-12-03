using System.Collections;
using System.Reflection;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Slice 9 T067 (FR-016, FR-017, HP-010, SC-004, US5-AS1 to AS3, AC-055; research R-10): the community views against
/// FR-016, through <see cref="CommunityService"/> over the real <c>CommunityStore</c> and catalog store on SQL Server.
/// The test resets <c>HT-IT-SEED</c> first and builds its own provider with its own <see cref="FakeTimeProvider"/>; the
/// fixture's shared clock is never moved. Everything is seeded through the use cases: the goals are created on Monday
/// 16 November 2026 at 08:00Z, starting that day, each date from 16 to 27 November is recorded (or excused) at 12:00Z
/// that day, and the views are read at Monday 30 November 2026, 12:00Z.
/// <para>
/// The participant "privacy-check-{suffix}@example.com" has the account name "Hidden Name", a goal named "Secret goal"
/// with the note "secret note", an excusal with a reason and a pause with a reason, an ended goal with an ending note,
/// and the custom habit "Secret habit" with a goal and the recorded amount 777; another participant records 777 on a
/// catalog habit. A non-participant (who took part once, so has a kept name) has the same goals. "Ipv Yoga" has five
/// contributors, "Ipv Reading" three. Every string and number the views carry is walked by reflection and checked against
/// what FR-016 allows; a second test pins the member types of every view and result type.
/// </para>
/// </summary>
[Collection(SeedDatabaseCollection.Name)]
public sealed class CommunityViewPrivacyTests(SeedDatabaseFixture database)
{
    private const string HiddenName = "Hidden Name";
    private const string SecretGoal = "Secret goal";
    private const string SecretNote = "secret note";
    private const string ExcusalReason = "secret excusal reason";
    private const string PauseReason = "secret pause reason";
    private const string EndingNote = "secret ending note";
    private const string SecretHabit = "Secret habit";
    private const int SecretAmount = 777;

    private static readonly ActingUser Administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

    private static readonly DateOnly Mon16 = new(2026, 11, 16);
    private static readonly DateOnly Fri20 = new(2026, 11, 20);
    private static readonly DateOnly Sat21 = new(2026, 11, 21);
    private static readonly DateOnly Fri27 = new(2026, 11, 27);
    private static readonly DateOnly Sat28 = new(2026, 11, 28);
    private static readonly DateOnly Sun29 = new(2026, 11, 29);

    private static readonly DateTimeOffset CreatedAt = new(2026, 11, 16, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Every type a community view or result is made of (data-model.md "Views", "Results").</summary>
    private static readonly Type[] ViewTypes =
    [
        typeof(ParticipationView), typeof(BandView), typeof(CommunityBandsView), typeof(BandCount), typeof(BandSummaryView),
        typeof(CatalogHabitPerformanceView), typeof(CommunityView),
    ];

    /// <summary>Every result type with the one outcome enum it may carry.</summary>
    private static readonly Dictionary<Type, Type> ResultOutcomes = new()
    {
        [typeof(ParticipationReadResult)] = typeof(ParticipationReadOutcome),
        [typeof(ParticipationSaveResult)] = typeof(ParticipationSaveOutcome),
        [typeof(CatalogHabitPerformanceResult)] = typeof(CatalogHabitPerformanceOutcome),
        [typeof(CommunityBandsResult)] = typeof(CommunityViewOutcome),
        [typeof(BandSummaryResult)] = typeof(CommunityViewOutcome),
        [typeof(CatalogHabitPerformanceListResult)] = typeof(CommunityViewOutcome),
        [typeof(CommunityResult)] = typeof(CommunityViewOutcome),
    };

    /// <summary>The member types FR-016 allows in a view (research R-10).</summary>
    private static readonly Type[] PlainTypes =
        [typeof(string), typeof(int), typeof(int?), typeof(bool), typeof(ConsistencyBand), typeof(ConsistencyBand?), typeof(HabitId)];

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

    private static GoalTargetFields FivePagesEveryDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Count, Amount = 5, CountUnit = "pages", ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    [Fact]
    public async Task FR_016_SC_004_no_community_view_holds_a_private_value_or_a_non_participant_and_a_3_contributor_habit_has_no_band_and_no_count()
    {
        await HtDatabase.ResetAsync(database.ConnectionString, None);
        var clock = new FakeTimeProvider(CreatedAt);
        await using var services = BuildServices(clock);
        var suffix = Suffix();
        var email = $"privacy-check-{suffix}@example.com";
        var formerEmail = $"privacy-check-former-{suffix}@example.com";
        var formerName = $"Ipv-{suffix} Former";

        var yoga = await CatalogHabitAsync(services, "Ipv Yoga");
        var reading = await CatalogHabitAsync(services, "Ipv Reading");

        // P1: the participant with every private value.
        var names = new List<string> { $"Ipv-{suffix} Anna", $"Ipv-{suffix} Bohdan", $"Ipv-{suffix} Cleo", $"Ipv-{suffix} Dmytro", $"Ipv-{suffix} Eva" };
        var p1 = await RegisterAsync(services, email, HiddenName);
        await TakePartAsync(services, p1, names[0]);
        var p1Secret = await CreateGoalAsync(services, p1, new GoalHabit(yoga, HabitKind.Catalog), YesNoEveryDay, SecretGoal);
        var p1Ended = await CreateGoalAsync(services, p1, new GoalHabit(yoga, HabitKind.Catalog), YesNoPerDay, null);
        var custom = await WithAsync<CustomHabitService, CustomHabitCreateResult>(services, s => s.CreateAsync(p1,
            new HabitInput { Name = SecretHabit, Category = Category.Body, Intent = Intent.Build, Icon = "book-open" }, None));
        Assert.Equal(CustomHabitCreateOutcome.Created, custom.Outcome);
        var customHabit = custom.HabitId!.Value;
        var p1Custom = await CreateGoalAsync(services, p1, new GoalHabit(customHabit, HabitKind.Custom), FivePagesEveryDay, null);

        // P2 to P5 on Yoga; P2 (who records 777 pages), P3 and P4 also on Reading.
        var others = new List<(ActingUser User, GoalId Yoga, GoalId? Reading)>();
        for (var i = 1; i < names.Count; i++)
        {
            var user = await RegisterAsync(services, $"it-cvp-{i}-{suffix}@example.com", null);
            await TakePartAsync(services, user, names[i]);
            var onYoga = await CreateGoalAsync(services, user, new GoalHabit(yoga, HabitKind.Catalog), YesNoPerDay, null);
            GoalId? onReading = i switch
            {
                1 => await CreateGoalAsync(services, user, new GoalHabit(reading, HabitKind.Catalog), FivePagesEveryDay, null),
                2 or 3 => await CreateGoalAsync(services, user, new GoalHabit(reading, HabitKind.Catalog), YesNoPerDay, null),
                _ => null,
            };
            others.Add((user, onYoga, onReading));
        }

        // The non-participant took part once, so the store keeps a name; their goals would make Yoga 6 and Reading 4.
        var former = await RegisterAsync(services, formerEmail, null);
        await TakePartAsync(services, former, formerName);
        var stopped = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(former, false, null, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, stopped.Outcome);
        var formerYoga = await CreateGoalAsync(services, former, new GoalHabit(yoga, HabitKind.Catalog), YesNoPerDay, null);
        var formerReading = await CreateGoalAsync(services, former, new GoalHabit(reading, HabitKind.Catalog), FivePagesEveryDay, null);

        for (var date = Mon16; date <= Fri27; date = date.AddDays(1))
        {
            clock.SetUtcNow(At(date));
            if (date == Mon16)
            {
                var ended = await WithAsync<GoalChangeService, GoalEndResult>(services, s => s.EndAsync(p1, p1Ended, Outcome.Abandoned, EndingNote, None));
                Assert.Equal(GoalEndOutcome.Ended, ended.Outcome);
            }

            if (date == Fri20)
            {
                var excused = await WithAsync<ExcusalService, ExcuseResult>(services, s => s.ExcuseAsync(p1, p1Secret, Fri20, ExcusalReason, None));
                Assert.Equal(ExcuseOutcome.Excused, excused.Outcome);
            }
            else
            {
                await RecordAsync(services, p1, p1Secret, date, new RecordInput { Answer = YesNoAnswer.Yes, Note = date == Sat21 ? SecretNote : null });
            }

            await RecordAsync(services, p1, p1Custom, date, new RecordInput { Amount = SecretAmount });
            foreach (var (user, onYoga, onReading) in others)
            {
                await RecordAsync(services, user, onYoga, date, new RecordInput { Answer = YesNoAnswer.Yes });
                if (onReading is { } goal)
                {
                    var amount = user == others[0].User ? new RecordInput { Amount = SecretAmount } : new RecordInput { Answer = YesNoAnswer.Yes };
                    await RecordAsync(services, user, goal, date, amount);
                }
            }

            await RecordAsync(services, former, formerYoga, date, new RecordInput { Answer = YesNoAnswer.Yes });
            await RecordAsync(services, former, formerReading, date, new RecordInput { Amount = SecretAmount });
        }

        var paused = await WithAsync<PauseService, PauseResult>(services, s => s.PauseAsync(p1, p1Secret, Sat28, Sun29, PauseReason, None));
        Assert.Equal(PauseOutcome.Paused, paused.Outcome);

        clock.SetUtcNow(ReadTime);
        var published = await WithAsync<ICatalogHabitStore, IReadOnlyList<CatalogHabit>>(services, s => s.ListPublishedAsync(None));
        var publishedNames = published.Select(h => h.Definition.Name.Value).ToHashSet(StringComparer.Ordinal);
        var publishedIds = published.Select(h => h.Id).ToHashSet();
        Assert.Equal(["Ipv Reading", "Ipv Yoga"], publishedNames.Order(StringComparer.Ordinal));

        var community = await WithAsync<CommunityService, CommunityResult>(services, s => s.GetCommunityAsync(None));
        var results = new object[]
        {
            community,
            await WithAsync<CommunityService, CommunityBandsResult>(services, s => s.GetBandsAsync(None)),
            await WithAsync<CommunityService, BandSummaryResult>(services, s => s.GetBandSummaryAsync(None)),
            await WithAsync<CommunityService, CatalogHabitPerformanceListResult>(services, s => s.GetCatalogHabitPerformanceListAsync(None)),
            await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(yoga, None)),
            await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(reading, None)),
            await WithAsync<CommunityService, CatalogHabitPerformanceResult>(services, s => s.GetCatalogHabitPerformanceAsync(customHabit, None)),
        };

        var walked = new Walked();
        foreach (var result in results)
        {
            Walk(result, walked);
        }

        // Every string is a participant's name, a band label, a count text, a fixed CommunityTexts text or a Published
        // catalog habit name; every number a participant or contributor count; every identifier a Published habit's.
        var participants = names.Count;
        var allowed = new HashSet<string>(names, StringComparer.Ordinal);
        allowed.UnionWith(publishedNames);
        allowed.UnionWith(Enum.GetValues<ConsistencyBand>().Select(CommunityTexts.BandLabel));
        allowed.UnionWith(FixedTexts());
        for (var n = 0; n <= participants; n++)
        {
            allowed.Add(CommunityTexts.Participants(n));
            allowed.Add(CommunityTexts.Contributors(n));
            allowed.Add(CommunityTexts.ParticipantsInAlphabeticalOrder(n));
        }

        Assert.NotEmpty(walked.Strings);
        Assert.All(walked.Strings, text => Assert.Contains(text, allowed));
        Assert.All(walked.Numbers, number => Assert.InRange(number, 0, participants));
        Assert.All(walked.Habits, habit => Assert.Contains(habit, publishedIds));

        string[] forbidden =
        [
            email, formerEmail, formerName, HiddenName, SecretGoal, SecretNote, ExcusalReason, PauseReason, EndingNote, SecretHabit,
            SecretAmount.ToString(System.Globalization.CultureInfo.InvariantCulture), "privacy-check", "@", "pages",
        ];
        Assert.All(walked.Strings, text => Assert.DoesNotContain(forbidden, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
        Assert.DoesNotContain(SecretAmount, walked.Numbers);
        Assert.DoesNotContain(customHabit, walked.Habits);

        // Each participant appears, by name and band only; the non-participant nowhere.
        var bands = community.Community.Bands.Bands;
        Assert.All(names, name => Assert.Single(bands, band => band.Names.Contains(name)));
        Assert.Equal(participants, community.Community.Bands.Participants);

        // Yoga has its 5 contributors (not 6); Reading's 3 give no band and no count.
        var performance = community.Community.Performance;
        var yogaEntry = Assert.Single(performance, entry => entry.Habit == yoga);
        Assert.True(yogaEntry.IsSufficient);
        Assert.Equal(5, yogaEntry.Contributors);
        Assert.NotNull(yogaEntry.Band);
        Assert.Equal("5 contributors", yogaEntry.ContributorsText);
        var readingEntry = Assert.Single(performance, entry => entry.Habit == reading);
        Assert.Equal(
            new CatalogHabitPerformanceView(reading, "Ipv Reading", false, null, null, "Insufficient community data", "fewer than 5"),
            readingEntry);
        var notFound = (CatalogHabitPerformanceResult)results[^1];
        Assert.Equal(CatalogHabitPerformanceOutcome.NotFound, notFound.Outcome);
        Assert.Null(notFound.Performance);
    }

    [Fact]
    public void R_10_every_member_of_a_view_type_is_a_name_a_band_a_count_a_flag_a_HabitId_or_a_list_or_view_of_these()
    {
        foreach (var type in ViewTypes)
        {
            Assert.Empty(type.GetFields(BindingFlags.Public | BindingFlags.Instance));
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            Assert.NotEmpty(properties);
            Assert.All(properties, property => Assert.True(
                IsViewMember(property.PropertyType, null),
                $"{type.Name}.{property.Name} has a member type that FR-016 does not allow."));
        }
    }

    [Fact]
    public void R_10_every_member_of_a_result_type_is_a_view_member_type_its_own_outcome_or_its_Message()
    {
        var community = typeof(CommunityService).Assembly.GetExportedTypes()
            .Where(t => t.Namespace == typeof(CommunityService).Namespace)
            .ToList();
        Assert.Equal(
            ResultOutcomes.Keys.Select(t => t.Name).Order(StringComparer.Ordinal),
            community.Where(t => t.Name.EndsWith("Result", StringComparison.Ordinal)).Select(t => t.Name).Order(StringComparer.Ordinal));
        Assert.Equal(
            ViewTypes.Select(t => t.Name).Where(n => n.EndsWith("View", StringComparison.Ordinal)).Order(StringComparer.Ordinal),
            community.Where(t => t.Name.EndsWith("View", StringComparison.Ordinal)).Select(t => t.Name).Order(StringComparer.Ordinal));

        foreach (var (type, outcome) in ResultOutcomes)
        {
            Assert.Empty(type.GetFields(BindingFlags.Public | BindingFlags.Instance));
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            Assert.Contains(properties, p => p.Name == "Outcome" && p.PropertyType == outcome);
            Assert.Contains(properties, p => p.Name == "Message" && p.PropertyType == typeof(string));
            Assert.All(properties, property => Assert.True(
                IsViewMember(property.PropertyType, outcome),
                $"{type.Name}.{property.Name} has a member type that FR-016 does not allow."));
        }
    }

    /// <summary>A plain allowed type, the result's own outcome, a view type, or a list of these.</summary>
    private static bool IsViewMember(Type type, Type? outcome) =>
        PlainTypes.Contains(type)
        || type == outcome
        || ViewTypes.Contains(type)
        || (type.IsGenericType
            && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>)
            && IsViewMember(type.GetGenericArguments()[0], null));

    /// <summary>Every public constant and fixed list text of <see cref="CommunityTexts"/>.</summary>
    private static IEnumerable<string> FixedTexts()
    {
        var constants = typeof(CommunityTexts).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);
        return constants.Concat(CommunityTexts.HowBandsWorkRules).Concat(CommunityTexts.WhatOthersCanSeeLines);
    }

    /// <summary>
    /// Collects every string, number and <see cref="HabitId"/> reachable from <paramref name="value"/> through public
    /// instance properties and lists. Any other type fails the test, so a new member cannot slip past the walk.
    /// </summary>
    private static void Walk(object? value, Walked walked)
    {
        switch (value)
        {
            case null:
                return;
            case string text:
                walked.Strings.Add(text);
                return;
            case int number:
                walked.Numbers.Add(number);
                return;
            case bool:
            case Enum:
                return;
            case HabitId habit:
                walked.Habits.Add(habit);
                return;
            case IEnumerable items:
                foreach (var item in items)
                {
                    Walk(item, walked);
                }

                return;
        }

        var type = value.GetType();
        Assert.True(ViewTypes.Contains(type) || ResultOutcomes.ContainsKey(type), $"The walk met the type {type.Name}.");
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Walk(property.GetValue(value), walked);
        }
    }

    private static DateTimeOffset At(DateOnly date) => new(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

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

    private static async Task<ActingUser> RegisterAsync(IServiceProvider services, string email, string? accountName)
    {
        var registered = await WithAsync<AccountService, RegistrationResult>(services,
            s => s.RegisterAsync(email, HabitAccounts.Password, "UTC", accountName, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task TakePartAsync(IServiceProvider services, ActingUser user, string name)
    {
        var saved = await WithAsync<CommunityService, ParticipationSaveResult>(services, s => s.SaveParticipationAsync(user, true, name, None));
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
    }

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider services, ActingUser user, GoalHabit habit, GoalTargetFields target, string? name)
    {
        var created = await WithAsync<GoalService, GoalCreateResult>(services, s => s.CreateAsync(user,
            new GoalInput { Habit = habit, Target = target, StartDate = Mon16, Name = name }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static async Task RecordAsync(IServiceProvider services, ActingUser user, GoalId goal, DateOnly date, RecordInput input)
    {
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(services, s => s.RecordAsync(user, goal, date, input, None));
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

    private sealed class Walked
    {
        public List<string> Strings { get; } = [];

        public List<int> Numbers { get; } = [];

        public List<HabitId> Habits { get; } = [];
    }
}
