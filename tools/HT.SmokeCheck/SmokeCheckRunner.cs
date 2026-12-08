using System.Collections.Frozen;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Application.Suggestions;
using HT.Domain.Community;
using HT.Domain.Evaluation;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Reports;

namespace HT.SmokeCheck;

/// <summary>
/// The checks of contracts/smoke-check.md, in order, over a client factory: each call gives a new client with its own
/// cookies (the tool's handler, or the in-process host's <c>CreateBrowser</c>). Writes one line per check, the
/// <c>TIMING</c> line and the <c>RESULT</c> line. A <c>FAIL</c> reason never contains a password, the administrator
/// email or page content.
/// </summary>
public sealed class SmokeCheckRunner(Func<HttpClient> createClient, SmokeCheckOptions options, TextWriter output)
{
    /// <summary>The first <c>h1</c> of the visitor Home (<c>src/HT.Ui/Components/Pages/Home.razor</c>).</summary>
    public const string VisitorHomeHeading = "Keep the habits you choose";

    /// <summary>How every failed check line starts.</summary>
    public const string FailPrefix = "FAIL ";

    private const string SignInPath = "/sign-in";
    private const string SignInHandler = "sign-in";
    private const string CatalogPath = "/catalog";
    private const string AdminPath = "/admin";
    private const string CustomHabitsPath = "/custom-habits";
    private const string GoalsPath = "/goals";
    private const string ProfilePath = "/profile";

    /// <summary>The title of the goal page's History card (<c>HistoryCard.razor</c>), whose text check 6 reads.</summary>
    private const string HistoryTitle = "History";

    /// <summary>The GoalStats card's consistency label (<c>GoalStats.razor</c>), which check 6 finds (slice 6 HP-008).</summary>
    private const string ConsistencyLabel = "Consistency";

    /// <summary>The Home's StatTile labels (<c>TodayPanel.razor</c>) that checks 6 and 7 find (slice 6 HP-008).</summary>
    private const string DueNowLabel = "Due now";

    private const string MissedThisWeekLabel = "Missed this week";

    /// <summary>The position of "Strength training, 2 times a week" in <see cref="DemoReport.GoalNames"/>, whose page check 7 reads.</summary>
    private const int StrengthTrainingIndex = 1;

    private const string HomePath = "/";

    /// <summary>The Goals page's Paused tab (slice 7 HP-004), which check 8 reads.</summary>
    private const string PausedTabPath = "/goals?tab=paused";

    /// <summary>The position of "Meditation, 10 min daily" in <see cref="DemoPauses.GoalNames"/>, whose page check 8 reads.</summary>
    private const int MeditationIndex = 0;

    /// <summary>The position of "Drinking water, 8 glasses a day" in <see cref="DemoPauses.GoalNames"/>, which check 8 finds on the Paused tab.</summary>
    private const int DrinkingWaterIndex = 1;

    /// <summary>The Goals page's Ended tab (slice 8 HP-005), which check 9 reads.</summary>
    private const string EndedTabPath = "/goals?tab=ended";

    /// <summary>The Profile's Goal history tab (slice 8 HP-006), which check 9 reads.</summary>
    private const string GoalHistoryTabPath = "/profile?tab=history";

    /// <summary>The label of the Profile's Goal history DataTable (<c>Profile.razor</c>), which check 9 reads (slice 8 HP-006).</summary>
    private const string GoalHistoryLabel = "Goal history";

    /// <summary>The Community page (slice 9 HP-002), which check 10 reads as an anonymous visitor and check 13 signed in (slice 12 HP-004).</summary>
    private const string CommunityPath = "/community";

    /// <summary>The Profile's Community tab (slice 9 HP-003), which check 10 reads signed in as <see cref="DemoCommunity.FirstEmail"/>.</summary>
    private const string CommunityTabPath = "/profile?tab=community";

    /// <summary>The Suggestions page (slice 10 HP-005), which check 11 reads signed in as the configured administrator.</summary>
    private const string SuggestionsPath = "/admin/suggestions";

    /// <summary>The Feedback tab with the filter All (slice 11 HP-003, contracts/host.md "Feedback tab"), which check 12 reads.</summary>
    private const string FeedbackAllPath = "/admin/feedback?filter=all";

    /// <summary>The Accounts tab (slice 11 HP-004), which check 12 reads with its default filter All.</summary>
    private const string AccountsPath = "/admin/accounts";

    /// <summary>The name of the session cookie a sign-in issues; check 12 expects none for the deactivated demo account.</summary>
    private const string SessionCookieName = ".AspNetCore.Identity.Application";

    /// <summary>The title of the goal page's Settings card (<c>GoalSettingsCard.razor</c>), whose text check 9 reads.</summary>
    private const string SettingsTitle = "Settings";

    /// <summary>The position of "Reading, 20 min daily" in <see cref="DemoGoalChanges.GoalNames"/>, whose page check 9 reads.</summary>
    private const int ChangedReadingIndex = 0;

    /// <summary>The position of "Meditation, 5 min daily" in <see cref="DemoGoalChanges.GoalNames"/>, whose page check 9 reads.</summary>
    private const int RestartedMeditationIndex = 1;

    /// <summary>The position of "Sugar, at most 1 sweet a day" in <see cref="DemoGoalChanges.GoalNames"/>, which check 9 finds on the Ended tab.</summary>
    private const int EndedSugarIndex = 2;

    /// <summary>
    /// The goal pages of check 6 and their expected texts, all from <c>HT.Application</c> (slice 5 research R-10): the
    /// History card of "Reading" (<see cref="DemoHistory.GoalNames"/>[0], a daily commitment) holds Met, Failed, Pending,
    /// Due today, the partial amount and the note; the one of "Yoga" ([2], a per-week period) holds Failed and Missed.
    /// On any weekday these lie in the card's first 10 rows. Slice 6 (HP-008, research R-11): "Reading"'s page also has
    /// the stat labels "Consistency" and "Streak, commitments", matched only among its stat labels.
    /// </summary>
    private static readonly IReadOnlyList<HistoryPage> HistoryPages =
    [
        new(0,
        [
            RecordingText.State(EvaluationState.Met, GoalScheduleKind.CommitmentBased, null),
            RecordingText.State(EvaluationState.Failed, GoalScheduleKind.CommitmentBased, null),
            RecordingText.State(EvaluationState.Pending, GoalScheduleKind.CommitmentBased, null),
            RecordingText.State(EvaluationState.Due, GoalScheduleKind.CommitmentBased, null),
            RecordingText.Amount(Measurement.Duration, null, DemoHistory.PartialMinutes),
            DemoHistory.ReadingNote,
        ],
        [ConsistencyLabel, ReportText.StreakLabel(StreakUnit.Commitments)]),
        new(2,
        [
            RecordingText.State(EvaluationState.Failed, GoalScheduleKind.PeriodBased, SchedulePeriod.Week),
            RecordingText.State(EvaluationState.Missed, GoalScheduleKind.PeriodBased, SchedulePeriod.Week),
        ],
        []),
    ];

    /// <summary>The stat label check 7 finds on "Strength training"'s page: "Streak, weeks" (slice 6 HP-008, research R-11).</summary>
    private static readonly string WeeksStreakLabel = ReportText.StreakLabel(StreakUnit.Weeks);

    /// <summary>The StatusChip word check 7 finds on demo5's Home: "Missed" (slice 6 HP-008).</summary>
    private static readonly string MissedChip = ReportText.State(EvaluationState.Missed, GoalScheduleKind.PeriodBased, SchedulePeriod.Day);

    /// <summary>The StatusChip word check 8 finds on "Meditation"'s page: "Excused" (slice 7 HP-011).</summary>
    private static readonly string ExcusedChip = ReportText.State(EvaluationState.Excused, GoalScheduleKind.CommitmentBased, null);

    /// <summary>
    /// How the meta text of a paused goal starts, "Paused until " (slice 7 HP-004, HP-011): <see cref="ReportText.PausedUntil"/>
    /// without its date, so the text is not typed in the tool and the check holds whatever the hosted run date is.
    /// </summary>
    private static readonly string PausedUntilPrefix = PausedUntilWithoutDate(new DateOnly(2026, 11, 22));

    /// <summary>
    /// How the attempt line of "Meditation, 5 min daily" starts, "Attempt 2 · started " (slice 8 HP-001, HP-012):
    /// <see cref="ReportText.AttemptStarted"/> for the number of its latest attempt in <see cref="DemoGoalChanges.For"/>,
    /// without its date, so no text is typed in the tool and the check holds whatever the hosted run date is.
    /// </summary>
    private static readonly string RestartedAttemptPrefix = AttemptStartedWithoutDate(new DateOnly(2026, 11, 22));

    /// <summary>
    /// How the Settings card's row of the later settings starts, "From " (slice 8 HP-001, HP-012): <see cref="ReportText.From"/>
    /// without its date.
    /// </summary>
    private static readonly string FromPrefix = FromWithoutDate(new DateOnly(2026, 11, 22));

    /// <summary>The outcome check 9 finds in the Goal history: "Abandoned", that of "Meditation"'s ended attempt 1 (slice 8 FR-031).</summary>
    private static readonly string AbandonedOutcome = ReportText.OutcomeText(Outcome.Abandoned);

    /// <summary>
    /// How the review card's sender line starts for the sender of the queue's entry with a message, "from Demo Hana · "
    /// (slice 10 HP-009): <see cref="SuggestionTexts.From"/> without its date, so no text is typed in the tool.
    /// </summary>
    private static readonly string ReviewSenderPrefix = FromSenderWithoutDate(ReviewedEntry().Sender, new DateOnly(2026, 12, 3));

