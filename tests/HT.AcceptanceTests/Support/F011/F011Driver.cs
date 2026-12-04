using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.AcceptanceTests.Support.F011;

/// <summary>
/// Builds the application without HT.Ui (ADR 0003: the persistence composition entry point plus the application
/// registration) and runs each use case in its own service scope, as one request would. The current time is supplied
/// by a <see cref="FakeTimeProvider"/> (constitution II). The acceptance tests configure no default time zone, so the
/// installation's default is UTC.
/// </summary>
public sealed class F011Driver : IDisposable
{
    /// <summary>No default is configured, so the installation's default time zone is UTC.</summary>
    public static readonly InstallationTimeZone DefaultZone = InstallationTimeZone.From(null);

    private static readonly CancellationToken None = CancellationToken.None;

    private readonly ServiceProvider _services;

    public F011Driver()
    {
        Time = new FakeTimeProvider(F011Text.ReadTime);

        var services = new ServiceCollection();
        services.AddHtPersistence(F011Database.ConnectionString);
        services.AddHtApplication();
        services.AddSingleton<TimeProvider>(new CurrentTimeProvider(this));
        _services = services.BuildServiceProvider();
    }

    /// <summary>The supplied current time of the step that runs now.</summary>
    public FakeTimeProvider Time { get; private set; }

    public DateTimeOffset Now => Time.GetUtcNow();

    /// <summary>Sets the supplied current time (a fake time provider only moves forward, so an earlier time gets a new one).</summary>
    public void SetNow(DateTimeOffset now)
    {
        if (now >= Time.GetUtcNow())
        {
            Time.SetUtcNow(now);
        }
        else
        {
            Time = new FakeTimeProvider(now);
        }
    }

    /// <summary>The reset entry point of ADR 0003: drops and rebuilds the HT-AC schema.</summary>
    public static Task ResetDatabaseAsync() => HtDatabase.ResetAsync(F011Database.ConnectionString, None);

    // ------------------------------------------------------------ accounts and operator capabilities

    public Task<RegistrationResult> RegisterAsync(string? email, string? password, string? timeZone, string? name) =>
        InScopeAsync(services => Accounts(services).RegisterAsync(email, password, timeZone, name, None));

    public Task<SignInResult> SignInAsync(string? email, string? password) =>
        InScopeAsync(services => Accounts(services).SignInAsync(email, password, None));

    public Task<AdministratorCreationResult> CreateAdministratorAsync(string? email, string? password) =>
        InScopeAsync(services => new OperatorService(services.GetRequiredService<IAccountStore>(), Time, DefaultZone)
            .CreateAdministratorAsync(email, password, None));

    public Task<NameChangeResult> ChangeNameAsync(ActingUser actingUser, string? name) =>
        InScopeAsync(services => new ProfileService(
                services.GetRequiredService<IAccountStore>(),
                services.GetRequiredService<IGoalStore>(),
                Time,
                DefaultZone)
            .ChangeNameAsync(actingUser, name, None));

