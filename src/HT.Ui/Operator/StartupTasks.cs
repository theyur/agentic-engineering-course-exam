using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Persistence;

namespace HT.Ui.Operator;

/// <summary>
/// The operator steps the host runs after <c>Build()</c> and before <c>Run()</c> (ADR 0007, research R-11).
/// Each step runs in its own scope and its own <c>try/catch</c>; a fault is logged without secrets and the start
/// goes on (HP-018, HP-021, HP-022). Log lines: contracts/host.md, written by source-generated log methods.
/// </summary>
internal static partial class StartupTasks
{
    /// <summary>The logger category of the operator log.</summary>
    public const string LoggerCategory = "HT.Ui.Operator.StartupTasks";

    /// <summary>The configuration keys of the first administrator (research R-11), kept out of source control.</summary>
    public const string AdministratorEmailKey = "Operator:AdministratorEmail";

    public const string AdministratorPasswordKey = "Operator:AdministratorPassword";

    /// <summary>The configuration key of the demo password (research R-11), kept out of source control.</summary>
    public const string DemoPasswordKey = "Operator:DemoPassword";

    /// <summary>The configuration key of the installation's default time zone (slice 4 research R-03); not a secret.</summary>
    public const string DefaultTimeZoneKey = "Operator:DefaultTimeZone";

    public static async Task RunAsync(IServiceProvider services, IHostEnvironment environment, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(logger);

        // Slice 4 contracts/host.md: only a configured value that is not a named time zone is reported, never the value.
        if (services.GetRequiredService<InstallationTimeZone>().IsConfiguredValueIgnored)
        {
            LogDefaultTimeZoneIgnored(logger);
        }

        if (environment.IsDevelopment())
        {
            await RunStepAsync("Schema migrations", logger, async () =>
            {
                var count = await HtDatabase.MigrateAsync(services, CancellationToken.None);
                LogMigrationsApplied(logger, count);
            });
        }

        await RunStepAsync("Administrator creation", logger, () => CreateAdministratorAsync(services, logger));
        await RunStepAsync("Demo loading", logger, () => LoadDemoDataAsync(services, logger));
        await RunStepAsync("Demo history loading", logger, () => LoadDemoHistoryAsync(services, logger));
        await RunStepAsync("Demo report loading", logger, () => LoadDemoReportAsync(services, logger));
        await RunStepAsync("Demo pause loading", logger, () => LoadDemoPausesAsync(services, logger));
        await RunStepAsync("Demo goal-change loading", logger, () => LoadDemoGoalChangesAsync(services, logger));
        await RunStepAsync("Demo community loading", logger, () => LoadDemoCommunityAsync(services, logger));
        await RunStepAsync("Demo suggestion loading", logger, () => LoadDemoSuggestionsAsync(services, logger));
        await RunStepAsync("Demo administration loading", logger, () => LoadDemoAdministrationAsync(services, logger));
        await RunStepAsync("Demo showcase loading", logger, () => LoadDemoShowcaseAsync(services, logger));
    }

