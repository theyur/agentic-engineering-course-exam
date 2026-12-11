using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using GoalOutcome = HT.Domain.Goals.Outcome;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>
/// Builds the application without HT.Ui (ADR 0003: the persistence composition entry point plus the application
/// registration) and runs each use case in its own service scope, as one request would. The current time is supplied
/// by a <see cref="FakeTimeProvider"/>; the MCP use cases take the supplied time as an argument as well. No default
/// time zone is configured, so the installation's default is UTC (acceptance.md, "Accounts").
/// </summary>
public sealed class F014Driver : IDisposable
{
    public static readonly InstallationTimeZone DefaultZone = InstallationTimeZone.From(null);

    private static readonly CancellationToken None = CancellationToken.None;

    private readonly ServiceProvider _services;

    public F014Driver()
    {
        Time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var services = new ServiceCollection();
        services.AddHtPersistence(F014Database.ConnectionString);
        services.AddHtApplication();
        services.AddSingleton<TimeProvider>(new CurrentTimeProvider(this));
        _services = services.BuildServiceProvider();
    }

    /// <summary>The supplied current time of the step that runs now.</summary>
    public FakeTimeProvider Time { get; private set; }

    public DateTimeOffset Now => Time.GetUtcNow();

    /// <summary>
    /// Sets the supplied current time. A fake time provider only moves forward, so a step that runs at an earlier time
    /// than the one before it gets a fresh provider started at its time.
    /// </summary>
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
    public static Task ResetDatabaseAsync() => HtDatabase.ResetAsync(F014Database.ConnectionString, None);

    // ------------------------------------------------------------ accounts

    public Task<RegistrationResult> RegisterAsync(string email, string password, string? timeZone) =>
        InScopeAsync(services => Accounts(services).RegisterAsync(email, password, timeZone, null, None));

    public Task<SignInResult> SignInAsync(string email, string password) =>
        InScopeAsync(services => Accounts(services).SignInAsync(email, password, None));

    public Task<AdministratorCreationResult> CreateAdministratorAsync(string email, string password) =>
        InScopeAsync(services => new OperatorService(services.GetRequiredService<IAccountStore>(), Time, DefaultZone)
            .CreateAdministratorAsync(email, password, None));

    public Task<PasswordChangeResult> ChangePasswordAsync(ActingUser actingUser, string current, string next) =>
        InScopeAsync(services => Accounts(services).ChangePasswordAsync(actingUser, current, next, None));

    public Task<AccountDeactivateResult> DeactivateAsync(ActingUser administrator, AccountId account, string reason) =>
        InScopeAsync(services => AccountAdministration(services).DeactivateAsync(administrator, account, reason, None));

    public Task<AccountReactivateResult> ReactivateAsync(ActingUser administrator, AccountId account) =>
        InScopeAsync(services => AccountAdministration(services).ReactivateAsync(administrator, account, None));

    // ------------------------------------------------------------ MCP access tokens (FR-001 to FR-011)

    public Task<McpTokenIssueResult> IssueTokenAsync(ActingUser actingUser, DateTimeOffset now) =>
        InScopeAsync(services => Credentials(services).IssueAsync(actingUser, now, None));

    public Task<McpTokenStatusResult> GetTokenStatusAsync(ActingUser actingUser, DateTimeOffset now) =>
        InScopeAsync(services => Credentials(services).GetStatusAsync(actingUser, now, None));

    public Task<McpTokenRevokeResult> RevokeTokenAsync(ActingUser actingUser, DateTimeOffset now) =>
        InScopeAsync(services => Credentials(services).RevokeAsync(actingUser, now, None));

    public Task<ActingUser?> ValidateTokenAsync(string? secret, DateTimeOffset now) =>
        InScopeAsync(services => Credentials(services).ValidateAsync(secret, now, None));

    // ------------------------------------------------------------ habits and goals

    public Task<CustomHabitCreateResult> CreateCustomHabitAsync(ActingUser actingUser, HabitInput input) =>
        InScopeAsync(services => new CustomHabitService(
                services.GetRequiredService<ICustomHabitStore>(),
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>())
            .CreateAsync(actingUser, input, None));

    public Task<CatalogHabitCreateResult> CreateCatalogHabitAsync(ActingUser actingUser, CatalogHabitInput input) =>
        InScopeAsync(services => CatalogAdministration(services).CreateAsync(actingUser, input, None));

    public Task<CatalogHabitPublishResult> PublishAsync(ActingUser actingUser, HabitId id) =>
        InScopeAsync(services => CatalogAdministration(services).PublishAsync(actingUser, id, None));

    public Task<GoalCreateResult> CreateGoalAsync(ActingUser actingUser, GoalInput input) =>
        InScopeAsync(services => new GoalService(
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>(),
                services.GetRequiredService<ICatalogHabitStore>(),
                services.GetRequiredService<ICustomHabitStore>(),
                Time,
                DefaultZone)
            .CreateAsync(actingUser, input, None));

    public Task<SettingsChangeResult> ChangeSettingsAsync(ActingUser actingUser, GoalId goal, GoalSettingsInput input) =>
        InScopeAsync(services => GoalChanges(services).ChangeSettingsAsync(actingUser, goal, input, None));

    public Task<GoalEndResult> EndGoalAsync(ActingUser actingUser, GoalId goal, GoalOutcome outcome, string? note) =>
        InScopeAsync(services => GoalChanges(services).EndAsync(actingUser, goal, outcome, note, None));

    public Task<AttemptStartResult> StartAttemptAsync(ActingUser actingUser, GoalId goal, NewAttemptInput input) =>
        InScopeAsync(services => GoalChanges(services).StartAttemptAsync(actingUser, goal, input, None));

    // ------------------------------------------------------------ recording, excusals and pauses (existing web use cases)

