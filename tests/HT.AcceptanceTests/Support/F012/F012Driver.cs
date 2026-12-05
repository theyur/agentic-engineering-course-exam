using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.AcceptanceTests.Support.F012;

/// <summary>
/// Builds the application without HT.Ui (ADR 0003: the persistence composition entry point plus the application
/// registration) and runs each use case in its own service scope, as one request would. The current time is supplied
/// by a <see cref="FakeTimeProvider"/> (constitution II). The acceptance tests configure no default time zone, so the
/// installation's default is UTC. Every use case that takes an acting user is built with the account store, so that it
/// can check the acting user's stored state (FR-031).
/// </summary>
public sealed class F012Driver : IDisposable
{
    /// <summary>No default is configured, so the installation's default time zone is UTC.</summary>
    public static readonly InstallationTimeZone DefaultZone = InstallationTimeZone.From(null);

    private static readonly CancellationToken None = CancellationToken.None;

    private readonly ServiceProvider _services;

    public F012Driver()
    {
        Time = new FakeTimeProvider(F012Text.ReadTime);

        var services = new ServiceCollection();
        services.AddHtPersistence(F012Database.ConnectionString);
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
    public static Task ResetDatabaseAsync() => HtDatabase.ResetAsync(F012Database.ConnectionString, None);

    // ------------------------------------------------------------ accounts (slices 1 and 4)

    public Task<RegistrationResult> RegisterAsync(string? email, string? password, string? timeZone, string? name) =>
        InScopeAsync(services => Accounts(services).RegisterAsync(email, password, timeZone, name, None));

    public Task<SignInResult> SignInAsync(string? email, string? password) =>
        InScopeAsync(services => Accounts(services).SignInAsync(email, password, None));

    public Task<AdministratorCreationResult> CreateAdministratorAsync(string? email, string? password) =>
        InScopeAsync(services => new OperatorService(services.GetRequiredService<IAccountStore>(), Time, DefaultZone)
            .CreateAdministratorAsync(email, password, None));

    public Task<TimeZoneChangeResult> ChangeTimeZoneAsync(ActingUser actingUser, string? timeZone) =>
        InScopeAsync(services => Profile(services).ChangeTimeZoneAsync(actingUser, timeZone, None));

    public Task<TimeZoneReadResult> GetTimeZoneAsync(ActingUser actingUser) =>
        InScopeAsync(services => Profile(services).GetTimeZoneAsync(actingUser, None));

    public Task<ProfileReadResult> GetProfileAsync(ActingUser actingUser) =>
        InScopeAsync(services => Profile(services).GetProfileAsync(actingUser, None));

    // ------------------------------------------------------------ feedback (this slice)

    public Task<FeedbackSendResult> SendFeedbackAsync(ActingUser actingUser, FeedbackTopic? topic, string? message) =>
        InScopeAsync(services => new FeedbackService(
                services.GetRequiredService<IFeedbackStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time)
            .SendAsync(actingUser, topic, message, None));

    public Task<FeedbackListResult> ListFeedbackAsync(ActingUser actingUser, FeedbackFilter filter, string? search) =>
        InScopeAsync(services => Review(services).ListAsync(actingUser, filter, search, None));

    public Task<FeedbackReadResult> GetFeedbackAsync(ActingUser actingUser, FeedbackId id) =>
        InScopeAsync(services => Review(services).GetAsync(actingUser, id, None));

    public Task<FeedbackStateResult> ResolveFeedbackAsync(ActingUser actingUser, FeedbackId id) =>
        InScopeAsync(services => Review(services).ResolveAsync(actingUser, id, None));

    public Task<FeedbackStateResult> ReopenFeedbackAsync(ActingUser actingUser, FeedbackId id) =>
        InScopeAsync(services => Review(services).ReopenAsync(actingUser, id, None));

    public Task<FeedbackNoteResult> SaveFeedbackNoteAsync(ActingUser actingUser, FeedbackId id, string? note) =>
        InScopeAsync(services => Review(services).SaveNoteAsync(actingUser, id, note, None));

    public Task<FeedbackCountResult> CountOpenFeedbackAsync(ActingUser actingUser) =>
        InScopeAsync(services => Review(services).CountOpenAsync(actingUser, None));

    // ------------------------------------------------------------ account administration (this slice)

    public Task<AccountListResult> ListAccountsAsync(ActingUser actingUser, AccountStateFilter filter, string? search) =>
        InScopeAsync(services => Administration(services).ListAsync(actingUser, filter, search, None));

    public Task<AccountDeactivateResult> DeactivateAsync(ActingUser actingUser, AccountId account, string? reason) =>
        InScopeAsync(services => Administration(services).DeactivateAsync(actingUser, account, reason, None));

    public Task<AccountReactivateResult> ReactivateAsync(ActingUser actingUser, AccountId account) =>
        InScopeAsync(services => Administration(services).ReactivateAsync(actingUser, account, None));

    // ------------------------------------------------------------ demo tasks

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

    public Task<DemoSuggestionLoadingResult> LoadDemoSuggestionsAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoSuggestionService(
                services.GetRequiredService<IDemoSuggestionStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time,
                DefaultZone)
            .LoadAsync(demoPassword, None));

    /// <summary>FR-050: demo administration loading.</summary>
    public Task<DemoAdministrationLoadingResult> LoadDemoAdministrationAsync(string? demoPassword) =>
        InScopeAsync(services => new DemoAdministrationService(
                services.GetRequiredService<IDemoAdministrationStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time)
            .LoadAsync(demoPassword, None));

