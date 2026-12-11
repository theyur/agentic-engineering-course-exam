using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Application.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HT.Application;

/// <summary>The composition entry point of HT.Application (ADR 0005).</summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Registers the use-case services (scoped, they use the scoped account store), and with TryAdd
    /// <see cref="TimeProvider.System"/> and the UTC <see cref="InstallationTimeZone"/>, so a test can register a fake
    /// clock before or after it, and the host its configured default time zone before it (research R-03).
    /// </summary>
    public static IServiceCollection AddHtApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddScoped<AccountService>();
        services.AddScoped<OperatorService>();
        services.AddScoped<DemoDataService>();
        services.AddScoped<DemoHistoryService>();
        services.AddScoped<DemoReportService>();
        services.AddScoped<DemoPauseService>();
        services.AddScoped<DemoGoalChangeService>();
        services.AddScoped<DemoCommunityService>();
        services.AddScoped<DemoShowcaseService>();
        services.AddScoped<DemoSuggestionService>();
        services.AddScoped<DemoAdministrationService>();
        // Slice 8 (research R-08): the catalog names goals at one time read, so the host builds it with the clock and
        // never falls back to the two-argument constructor. Slice 11 (FR-031, research R-03, ADR 0034): the four services
        // with kept constructors that skip the deactivated check are built explicitly with the constructor that takes the
        // account store, so the host and every test that composes the application never get a kept one. Only the clock
        // and the account store are passed (no kept constructor takes the account store, so only the new one matches);
        // the other stores are resolved by that constructor, so this file names no other store port.
        services.AddScoped(provider => ActivatorUtilities.CreateInstance<CatalogService>(
            provider, provider.GetRequiredService<TimeProvider>(), provider.GetRequiredService<IAccountStore>()));
        services.AddScoped(provider => ActivatorUtilities.CreateInstance<CatalogAdministrationService>(
            provider, provider.GetRequiredService<IAccountStore>()));
        services.AddScoped(provider => ActivatorUtilities.CreateInstance<CustomHabitService>(
            provider, provider.GetRequiredService<IAccountStore>()));
        services.AddScoped<GoalService>();
        services.AddScoped<GoalChangeService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<McpCredentialService>();
        services.AddScoped<McpCurrentGoalReads>();
        services.AddScoped<McpEvaluationReads>();
        services.AddScoped<McpAttemptReads>();
        services.AddScoped<McpReportReads>();
        services.AddScoped<McpRangeConsistencyReads>();
        services.AddScoped<RecordingService>();
        services.AddScoped<ReportService>();
        services.AddScoped<AttemptService>();
        services.AddScoped<ExcusalService>();
        services.AddScoped<PauseService>();
        services.AddScoped<CommunityService>();
        services.AddScoped(provider => ActivatorUtilities.CreateInstance<HabitSuggestionService>(
            provider, provider.GetRequiredService<IAccountStore>()));
        services.AddScoped<SuggestionReviewService>();
        services.AddScoped<AccountAdministrationService>();
        services.AddScoped<FeedbackService>();
        services.AddScoped<FeedbackReviewService>();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton(InstallationTimeZone.From(null));
        return services;
    }
}
