using System.Reflection;
using System.Text.Json;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Exemptions;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Administration;

/// <summary>
/// The enforcing mechanism of FR-031 (specs/012 research R-03, constitution V) on SQL Server: every public method whose
/// first parameter is <see cref="ActingUser"/>, on every type <see cref="ApplicationServiceCollectionExtensions.AddHtApplication"/>
/// registers, called with a deactivated registered user through the composed application (<c>AddHtApplication</c> and
/// <c>AddHtPersistence</c> over <c>HT-IT</c>, the fixture's container), gives the outcome named <c>Deactivated</c> and
/// "This account is deactivated.". The services are found by reflection, so a new use case is covered automatically;
/// arguments come from one sample table keyed by parameter type, and a parameter type with no sample fails the test with
/// its name, so no use case is skipped. Administrators are never deactivated (D-3), and the check comes before the role
/// check, so the deactivated registered user also covers the administrator-only use cases. A second test seeds the
/// account's goal, record, note, custom habit and participation, makes every call with their real identifiers, and checks
/// that nothing changed. <c>HT-IT</c> is shared, so emails start with "it-dau-". The fixture's clock (Wednesday 11
/// November 2026, 09:00Z) is never set.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class DeactivatedActingUserTests(DatabaseFixture database)
{
    private const string Reason = "Spam display name x7";
    private const string NoteText = "Zqdaunote felt strong";
    private const string GoalName = "Zqdaugoal morning";

    private static readonly DateOnly Wed11 = new(2026, 11, 11);
    private static readonly DateOnly Fri13 = new(2026, 11, 13);

    private static CancellationToken None => CancellationToken.None;

    /// <summary>The use-case types <c>AddHtApplication</c> registers: every registered service type of HT.Application.</summary>
    private static List<Type> RegisteredUseCaseTypes() =>
        new ServiceCollection().AddHtApplication()
            .Select(descriptor => descriptor.ServiceType)
            .Where(type => type.Assembly == typeof(AccountService).Assembly)
            .Distinct()
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToList();

    /// <summary>Every public instance method of <paramref name="type"/> whose first parameter is <see cref="ActingUser"/>.</summary>
    private static IEnumerable<MethodInfo> UseCasesOf(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetParameters() is [{ } first, ..] && first.ParameterType == typeof(ActingUser))
            .OrderBy(method => method.ToString(), StringComparer.Ordinal);

    private static GoalTargetFields YesNoEveryDay => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };

    /// <summary>
    /// The one sample table, keyed by parameter type. The identifiers are those of the deactivated account's own seeded
    /// rows where there are any (the second test), so a write that was not refused would change them; every input is
    /// valid, so only the acting user can refuse it.
    /// </summary>
    private static Dictionary<Type, object?> Samples(ActingUser user, HabitId habit, GoalId goal, RecordId record) => new()
    {
        [typeof(ActingUser)] = user,
        [typeof(CancellationToken)] = None,
        [typeof(string)] = "Zqdau changed text",
        [typeof(bool)] = true,
        [typeof(int)] = 1,
        [typeof(int?)] = 1,
        [typeof(DateOnly)] = Wed11,
        [typeof(DateTimeOffset)] = new DateTimeOffset(2026, 11, 11, 9, 0, 0, TimeSpan.Zero),
        [typeof(DateOnly?)] = Fri13,
        [typeof(HabitId)] = habit,
        [typeof(GoalId)] = goal,
        [typeof(RecordId)] = record,
        [typeof(PauseId)] = new PauseId(Guid.NewGuid()),
        [typeof(HabitSuggestionId)] = new HabitSuggestionId(Guid.NewGuid()),
        [typeof(AccountId)] = user.AccountId!.Value,
        [typeof(AccountStateFilter)] = AccountStateFilter.All,
        [typeof(FeedbackTopic?)] = FeedbackTopic.IdeaForTheApp,
        [typeof(FeedbackFilter)] = FeedbackFilter.All,
        [typeof(FeedbackId)] = new FeedbackId(Guid.NewGuid()),
        [typeof(Outcome?)] = Outcome.Abandoned,
        [typeof(McpEvaluationScope)] = new McpEvaluationScope(McpScopeKind.Goal, goal, null),
        [typeof(EvaluationState?)] = EvaluationState.Pending,
        [typeof(GoalHabit)] = new GoalHabit(habit, HabitKind.Custom),
        [typeof(GoalHabit?)] = new GoalHabit(habit, HabitKind.Custom),
        [typeof(CatalogFilter)] = new CatalogFilter(),
        [typeof(CatalogHabitInput)] = new CatalogHabitInput
        {
            Name = "It-Dau Zqdau catalog habit", Category = Category.Body, Intent = Intent.Build, Icon = "droplet",
        },
        [typeof(HabitInput)] = new HabitInput
        {
            Name = "It-Dau Zqdau renamed habit", Category = Category.Body, Intent = Intent.Build, Icon = "droplet",
        },
        [typeof(GoalInput)] = new GoalInput { Habit = new GoalHabit(habit, HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11 },
        [typeof(GoalSettingsInput)] = new GoalSettingsInput { Target = YesNoEveryDay, Name = "Zqdau renamed goal" },
        [typeof(NewAttemptInput)] = new NewAttemptInput { Target = YesNoEveryDay, StartDate = Fri13 },
        [typeof(RecordInput)] = new RecordInput { Answer = YesNoAnswer.No, Note = "Zqdau changed note" },
    };

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>Deactivates this registered user through <see cref="AccountAdministrationService"/>.</summary>
    private async Task DeactivateAsync(ActingUser user, string adminEmail)
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, adminEmail);
        var deactivated = await WithAsync<AccountAdministrationService, AccountDeactivateResult>(s => s.DeactivateAsync(admin, user.AccountId!.Value, Reason, None));
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
    }

    /// <summary>
    /// Calls every use case with the samples, each on its own scope's service, and returns "Type.Method: Outcome | Message"
    /// for each. A parameter type with no sample fails here with its name.
    /// </summary>
    private async Task<List<(string UseCase, string Outcome, string? Message)>> CallEveryUseCaseAsync(Dictionary<Type, object?> samples)
    {
        var results = new List<(string, string, string?)>();
        foreach (var type in RegisteredUseCaseTypes())
        {
            foreach (var method in UseCasesOf(type))
            {
                var useCase = $"{type.Name}.{method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})";
                var arguments = method.GetParameters()
                    .Select(parameter => samples.TryGetValue(parameter.ParameterType, out var sample)
                        ? sample
                        : throw new InvalidOperationException($"No sample value for the parameter type {parameter.ParameterType} of {useCase}; add one to the sample table."))
                    .ToArray();

                await using var scope = database.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService(type);
                var task = (Task)method.Invoke(service, arguments)!;
                await task;
                var result = task.GetType().GetProperty(nameof(Task<object>.Result))!.GetValue(task)!;
                var outcome = result.GetType().GetProperty("Outcome")!.GetValue(result)!.ToString()!;
                var message = (string?)result.GetType().GetProperty("Message")!.GetValue(result);
                results.Add((useCase, outcome, message));
            }
        }

        return results;
    }

    [Fact]
    public async Task FR_031_every_use_case_with_an_acting_user_refuses_a_deactivated_account()
    {
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-dau-every@example.com");
        await DeactivateAsync(user, "it-dau-admin1@example.com");

        var results = await CallEveryUseCaseAsync(Samples(user, new HabitId(Guid.NewGuid()), new GoalId(Guid.NewGuid()), new RecordId(Guid.NewGuid())));

        // The 58 use cases of contracts/application-api.md "Changed" (R-03) and the 3 of AccountAdministrationService;
        // later slices only add to them.
        Assert.True(results.Count >= 61, $"Only {results.Count} use cases were found.");
        var notRefused = results
            .Where(r => r.Outcome != "Deactivated" || r.Message != "This account is deactivated.")
            .Select(r => $"{r.UseCase}: {r.Outcome} | {r.Message}")
            .ToList();
        Assert.Empty(notRefused);
    }

    [Fact]
    public async Task FR_031_the_refused_calls_change_none_of_the_deactivated_accounts_data()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-dau-kept@example.com");
        var publicName = $"Zqdaupublic {suffix}";
        Assert.Equal(ParticipationSaveOutcome.Saved,
            (await WithAsync<CommunityService, ParticipationSaveResult>(s => s.SaveParticipationAsync(user, true, publicName, None))).Outcome);
        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(user,
            new HabitInput { Name = "It-Dau Zqdau cold shower", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        var created = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(user,
            new GoalInput { Habit = new GoalHabit(habit, HabitKind.Custom), Target = YesNoEveryDay, StartDate = Wed11, Name = GoalName }, None));
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        var goal = created.GoalId!.Value;
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(user, goal, Wed11,
            new RecordInput { Answer = YesNoAnswer.Yes, Note = NoteText }, None));
        Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);

        var before = await OwnerReadsAsync(user, habit, goal);
        var rowBefore = await Sql.ReadUserAsync(database.ConnectionString, "it-dau-kept@example.com");
        await DeactivateAsync(user, "it-dau-admin2@example.com");

        var results = await CallEveryUseCaseAsync(Samples(user, habit, goal, recorded.RecordId!.Value));

        Assert.All(results, r => Assert.Equal("Deactivated", r.Outcome));
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it-dau-admin3@example.com");
        Assert.Equal(AccountReactivateOutcome.Reactivated,
            (await WithAsync<AccountAdministrationService, AccountReactivateResult>(s => s.ReactivateAsync(admin, user.AccountId!.Value, None))).Outcome);
        var after = await OwnerReadsAsync(user, habit, goal);
        var rowAfter = await Sql.ReadUserAsync(database.ConnectionString, "it-dau-kept@example.com");

        Assert.Equal(before, after);
        foreach (var column in new[] { "PasswordHash", "Name", "TimeZone", "TakesPartInCommunity", "PublicDisplayName" })
        {
            Assert.Equal(rowBefore![column], rowAfter![column]);
        }

        Assert.Contains(before, json => json.Contains(NoteText, StringComparison.Ordinal));
        Assert.Contains(before, json => json.Contains(GoalName, StringComparison.Ordinal));
        Assert.Contains(before, json => json.Contains(publicName, StringComparison.Ordinal));
    }

    /// <summary>The owner's reads of the seeded values, each as the JSON of its result.</summary>
    private async Task<List<string>> OwnerReadsAsync(ActingUser user, HabitId habit, GoalId goal)
    {
        var results = new List<object>
        {
            await WithAsync<ProfileService, ProfileReadResult>(s => s.GetProfileAsync(user, None)),
            await WithAsync<ProfileService, TimeZoneReadResult>(s => s.GetTimeZoneAsync(user, None)),
            await WithAsync<CommunityService, ParticipationReadResult>(s => s.GetParticipationAsync(user, None)),
            await WithAsync<CustomHabitService, CustomHabitListResult>(s => s.ListAsync(user, None)),
            await WithAsync<CustomHabitService, CustomHabitResult>(s => s.GetAsync(user, habit, None)),
            await WithAsync<GoalService, GoalListResult>(s => s.ListAsync(user, None)),
            await WithAsync<GoalService, GoalReadResult>(s => s.GetAsync(user, goal, None)),
            await WithAsync<RecordingService, HistoryResult>(s => s.GetHistoryAsync(user, goal, Wed11, Fri13, None)),
            await WithAsync<RecordingService, RecentNotesResult>(s => s.GetRecentNotesAsync(user, goal, None)),
            await WithAsync<PauseService, PausesResult>(s => s.GetPausesAsync(user, goal, None)),
            await WithAsync<HT.Application.Reports.AttemptService, HT.Application.Reports.AttemptListResult>(s => s.GetAttemptsAsync(user, goal, None)),
        };
        return [.. results.Select(result => JsonSerializer.Serialize(result, result.GetType()))];
    }
}
