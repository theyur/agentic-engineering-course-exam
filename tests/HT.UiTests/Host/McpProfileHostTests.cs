using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using HT.Application.Administration;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpProfileHostTests(HostFixture host)
{
    private const string Profile = "/profile";
    private const string Issue = "mcp-issue";
    private const string Revoke = "mcp-revoke";
    internal const string Password = "mcp-profile-test-7";

    [Fact]
    public async Task HP_015_only_an_active_registered_web_account_can_manage_credentials()
    {
        using var browser = host.CreateBrowser();
        var (anonymous, _) = await browser.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.Redirect, anonymous);

        const string admin = "mcp-profile-admin@example.com";
        var administrator = await host.CreateAccountAsync(admin, Password, Role.Administrator);
        using var adminBrowser = host.CreateBrowser();
        await SignInAsync(adminBrowser, admin);
        var (status, html) = await adminBrowser.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Null(Parse(html).QuerySelector("#mcp-access"));

        const string registered = "mcp-profile-forgery@example.com";
        var account = await host.CreateAccountAsync(registered, Password);
        await SignInAsync(browser, registered);
        using var body = new FormUrlEncodedContent([new("_handler", Issue)]);
        using var request = await browser.PostAsync(new Uri(Profile, UriKind.Relative), body);
        Assert.Equal(HttpStatusCode.BadRequest, request.StatusCode);
        var (_, afterForgery) = await browser.GetPageAsync(Profile);
        Assert.Contains("No valid token.", afterForgery, StringComparison.Ordinal);

        await using var scope = host.Services.CreateAsyncScope();
        var administration = scope.ServiceProvider.GetRequiredService<AccountAdministrationService>();
        var deactivated = await administration.DeactivateAsync(
            ActingUser.ForAccount(administrator.Id, Role.Administrator), account.Id, "MCP profile test", CancellationToken.None);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);

        var (deactivatedStatus, deactivatedHtml) = await browser.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.Redirect, deactivatedStatus);
        Assert.Null(Parse(deactivatedHtml).QuerySelector("#mcp-access"));
    }

    [Fact]
    public async Task HP_016_issuance_and_replacement_reveal_once_and_revoke_clears_the_status()
    {
        var activities = new ConcurrentQueue<Activity>();
        using var listener = CaptureActivities(activities);
        const string email = "mcp-profile-lifecycle@example.com";
        await host.CreateAccountAsync(email, Password);
        using var browser = host.CreateBrowser();
        await SignInAsync(browser, email);

        var initial = await browser.GetFormAsync(Profile, Issue);
        Assert.Contains("No valid token.", initial.Html, StringComparison.Ordinal);
        Assert.Contains("Generate token", initial.Html, StringComparison.Ordinal);
        var first = await IssueAsync(browser, initial);

        var current = await browser.GetFormAsync(Profile, Issue);
        Assert.False(current.Html.Contains(first, StringComparison.Ordinal));
        Assert.Contains("Replace token", current.Html, StringComparison.Ordinal);
        var replacement = await IssueAsync(browser, current);
        Assert.True(first != replacement, "Replacing a token returned the original credential.");
        Assert.All(host.Logs.Entries, entry =>
        {
            var diagnostic = entry.Message + entry.Exception?.ToString();
            Assert.False(diagnostic.Contains(first, StringComparison.Ordinal), "Profile diagnostics contained the first issued credential.");
            Assert.False(diagnostic.Contains(replacement, StringComparison.Ordinal), "Profile diagnostics contained the replacement credential.");
        });

        Assert.NotEmpty(activities);
        Assert.All(ActivityValues(activities), value =>
        {
            Assert.False(value?.Contains(first, StringComparison.Ordinal) is true, "Profile telemetry contained the first issued credential.");
            Assert.False(value?.Contains(replacement, StringComparison.Ordinal) is true, "Profile telemetry contained the replacement credential.");
        });

        var revoke = await browser.GetFormAsync(Profile, Revoke);
        using var response = await browser.PostFormAsync(Profile, revoke, []);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Token revoked.", html, StringComparison.Ordinal);
        Assert.Contains("No valid token.", html, StringComparison.Ordinal);
        Assert.Null(Parse(html).QuerySelector("#mcp-issued"));
        Assert.Null(Parse(html).QuerySelector("#mcp-expires"));
    }

    [Fact]
    public async Task HP_010_a_failure_after_generation_displays_only_the_safe_issuance_error()
    {
        const string email = "mcp-profile-fault@example.com";
        await host.CreateAccountAsync(email, Password);
        using var initialBrowser = host.CreateBrowser();
        await SignInAsync(initialBrowser, email);
        var issuedSecret = await IssueAsync(initialBrowser, await initialBrowser.GetFormAsync(Profile, Issue));

        // Use a real issued credential in the fault detail to exercise redaction after generation.
        var activities = new ConcurrentQueue<Activity>();
        using var listener = CaptureActivities(activities);
        var store = new FailingCredentialStore(issuedSecret);
        using var faultHost = host.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.AddSingleton<IMcpCredentialStore>(store)));
        using var browser = faultHost.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });

        await SignInAsync(browser, email);
        var form = await browser.GetFormAsync(Profile, Issue);

        using var response = await browser.PostFormAsync(Profile, form, []);
        var html = await response.Content.ReadAsStringAsync();
        Assert.True(store.WriteAttempted);
        Assert.True(response.Headers.CacheControl?.NoStore is true);
        Assert.NotNull(Parse(html).QuerySelector("#mcp-access [role='alert']"));
        Assert.Null(Parse(html).QuerySelector("#mcp-token"));
        Assert.False(html.Contains(issuedSecret, StringComparison.Ordinal), "The error response exposed an issued credential.");
        Assert.All(host.Logs.Entries, entry =>
            Assert.False((entry.Message + entry.Exception?.ToString()).Contains(issuedSecret, StringComparison.Ordinal),
                "The fault was logged with an issued credential."));
        Assert.NotEmpty(activities);
        Assert.All(ActivityValues(activities), value =>
            Assert.False(value?.Contains(issuedSecret, StringComparison.Ordinal) is true, "Fault telemetry exposed an issued credential."));
    }

    [Fact]
    public async Task HP_028_a_previously_valid_token_has_no_timestamps_at_exact_expiry()
    {
        var issuedAt = new DateTimeOffset(2026, 12, 9, 10, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(issuedAt);
        using var clockHost = host.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.AddSingleton<TimeProvider>(clock);
            services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(
                IdentityConstants.ApplicationScheme, options => options.TimeProvider = clock);
        }));
        using var browser = clockHost.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });

        const string email = "mcp-profile-expiry@example.com";
        await host.CreateAccountAsync(email, Password);
        await SignInAsync(browser, email);
        await IssueAsync(browser, await browser.GetFormAsync(Profile, Issue));

        var (_, validHtml) = await browser.GetPageAsync(Profile);
        var valid = Parse(validHtml);
        Assert.Equal(Iso(issuedAt), valid.QuerySelector("#mcp-issued")?.GetAttribute("datetime"));
        Assert.Equal(Iso(issuedAt.AddDays(30)), valid.QuerySelector("#mcp-expires")?.GetAttribute("datetime"));
        clock.Advance(TimeSpan.FromDays(30));
        await SignInAsync(browser, email);
        var (_, expiredHtml) = await browser.GetPageAsync(Profile);
        var expired = Parse(expiredHtml);
        Assert.Contains("No valid token.", expiredHtml, StringComparison.Ordinal);
        Assert.Null(expired.QuerySelector("#mcp-issued"));
        Assert.Null(expired.QuerySelector("#mcp-expires"));
    }

    private static ActivityListener CaptureActivities(ConcurrentQueue<Activity> activities)
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal),
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activities.Enqueue,
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    private static IEnumerable<string?> ActivityValues(IEnumerable<Activity> activities) =>
        activities.SelectMany(activity => activity.TagObjects.Select(tag => tag.Value?.ToString())
            .Concat(activity.Events.SelectMany(entry => entry.Tags.Select(tag => tag.Value?.ToString()))));

    private static string Iso(DateTimeOffset time) => time.ToString("O", CultureInfo.InvariantCulture);

    private static async Task<string> IssueAsync(HttpClient browser, FormPage form)
    {
        using var response = await browser.PostFormAsync(Profile, form, []);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore is true);
        Assert.Null(response.Headers.Location);
        var body = await response.Content.ReadAsStringAsync();
        var html = Parse(body);
        var token = Assert.IsAssignableFrom<IHtmlInputElement>(html.QuerySelector("#mcp-token")).Value;
        Assert.True(token.Length == 43, "The reveal must contain a canonical token.");
        var occurrences = body.Split(token, StringSplitOptions.None).Length - 1;
        Assert.True(occurrences == 1, "The secret appeared outside the one-time token field.");
        Assert.False(response.RequestMessage?.RequestUri?.AbsoluteUri.Contains(token, StringComparison.Ordinal) is true,
            "The request URL contained the issued credential.");
        Assert.All(response.Headers.Concat(response.Content.Headers).SelectMany(header => header.Value), value =>
            Assert.False(value.Contains(token, StringComparison.Ordinal), "A response header contained the issued credential."));
        Assert.Equal("mcp-token", html.QuerySelector("button[data-ht-copy='mcp-token']")?.GetAttribute("data-ht-copy"));
        Assert.Contains("Copy this token now.", html.QuerySelector("#mcp-access [role='status']")!.TextContent, StringComparison.Ordinal);
        return token;
    }

    internal static async Task SignInAsync(HttpClient browser, string email)
    {
        var form = await browser.GetFormAsync("/sign-in", "sign-in");
        using var response = await browser.PostFormAsync("/sign-in", form,
            [new("Input.Email", email), new("Input.Password", Password)]);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    internal static IHtmlDocument Parse(string html) => new HtmlParser().ParseDocument(html);

    private sealed class FailingCredentialStore(string issuedSecret) : IMcpCredentialStore
    {
        public bool WriteAttempted { get; private set; }

        public Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken) =>
            Task.FromResult<McpCredentialSlot?>(new McpCredentialSlot(null, null));

        public Task<bool> ReplaceAsync(AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt,
            CancellationToken cancellationToken)
        {
            WriteAttempted = true;
            throw new InvalidOperationException(issuedSecret);
        }

        public Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
