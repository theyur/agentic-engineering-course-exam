using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using GoalOutcome = HT.Domain.Goals.Outcome;

namespace HT.AcceptanceTests.Support.F010;

/// <summary>
/// Builds the application without HT.Ui (ADR 0003: the persistence composition entry point plus the application
/// registration) and runs each use case in its own service scope, as one request would. The current time is supplied
/// by a <see cref="FakeTimeProvider"/> (constitution II). The acceptance tests configure no default time zone, so the
/// installation's default is UTC (acceptance.md, "Demo data").
/// </summary>
public sealed class F010Driver : IDisposable
{
    /// <summary>acceptance.md, "Time": a When step that gives no time runs at the read time.</summary>
    public static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    /// <summary>No default is configured, so the installation's default time zone is UTC.</summary>
    public static readonly InstallationTimeZone DefaultZone = InstallationTimeZone.From(null);

    private static readonly CancellationToken None = CancellationToken.None;

    private readonly ServiceProvider _services;

    public F010Driver()
    {
        Time = new FakeTimeProvider(ReadTime);

        var services = new ServiceCollection();
        services.AddHtPersistence(F010Database.ConnectionString);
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
    public static Task ResetDatabaseAsync() => HtDatabase.ResetAsync(F010Database.ConnectionString, None);

    // ------------------------------------------------------------ accounts and operator capabilities

    public Task<RegistrationResult> RegisterAsync(string? email, string? password, string? timeZone, string? name) =>
        InScopeAsync(services => Accounts(services).RegisterAsync(email, password, timeZone, name, None));

    public Task<SignInResult> SignInAsync(string? email, string? password) =>
        InScopeAsync(services => Accounts(services).SignInAsync(email, password, None));

    public Task<AdministratorCreationResult> CreateAdministratorAsync(string? email, string? password) =>
        InScopeAsync(services => new OperatorService(services.GetRequiredService<IAccountStore>(), Time, DefaultZone)
            .CreateAdministratorAsync(email, password, None));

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

    /// <summary>FR-031: demo community loading.</summary>
    public Task<DemoCommunityLoadingResult> LoadDemoCommunityAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoCommunityService(
                services.GetRequiredService<IDemoCommunityStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    // ------------------------------------------------------------ community (this slice)

    public Task<ParticipationReadResult> GetParticipationAsync(ActingUser actingUser) =>
        InScopeAsync(services => Community(services).GetParticipationAsync(actingUser, None));

    public Task<ParticipationSaveResult> SaveParticipationAsync(ActingUser actingUser, bool takesPart, string? name) =>
        InScopeAsync(services => Community(services).SaveParticipationAsync(actingUser, takesPart, name, None));

    public Task<CommunityBandsResult> GetBandsAsync() =>
        InScopeAsync(services => Community(services).GetBandsAsync(None));

    public Task<BandSummaryResult> GetBandSummaryAsync() =>
        InScopeAsync(services => Community(services).GetBandSummaryAsync(None));

    public Task<CatalogHabitPerformanceListResult> GetPerformanceListAsync() =>
        InScopeAsync(services => Community(services).GetCatalogHabitPerformanceListAsync(None));

    public Task<CatalogHabitPerformanceResult> GetPerformanceAsync(HabitId habit) =>
        InScopeAsync(services => Community(services).GetCatalogHabitPerformanceAsync(habit, None));

    // ------------------------------------------------------------ habits and catalog (slice 2)

    public Task<CustomHabitCreateResult> CreateCustomHabitAsync(ActingUser actingUser, HabitInput input) =>
        InScopeAsync(services => new CustomHabitService(
                services.GetRequiredService<ICustomHabitStore>(),
                services.GetRequiredService<IGoalStore>())
            .CreateAsync(actingUser, input, None));

    public Task<CatalogHabitCreateResult> CreateCatalogHabitAsync(ActingUser actingUser, CatalogHabitInput input) =>
        InScopeAsync(services => Administration(services).CreateAsync(actingUser, input, None));

    public Task<CatalogHabitPublishResult> PublishAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => Administration(services).PublishAsync(actingUser, id, None));

    public Task<CatalogHabitUnpublishResult> UnpublishAsync(ActingUser actingUser, HabitId id, bool confirmed) =>
        InScopeAsync(services => Administration(services).UnpublishAsync(actingUser, id, confirmed, None));

    public Task<CatalogHabitListResult> ListCatalogHabitsAsync(ActingUser actingUser, string? search) =>
        InScopeAsync(services => Administration(services).ListAsync(actingUser, search, None));

    // ------------------------------------------------------------ goals (slices 4 and 8)

    public Task<GoalCreateResult> CreateGoalAsync(ActingUser actingUser, GoalInput input) =>
        InScopeAsync(services => Goals(services).CreateAsync(actingUser, input, None));

    public Task<SettingsChangeResult> ChangeSettingsAsync(ActingUser actingUser, GoalId goal, GoalSettingsInput input) =>
        InScopeAsync(services => GoalChanges(services).ChangeSettingsAsync(actingUser, goal, input, None));

    public Task<GoalEndResult> EndGoalAsync(ActingUser actingUser, GoalId goal, GoalOutcome? outcome, string? note) =>
        InScopeAsync(services => GoalChanges(services).EndAsync(actingUser, goal, outcome, note, None));

    public Task<AttemptStartResult> StartAttemptAsync(ActingUser actingUser, GoalId goal, NewAttemptInput input) =>
        InScopeAsync(services => GoalChanges(services).StartAttemptAsync(actingUser, goal, input, None));

    // ------------------------------------------------------------ recording (slice 5)

    public Task<RecordWriteResult> RecordAsync(ActingUser actingUser, GoalId goal, DateOnly date, RecordInput input) =>
        InScopeAsync(services => Recording(services).RecordAsync(actingUser, goal, date, input, None));

    public Task<RecordWriteResult> ChangeRecordAsync(ActingUser actingUser, GoalId goal, RecordId record, RecordInput input) =>
        InScopeAsync(services => Recording(services).ChangeRecordAsync(actingUser, goal, record, input, None));

    public Task<NoteSaveResult> SaveNoteAsync(ActingUser actingUser, GoalId goal, DateOnly date, string? note) =>
        InScopeAsync(services => Recording(services).SaveNoteAsync(actingUser, goal, date, note, None));

    public Task<HistoryResult> GetHistoryAsync(ActingUser actingUser, GoalId goal, DateOnly first, DateOnly last) =>
        InScopeAsync(services => Recording(services).GetHistoryAsync(actingUser, goal, first, last, None));

    public Task<RecentNotesResult> GetRecentNotesAsync(ActingUser actingUser, GoalId goal) =>
        InScopeAsync(services => Recording(services).GetRecentNotesAsync(actingUser, goal, None));

    // ------------------------------------------------------------ reports (slice 6)

    public Task<GoalReportResult> GetGoalReportAsync(ActingUser actingUser, GoalId goal) =>
        InScopeAsync(services => Reports(services).GetGoalReportAsync(actingUser, goal, None));

    public Task<GoalsOverviewResult> GetGoalsOverviewAsync(ActingUser actingUser) =>
        InScopeAsync(services => Reports(services).GetGoalsOverviewAsync(actingUser, None));

    // ------------------------------------------------------------ excusals and pauses (slice 7)

    public Task<ExcuseResult> ExcuseAsync(ActingUser actingUser, GoalId goal, DateOnly date, string? reason) =>
        InScopeAsync(services => new ExcusalService(
                services.GetRequiredService<IRecordStore>(),
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time)
            .ExcuseAsync(actingUser, goal, date, reason, None));

    public Task<PauseResult> PauseAsync(ActingUser actingUser, GoalId goal, DateOnly? firstDay, DateOnly? lastDay, string? reason) =>
        InScopeAsync(services => new PauseService(
                services.GetRequiredService<IRecordStore>(),
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .PauseAsync(actingUser, goal, firstDay, lastDay, reason, None));

    public void Dispose() => _services.Dispose();

    private AccountService Accounts(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), Time, DefaultZone);

    private CommunityService Community(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICommunityStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private GoalService Goals(IServiceProvider services) =>
        new(
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<ICustomHabitStore>(),
            Time,
            DefaultZone);

    private GoalChangeService GoalChanges(IServiceProvider services) =>
        new(
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private RecordingService Recording(IServiceProvider services) =>
        new(
            services.GetRequiredService<IRecordStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private ReportService Reports(IServiceProvider services) =>
        new(
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IRecordStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private static CatalogAdministrationService Administration(IServiceProvider services) =>
        new(services.GetRequiredService<ICatalogHabitStore>(), services.GetRequiredService<IGoalStore>());

    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> useCase)
    {
        await using var scope = _services.CreateAsyncScope();
        return await useCase(scope.ServiceProvider);
    }

    /// <summary>Gives services resolved from the container the same supplied time as the use cases.</summary>
    private sealed class CurrentTimeProvider(F010Driver driver) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => driver.Now;
    }
}