    /// <summary>
    /// Every text <see cref="DateTexts.DayMonth"/> writes, mapped to its month and day, over a leap year so that
    /// "29 Feb" is one of them: check 11 reads the dates on <c>/admin/suggestions</c> back with it (research R-12).
    /// </summary>
    private static readonly FrozenDictionary<string, (int Month, int Day)> DayMonths = Enumerable
        .Range(0, 366)
        .Select(offset => new DateOnly(2000, 1, 1).AddDays(offset))
        .ToFrozenDictionary(date => DateTexts.DayMonth(date), date => (date.Month, date.Day), StringComparer.Ordinal);

    /// <summary>The pause between two tries of check 1, shortened to the warm-up time that is left.</summary>
    private static readonly TimeSpan RetryPause = TimeSpan.FromSeconds(5);

    private static readonly HashSet<HttpStatusCode> RedirectStatuses =
    [
        HttpStatusCode.MovedPermanently,
        HttpStatusCode.Found,
        HttpStatusCode.TemporaryRedirect,
        HttpStatusCode.PermanentRedirect,
    ];

    private readonly Func<HttpClient> _createClient = createClient ?? throw new ArgumentNullException(nameof(createClient));
    private readonly SmokeCheckOptions _options = options ?? throw new ArgumentNullException(nameof(options));
    private readonly TextWriter _output = output ?? throw new ArgumentNullException(nameof(output));

    /// <summary>Runs every check, writes the lines and returns the outcome.</summary>
    public async Task<SmokeCheckResult> RunAsync()
    {
        var lines = new List<string>();

        var home = await CheckHomeAsync().ConfigureAwait(false);
        await WriteCheckAsync(lines, home.Line).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckHttpsRedirectAsync().ConfigureAwait(false)).ConfigureAwait(false);

        await WriteCheckAsync(lines, await CheckCatalogAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckAdministratorAsync().ConfigureAwait(false)).ConfigureAwait(false);

        // The "later" timing comes from the first demo account that signs in.
        LaterTiming? later = null;
        foreach (var email in DemoDataService.DemoEmails)
        {
            var demo = await CheckDemoAccountAsync(email, measureLater: later is null).ConfigureAwait(false);
            await WriteCheckAsync(lines, demo.Line).ConfigureAwait(false);
            later ??= demo.Later;
        }

        await WriteCheckAsync(lines, await CheckDemoHistoryAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoReportAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoPauseAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoGoalChangesAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoCommunityAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoSuggestionsAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoAdministrationAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await WriteCheckAsync(lines, await CheckDemoShowcaseAsync().ConfigureAwait(false)).ConfigureAwait(false);

        var laterMilliseconds = later?.Milliseconds;
        var laterRequests = later?.Requests ?? 0;
        var timing = TimingLine(home.FirstMilliseconds, home.FirstRetried, laterMilliseconds, laterRequests);
        var result = new SmokeCheckResult(lines, timing, home.FirstMilliseconds, home.FirstRetried, laterMilliseconds, laterRequests);
        await _output.WriteLineAsync(timing).ConfigureAwait(false);
        await _output.WriteLineAsync(result.Passed ? "RESULT PASS" : "RESULT FAIL").ConfigureAwait(false);
        return result;
    }

    /// <summary>
    /// The <c>TIMING</c> line (contracts/smoke-check.md "Timings"): <c>first</c> with <c>(retried)</c> when check 1's
    /// first request did not get the visitor Home, and <c>later</c>, or <c>later n/a</c> when no demo account signed in.
    /// </summary>
    internal static string TimingLine(long firstMilliseconds, bool firstRetried, long? laterMilliseconds, int laterRequests)
    {
        var first = string.Create(CultureInfo.InvariantCulture, $"first {firstMilliseconds} ms{(firstRetried ? " (retried)" : string.Empty)}");
        var later = laterMilliseconds is { } milliseconds
            ? string.Create(CultureInfo.InvariantCulture, $"later {milliseconds} ms ({laterRequests} requests)")
            : "later n/a";
        return $"TIMING {first}, {later}";
    }

    private async Task WriteCheckAsync(List<string> lines, string line)
    {
        lines.Add(line);
        await _output.WriteLineAsync(line).ConfigureAwait(false);
    }

