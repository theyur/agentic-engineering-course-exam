using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Persistence.Administration;
using HT.Persistence.Community;
using HT.Persistence.Feedback;
using HT.Persistence.Goals;
using HT.Persistence.Habits;
using HT.Persistence.Identity;
using HT.Persistence.Records;
using HT.Persistence.Suggestions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HT.Persistence;

/// <summary>The composition entry point of HT.Persistence (ADR 0003, ADR 0004).</summary>
public static class PersistenceServiceCollectionExtensions
{
    /// <summary>
    /// Registers the database context on SQL Server, Identity's user services with options no stricter than the
    /// domain rules (research R-03), the account store, the habit stores, the demo data store (research R-09) and the
    /// goal store (slice 4 research R-08), the record store (slice 5 research R-05) and the demo history store (slice 5
    /// research R-08), the community store (slice 9 research R-04, ADR 0030), the habit suggestion store (slice 10
    /// research R-04, ADR 0031), the demo suggestion store (slice 10 research R-09, ADR 0032) and the account administration
    /// store (slice 11 research R-02, R-09, ADR 0033).
    /// Adds no token providers, roles or sign-in manager (research R-02). EF Core never logs a database error text:
    /// such a text can carry a custom habit's name (HP-015, research R-14); the stores' own exceptions carry no field
    /// value. Sensitive-data logging stays off.
    /// </summary>
    public static IServiceCollection AddHtPersistence(this IServiceCollection services, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<HtDbContext>(options => options
            .UseSqlServer(connectionString)
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.SaveChangesFailed, RelationalEventId.CommandError)));

        services.AddIdentityCore<HtUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 1;

                // Identity checks characters only when the set is not empty.
                options.User.AllowedUserNameCharacters = string.Empty;
                options.User.RequireUniqueEmail = false;

                options.Lockout.AllowedForNewUsers = false;

                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<HtDbContext>()
            .AddClaimsPrincipalFactory<HtUserClaimsPrincipalFactory>();

        services.Replace(ServiceDescriptor.Scoped<ILookupNormalizer, EmailLookupNormalizer>());
        services.AddScoped<IAccountStore, AccountStore>();
        services.AddScoped<IMcpCredentialStore, McpCredentialStore>();
        services.AddScoped<ICatalogHabitStore, CatalogHabitStore>();
        services.AddScoped<ICustomHabitStore, CustomHabitStore>();
        services.AddScoped<IDemoDataStore, DemoDataStore>();
        services.AddScoped<IDemoHistoryStore, DemoHistoryStore>();
        services.AddScoped<IDemoReportStore, DemoReportStore>();
        services.AddScoped<IDemoPauseStore, DemoPauseStore>();
        services.AddScoped<IDemoGoalChangeStore, DemoGoalChangeStore>();
        services.AddScoped<IDemoCommunityStore, DemoCommunityStore>();
        services.AddScoped<IDemoShowcaseStore, DemoShowcaseStore>();
        services.AddScoped<IDemoSuggestionStore, DemoSuggestionStore>();
        services.AddScoped<IDemoAdministrationStore, DemoAdministrationStore>();
        services.AddScoped<IGoalStore, GoalStore>();
        services.AddScoped<IRecordStore, RecordStore>();
        services.AddScoped<ICommunityStore, CommunityStore>();
        services.AddScoped<IHabitSuggestionStore, HabitSuggestionStore>();
        services.AddScoped<IAccountAdministrationStore, AccountAdministrationStore>();
        services.AddScoped<IFeedbackStore, FeedbackStore>();
        return services;
    }
}