    public Task<RecordWriteResult> RecordAsync(ActingUser actingUser, GoalId goal, DateOnly date, RecordInput input) =>
        InScopeAsync(services => Recording(services).RecordAsync(actingUser, goal, date, input, None));

    public Task<RecordWriteResult> ChangeRecordAsync(ActingUser actingUser, GoalId goal, RecordId record, RecordInput input) =>
        InScopeAsync(services => Recording(services).ChangeRecordAsync(actingUser, goal, record, input, None));

    public Task<HistoryResult> GetHistoryAsync(ActingUser actingUser, GoalId goal, DateOnly first, DateOnly last) =>
        InScopeAsync(services => Recording(services).GetHistoryAsync(actingUser, goal, first, last, None));

    public Task<ExcuseResult> ExcuseAsync(ActingUser actingUser, GoalId goal, DateOnly date, string? reason) =>
        InScopeAsync(services => new ExcusalService(
                services.GetRequiredService<IRecordStore>(),
                services.GetRequiredService<IGoalStore>(),
                services.GetRequiredService<IAccountStore>(),
                Time)
            .ExcuseAsync(actingUser, goal, date, reason, None));

    public Task<PauseResult> PauseAsync(ActingUser actingUser, GoalId goal, DateOnly first, DateOnly last, string? reason) =>
        InScopeAsync(services => Pauses(services).PauseAsync(actingUser, goal, first, last, reason, None));

    public Task<PausesResult> GetPausesAsync(ActingUser actingUser, GoalId goal) =>
        InScopeAsync(services => Pauses(services).GetPausesAsync(actingUser, goal, None));

    // ------------------------------------------------------------ the free-text-free personal reads (FR-012 to FR-023)

    public Task<McpReadResult<IReadOnlyList<McpCurrentGoal>>> CurrentGoalsAsync(ActingUser actingUser, DateTimeOffset now) =>
        InScopeAsync(services => new McpCurrentGoalReads(Goals(services), Records(services), AccountStore(services))
            .ListAsync(actingUser, now, None));

    public Task<McpReadResult<IReadOnlyList<McpEvaluationResult>>> EvaluationsAsync(
        ActingUser actingUser, McpEvaluationScope scope, DateOnly from, DateOnly through, EvaluationState? state, DateTimeOffset now) =>
        InScopeAsync(services => new McpEvaluationReads(Goals(services), Records(services), AccountStore(services))
            .ListAsync(actingUser, scope, from, through, state, now, None));

    public Task<McpReadResult<McpRangeConsistency>> RangeConsistencyAsync(
        ActingUser actingUser, GoalId goal, int? attempt, DateOnly from, DateOnly through, DateTimeOffset now) =>
        InScopeAsync(services => new McpRangeConsistencyReads(Goals(services), Records(services), AccountStore(services))
            .GetAsync(actingUser, goal, attempt, from, through, now, None));

    public Task<McpReadResult<IReadOnlyList<McpGoalAttempt>>> AttemptsAsync(ActingUser actingUser, GoalId goal, DateTimeOffset now) =>
        InScopeAsync(services => new McpAttemptReads(Goals(services), Records(services), AccountStore(services))
            .ListAttemptsAsync(actingUser, goal, now, None));

    public Task<McpReadResult<IReadOnlyList<McpEndedAttempt>>> GoalHistoryAsync(ActingUser actingUser, DateTimeOffset now) =>
        InScopeAsync(services => new McpAttemptReads(Goals(services), Records(services), AccountStore(services))
            .ListHistoryAsync(actingUser, now, None));

    public Task<McpReadResult<McpPersonalReport>> ReportAsync(ActingUser actingUser, GoalId goal, int? attempt, DateTimeOffset now) =>
        InScopeAsync(services => new McpReportReads(Goals(services), Records(services), AccountStore(services))
            .GetAsync(actingUser, goal, attempt, now, None));

    public void Dispose() => _services.Dispose();

    // ------------------------------------------------------------ composition

    private static IGoalStore Goals(IServiceProvider services) => services.GetRequiredService<IGoalStore>();

    private static IRecordStore Records(IServiceProvider services) => services.GetRequiredService<IRecordStore>();

    private static IAccountStore AccountStore(IServiceProvider services) => services.GetRequiredService<IAccountStore>();

    private static McpCredentialService Credentials(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), services.GetRequiredService<IMcpCredentialStore>());

    private AccountService Accounts(IServiceProvider services) =>
        new(services.GetRequiredService<IAccountStore>(), Time, DefaultZone);

    private AccountAdministrationService AccountAdministration(IServiceProvider services) =>
        new(
            services.GetRequiredService<IAccountAdministrationStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private static CatalogAdministrationService CatalogAdministration(IServiceProvider services) =>
        new(
            services.GetRequiredService<ICatalogHabitStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>());

    private GoalChangeService GoalChanges(IServiceProvider services) =>
        new(services.GetRequiredService<IGoalStore>(), services.GetRequiredService<IAccountStore>(), Time, DefaultZone);

    private RecordingService Recording(IServiceProvider services) =>
        new(
            services.GetRequiredService<IRecordStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time);

    private PauseService Pauses(IServiceProvider services) =>
        new(
            services.GetRequiredService<IRecordStore>(),
            services.GetRequiredService<IGoalStore>(),
            services.GetRequiredService<IAccountStore>(),
            Time,
            DefaultZone);

    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> useCase)
    {
        await using var scope = _services.CreateAsyncScope();
        return await useCase(scope.ServiceProvider);
    }

    /// <summary>Gives services resolved from the container the same supplied time as the use cases.</summary>
    private sealed class CurrentTimeProvider(F014Driver driver) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => driver.Now;
    }
}