    public Task<DemoLoadingResult> LoadDemoDataAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoDataService(
                services.GetRequiredService<IAccountStore>(),
                services.GetRequiredService<IDemoDataStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    public Task<DemoHistoryLoadingResult> LoadDemoHistoryAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoHistoryService(
                services.GetRequiredService<IAccountStore>(),
                services.GetRequiredService<IDemoHistoryStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    public Task<DemoReportLoadingResult> LoadDemoReportAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoReportService(
                services.GetRequiredService<IAccountStore>(),
                services.GetRequiredService<IDemoReportStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    public Task<DemoPauseLoadingResult> LoadDemoPausesAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoPauseService(
                services.GetRequiredService<IDemoPauseStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    public Task<DemoGoalChangeLoadingResult> LoadDemoGoalChangesAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoGoalChangeService(
                services.GetRequiredService<IDemoGoalChangeStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    public Task<DemoCommunityLoadingResult> LoadDemoCommunityAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoCommunityService(
                services.GetRequiredService<IDemoCommunityStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    /// <summary>FR-030: demo suggestion loading.</summary>
    public Task<DemoSuggestionLoadingResult> LoadDemoSuggestionsAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoSuggestionService(
                services.GetRequiredService<IDemoSuggestionStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    // ------------------------------------------------------------ suggestions (this slice)

    public Task<SuggestResult> SuggestAsync(ActingUser actingUser, HabitId customHabit, string? message) =>
        InScopeAsync(services => new HabitSuggestionService(
                services.GetRequiredService<IHabitSuggestionStore>(),
                services.GetRequiredService<ICustomHabitStore>(),
                Time)
            .SuggestAsync(actingUser, customHabit, message, None));

    public Task<SuggestionQueueResult> ListQueueAsync(ActingUser actingUser) =>
        InScopeAsync(services => Review(services).ListQueueAsync(actingUser, None));

    public Task<WaitingSuggestionResult> GetWaitingAsync(ActingUser actingUser, HabitSuggestionId suggestion) =>
        InScopeAsync(services => Review(services).GetWaitingAsync(actingUser, suggestion, None));

    public Task<SuggestionDecisionResult> ApproveAsync(ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input) =>
        InScopeAsync(services => Review(services).ApproveAsync(actingUser, suggestion, input, None));

    public Task<SuggestionDecisionResult> SaveAsDraftAsync(ActingUser actingUser, HabitSuggestionId suggestion, CatalogHabitInput input) =>
        InScopeAsync(services => Review(services).SaveAsDraftAsync(actingUser, suggestion, input, None));

    public Task<SuggestionRejectResult> RejectAsync(ActingUser actingUser, HabitSuggestionId suggestion, string? reason) =>
        InScopeAsync(services => Review(services).RejectAsync(actingUser, suggestion, reason, None));

    public Task<SuggestionHistoryResult> ListHistoryAsync(ActingUser actingUser) =>
        InScopeAsync(services => Review(services).ListHistoryAsync(actingUser, None));

    // ------------------------------------------------------------ custom habits (slice 2)

    public Task<CustomHabitCreateResult> CreateCustomHabitAsync(ActingUser actingUser, HabitInput input) =>
        InScopeAsync(services => CustomHabits(services).CreateAsync(actingUser, input, None));

    public Task<CustomHabitListResult> ListCustomHabitsAsync(ActingUser actingUser) =>
        InScopeAsync(services => CustomHabits(services).ListAsync(actingUser, None));

    public Task<CustomHabitResult> GetCustomHabitAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => CustomHabits(services).GetAsync(actingUser, id, None));

    public Task<CustomHabitEditResult> EditCustomHabitAsync(ActingUser actingUser, HabitId id, HabitInput input) =>
        InScopeAsync(services => CustomHabits(services).EditAsync(actingUser, id, input, None));

    public Task<CustomHabitDeleteResult> DeleteCustomHabitAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => CustomHabits(services).DeleteAsync(actingUser, id, None));

    // ------------------------------------------------------------ catalog (slice 2)

    public Task<CatalogHabitCreateResult> CreateCatalogHabitAsync(ActingUser actingUser, CatalogHabitInput input) =>
        InScopeAsync(services => Administration(services).CreateAsync(actingUser, input, None));

    public Task<CatalogHabitEditResult> EditCatalogHabitAsync(ActingUser actingUser, HabitId id, CatalogHabitInput input) =>
        InScopeAsync(services => Administration(services).EditAsync(actingUser, id, input, None));

    public Task<CatalogHabitPublishResult> PublishAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => Administration(services).PublishAsync(actingUser, id, None));

    public Task<CatalogHabitUnpublishResult> UnpublishAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => Administration(services).UnpublishAsync(actingUser, id, None));

    public Task<CatalogHabitUnpublishResult> UnpublishAsync(ActingUser actingUser, HabitId id, bool confirmed) =>
        InScopeAsync(services => Administration(services).UnpublishAsync(actingUser, id, confirmed, None));

    public Task<CatalogHabitListResult> ListCatalogHabitsAsync(ActingUser actingUser) =>
        InScopeAsync(services => Administration(services).ListAsync(actingUser, null, None));

    public Task<CatalogHabitAdminResult> GetCatalogHabitAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => Administration(services).GetAsync(actingUser, id, None));

    public Task<CatalogBrowseResult> BrowseAsync(CatalogFilter filter) =>
        InScopeAsync(services => Catalog(services).BrowseAsync(filter, None));

    public Task<CatalogBrowseResult> BrowseAsync(ActingUser actingUser, CatalogFilter filter) =>
        InScopeAsync(services => Catalog(services).BrowseAsync(actingUser, filter, false, None));

    public Task<CatalogHabitDetailsResult> GetDetailsAsync(HabitId id) =>
        InScopeAsync(services => Catalog(services).GetDetailsAsync(id, None));

    // ------------------------------------------------------------ goals, records and community (slices 4 to 9)

    public Task<GoalCreateResult> CreateGoalAsync(ActingUser actingUser, GoalInput input) =>
        InScopeAsync(services => Goals(services).CreateAsync(actingUser, input, None));

    public Task<GoalReadResult> GetGoalAsync(ActingUser actingUser, GoalId goal) =>
        InScopeAsync(services => Goals(services).GetAsync(actingUser, goal, None));

    public Task<RecordWriteResult> RecordAsync(ActingUser actingUser, GoalId goal, DateOnly date, RecordInput input) =>
        InScopeAsync(services => new RecordingService(
                services.GetRequiredService<IRecordStore>(),
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time)
            .RecordAsync(actingUser, goal, date, input, None));

    public Task<ParticipationSaveResult> SaveParticipationAsync(ActingUser actingUser, bool takesPart, string? name) =>
        InScopeAsync(services => Community(services).SaveParticipationAsync(actingUser, takesPart, name, None));

    public Task<CommunityBandsResult> GetBandsAsync() =>
        InScopeAsync(services => Community(services).GetBandsAsync(None));

    public Task<CatalogHabitPerformanceResult> GetPerformanceAsync(HabitId habit) =>
        InScopeAsync(services => Community(services).GetCatalogHabitPerformanceAsync(habit, None));

    public void Dispose() => _services.Dispose();

    private AccountService Accounts(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), Time, DefaultZone);

    private SuggestionReviewService Review(IServiceProvider services) =>
        new(
            services.GetRequiredService<IHabitSuggestionStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private static CustomHabitService CustomHabits(IServiceProvider services) =>
        new(services.GetRequiredService<ICustomHabitStore>(), services.GetRequiredService<IGoalStore>());

    private static CatalogAdministrationService Administration(IServiceProvider services) =>
        new(services.GetRequiredService<ICatalogHabitStore>(), services.GetRequiredService<IGoalStore>());

    private CatalogService Catalog(IServiceProvider services) =>
        new(services.GetRequiredService<ICatalogHabitStore>(), services.GetRequiredService<IGoalStore>(), Time);

    private GoalService Goals(IServiceProvider services) =>
        new(
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<ICustomHabitStore>(),
            Time,
            DefaultZone);

    private CommunityService Community(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICommunityStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> useCase)
    {
        await using var scope = _services.CreateAsyncScope();
        return await useCase(scope.ServiceProvider);
    }

    /// <summary>Gives services resolved from the container the same supplied time as the use cases.</summary>
    private sealed class CurrentTimeProvider(F011Driver driver) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => driver.Now;
    }
}