    // Slice 12 HP-001: at every start, right after demo administration loading (ADR 0036). The demo password, from the
    // same key, is passed on and never logged.
    private static async Task LoadDemoShowcaseAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoShowcaseService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoShowcaseLoadingOutcome.Loaded)
        {
            LogDemoShowcaseLoading(logger, result.Message);
            return;
        }

        // Slice 12 contracts/host.md "Log lines": demo community loading's templates, the account line, then for a
        // created account its goal line and its record line; "already exists" and "public display name already taken"
        // have no further line. The results name the demo email and a result text only, never a public display name,
        // goal, habit, note, reason or record (FR-003, HP-005).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // Slice 11 HP-008: at every start, right after demo suggestion loading (ADR 0035). The demo password, from the same
    // key, is passed on and never logged.
    private static async Task LoadDemoAdministrationAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoAdministrationService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoAdministrationLoadingOutcome.Loaded)
        {
            LogDemoAdministrationLoading(logger, result.Message);
            return;
        }

        // Slice 11 contracts/host.md "Startup task": one account line each, naming the demo email and the result text
        // only, never a feedback message, internal note or deactivation reason (HP-010).
        foreach (var account in result.Accounts)
        {
            LogDemoAccount(logger, account.Email, account.Message);
        }
    }

    // Slice 10 HP-008: at every start, right after demo community loading (ADR 0032). The demo password, from the same
    // key, is passed on and never logged.
    private static async Task LoadDemoSuggestionsAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoSuggestionService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoSuggestionLoadingOutcome.Loaded)
        {
            LogDemoSuggestionLoading(logger, result.Message);
            return;
        }

        // Slice 10 contracts/host.md "Startup task": the account line, then for a created account its custom-habit line and
        // its suggestion line; "already exists" and "catalog habit name already taken" have no further line. The results
        // name the demo email and a result text only, never a habit, message, reason or account name (FR-030, HP-013).
        foreach (var account in result.Accounts)
        {
            LogDemoAccount(logger, account.Email, account.Message);
            if (account.CustomHabitsMessage is { } customHabits)
            {
                LogDemoCustomHabits(logger, account.Email, customHabits);
            }

            if (account.SuggestionsMessage is { } suggestions)
            {
                LogDemoSuggestions(logger, account.Email, suggestions);
            }
        }
    }

    // Slice 9 HP-009: at every start, right after demo goal-change loading (ADR 0029). The demo password, from the same
    // key, is passed on and never logged.
    private static async Task LoadDemoCommunityAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoCommunityService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoCommunityLoadingOutcome.Loaded)
        {
            LogDemoCommunityLoading(logger, result.Message);
            return;
        }

        // Slice 9 contracts/host.md "Operator log": demo goal-change loading's templates, the account line, then for a
        // created account its goal line and its record line; "already exists" and "public display name already taken"
        // have no further line. The results name the demo email and a result text only, never a public display name,
        // goal, habit or record (FR-031, HP-009).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // Slice 8 HP-011: at every start, right after demo pause loading (ADR 0026). The demo password, from the same key,
    // is passed on and never logged.
    private static async Task LoadDemoGoalChangesAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoGoalChangeService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoGoalChangeLoadingOutcome.Loaded)
        {
            LogDemoGoalChangeLoading(logger, result.Message);
            return;
        }

        // Slice 8 contracts/host.md "Operator log": demo pause loading's templates, the account line, then for a created
        // account its goal line and its record line. The results name the demo email and a result text only, never a
        // goal, habit, note, outcome, unit or amount (FR-031, HP-010).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // Slice 7 HP-010: at every start, right after demo report loading (ADR 0023). The demo password, from the same key,
    // is passed on and never logged.
    private static async Task LoadDemoPausesAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoPauseService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoPauseLoadingOutcome.Loaded)
        {
            LogDemoPauseLoading(logger, result.Message);
            return;
        }

        // Slice 7 contracts/host.md "Operator log": demo report loading's templates, the account line, then for a created
        // account its goal line and its record line. The results name the demo email and a result text only, never a
        // goal, habit, note, reason, unit or amount (FR-031, HP-009).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // Slice 6 HP-011: at every start, right after demo history loading (ADR 0021). The demo password, from the same key,
    // is passed on and never logged.
    private static async Task LoadDemoReportAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoReportService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoReportLoadingOutcome.Loaded)
        {
            LogDemoReportLoading(logger, result.Message);
            return;
        }

        // Slice 6 contracts/host.md "Operator log": demo history loading's templates, the account line, then for a created
        // account its goal line and its record line. The results name the demo email and a result text only, never a
        // goal, habit, note, unit or amount (FR-032, HP-007).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // HP-021, HP-017: at every start, right after administrator creation. The demo password is passed on and never logged.
    private static async Task LoadDemoDataAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoDataService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoLoadingOutcome.Loaded)
        {
            LogDemoLoading(logger, result.Message);
            return;
        }

        // Slice 4 HP-013, in the order of the work (FR-040): the catalog line once, first; then per demo email its account
        // line, its custom-habit line and its goal line. The results name the demo email and a result text only, never
        // a goal, habit or account name, setting, unit or amount.
        if (result.Catalog is { } catalog)
        {
            LogDemoCatalog(logger, catalog.Message);
        }

        foreach (var account in result.Accounts)
        {
            LogDemoAccount(logger, account.Email, account.Message);
            if (account.CustomHabits is { } customHabits)
            {
                LogDemoCustomHabits(logger, account.Email, customHabits.Message);
            }

            if (account.Goals is { } goals)
            {
                LogDemoGoals(logger, account.Email, goals.Message);
            }
        }
    }

    // HP-007: at every start, right after demo loading (ADR 0018). The demo password is passed on and never logged.
    private static async Task LoadDemoHistoryAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<DemoHistoryService>()
            .LoadAsync(configuration[DemoPasswordKey], CancellationToken.None);

        if (result.Outcome != DemoHistoryLoadingOutcome.Loaded)
        {
            LogDemoHistoryLoading(logger, result.Message);
            return;
        }

        // Slice 5 contracts/host.md: the account line, with demo loading's template, then for a created account its goal
        // line and its record line; no custom-habit line. The results name the demo email and a result text only, never
        // a goal, habit, note, unit or amount (HP-006).
        foreach (var account in result.Accounts)
        {
            LogHistoryAccountLines(logger, account.Email, account.Message, account.Goals, account.Records);
        }
    }

    // The lines of one account of demo history, demo report, demo pause, demo goal-change or demo community loading: the account line,
    // then for a created account its goal line and its record line. They name the demo email and a result text only.
    private static void LogHistoryAccountLines(
        ILogger logger, string email, string message, DemoGoalsResult? goals, DemoRecordsResult? records)
    {
        LogDemoAccount(logger, email, message);
        if (goals is not null)
        {
            LogDemoGoals(logger, email, goals.Message);
        }

        if (records is not null)
        {
            LogDemoRecords(logger, email, records.Message);
        }
    }

    // HP-018: at every start. The password is passed on and never logged.
    private static async Task CreateAdministratorAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var email = configuration[AdministratorEmailKey];

        await using var scope = services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<OperatorService>()
            .CreateAdministratorAsync(email, configuration[AdministratorPasswordKey], CancellationToken.None);

        if (string.IsNullOrWhiteSpace(email))
        {
            LogAdministratorCreation(logger, result.Message);
        }
        else
        {
            var configuredEmail = email.Trim();
            LogAdministratorCreationFor(logger, result.Message, configuredEmail);
        }
    }

    private static async Task RunStepAsync(string step, ILogger logger, Func<Task> run)
    {
        try
        {
            await run();
        }
        catch (Exception exception) // A fault in one step must not stop the start (HP-018, HP-021).
        {
            LogStepFailed(logger, exception, step);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Default time zone: not a named time zone, using UTC")]
    private static partial void LogDefaultTimeZoneIgnored(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Schema migrations applied: {Count}")]
    private static partial void LogMigrationsApplied(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Administrator creation: {Result}")]
    private static partial void LogAdministratorCreation(ILogger logger, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Administrator creation: {Result} ({Email})")]
    private static partial void LogAdministratorCreationFor(ILogger logger, string result, string email);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo loading: {Result}")]
    private static partial void LogDemoLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo account {Email}: {Result}")]
    private static partial void LogDemoAccount(ILogger logger, string email, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo custom habits {Email}: {Result}")]
    private static partial void LogDemoCustomHabits(ILogger logger, string email, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo goals {Email}: {Result}")]
    private static partial void LogDemoGoals(ILogger logger, string email, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo catalog: {Result}")]
    private static partial void LogDemoCatalog(ILogger logger, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo history loading: {Result}")]
    private static partial void LogDemoHistoryLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo report loading: {Result}")]
    private static partial void LogDemoReportLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo pause loading: {Result}")]
    private static partial void LogDemoPauseLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo goal-change loading: {Result}")]
    private static partial void LogDemoGoalChangeLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo community loading: {Result}")]
    private static partial void LogDemoCommunityLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo suggestion loading: {Result}")]
    private static partial void LogDemoSuggestionLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo administration loading: {Result}")]
    private static partial void LogDemoAdministrationLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo showcase loading: {Result}")]
    private static partial void LogDemoShowcaseLoading(ILogger logger, string? result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo suggestions {Email}: {Result}")]
    private static partial void LogDemoSuggestions(ILogger logger, string email, string result);

    [LoggerMessage(Level = LogLevel.Information, Message = "Demo records {Email}: {Result}")]
    private static partial void LogDemoRecords(ILogger logger, string email, string result);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Step} failed; the app starts without it")]
    private static partial void LogStepFailed(ILogger logger, Exception exception, string step);
}