    /// <summary>
    /// Check 1 <c>home</c>: <c>GET /</c> until it returns 200 with the visitor Home, or until the warm-up time ends.
    /// Records the duration of the first request, from sending to the full response, whether it succeeded or not.
    /// </summary>
    private async Task<(string Line, long FirstMilliseconds, bool FirstRetried)> CheckHomeAsync()
    {
        using var client = _createClient();
        var clock = Stopwatch.StartNew();
        long? firstMilliseconds = null;
        var firstSucceeded = false;

        while (true)
        {
            var started = clock.Elapsed;
            var problem = await TryHomeAsync(client).ConfigureAwait(false);
            if (firstMilliseconds is null)
            {
                firstMilliseconds = (long)(clock.Elapsed - started).TotalMilliseconds;
                firstSucceeded = problem is null;
            }

            if (problem is null)
            {
                return ("PASS home", firstMilliseconds.Value, !firstSucceeded);
            }

            var remaining = _options.WarmUp - clock.Elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                var seconds = (long)_options.WarmUp.TotalSeconds;
                return (string.Create(CultureInfo.InvariantCulture, $"{FailPrefix}home: no visitor Home within {seconds} s (last try: {problem})"),
                    firstMilliseconds.Value, !firstSucceeded);
            }

            await Task.Delay(remaining < RetryPause ? remaining : RetryPause).ConfigureAwait(false);
        }
    }

    /// <summary>One try of check 1: null when <c>GET /</c> gave the visitor Home, otherwise what it gave instead.</summary>
    private static async Task<string?> TryHomeAsync(HttpClient client)
    {
        try
        {
            using var response = await client.GetAsync(new Uri("/", UriKind.Relative)).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                return StatusText(response.StatusCode);
            }

            var html = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return PageReader.ReadFirstHeading(html) == VisitorHomeHeading ? null : "200 without the visitor Home";
        }
        catch (HttpRequestException exception)
        {
            return $"no response ({exception.HttpRequestError})";
        }
        catch (TaskCanceledException)
        {
            return "no response in time";
        }
    }

    /// <summary>
    /// Check 2 <c>https-redirect</c>: <c>GET http://&lt;host&gt;/</c> returns 301, 302, 307 or 308 with
    /// <c>Location</c> <c>https://&lt;host&gt;/</c>. Skipped with <c>--skip-http-redirect</c>.
    /// </summary>
    private async Task<string> CheckHttpsRedirectAsync()
    {
        const string name = "https-redirect";
        if (_options.SkipHttpRedirect)
        {
            return $"SKIP {name}";
        }

        var httpAddress = new UriBuilder(_options.BaseUrl) { Scheme = Uri.UriSchemeHttp, Port = -1, Path = "/" }.Uri;
        try
        {
            using var client = _createClient();
            using var response = await client.GetAsync(httpAddress).ConfigureAwait(false);
            if (!RedirectStatuses.Contains(response.StatusCode))
            {
                return $"{FailPrefix}{name}: {StatusText(response.StatusCode)}, not a redirect";
            }

            return IsHttpsRoot(response.Headers.Location)
                ? $"PASS {name}"
                : $"{FailPrefix}{name}: the redirect does not go to the https:// address";
        }
        catch (HttpRequestException exception)
        {
            return $"{FailPrefix}{name}: no response ({exception.HttpRequestError})";
        }
        catch (TaskCanceledException)
        {
            return $"{FailPrefix}{name}: no response in time";
        }
    }

    /// <summary>True when the location is the root of the published https:// address.</summary>
    private bool IsHttpsRoot(Uri? location) =>
        location is { IsAbsoluteUri: true }
        && location.Scheme == Uri.UriSchemeHttps
        && string.Equals(location.Host, _options.BaseUrl.Host, StringComparison.OrdinalIgnoreCase)
        && location.Port == _options.BaseUrl.Port
        && location.AbsolutePath == "/";

    /// <summary>
    /// Check 3 <c>catalog</c>: anonymous <c>GET /catalog</c> shows the name of every Published habit of
    /// <see cref="SeedCatalog.Habits"/>, whatever else it shows.
    /// </summary>
    private async Task<string> CheckCatalogAsync()
    {
        const string name = "catalog";
        var expected = SeedCatalog.Habits
            .Where(habit => habit.State == CatalogHabitState.Published)
            .Select(habit => habit.Definition.Name.Value)
            .ToList();

        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            using var response = await client.GetAsync(new Uri(CatalogPath, UriKind.Relative)).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                return $"{FailPrefix}{name}: GET {CatalogPath} gave {StatusText(response.StatusCode)}";
            }

            var html = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return NamesLine(name, PageReader.ReadHabitNames(html), expected, "Published seed habits");
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Check 4 <c>administrator</c>: the configured administrator signs in on a new client and <c>GET /admin</c>
    /// returns 200. The line names the word <c>administrator</c>, never the email.
    /// </summary>
    private async Task<string> CheckAdministratorAsync()
    {
        const string name = "administrator";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, _options.AdministratorEmail, _options.AdministratorPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            using var response = await client.GetAsync(new Uri(AdminPath, UriKind.Relative)).ConfigureAwait(false);
            return response.StatusCode == HttpStatusCode.OK
                ? $"PASS {name}"
                : $"{FailPrefix}{name}: GET {AdminPath} gave {StatusText(response.StatusCode)}";
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Check 5 <c>demo &lt;email&gt;</c>: the demo account signs in on a new client with the demo password, then
    /// <c>GET /custom-habits</c> shows the name of every habit of <see cref="DemoCustomHabits.For"/>, <c>GET /goals</c>
    /// the name of every goal of <see cref="DemoGoals.DisplayNames"/>, and, for an account with a name
    /// (<see cref="DemoAccounts.NameFor"/>, demo1), <c>GET /profile</c> that name as its first heading (slice 4
    /// HP-018). Every page is read; the line counts the expected names of all of them, and a <c>FAIL</c> names the first
    /// part that misses, in that order. With <paramref name="measureLater"/>, also measures the <c>later</c> timing
    /// (contracts/smoke-check.md "Timings"): <c>GET /custom-habits</c> together with every stylesheet and script the
    /// page links, fetched one after another with the account's cookie.
    /// </summary>
    private async Task<(string Line, LaterTiming? Later)> CheckDemoAccountAsync(string email, bool measureLater)
    {
        var name = $"demo {email}";
        var expectedHabits = DemoCustomHabits.For(email).Select(habit => habit.Name.Value).ToList();
        var expectedGoals = DemoGoals.DisplayNames(email);
        var expectedAccountName = DemoAccounts.NameFor(email);
        LaterTiming? later = null;

        var line = await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, email, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            var clock = Stopwatch.StartNew();
            var (habitsStatus, habitsHtml) = await GetPageAsync(client, CustomHabitsPath).ConfigureAwait(false);
            if (measureLater)
            {
                var assets = await FetchAssetsAsync(client, habitsHtml).ConfigureAwait(false);
                later = new LaterTiming((long)clock.Elapsed.TotalMilliseconds, 1 + assets);
            }

            List<NamesPart> parts =
            [
                NamesPart.Of(CustomHabitsPath, habitsStatus, PageReader.ReadHabitNames(habitsHtml), expectedHabits, "custom habits"),
            ];

            var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
            parts.Add(NamesPart.Of(GoalsPath, goalsStatus, PageReader.ReadGoalNames(goalsHtml), expectedGoals, "goals"));

            if (expectedAccountName is not null)
            {
                var (profileStatus, profileHtml) = await GetPageAsync(client, ProfilePath).ConfigureAwait(false);
                parts.Add(NamesPart.OfAccountName(profileStatus, PageReader.ReadFirstHeading(profileHtml), expectedAccountName));
            }

            return PartsLine(name, parts);
        }).ConfigureAwait(false);

        return (line, later);
    }

    /// <summary>
    /// Check 6 <c>demo history &lt;email&gt;</c> (slice 5 HP-008, SC-005, research R-10): <see cref="DemoHistoryService.DemoEmail"/>
    /// signs in on a new client with the demo password, <c>GET /goals</c> shows the 3 names of
    /// <see cref="DemoHistory.GoalNames"/>, and the History card of each goal page of <see cref="HistoryPages"/>, reached
    /// through the goal's link on Goals, contains its expected texts as ordinal substrings: 11 expected texts. Slice 6
    /// (HP-008, research R-11) adds 3: the stat labels "Consistency" and "Streak, commitments" among the stat labels of
    /// "Reading"'s page, and "Due now" among the Home's tile labels, each matched whole: 14 in all. Every page is read; a
    /// <c>FAIL</c> names the first part that misses, in that order. A goal page is named by its position in
    /// <see cref="DemoHistory.GoalNames"/>, never by its name or its path, which holds an identifier read from the page;
    /// no name, note or amount is printed.
    /// </summary>
    private async Task<string> CheckDemoHistoryAsync()
    {
        var name = $"demo history {DemoHistoryService.DemoEmail}";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, DemoHistoryService.DemoEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
            IReadOnlyList<GoalLink> links = goalsStatus == HttpStatusCode.OK ? PageReader.ReadGoalLinks(goalsHtml) : [];
            List<NamesPart> parts =
            [
                NamesPart.Of(GoalsPath, goalsStatus, [.. links.Select(link => link.Name)], DemoHistory.GoalNames, "goal names"),
            ];

            foreach (var page in HistoryPages)
            {
                parts.AddRange(await CheckHistoryPageAsync(client, links, page).ConfigureAwait(false));
            }

            var (homeStatus, homeHtml) = await GetPageAsync(client, HomePath).ConfigureAwait(false);
            parts.Add(LabelsPart(HomePath, homeStatus, () => PageReader.ReadTileLabels(homeHtml), [DueNowLabel], "tile labels on the Home"));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// One goal page of check 6: its link on Goals (the first goal item with the goal's name, whose <c>href</c> is a path
    /// on this site), then its History card's text (<see cref="PageReader.ReadCardText"/>) holding each expected text,
    /// then, when the page has any, its expected stat labels (<see cref="PageReader.ReadStatLabels"/>).
    /// </summary>
    private static async Task<IReadOnlyList<NamesPart>> CheckHistoryPageAsync(HttpClient client, IReadOnlyList<GoalLink> links, HistoryPage page)
    {
        var position = (page.Index + 1).ToString(CultureInfo.InvariantCulture);
        var expected = page.Texts.Count + page.StatLabels.Count;
        var (problem, html) = await GetGoalPageAsync(client, links, DemoHistory.GoalNames[page.Index], position).ConfigureAwait(false);
        if (problem is not null)
        {
            return [new NamesPart(0, expected, problem)];
        }

        var card = PageReader.ReadCardText(html, HistoryTitle) ?? string.Empty;
        var found = page.Texts.Count(text => card.Contains(text, StringComparison.Ordinal));
        List<NamesPart> parts =
        [
            found == page.Texts.Count
                ? new NamesPart(found, page.Texts.Count, null)
                : new NamesPart(found, page.Texts.Count, string.Create(CultureInfo.InvariantCulture, $"{found} of {page.Texts.Count} texts on goal page {position} shown")),
        ];
        if (page.StatLabels.Count > 0)
        {
            parts.Add(LabelsPart("goal page", HttpStatusCode.OK, () => PageReader.ReadStatLabels(html), page.StatLabels, $"stat labels on goal page {position}"));
        }

        return parts;
    }

    /// <summary>
    /// Check 7 <c>demo report &lt;email&gt;</c> (slice 6 HP-008, research R-11): <see cref="DemoReportService.DemoEmail"/>
    /// signs in on a new client with the demo password; <c>GET /goals</c> shows the 3 names of
    /// <see cref="DemoReport.GoalNames"/>; the page of "Strength training, 2 times a week", reached through its link on
    /// Goals, has the stat label "Streak, weeks"; and the Home has "Missed this week" among its tile labels and "Missed"
    /// among its status chips: 6 expected texts, each matched whole. Every page is read; a <c>FAIL</c> names the first
    /// part that misses, in that order. No name, note, figure or goal path is printed.
    /// </summary>
    private async Task<string> CheckDemoReportAsync()
    {
        var name = $"demo report {DemoReportService.DemoEmail}";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, DemoReportService.DemoEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
            IReadOnlyList<GoalLink> links = goalsStatus == HttpStatusCode.OK ? PageReader.ReadGoalLinks(goalsHtml) : [];
            List<NamesPart> parts =
            [
                NamesPart.Of(GoalsPath, goalsStatus, [.. links.Select(link => link.Name)], DemoReport.GoalNames, "goal names"),
            ];

            var position = (StrengthTrainingIndex + 1).ToString(CultureInfo.InvariantCulture);
            var (problem, strengthHtml) = await GetGoalPageAsync(client, links, DemoReport.GoalNames[StrengthTrainingIndex], position).ConfigureAwait(false);
            parts.Add(problem is not null
                ? new NamesPart(0, 1, problem)
                : LabelsPart("goal page", HttpStatusCode.OK, () => PageReader.ReadStatLabels(strengthHtml), [WeeksStreakLabel], $"stat labels on goal page {position}"));

            var (homeStatus, homeHtml) = await GetPageAsync(client, HomePath).ConfigureAwait(false);
            parts.Add(LabelsPart(HomePath, homeStatus, () => PageReader.ReadTileLabels(homeHtml), [MissedThisWeekLabel], "tile labels on the Home"));
            parts.Add(LabelsPart(HomePath, homeStatus, () => PageReader.ReadStatusChips(homeHtml), [MissedChip], "status chips on the Home"));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Check 8 <c>demo pause &lt;email&gt;</c> (slice 7 HP-011): <see cref="DemoPauseService.DemoEmail"/> signs in on a new
    /// client with the demo password; the page of "Meditation, 10 min daily" (<see cref="DemoPauses.GoalNames"/>[0]),
    /// reached through its link on <c>GET /goals</c>, has "Excused" among its status chips; and the Paused tab
    /// <c>GET /goals?tab=paused</c> shows the goal "Drinking water, 8 glasses a day" ([1]) with a meta text that starts
    /// "Paused until" in the same goal item: 3 expected texts, the chip and the name matched whole. Every page is read; a
    /// <c>FAIL</c> names the first part that misses, in that order. No goal name, reason, note, figure, date or goal path
    /// is printed.
    /// </summary>
    private async Task<string> CheckDemoPauseAsync()
    {
        var name = $"demo pause {DemoPauseService.DemoEmail}";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, DemoPauseService.DemoEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            List<NamesPart> parts = [await CheckExcusedChipAsync(client).ConfigureAwait(false)];

            var pausedGoal = DemoPauses.GoalNames[DrinkingWaterIndex];
            var (pausedStatus, pausedHtml) = await GetPageAsync(client, PausedTabPath).ConfigureAwait(false);
            IReadOnlyList<GoalMeta> metas = pausedStatus == HttpStatusCode.OK ? PageReader.ReadGoalMetas(pausedHtml) : [];
            parts.Add(NamesPart.Of(PausedTabPath, pausedStatus, [.. metas.Select(meta => meta.Name)], [pausedGoal], "goal names on the Paused tab"));
            parts.Add(metas.Any(meta => meta.Name == pausedGoal && meta.Meta is { } text && text.StartsWith(PausedUntilPrefix, StringComparison.Ordinal))
                ? new NamesPart(1, 1, null)
                : new NamesPart(0, 1, "0 of 1 paused goal metas on the Paused tab shown"));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// The first part of check 8: <c>GET /goals</c>, then the page of "Meditation" through its link there, then "Excused"
    /// among that page's status chips (<see cref="PageReader.ReadStatusChips"/>). The page is named by its position only.
    /// </summary>
    private static async Task<NamesPart> CheckExcusedChipAsync(HttpClient client)
    {
        var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
        if (goalsStatus != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {GoalsPath} gave {StatusText(goalsStatus)}");
        }

        var position = (MeditationIndex + 1).ToString(CultureInfo.InvariantCulture);
        var (problem, html) = await GetGoalPageAsync(client, PageReader.ReadGoalLinks(goalsHtml), DemoPauses.GoalNames[MeditationIndex], position)
            .ConfigureAwait(false);
        return problem is not null
            ? new NamesPart(0, 1, problem)
            : LabelsPart("goal page", HttpStatusCode.OK, () => PageReader.ReadStatusChips(html), [ExcusedChip], $"status chips on goal page {position}");
    }

    /// <summary>"Paused until Sun 22 Nov" without "Sun 22 Nov": the text before the date, whatever the date is.</summary>
    private static string PausedUntilWithoutDate(DateOnly lastDay)
    {
        var text = ReportText.PausedUntil(lastDay);
        return text[..^DateTexts.ShortDate(lastDay).Length];
    }

    /// <summary>
    /// Check 9 <c>demo goal changes &lt;email&gt;</c> (slice 8 HP-012): <see cref="DemoGoalChangeService.DemoEmail"/> signs in
    /// on a new client with the demo password; the Ended tab <c>GET /goals?tab=ended</c> shows the goal "Sugar, at most 1
    /// sweet a day" (<see cref="DemoGoalChanges.GoalNames"/>[2]); the page of "Meditation, 5 min daily" ([1]), reached
    /// through its link on <c>GET /goals</c>, has an attempt line that starts "Attempt 2 · started"; the page of "Reading,
    /// 20 min daily" ([0]) has, in its Settings card, the row "From …" with the later target "25 min daily" after it; and
    /// the Profile's Goal history tab <c>GET /profile?tab=history</c> has the table "Goal history" with "Abandoned" in it:
    /// 4 expected texts, the goal name matched whole. Every page is read; a <c>FAIL</c> names the first part that misses,
    /// in that order. No goal name, note, outcome, figure, date or goal path is printed.
    /// </summary>
    private async Task<string> CheckDemoGoalChangesAsync()
    {
        var name = $"demo goal changes {DemoGoalChangeService.DemoEmail}";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, DemoGoalChangeService.DemoEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            var (endedStatus, endedHtml) = await GetPageAsync(client, EndedTabPath).ConfigureAwait(false);
            List<NamesPart> parts =
            [
                NamesPart.Of(EndedTabPath, endedStatus, PageReader.ReadGoalNames(endedHtml), [DemoGoalChanges.GoalNames[EndedSugarIndex]], "goal names on the Ended tab"),
            ];

            var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
            IReadOnlyList<GoalLink> links = goalsStatus == HttpStatusCode.OK ? PageReader.ReadGoalLinks(goalsHtml) : [];
            parts.Add(await GoalChangePagePartAsync(client, goalsStatus, links, RestartedMeditationIndex, ShowsRestartedAttempt, "attempt lines").ConfigureAwait(false));
            parts.Add(await GoalChangePagePartAsync(client, goalsStatus, links, ChangedReadingIndex, ShowsLaterSettingsRow, "later settings rows").ConfigureAwait(false));

            var (historyStatus, historyHtml) = await GetPageAsync(client, GoalHistoryTabPath).ConfigureAwait(false);
            parts.Add(historyStatus != HttpStatusCode.OK
                ? new NamesPart(0, 1, $"GET {GoalHistoryTabPath} gave {StatusText(historyStatus)}")
                : PageReader.ReadTableText(historyHtml, GoalHistoryLabel) is { } table && table.Contains(AbandonedOutcome, StringComparison.Ordinal)
                    ? new NamesPart(1, 1, null)
                    : new NamesPart(0, 1, "0 of 1 outcomes in the Goal history shown"));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Check 10 (slice 9 HP-012, contracts/smoke-check.md): as an anonymous visitor, the Community page shows one demo
    /// participant in each band (<see cref="DemoCommunity.ExpectedBands"/>, parts 1 to 4) and the catalog habit
    /// performance of <see cref="DemoCommunityExpectations.WholeDemoDataPerformance"/> (parts 5 to 7; slice 12 HP-004:
    /// the whole demo data's, so "Yoga" has 6 contributors on a host where every startup task ran); then
    /// <see cref="DemoCommunity.FirstEmail"/> signs in and the Profile's Community tab shows
    /// <see cref="DemoCommunity.SignInBand"/> after "Your band now" (part 8). Every expected text comes from
    /// <c>HT.Application</c>, so none is typed in the tool, and is matched whole and
    /// ordinally. Every page that can be reached is read; the reason is the first failing part's and holds counts, a path
    /// or a status only, never a name, habit, band, count read from the page or page content. It does not measure
    /// <c>later</c>, which stays check 5's.
    /// </summary>
    private async Task<string> CheckDemoCommunityAsync()
    {
        var name = $"demo community {DemoCommunity.FirstEmail}";
        return await GuardAsync(name, async () =>
        {
            List<NamesPart> parts = [];
            using (var visitor = _createClient())
            {
                var (status, html) = await GetPageAsync(visitor, CommunityPath).ConfigureAwait(false);
                parts.Add(CommunityBandsPart(status, html));
                parts.Add(CommunityPerformancePart(status, html));
            }

            using var client = _createClient();
            if (!await SignInAsync(client, DemoCommunity.FirstEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                parts.Add(new NamesPart(0, 1, "the sign-in was refused"));
                return PartsLine(name, parts);
            }

            var (profileStatus, profileHtml) = await GetPageAsync(client, CommunityTabPath).ConfigureAwait(false);
            parts.Add(profileStatus != HttpStatusCode.OK
                ? new NamesPart(0, 1, $"GET {CommunityTabPath} gave {StatusText(profileStatus)}")
                : string.Equals(PageReader.ReadBandNow(profileHtml), CommunityTexts.BandLabel(DemoCommunity.SignInBand), StringComparison.Ordinal)
                    ? new NamesPart(1, 1, null)
                    : new NamesPart(0, 1, "0 of 1 band lines on the Profile shown"));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Parts 1 to 4 of check 10: how many names of <see cref="DemoCommunity.ExpectedBands"/> are in the band row of their
    /// band (<see cref="PageReader.ReadBands"/>), each name and label matched whole and ordinally.
    /// </summary>
    private static NamesPart CommunityBandsPart(HttpStatusCode status, string html)
    {
        var expected = DemoCommunity.ExpectedBands.Count;
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, expected, $"GET {CommunityPath} gave {StatusText(status)}");
        }

        var bands = PageReader.ReadBands(html);
        var count = DemoCommunity.ExpectedBands.Count(entry =>
            bands.TryGetValue(CommunityTexts.BandLabel(entry.Band), out var names) && names.Contains(entry.Name.Value, StringComparer.Ordinal));
        return count == expected
            ? new NamesPart(count, expected, null)
            : new NamesPart(count, expected, string.Create(CultureInfo.InvariantCulture, $"{count} of {expected} band names on the Community page shown"));
    }

    /// <summary>
    /// Parts 5 to 7 of check 10: how many habits of <see cref="DemoCommunityExpectations.WholeDemoDataPerformance"/> have
    /// their row in the catalog habit performance table (<see cref="PageReader.ReadPerformance"/>) with the expected band
    /// and contributors (<see cref="CommunityTexts.BandLabel"/>, <see cref="CommunityTexts.Contributors"/>), or with
    /// <see cref="CommunityTexts.InsufficientCommunityData"/> for a habit with neither, each matched whole and ordinally.
    /// The expectation is that of the whole demo data, demo showcase loading's contributor included (slice 12 HP-004).
    /// </summary>
    private static NamesPart CommunityPerformancePart(HttpStatusCode status, string html)
    {
        var expected = DemoCommunityExpectations.WholeDemoDataPerformance.Count;
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, expected, $"GET {CommunityPath} gave {StatusText(status)}");
        }

        var rows = PageReader.ReadPerformance(html);
        var count = DemoCommunityExpectations.WholeDemoDataPerformance.Count(entry =>
            rows.TryGetValue(entry.Habit.Value, out var row) && ShowsPerformance(row, entry.Band, entry.Contributors));
        return count == expected
            ? new NamesPart(count, expected, null)
            : new NamesPart(count, expected, string.Create(CultureInfo.InvariantCulture, $"{count} of {expected} catalog habit rows on the Community page shown"));
    }

    /// <summary>True when the row's band and contributors cells are the expected texts, or its band cell is "Insufficient community data" for a habit with no band.</summary>
    private static bool ShowsPerformance(PerformanceRow row, ConsistencyBand? band, int? contributors) =>
        band is { } shown && contributors is { } count
            ? string.Equals(row.Band, CommunityTexts.BandLabel(shown), StringComparison.Ordinal)
                && string.Equals(row.Contributors, CommunityTexts.Contributors(count), StringComparison.Ordinal)
            : string.Equals(row.Band, CommunityTexts.InsufficientCommunityData, StringComparison.Ordinal);

    /// <summary>
    /// Check 11 (slice 10 HP-009, contracts/host.md "Smoke check 11", research R-12), in three parts: (1) as an anonymous
    /// visitor, <c>GET /catalog</c> lists the published demo suggestion and neither decided one that was not published;
    /// (2) each of <see cref="DemoSuggestions.Emails"/> signs in with the demo password and its custom habits show
    /// <see cref="DemoSuggestions.ExpectedTags"/>; (3) the configured administrator signs in, and <c>GET
    /// /admin/suggestions</c> holds <see cref="DemoSuggestions.ExpectedQueue"/> in order with dates one day apart, the
    /// review reached through the link of the entry with a message names its sender and quotes the message, and the Decided
    /// table holds <see cref="DemoSuggestions.ExpectedDecided"/> in order, each decided one day after it was sent and the
    /// rows two days apart. The tool does not know the run time, so dates are checked relative to each other. Every
    /// expected text comes from <c>HT.Application</c>. Every page that can be reached is read; the reason is the first
    /// failing part's, in contracts/host.md's order, and never names a habit, message, reason or account name.
    /// </summary>
    private async Task<string> CheckDemoSuggestionsAsync()
    {
        var name = $"demo suggestions {DemoSuggestions.FirstEmail}";
        return await GuardAsync(name, async () =>
        {
            List<NamesPart> parts = [];
            using (var visitor = _createClient())
            {
                var (status, html) = await GetPageAsync(visitor, CatalogPath).ConfigureAwait(false);
                parts.Add(SuggestionCatalogPart(status, html));
            }

            parts.Add(await SuggestionTagsPartAsync().ConfigureAwait(false));
            parts.Add(await SuggestionReviewPartAsync().ConfigureAwait(false));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>Part 1 of check 11: the catalog lists the published demo suggestion and no decided one that was not published.</summary>
    private static NamesPart SuggestionCatalogPart(HttpStatusCode status, string html)
    {
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {CatalogPath} gave {StatusText(status)}");
        }

        var names = PageReader.ReadHabitNames(html).ToHashSet(StringComparer.Ordinal);
        var published = DemoSuggestions.ExpectedDecided.Where(d => d.Decision == SuggestionTexts.PublishedInCatalog).Select(d => d.Habit);
        var unpublished = DemoSuggestions.ExpectedDecided.Where(d => d.Decision != SuggestionTexts.PublishedInCatalog).Select(d => d.Habit);
        if (!published.All(names.Contains))
        {
            return new NamesPart(0, 1, "catalog does not list the published demo suggestion");
        }

        return unpublished.Any(names.Contains)
            ? new NamesPart(0, 1, "catalog lists an unpublished demo suggestion")
            : new NamesPart(1, 1, null);
    }

    /// <summary>
    /// Part 2 of check 11: each demo suggester signs in on a new client, and on <c>GET /custom-habits</c> every expected
    /// (habit, Tag, reason) of <see cref="DemoSuggestions.ExpectedTags"/> is one card's (<see cref="PageReader.ReadSuggestionTags"/>),
    /// matched ordinally, whatever else the page shows. Every account is read; the first problem is kept.
    /// </summary>
    private async Task<NamesPart> SuggestionTagsPartAsync()
    {
        string? problem = null;
        foreach (var email in DemoSuggestions.Emails)
        {
            using var client = _createClient();
            if (!await SignInAsync(client, email, _options.DemoPassword).ConfigureAwait(false))
            {
                problem ??= "the sign-in was refused";
                continue;
            }

            var (status, html) = await GetPageAsync(client, CustomHabitsPath).ConfigureAwait(false);
            if (status != HttpStatusCode.OK)
            {
                problem ??= $"GET {CustomHabitsPath} gave {StatusText(status)}";
                continue;
            }

            var cards = PageReader.ReadSuggestionTags(html);
            if (!DemoSuggestions.ExpectedTags[email].All(expected => cards.Contains(new SuggestionTag(expected.Habit, expected.Tag, expected.Reason))))
            {
                problem ??= "custom habits do not show the expected suggestion states";
            }
        }

        return new NamesPart(problem is null ? 1 : 0, 1, problem);
    }

    /// <summary>
    /// Part 3 of check 11: the configured administrator signs in on a new client; <c>GET /admin/suggestions</c> gives the
    /// queue (<see cref="PageReader.ReadSuggestionQueue"/>) and the Decided table (<see cref="PageReader.ReadTableText"/>);
    /// the review is reached through the link of the queue entry with a message. The first problem is kept, in
    /// contracts/host.md's order.
    /// </summary>
    private async Task<NamesPart> SuggestionReviewPartAsync()
    {
        using var client = _createClient();
        if (!await SignInAsync(client, _options.AdministratorEmail, _options.AdministratorPassword).ConfigureAwait(false))
        {
            return new NamesPart(0, 1, "the sign-in was refused");
        }

        var (status, html) = await GetPageAsync(client, SuggestionsPath).ConfigureAwait(false);
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {SuggestionsPath} gave {StatusText(status)}");
        }

        var queue = QueueRows(PageReader.ReadSuggestionQueue(html));
        var review = await ReviewProblemAsync(client, queue).ConfigureAwait(false);
        var history = HistoryRows(PageReader.ReadTableText(html, SuggestionTexts.DecidedTableLabel));
        var problem = queue is null ? "queue does not hold the demo suggestions"
            : !DatesStep([.. queue.Select(row => row.Date)], 1) ? "queue dates do not match the demo suggestions"
            : review
            ?? (history is null ? "history does not hold the demo decisions"
                : !HistoryDatesMatch(history) ? "history dates do not match the demo decisions"
                : null);
        return new NamesPart(problem is null ? 1 : 0, 1, problem);
    }

    /// <summary>
    /// The rows of <see cref="DemoSuggestions.ExpectedQueue"/> on the page, in its order: for each expected habit the first
    /// row with its name, after the previous one's, with a link on this site and a date part
    /// <see cref="SuggestionTexts.SuggestedOn"/> wrote; null when one is missing.
    /// </summary>
    private static List<(string Href, string Date)>? QueueRows(IReadOnlyList<SuggestionQueueRow> rows)
    {
        var prefix = SuggestedWithoutDate(new DateOnly(2026, 12, 3));
        var found = new List<(string Href, string Date)>();
        var from = 0;
        foreach (var expected in DemoSuggestions.ExpectedQueue)
        {
            var index = -1;
            for (var i = from; i < rows.Count; i++)
            {
                if (string.Equals(rows[i].Name, expected.Habit, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0 || rows[index] is not { Href: { } href, Suggested: { } suggested } || !IsSitePath(href)
                || !suggested.StartsWith(prefix, StringComparison.Ordinal) || !DayMonths.ContainsKey(suggested[prefix.Length..]))
            {
                return null;
            }

            found.Add((href, suggested[prefix.Length..]));
            from = index + 1;
        }

        return found;
    }

    /// <summary>
    /// The review of the queue entry with a message, through its link: null when its card "Review suggestion"
    /// (<see cref="PageReader.ReadCardText"/>) holds the sender line of <see cref="ReviewSenderPrefix"/> and the message;
    /// otherwise the reason, which names no habit, sender, message or link.
    /// </summary>
    private static async Task<string?> ReviewProblemAsync(HttpClient client, List<(string Href, string Date)>? queue)
    {
        const string problem = "review does not show the demo sender";
        var entry = ReviewedEntry();
        var position = DemoSuggestions.ExpectedQueue.ToList().IndexOf(entry);
        if (queue is null || entry.Message is not { } message)
        {
            return problem;
        }

        var (status, html) = await GetPageAsync(client, queue[position].Href).ConfigureAwait(false);
        if (status != HttpStatusCode.OK)
        {
            return string.Create(CultureInfo.InvariantCulture, $"GET the review page gave {StatusText(status)}");
        }

        var card = PageReader.ReadCardText(html, SuggestionTexts.ReviewHeading);
        return card is not null && card.Contains(ReviewSenderPrefix, StringComparison.Ordinal) && card.Contains(message, StringComparison.Ordinal)
            ? null
            : problem;
    }

    /// <summary>
    /// The Sent and Decided dates of <see cref="DemoSuggestions.ExpectedDecided"/> in the Decided table's text, in its
    /// order: for each expected habit, its name, then any sender, the Sent date, its decision word, the Decided date and its
    /// reason (or <see cref="SuggestionTexts.NoReason"/>), after the previous row's; null when one is missing.
    /// </summary>
    private static List<(string Sent, string Decided)>? HistoryRows(string? table)
    {
        if (table is null)
        {
            return null;
        }

        var found = new List<(string Sent, string Decided)>();
        var from = 0;
        foreach (var expected in DemoSuggestions.ExpectedDecided)
        {
            var start = table.IndexOf(expected.Habit + " ", from, StringComparison.Ordinal);
            var word = start < 0 ? -1 : table.IndexOf(" " + expected.Decision + " ", start + expected.Habit.Length, StringComparison.Ordinal);
            if (word < 0)
            {
                return null;
            }

            var before = table[(start + expected.Habit.Length + 1)..word].Split(' ');
            var after = table[(word + expected.Decision.Length + 2)..].Split(' ', 3);
            if (before.Length < 3 || after.Length < 3)
            {
                return null;
            }

            var sent = before[^2] + " " + before[^1];
            var decided = after[0] + " " + after[1];
            if (!DayMonths.ContainsKey(sent) || !DayMonths.ContainsKey(decided)
                || !after[2].StartsWith(expected.Reason ?? SuggestionTexts.NoReason, StringComparison.Ordinal))
            {
                return null;
            }

            found.Add((sent, decided));
            from = word + expected.Decision.Length + 2;
        }

        return found;
    }

    /// <summary>Each row decided one day after it was sent, and each row's dates two days after the next row's (FR-030).</summary>
    private static bool HistoryDatesMatch(List<(string Sent, string Decided)> rows) =>
        rows.All(row => Follows(row.Sent, row.Decided, 1))
        && DatesStep([.. Enumerable.Reverse(rows).Select(row => row.Decided)], 2);

    /// <summary>True when each date of <paramref name="dates"/> is <paramref name="days"/> days after the one before it.</summary>
    private static bool DatesStep(IReadOnlyList<string> dates, int days) =>
        Enumerable.Range(1, Math.Max(0, dates.Count - 1)).All(i => Follows(dates[i - 1], dates[i], days));

    /// <summary>
    /// True when <paramref name="later"/> is <paramref name="days"/> days after <paramref name="earlier"/>, both written by
    /// <see cref="DateTexts.DayMonth"/> without a year: a later date before the earlier one in the year is in the next year
    /// (a step across New Year), and the year is taken as a leap year or not, whichever fits, as the run's year is unknown.
    /// </summary>
    private static bool Follows(string earlier, string later, int days)
    {
        var (earlierMonth, earlierDay) = DayMonths[earlier];
        var (laterMonth, laterDay) = DayMonths[later];
        // 2000 is a leap year, 2001 is not.
        for (var year = 2000; year <= 2001; year++)
        {
            if (!IsDate(year, earlierMonth, earlierDay))
            {
                continue;
            }

            var first = new DateOnly(year, earlierMonth, earlierDay);
            var laterYear = (laterMonth, laterDay).CompareTo((earlierMonth, earlierDay)) < 0 ? year + 1 : year;
            if (IsDate(laterYear, laterMonth, laterDay) && new DateOnly(laterYear, laterMonth, laterDay).DayNumber - first.DayNumber == days)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsDate(int year, int month, int day) => day <= DateTime.DaysInMonth(year, month);

    /// <summary>The queue entry check 11 opens: the one with a message, "Cold shower" from "Demo Hana" (FR-030).</summary>
    private static (string Habit, string Sender, string? Message) ReviewedEntry() =>
        DemoSuggestions.ExpectedQueue.First(entry => entry.Message is not null);

    /// <summary>"suggested 3 Dec" without "3 Dec".</summary>
    private static string SuggestedWithoutDate(DateOnly date) =>
        SuggestionTexts.SuggestedOn(date)[..^DateTexts.DayMonth(date).Length];

    /// <summary>"from Demo Hana · 3 Dec" without "3 Dec".</summary>
    private static string FromSenderWithoutDate(string sender, DateOnly date) =>
        SuggestionTexts.From(sender, date)[..^DateTexts.DayMonth(date).Length];

    /// <summary>
    /// Check 12 (slice 11 HP-008, contracts/host.md "Smoke check 12", ADR 0035), in three parts: (1) a sign-in as
    /// <see cref="DemoAdministration.DeactivatedEmail"/> with the demo password shows the deactivated Notice
    /// (<see cref="AccountTexts.SignInDeactivated"/>) and sets no session cookie; (2) the configured administrator signs in,
    /// and <c>GET /admin/feedback?filter=all</c> holds the four demo items of <see cref="DemoAdministration.Accounts"/> with
    /// their topics, senders and states, the Open ones newest first with dates the data's days apart, and the Resolved
    /// item's detail card, reached through its row anchor, holds its internal note; (3) <c>GET /admin/accounts</c> shows the
    /// deactivated demo account as "Deactivated" with its reason under the Tag, the others as "Active" and "Not taking part",
    /// all with the same Joined month. The tool does not know the run time, so dates are checked relative to each other.
    /// Every expected text comes from <c>HT.Application</c>. The deactivated account is used only for the refused sign-in.
    /// The reason is the first failing part's, in contracts/host.md's order, and never names a message, note, reason or
    /// account name (HP-010).
    /// </summary>
    private async Task<string> CheckDemoAdministrationAsync()
    {
        var name = $"demo administration {DemoAdministration.DeactivatedEmail}";
        return await GuardAsync(name, async () =>
        {
            List<NamesPart> parts = [await DeactivatedSignInPartAsync().ConfigureAwait(false)];
            using var client = _createClient();
            if (!await SignInAsync(client, _options.AdministratorEmail, _options.AdministratorPassword).ConfigureAwait(false))
            {
                parts.Add(new NamesPart(0, 2, "the sign-in was refused"));
                return PartsLine(name, parts);
            }

            parts.Add(await AdministrationFeedbackPartAsync(client).ConfigureAwait(false));
            parts.Add(await AdministrationAccountsPartAsync(client).ConfigureAwait(false));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Part 1 of check 12: on a new client, the sign-in post of the deactivated demo account with the demo password answers
    /// 200 with the deactivated Notice and no <see cref="SessionCookieName"/> cookie.
    /// </summary>
    private async Task<NamesPart> DeactivatedSignInPartAsync()
    {
        using var client = _createClient();
        using var response = await PostSignInAsync(client, DemoAdministration.DeactivatedEmail, _options.DemoPassword).ConfigureAwait(false);
        if (response is not { StatusCode: HttpStatusCode.OK })
        {
            return new NamesPart(0, 1, "deactivated demo account is not refused at sign-in");
        }

        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
        return html.Contains(AccountTexts.SignInDeactivated, StringComparison.Ordinal) && !SetsSessionCookie(response)
            ? new NamesPart(1, 1, null)
            : new NamesPart(0, 1, "deactivated demo account is not refused at sign-in");
    }

    /// <summary>True when the response sets the session cookie, or a chunk of it.</summary>
    private static bool SetsSessionCookie(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Set-Cookie", out var cookies)
        && cookies.Any(cookie => cookie.StartsWith(SessionCookieName, StringComparison.Ordinal));

    /// <summary>
    /// Part 2 of check 12: <c>GET /admin/feedback?filter=all</c> (<see cref="PageReader.ReadFeedbackRows"/>) holds a row for
    /// each demo item with its message, topic, sender and state; the Open ones are newest first, each the data's days after
    /// the next; the Resolved row's anchor leads to a detail card that holds its note. The first problem is kept, in
    /// contracts/host.md's order.
    /// </summary>
    private static async Task<NamesPart> AdministrationFeedbackPartAsync(HttpClient client)
    {
        var (status, html) = await GetPageAsync(client, FeedbackAllPath).ConfigureAwait(false);
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {FeedbackAllPath} gave {StatusText(status)}");
        }

        var rows = PageReader.ReadFeedbackRows(html);
        var found = new List<(DemoFeedbackItem Item, FeedbackListRow Row, int Index)>();
        foreach (var item in DemoFeedbackItems())
        {
            var index = IndexOf(rows, row => string.Equals(row.Message, item.Message, StringComparison.Ordinal)
                && string.Equals(row.Topic, FeedbackTexts.TopicText(item.Topic), StringComparison.Ordinal)
                && string.Equals(row.From, item.Sender, StringComparison.Ordinal)
                && string.Equals(row.Status, item.Resolved ? FeedbackTexts.ResolvedState : FeedbackTexts.OpenState, StringComparison.Ordinal));
            if (index < 0)
            {
                return new NamesPart(0, 1, "feedback does not hold the demo items");
            }

            found.Add((item, rows[index], index));
        }

        var open = found.Where(f => !f.Item.Resolved).OrderBy(f => f.Item.SentDaysBefore).ToList();
        var datesMatch = open.All(f => DayMonths.ContainsKey(f.Row.Date))
            && Enumerable.Range(1, Math.Max(0, open.Count - 1)).All(i =>
                open[i - 1].Index < open[i].Index
                && Follows(open[i].Row.Date, open[i - 1].Row.Date, open[i].Item.SentDaysBefore - open[i - 1].Item.SentDaysBefore));
        if (!datesMatch)
        {
            return new NamesPart(0, 1, "feedback dates do not match the demo items");
        }

        var noteProblem = await ResolvedNoteProblemAsync(client, found.Where(f => f.Item.Resolved).Select(f => (f.Item, f.Row))).ConfigureAwait(false);
        return noteProblem is null ? new NamesPart(1, 1, null) : new NamesPart(0, 1, noteProblem);
    }

    /// <summary>
    /// For each Resolved demo item, its detail card through the row anchor (<see cref="PageReader.ReadCardText"/> with the
    /// topic as the card's title) holds its internal note; null when all do, otherwise the reason, which names no note or
    /// link.
    /// </summary>
    private static async Task<string?> ResolvedNoteProblemAsync(HttpClient client, IEnumerable<(DemoFeedbackItem Item, FeedbackListRow Row)> resolved)
    {
        const string problem = "resolved demo item has no note";
        foreach (var (item, row) in resolved)
        {
            if (row.Href is not { } href || !IsSitePath(href) || item.Note is not { } note)
            {
                return problem;
            }

            var (status, html) = await GetPageAsync(client, href).ConfigureAwait(false);
            if (status != HttpStatusCode.OK)
            {
                return string.Create(CultureInfo.InvariantCulture, $"GET the resolved demo item gave {StatusText(status)}");
            }

            var card = PageReader.ReadCardText(html, FeedbackTexts.TopicText(item.Topic));
            if (card is null || !card.Contains(note, StringComparison.Ordinal))
            {
                return problem;
            }
        }

        return null;
    }

    /// <summary>
    /// Part 3 of check 12: <c>GET /admin/accounts</c> (<see cref="PageReader.ReadAccountRows"/>) has a row for each demo
    /// administration email: a deactivated one "Deactivated" with its reason at the end of the line under the Tag, an
    /// active one "Active" and "Not taking part"; all with the same Joined month, which is not "—".
    /// </summary>
    private static async Task<NamesPart> AdministrationAccountsPartAsync(HttpClient client)
    {
        var (status, html) = await GetPageAsync(client, AccountsPath).ConfigureAwait(false);
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {AccountsPath} gave {StatusText(status)}");
        }

        var rows = PageReader.ReadAccountRows(html);
        var shown = DemoAdministration.Accounts
            .Select(account => (Account: account, Row: rows.FirstOrDefault(row => string.Equals(row.Email, account.Email, StringComparison.Ordinal))))
            .ToList();
        var joined = shown[0].Row?.Joined;
        var match = joined is not null && !string.Equals(joined, AdministrationTexts.None, StringComparison.Ordinal)
            && shown.All(s => s.Row is { } row && string.Equals(row.Joined, joined, StringComparison.Ordinal) && ShowsState(s.Account, row));
        return match ? new NamesPart(1, 1, null) : new NamesPart(0, 1, "accounts do not show the demo states");
    }

    /// <summary>A deactivated demo account shows "Deactivated" with its reason under the Tag; an active one "Active" and "Not taking part".</summary>
    private static bool ShowsState(DemoAdministrationAccount account, AccountListRow row) =>
        account.Deactivation is { } deactivation
            ? string.Equals(row.Status, AdministrationTexts.DeactivatedState, StringComparison.Ordinal)
                && row.StatusLine is { } line && line.EndsWith(deactivation.Reason, StringComparison.Ordinal)
            : string.Equals(row.Status, AdministrationTexts.ActiveState, StringComparison.Ordinal)
                && string.Equals(row.Community, AdministrationTexts.NotTakingPart, StringComparison.Ordinal);

    /// <summary>Every demo feedback item of <see cref="DemoAdministration.Accounts"/> with its sender, in the data's order.</summary>
    private static IEnumerable<DemoFeedbackItem> DemoFeedbackItems() =>
        DemoAdministration.Accounts.SelectMany(account => account.Feedback.Select(f =>
            new DemoFeedbackItem(account.Email, f.Topic, f.Message, f.SentDaysBefore, f.Resolved, f.InternalNote)));

    /// <summary>The index of the first row that matches, or -1.</summary>
    private static int IndexOf<T>(IReadOnlyList<T> rows, Func<T, bool> match)
    {
        for (var i = 0; i < rows.Count; i++)
        {
            if (match(rows[i]))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Check 13 <c>demo showcase &lt;email&gt;</c> (slice 12 HP-004, contracts/host.md "Smoke check", research R-06):
    /// <see cref="DemoShowcaseService.DemoEmail"/> signs in on a new client with the demo password; <c>GET /goals</c>
    /// shows the five goal names of <see cref="DemoShowcase.GoalNames"/>, each matched whole (part 1, 5 expected texts);
    /// and <c>GET /community</c> shows <see cref="DemoShowcase.PublicName"/> in the band row of
    /// <see cref="DemoShowcase.SignInBand"/> (<see cref="PageReader.ReadBands"/>), counted as check 10 counts a band name
    /// (part 2, 1 expected text): 6 expected texts. Every page is read; a <c>FAIL</c> names the first part that misses, in
    /// that order, with counts, a path or a status only. No goal name, habit, note, reason, figure, band or public display
    /// name is printed. It does not measure <c>later</c>, which stays check 5's.
    /// </summary>
    private async Task<string> CheckDemoShowcaseAsync()
    {
        var name = $"demo showcase {DemoShowcaseService.DemoEmail}";
        return await GuardAsync(name, async () =>
        {
            using var client = _createClient();
            if (!await SignInAsync(client, DemoShowcaseService.DemoEmail, _options.DemoPassword).ConfigureAwait(false))
            {
                return $"{FailPrefix}{name}: the sign-in was refused";
            }

            var (goalsStatus, goalsHtml) = await GetPageAsync(client, GoalsPath).ConfigureAwait(false);
            List<NamesPart> parts =
            [
                NamesPart.Of(GoalsPath, goalsStatus, PageReader.ReadGoalNames(goalsHtml), DemoShowcase.GoalNames, "goal names"),
            ];

            var (communityStatus, communityHtml) = await GetPageAsync(client, CommunityPath).ConfigureAwait(false);
            parts.Add(ShowcaseBandPart(communityStatus, communityHtml));
            return PartsLine(name, parts);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Part 2 of check 13: whether <see cref="DemoShowcase.PublicName"/> is in the band row of
    /// <see cref="DemoShowcase.SignInBand"/> on the Community page, name and label matched whole and ordinally.
    /// </summary>
    private static NamesPart ShowcaseBandPart(HttpStatusCode status, string html)
    {
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {CommunityPath} gave {StatusText(status)}");
        }

        return PageReader.ReadBands(html).TryGetValue(CommunityTexts.BandLabel(DemoShowcase.SignInBand), out var names)
            && names.Contains(DemoShowcase.PublicName.Value, StringComparer.Ordinal)
                ? new NamesPart(1, 1, null)
                : new NamesPart(0, 1, "0 of 1 band names on the Community page shown");
    }

    /// <summary>
    /// One goal page of check 9: the status of <c>GET /goals</c>, then the page through its link there, then whether it
    /// <paramref name="shows"/> its expected text. The page is named by its position in <see cref="DemoGoalChanges.GoalNames"/> only.
    /// </summary>
    private static async Task<NamesPart> GoalChangePagePartAsync(
        HttpClient client, HttpStatusCode goalsStatus, IReadOnlyList<GoalLink> links, int index, Func<string, bool> shows, string what)
    {
        if (goalsStatus != HttpStatusCode.OK)
        {
            return new NamesPart(0, 1, $"GET {GoalsPath} gave {StatusText(goalsStatus)}");
        }

        var position = (index + 1).ToString(CultureInfo.InvariantCulture);
        var (problem, html) = await GetGoalPageAsync(client, links, DemoGoalChanges.GoalNames[index], position).ConfigureAwait(false);
        if (problem is not null)
        {
            return new NamesPart(0, 1, problem);
        }

        return shows(html) ? new NamesPart(1, 1, null) : new NamesPart(0, 1, $"0 of 1 {what} on goal page {position} shown");
    }

    /// <summary>True when an attempt line of the page (<see cref="PageReader.ReadAttemptLines"/>) starts with <see cref="RestartedAttemptPrefix"/>.</summary>
    private static bool ShowsRestartedAttempt(string html) =>
        PageReader.ReadAttemptLines(html).Any(line => line.StartsWith(RestartedAttemptPrefix, StringComparison.Ordinal));

    /// <summary>
    /// True when the page's Settings card (<see cref="PageReader.ReadCardText"/>) holds "From " with the later target text
    /// <see cref="DemoGoalChanges.WaitingTargetText"/> after it. The card shows that target only in its "From …" row, so
    /// the History card or the Target row cannot satisfy it.
    /// </summary>
    private static bool ShowsLaterSettingsRow(string html)
    {
        var card = PageReader.ReadCardText(html, SettingsTitle);
        var from = card?.IndexOf(FromPrefix, StringComparison.Ordinal) ?? -1;
        return from >= 0 && card!.IndexOf(DemoGoalChanges.WaitingTargetText, from + FromPrefix.Length, StringComparison.Ordinal) >= 0;
    }

    /// <summary>"Attempt 2 · started 18 Nov" without "18 Nov", for the number of "Meditation"'s latest demo attempt.</summary>
    private static string AttemptStartedWithoutDate(DateOnly runDate)
    {
        var number = DemoGoalChanges.For(runDate)[RestartedMeditationIndex].Attempts[^1].Number;
        var text = ReportText.AttemptStarted(number, runDate);
        return text[..^DateTexts.DayMonth(runDate).Length];
    }

    /// <summary>"From Thu 12 Nov" without "Thu 12 Nov": the text before the date, whatever the date is.</summary>
    private static string FromWithoutDate(DateOnly appliesFrom)
    {
        var text = ReportText.From(appliesFrom);
        return text[..^DateTexts.ShortDate(appliesFrom).Length];
    }

    /// <summary>
    /// A goal page reached through its link on Goals: the first goal item with <paramref name="goalName"/> whose
    /// <c>href</c> is a path on this site. Gives a reason that names the page by its <paramref name="position"/> only, or
    /// null and the page's HTML.
    /// </summary>
    private static async Task<(string? Problem, string Html)> GetGoalPageAsync(
        HttpClient client, IReadOnlyList<GoalLink> links, string goalName, string position)
    {
        var href = links.FirstOrDefault(link => string.Equals(link.Name, goalName, StringComparison.Ordinal))?.Href;
        if (href is null || !IsSitePath(href))
        {
            return ($"no link for goal page {position}", string.Empty);
        }

        var (status, html) = await GetPageAsync(client, href).ConfigureAwait(false);
        return status == HttpStatusCode.OK
            ? (null, html)
            : ($"GET goal page {position} gave {StatusText(status)}", string.Empty);
    }

    /// <summary>
    /// The part of a check that finds whole labels or chips (<see cref="PageReader.ContainsAll"/>, ordinal): the page's
    /// status first, then how many of <paramref name="expected"/> are among the texts read. The reason holds counts and
    /// a path only, never a label read from the page.
    /// </summary>
    private static NamesPart LabelsPart(
        string path, HttpStatusCode status, Func<IReadOnlyList<string>> read, IReadOnlyList<string> expected, string what)
    {
        if (status != HttpStatusCode.OK)
        {
            return new NamesPart(0, expected.Count, $"GET {path} gave {StatusText(status)}");
        }

        var found = read();
        var present = found.ToHashSet(StringComparer.Ordinal);
        var count = expected.Count(present.Contains);
        return PageReader.ContainsAll(found, expected)
            ? new NamesPart(count, expected.Count, null)
            : new NamesPart(count, expected.Count, string.Create(CultureInfo.InvariantCulture, $"{count} of {expected.Count} {what} shown"));
    }

    /// <summary>True for a path on this site (<c>/goals/7</c>), never an absolute or protocol-relative address.</summary>
    private static bool IsSitePath(string href) =>
        href.StartsWith('/') && !href.StartsWith("//", StringComparison.Ordinal) && !href.StartsWith("/\\", StringComparison.Ordinal);

    /// <summary>A page's status and its HTML; the HTML of a status other than 200 is not read for names.</summary>
    private static async Task<(HttpStatusCode Status, string Html)> GetPageAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(new Uri(path, UriKind.Relative)).ConfigureAwait(false);
        return (response.StatusCode, await response.Content.ReadAsStringAsync().ConfigureAwait(false));
    }

    /// <summary>
    /// <c>PASS &lt;name&gt; (&lt;found&gt; of &lt;expected&gt;)</c>, counting the expected names of every part together, when
    /// no part misses; otherwise a <c>FAIL</c> with the first part's reason. No name is printed.
    /// </summary>
    private static string PartsLine(string name, IReadOnlyList<NamesPart> parts)
    {
        if (parts.FirstOrDefault(part => part.Problem is not null) is { Problem: { } problem })
        {
            return $"{FailPrefix}{name}: {problem}";
        }

        var found = parts.Sum(part => part.Found);
        var expected = parts.Sum(part => part.Expected);
        return string.Create(CultureInfo.InvariantCulture, $"PASS {name} ({found} of {expected})");
    }

    /// <summary>
    /// Fetches every stylesheet and script the page links, one after another with this client, as a browser without a
    /// cache does; returns how many requests were sent. A failed asset never fails a check: timings only report.
    /// </summary>
    private async Task<int> FetchAssetsAsync(HttpClient client, string html)
    {
        var requests = 0;
        foreach (var url in PageReader.ReadAssetUrls(html))
        {
            if (!Uri.TryCreate(_options.BaseUrl, url, out var address))
            {
                continue;
            }

            requests++;
            try
            {
                using var response = await client.GetAsync(address).ConfigureAwait(false);
                await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            }
            catch (HttpRequestException)
            {
                // Reported through the timing only.
            }
            catch (TaskCanceledException)
            {
                // Reported through the timing only.
            }
        }

        return requests;
    }

    /// <summary>
    /// <c>PASS &lt;name&gt; (&lt;found&gt; of &lt;expected&gt;)</c> when every expected name is on the page, otherwise a
    /// <c>FAIL</c> with the counts only: names are compared in memory and never printed.
    /// </summary>
    private static string NamesLine(string name, IReadOnlyList<string> found, IReadOnlyList<string> expected, string what)
    {
        var present = found.ToHashSet(StringComparer.Ordinal);
        var count = expected.Count(present.Contains);
        return PageReader.ContainsAll(found, expected)
            ? string.Create(CultureInfo.InvariantCulture, $"PASS {name} ({count} of {expected.Count})")
            : string.Create(CultureInfo.InvariantCulture, $"{FailPrefix}{name}: {count} of {expected.Count} {what} shown");
    }

    /// <summary>Runs one check; a request that gets no response fails it with a reason that holds no value.</summary>
    private static async Task<string> GuardAsync(string name, Func<Task<string>> check)
    {
        try
        {
            return await check().ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            return $"{FailPrefix}{name}: no response ({exception.HttpRequestError})";
        }
        catch (TaskCanceledException)
        {
            return $"{FailPrefix}{name}: no response in time";
        }
    }

    /// <summary>
    /// Signs in through the sign-in page as a browser does: <c>GET /sign-in</c>, its antiforgery token and the
    /// <c>sign-in</c> form handler, then <c>POST /sign-in</c>. True when the answer is a redirect that does not go back
    /// to <c>/sign-in</c>; the client then holds the session cookie. Used by checks 4 to 12.
    /// </summary>
    private static async Task<bool> SignInAsync(HttpClient client, string email, string password)
    {
        using var response = await PostSignInAsync(client, email, password).ConfigureAwait(false);
        return response is not null
            && RedirectStatuses.Contains(response.StatusCode)
            && response.Headers.Location is { } location
            && !IsSignInPage(location);
    }

    /// <summary>
    /// The answer to the sign-in post as a browser sends it (<c>GET /sign-in</c>, its antiforgery token and the
    /// <c>sign-in</c> form handler, then <c>POST /sign-in</c>); null when the page, its handler or its token is missing.
    /// Check 12 reads the answer of the deactivated demo account's refused sign-in from it.
    /// </summary>
    private static async Task<HttpResponseMessage?> PostSignInAsync(HttpClient client, string email, string password)
    {
        using var page = await client.GetAsync(new Uri(SignInPath, UriKind.Relative)).ConfigureAwait(false);
        if (page.StatusCode != HttpStatusCode.OK)
        {
            return null;
        }

        var html = await page.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!PageReader.ReadHandlers(html).Contains(SignInHandler, StringComparer.Ordinal))
        {
            return null;
        }

        string token;
        try
        {
            token = PageReader.ReadToken(html, SignInPath);
        }
        catch (InvalidOperationException)
        {
            return null;
        }

        using var form = new FormUrlEncodedContent(
        [
            new("Input.Email", email),
            new("Input.Password", password),
            new("__RequestVerificationToken", token),
            new("_handler", SignInHandler),
        ]);
        return await client.PostAsync(new Uri(SignInPath, UriKind.Relative), form).ConfigureAwait(false);
    }

    private static bool IsSignInPage(Uri location)
    {
        var absolute = location.IsAbsoluteUri ? location : new Uri(new Uri("https://localhost/"), location);
        return string.Equals(absolute.AbsolutePath, SignInPath, StringComparison.OrdinalIgnoreCase);
    }

    private static string StatusText(HttpStatusCode status) =>
        string.Create(CultureInfo.InvariantCulture, $"status {(int)status}");

    /// <summary>The <c>later</c> timing: its duration and how many requests it covers.</summary>
    private readonly record struct LaterTiming(long Milliseconds, int Requests);

    /// <summary>One demo feedback item of check 12 with its sender (slice 11 FR-050).</summary>
    private sealed record DemoFeedbackItem(string Sender, FeedbackTopic Topic, string Message, int SentDaysBefore, bool Resolved, string? Note);

    /// <summary>
    /// A goal page of check 6: the goal's index in <see cref="DemoHistory.GoalNames"/>, its History card's expected texts
    /// and its expected stat labels (slice 6).
    /// </summary>
    private sealed record HistoryPage(int Index, IReadOnlyList<string> Texts, IReadOnlyList<string> StatLabels);

    /// <summary>
    /// One page of check 5: how many of its expected names it shows, how many it should, and the reason it misses, or
    /// null. The reason holds counts and a path only, never a name.
    /// </summary>
    private sealed record NamesPart(int Found, int Expected, string? Problem)
    {
        public static NamesPart Of(
            string path, HttpStatusCode status, IReadOnlyList<string> found, IReadOnlyList<string> expected, string what)
        {
            if (status != HttpStatusCode.OK)
            {
                return new NamesPart(0, expected.Count, $"GET {path} gave {StatusText(status)}");
            }

            var present = found.ToHashSet(StringComparer.Ordinal);
            var count = expected.Count(present.Contains);
            return count == expected.Count
                ? new NamesPart(count, expected.Count, null)
                : new NamesPart(count, expected.Count, string.Create(CultureInfo.InvariantCulture, $"{count} of {expected.Count} {what} shown"));
        }

        public static NamesPart OfAccountName(HttpStatusCode status, string? heading, string expected)
        {
            if (status != HttpStatusCode.OK)
            {
                return new NamesPart(0, 1, $"GET {ProfilePath} gave {StatusText(status)}");
            }

            return string.Equals(heading, expected, StringComparison.Ordinal)
                ? new NamesPart(1, 1, null)
                : new NamesPart(0, 1, "account name not shown");
        }
    }
}
