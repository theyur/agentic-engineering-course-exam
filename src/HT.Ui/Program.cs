using HT.Application;
using HT.Application.Accounts;
using HT.Persistence;
using HT.Persistence.Identity;
using HT.Ui.Account;
using HT.Ui.Components;
using HT.Ui.Habits;
using HT.Ui.Mcp;
using HT.Ui.Operator;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Read before the services are built: host settings (UseSetting in host tests) are already visible here.
var connectionString = builder.Configuration.GetConnectionString("HabitTracker");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string 'HabitTracker' is not configured.");
}

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// FR-025, research R-03: the installation's default time zone, registered before AddHtApplication's UTC fallback.
// A value that is not a named time zone gives UTC; StartupTasks logs that fact, never the value.
builder.Services.AddSingleton(InstallationTimeZone.From(builder.Configuration[StartupTasks.DefaultTimeZoneKey]));
builder.Services.AddHtApplication();
builder.Services.AddHtPersistence(connectionString);

// The session is the host's only job (research R-02, R-09).
new IdentityBuilder(typeof(HtUser), builder.Services).AddSignInManager();
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.LoginPath = "/sign-in";
        options.ReturnUrlParameter = "returnUrl";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync,
        };
    })
    // Not used for sign-in: SecurityStampValidator signs this scheme out when it rejects a stale session
    // (HP-007), and an unregistered scheme would throw instead of sending the browser to Sign in.
    .AddCookie(IdentityConstants.TwoFactorRememberMeScheme);
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
builder.Services.AddAuthorization();
builder.Services.AddMcpEndpoint();
builder.Logging.AddFilter("ModelContextProtocol", LogLevel.None);
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Services.AddCascadingAuthenticationState();
// The circuit's session is revalidated against the security stamp every 30 minutes (HP-007).
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddScoped<AccountSession>();
builder.Services.AddScoped<ActingUserAccessor>();
// Interactive pages call each use case in a scope of its own (research R-15).
builder.Services.AddSingleton<UseCaseScope>();

// HP-018 (slice 3 research R-07): the hosted app keeps its session keys in an explicit directory on persistent
// storage, so a restart that is not a deployment or refresh keeps users signed in. Unset (local runs, tests):
// the framework's default key storage, unchanged.
var keysDirectory = builder.Configuration["DataProtection:KeysDirectory"];
if (!string.IsNullOrWhiteSpace(keysDirectory))
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keysDirectory))
        .SetApplicationName("HabitTracker");
}

var app = builder.Build();

await StartupTasks.RunAsync(
    app.Services,
    app.Environment,
    app.Services.GetRequiredService<ILoggerFactory>().CreateLogger(StartupTasks.LoggerCategory));

// Keep browser status re-execution on the root router. The MCP branch disables it for its requests.
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseMcpBoundary();
app.UseWhen(context => !McpEndpoint.IsMcp(context), browser =>
{
    if (!app.Environment.IsDevelopment())
    {
        browser.UseExceptionHandler("/Error", createScopeForErrors: true);
        browser.UseHsts();
    }

    browser.UseHttpsRedirection();
    browser.UseAuthentication();
});

app.UseAuthorization();
app.UseRateLimiter();
app.UseMcpDispatchChecks();
app.UseAntiforgery();

app.MapMcpEndpoint();
app.MapStaticAssets();
app.MapSignOut();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