    // ------------------------------------------------------------ custom habits and the catalog (slices 2 and 4)

    public Task<CustomHabitCreateResult> CreateCustomHabitAsync(ActingUser actingUser, HabitInput input) =>
        InScopeAsync(services => CustomHabits(services).CreateAsync(actingUser, input, None));

    public Task<CustomHabitListResult> ListCustomHabitsAsync(ActingUser actingUser) =>
        InScopeAsync(services => CustomHabits(services).ListAsync(actingUser, None));

    public Task<CatalogHabitCreateResult> CreateCatalogHabitAsync(ActingUser actingUser, CatalogHabitInput input) =>
        InScopeAsync(services => CatalogAdministration(services).CreateAsync(actingUser, input, None));

    public Task<CatalogHabitPublishResult> PublishCatalogHabitAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => CatalogAdministration(services).PublishAsync(actingUser, id, None));

    /// <summary>Slice 4 FR-031: browsing the catalog with the acting user's goal information.</summary>
    public Task<CatalogBrowseResult> BrowseAsync(ActingUser actingUser, bool onlyTracked) =>
        InScopeAsync(services => Catalog(services).BrowseAsync(actingUser, new CatalogFilter(), onlyTracked, None));

    /// <summary>Slice 4 FR-032: a catalog habit's details with the acting user's goal information.</summary>
    public Task<CatalogHabitDetailsResult> GetDetailsAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => Catalog(services).GetDetailsAsync(actingUser, id, None));

    // ------------------------------------------------------------ goals and records (slices 4 and 5)

    public Task<GoalCreateResult> CreateGoalAsync(ActingUser actingUser, GoalInput input) =>
        InScopeAsync(services => Goals(services).CreateAsync(actingUser, input, None));

    public Task<GoalListResult> ListGoalsAsync(ActingUser actingUser) =>
        InScopeAsync(services => Goals(services).ListAsync(actingUser, None));

    public Task<RecordWriteResult> RecordAsync(ActingUser actingUser, GoalId goal, DateOnly date, RecordInput input) =>
        InScopeAsync(services => Recording(services).RecordAsync(actingUser, goal, date, input, None));

    public Task<NoteSaveResult> SaveNoteAsync(ActingUser actingUser, GoalId goal, DateOnly date, string? note) =>
        InScopeAsync(services => Recording(services).SaveNoteAsync(actingUser, goal, date, note, None));

    public Task<HistoryResult> GetHistoryAsync(ActingUser actingUser, GoalId goal, DateOnly first, DateOnly last) =>
        InScopeAsync(services => Recording(services).GetHistoryAsync(actingUser, goal, first, last, None));

    // ------------------------------------------------------------ community (slice 9)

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

    // ------------------------------------------------------------ suggestions (slice 10)

    public Task<SuggestResult> SuggestAsync(ActingUser actingUser, HabitId customHabit, string? message) =>
        InScopeAsync(services => new HabitSuggestionService(
                services.GetRequiredService<IHabitSuggestionStore>(),
                services.GetRequiredService<ICustomHabitStore>(),
                Time,
                services.GetRequiredService<IAccountStore>())
            .SuggestAsync(actingUser, customHabit, message, None));

    public Task<SuggestionQueueResult> ListQueueAsync(ActingUser actingUser) =>
        InScopeAsync(services => SuggestionReview(services).ListQueueAsync(actingUser, None));

    public Task<SuggestionRejectResult> RejectAsync(ActingUser actingUser, HabitSuggestionId suggestion, string? reason) =>
        InScopeAsync(services => SuggestionReview(services).RejectAsync(actingUser, suggestion, reason, None));

    public Task<SuggestionHistoryResult> ListHistoryAsync(ActingUser actingUser) =>
        InScopeAsync(services => SuggestionReview(services).ListHistoryAsync(actingUser, None));

    public void Dispose() => _services.Dispose();

    // ------------------------------------------------------------ composition

    private AccountService Accounts(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), Time, DefaultZone);

    private ProfileService Profile(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), services.GetRequiredService<IGoalStore>(), Time, DefaultZone);

    private static FeedbackReviewService Review(IServiceProvider services) =>
        new(services.GetRequiredService<IFeedbackStore>(), services.GetRequiredService<IAccountStore>(), DefaultZone);

    private AccountAdministrationService Administration(IServiceProvider services) =>
        new(
            services.GetRequiredService<IAccountAdministrationStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private static CustomHabitService CustomHabits(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICustomHabitStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>());

    private static CatalogAdministrationService CatalogAdministration(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>());

    private CatalogService Catalog(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IGoalStore>(),
            Time,
            services.GetRequiredService<IAccountStore>());

    private GoalService Goals(IServiceProvider services) =>
        new(
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<ICustomHabitStore>(),
            Time,
            DefaultZone);

    private RecordingService Recording(IServiceProvider services) =>
        new(
            services.GetRequiredService<IRecordStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private CommunityService Community(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICommunityStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private SuggestionReviewService SuggestionReview(IServiceProvider services) =>
        new(
            services.GetRequiredService<IHabitSuggestionStore>(),
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> useCase)
    {
        await using var scope = _services.CreateAsyncScope();
        return await useCase(scope.ServiceProvider);
    }

    /// <summary>Gives services resolved from the container the same supplied time as the use cases.</summary>
    private sealed class CurrentTimeProvider(F012Driver driver) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => driver.Now;
    }
}
