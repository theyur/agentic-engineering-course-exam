using System.Collections;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using HT.Application.Operator;
using HT.Domain.Habits;
using HT.SmokeCheck;

namespace HT.UiTests.SmokeChecks;

/// <summary>
/// T008, T024, T025: the smoke check against a scripted site (<see cref="ScriptedHandler"/>), through
/// <see cref="SmokeCheckCommand.RunAsync"/> with no network: check 1 <c>home</c>, check 2 <c>https-redirect</c>,
/// check 3 <c>catalog</c>, check 4 <c>administrator</c>, check 5 <c>demo &lt;email&gt;</c> (with slice 4's goal names and
/// account name, HP-018), check 6 <c>demo history demo4@example.com</c> (slice 5 HP-008, research R-10, with slice 6's
/// stat labels and tile label), check 7 <c>demo report demo5@example.com</c> (slice 6 HP-008, research R-11), check 8
/// <c>demo pause demo6@example.com</c> (slice 7 HP-011), check 9 <c>demo goal changes demo7@example.com</c> (slice 8
/// HP-012), check 10 <c>demo community demo8@example.com</c> (slice 9 HP-012), check 11 <c>demo suggestions
/// demo16@example.com</c> (slice 10 HP-009), check 12 <c>demo administration demo19@example.com</c> (slice 11 HP-008), check 13
/// <c>demo showcase demo23@example.com</c> (slice 12 HP-004), the <c>TIMING</c> line and the result.
/// </summary>
public sealed class RunnerBehaviourTests
{
    private const string Host = "ht-demo.example.net";
    private const string Https = "https://" + Host + "/";
    private const string Http = "http://" + Host + "/";

    private const string DemoPassword = "sentinel-pw-1";
    private const string AdministratorEmail = "sentinel-admin-2@example.com";
    private const string AdministratorPassword = "sentinel-pw-3";

    /// <summary>
    /// The scripted site's one Home, for every client: the visitor hero, whose first <c>h1</c> check 1 reads, and, as a
    /// signed-in Home would show them, the tiles "Due now" and "Missed this week" and a Today row with a "Missed" chip,
    /// which checks 6 and 7 read (slice 6 HP-008). A plain chip and the hero's "Missed" text do not count.
    /// </summary>
    private const string VisitorHome = """
        <!DOCTYPE html><html><body>
        <section class="ht-hero"><div class="ht-hero__inner"><div><h1>Keep the habits you choose</h1></div></div></section>
        <div class="ht-tiles">
        <button type="button" class="ht-tile" aria-pressed="false"><span class="ht-tile__value">3</span><span class="ht-tile__label">Due now</span></button>
        <button type="button" class="ht-tile ht-tile--failed" aria-pressed="false"><span class="ht-tile__value">1</span><span class="ht-tile__label">Missed this week</span></button>
        </div>
        <div class="ht-row"><span class="ht-chip ht-status ht-status--missed">Missed</span></div>
        </body></html>
        """;

    /// <summary>The scripted Home with none of the slice-6 labels or chips: only the hero, as before slice 6.</summary>
    private const string HeroOnlyHome = """
        <!DOCTYPE html><html><body>
        <section class="ht-hero"><div class="ht-hero__inner"><div><h1>Keep the habits you choose</h1></div></div></section>
        <span class="ht-chip">Missed this week</span><span class="ht-chip">Missed</span><span class="ht-chip">Due now</span>
        </body></html>
        """;

    private const string SignedInHome = "<!DOCTYPE html><html><body><h1>Today</h1></body></html>";

    private const string SignInPage = """
        <!DOCTYPE html><html><body><form method="post" action="/sign-in">
        <input type="hidden" name="_handler" value="sign-in" />
        <input type="hidden" name="__RequestVerificationToken" value="scripted-token" />
        </form></body></html>
        """;

    private const string Stylesheet = Https + "app.css";
    private const string Script = Https + "_framework/blazor.web.js";

    private static readonly Regex FirstTiming =
        new(@"^TIMING first \d+ ms, later \d+ ms \(3 requests\)$", RegexOptions.None, TimeSpan.FromSeconds(1));

    private static readonly Regex RetriedTiming =
        new(@"^TIMING first \d+ ms \(retried\), later \d+ ms \(3 requests\)$", RegexOptions.None, TimeSpan.FromSeconds(1));

    private static readonly Regex NoLaterTiming =
        new(@"^TIMING first \d+ ms, later n/a$", RegexOptions.None, TimeSpan.FromSeconds(1));

    /// <summary>The names of the Published habits of the seed catalog: what check 3 expects.</summary>
    private static readonly IReadOnlyList<string> PublishedNames =
        [.. SeedCatalog.Habits.Where(h => h.State == CatalogHabitState.Published).Select(h => h.Definition.Name.Value)];

    /// <summary>The demo custom-habit names of every demo account: what check 5 expects, in all.</summary>
    private static readonly IReadOnlyList<string> DemoHabitNames =
        [.. DemoDataService.DemoEmails.SelectMany(DemoCustomHabits.For).Select(h => h.Name.Value)];

    /// <summary>The demo goal names of every demo account: what check 5 expects on Goals, in all (slice 4 HP-018).</summary>
    private static readonly IReadOnlyList<string> DemoGoalNames =
        [.. DemoDataService.DemoEmails.SelectMany(DemoGoals.DisplayNames)];

    /// <summary>The names of demo4's goals: what check 6 expects on Goals (slice 5 research R-10).</summary>
    private static readonly IReadOnlyList<string> HistoryGoalNames = DemoHistory.GoalNames;

    /// <summary>What check 6 expects in the History card of "Reading": Met, Failed, Pending, Due today, the partial amount and the note.</summary>
    private static readonly IReadOnlyList<string> ReadingTexts =
        ["Met", "Failed", "Pending", "Due today", "12 min", DemoHistory.ReadingNote];

    /// <summary>What check 6 expects in the History card of "Yoga".</summary>
    private static readonly IReadOnlyList<string> YogaTexts = ["Failed", "Missed"];

    /// <summary>The GoalStats stat labels of "Reading"'s page, two of which check 6 expects (slice 6 HP-008).</summary>
    private static readonly IReadOnlyList<string> ReadingStatLabels = ["Consistency", "Streak, commitments", "Longest, commitments"];

    /// <summary>The names of demo5's goals: what check 7 expects on Goals (slice 6 HP-008).</summary>
    private static readonly IReadOnlyList<string> ReportGoalNames = DemoReport.GoalNames;

    /// <summary>The GoalStats stat labels of "Strength training"'s page, one of which check 7 expects (slice 6 HP-008).</summary>
    private static readonly IReadOnlyList<string> StrengthStatLabels = ["Consistency", "Streak, weeks", "Longest, weeks"];

    /// <summary>The names of demo6's goals: "Meditation", whose page check 8 reads, and the paused "Drinking water" (slice 7 HP-011).</summary>
    private static readonly IReadOnlyList<string> PauseGoalNames = DemoPauses.GoalNames;

    /// <summary>The meta text of a paused goal item, as <c>GoalItem</c> renders it (slice 7 HP-004).</summary>
    private const string PausedMeta = "Paused until Sun 22 Nov";

    /// <summary>
    /// The names of demo7's goals: "Reading", whose page check 9 reads, "Meditation", whose page check 9 reads, and the
    /// ended "Sugar" (slice 8 HP-012).
    /// </summary>
    private static readonly IReadOnlyList<string> GoalChangeGoalNames = DemoGoalChanges.GoalNames;

    /// <summary>The names of demo23's five goals: what check 13 expects on Goals (slice 12 HP-004).</summary>
    private static readonly IReadOnlyList<string> ShowcaseGoalNames = DemoShowcase.GoalNames;

    /// <summary>
    /// The good site's Goals page: every demo goal of checks 5, 6, 7, 8, 9 and 13, then a reviewer's goal. demo7's "Reading, 20
    /// min daily" has demo4's name, so on this one-page site it is listed once and check 9 reaches demo4's Reading page,
    /// whose Settings card has the later settings row (slice 8).
    /// </summary>
    private static readonly IReadOnlyList<string> AllGoalNames =
        [.. DemoGoalNames, .. HistoryGoalNames, .. ReportGoalNames, .. PauseGoalNames, .. GoalChangeGoalNames.Except(HistoryGoalNames), .. ShowcaseGoalNames, "A reviewer's goal"];

    /// <summary>The Settings card rows of "Reading"'s page: its target, the later settings row and its schedule (slice 8 HP-001).</summary>
    private static readonly IReadOnlyList<(string Label, string Value)> LaterSettingsRows =
        [("Target", "20 min daily"), ("From Mon 23 Nov", "25 min daily"), ("Schedule", "Every day")];

    /// <summary>The attempt line of demo7's "Meditation, 5 min daily", as <c>GoalDetailBody</c> renders it (slice 8 HP-001).</summary>
    private const string RestartedAttemptLine = "Attempt 2 · started 8 Nov";

    /// <summary>The outcomes of demo7's Goal history, as the Profile's DataTable shows them (slice 8 HP-006).</summary>
    private static readonly IReadOnlyList<string> GoalHistoryOutcomes = ["Achieved", "Abandoned"];

    /// <summary>demo8's band on the Profile's Community tab, as the spec gives it (slice 9 FR-031).</summary>
    private const string SignInBand = "90%+";

    /// <summary>
    /// The good site's Consistency Bands (slice 9 FR-031): one demo participant in each band, with reviewers' names;
    /// "Demo Ada" is the 7th name of "90%+", so it is behind the "+ N more" button.
    /// </summary>
    private static readonly IReadOnlyList<(string Label, IReadOnlyList<string> Names)> CommunityBands =
    [
        ("90%+", ["Ana", "Bo", "Cal", "Dee", "Del", "Demi", "Demo Ada", "Demo Ben", "John Doe"]),
        ("70%+", ["Demo Cleo"]),
        ("50%+", ["Demo Dan", "Demo Eva"]),
        ("Below 50%", ["Demo Finn", "Zed"]),
    ];

    /// <summary>The good site's catalog habit performance (slice 9 FR-031), with a reviewer's habit.</summary>
    private static readonly IReadOnlyList<(string Habit, string Band, string Contributors)> PerformanceRows =
    [
        ("A reviewer's habit", "70%+", "9 contributors"),
        ("Reading", "50%+", "6 contributors"),
        ("Walking", "Insufficient community data", "fewer than 5"),
        ("Yoga", "90%+", "6 contributors"),
    ];

    /// <summary>
    /// The custom-habit cards of demo16 to demo18 with their suggestion Tags and reason (slice 10 FR-030), which the good
    /// site's one custom-habits page shows to every account.
    /// </summary>
    private static readonly IReadOnlyList<(string Habit, string? Tag, string? Reason)> SuggestionCards =
    [
        ("Cold shower", "Suggested", null),
        ("Stretch breaks", "Published in catalog", null),
        ("Gratitude notes", "Suggested", null),
        ("Plant care", "Accepted", null),
        ("No phone in bed", "Suggested", null),
        ("Night jogging", "Not accepted", "Too close to Walking."),
    ];

    /// <summary>The message of "Cold shower", which its review quotes (slice 10 FR-030).</summary>
    private const string ColdShowerMessage = "Many of my friends try this; it would be good to have it ready.";

    /// <summary>The link of "Cold shower" in the good site's queue.</summary>
    private const string ColdShowerReview = "/admin/suggestions?suggestion=d17a98dd-037e-4714-88af-f83c87617c19";

    /// <summary>
    /// The good site's queue (slice 10 FR-030): the three waiting demo suggestions oldest first, one day apart, then a
    /// reviewer's.
    /// </summary>
    private static readonly IReadOnlyList<(string Name, string Meta, string Href)> SuggestionQueue =
    [
        ("No phone in bed", "Health · Reduce · suggested 1 Dec", "/admin/suggestions?suggestion=6f4b966c-1561-4ca3-b82c-07f7a3e29131"),
        ("Gratitude notes", "Mind · Build · suggested 2 Dec", "/admin/suggestions?suggestion=0f37fd02-7e4f-4fb2-85df-152276949824"),
        ("Cold shower", "Body · Build · suggested 3 Dec", ColdShowerReview),
        ("A reviewer's habit", "Home · Build · suggested 4 Dec", "/admin/suggestions?suggestion=5a3c0e1d-2b4f-4c6a-9d8e-7f1a2b3c4d5e"),
    ];

    /// <summary>
    /// The good site's Decided history (slice 10 FR-030), latest decision first: a reviewer's, then the three demo decisions,
    /// each decided one day after it was sent and two days after the next.
    /// </summary>
    private static readonly IReadOnlyList<(string Habit, string Sender, string Sent, string Decision, string Decided, string Reason)> DecidedRows =
    [
        ("A reviewer's habit", "Bo", "3 Dec", "Accepted", "4 Dec", "—"),
        ("Night jogging", "Demo Ivo", "28 Nov", "Not accepted", "29 Nov", "Too close to Walking."),
        ("Plant care", "demo17@example.com", "26 Nov", "Accepted", "27 Nov", "—"),
        ("Stretch breaks", "Demo Hana", "24 Nov", "Published in catalog", "25 Nov", "—"),
    ];

    /// <summary>Check 12's line on a good site (slice 11 HP-008): the refused sign-in, the Feedback tab and the Accounts tab.</summary>
    private const string GoodAdministrationLine = "PASS demo administration demo19@example.com (3 of 3)";

    /// <summary>Check 13's line on a good site (slice 12 HP-004): demo23's five goal names and its name in its band.</summary>
    private const string GoodShowcaseLine = "PASS demo showcase demo23@example.com (6 of 6)";

    /// <summary>Check 12's line when the deactivated demo account's sign-in is not refused with the Notice (slice 11 HP-008).</summary>
    private const string RefusedAdministrationLine =
        "FAIL demo administration demo19@example.com: deactivated demo account is not refused at sign-in";

    /// <summary>The note of the Resolved demo item, in its detail card (slice 11 FR-050).</summary>
    private const string ResolvedNote = "No action needed.";

    /// <summary>The Resolved demo item's row anchor on the Feedback tab (slice 11 HP-003).</summary>
    private const string ResolvedAnchor = "/admin/feedback?filter=all&feedback=d4";

    /// <summary>
    /// The good site's Feedback tab with the filter All (slice 11 FR-050, HP-003): the four demo items, newest first, with a
    /// reviewer's item between them, as <c>AdminFeedback.razor</c> renders its DataTable.
    /// </summary>
    private static readonly IReadOnlyList<(string Date, string Topic, string From, string Message, string Status, string Href)> FeedbackRows =
    [
        ("4 Dec", "Something does not work", "demo20@example.com", "The Record button on Today does nothing on my phone.", "Open", "/admin/feedback?filter=all&feedback=d1"),
        ("3 Dec", "Other", "bo@example.com", "A reviewer's feedback.", "Open", "/admin/feedback?filter=all&feedback=r1"),
        ("3 Dec", "Idea for the app", "demo21@example.com", "Could the week start on Sunday for me?", "Open", "/admin/feedback?filter=all&feedback=d2"),
        ("2 Dec", "Catalog content", "demo22@example.com", "Please add Stretching to the catalog.", "Open", "/admin/feedback?filter=all&feedback=d3"),
        ("27 Nov", "Other", "demo20@example.com", "Thanks, a calm and clear app.", "Resolved", ResolvedAnchor),
    ];

    /// <summary>
    /// The good site's Accounts tab (slice 11 FR-050, HP-004): a reviewer's account and the four demo accounts, as
    /// <c>AdminAccounts.razor</c> renders its DataTable.
    /// </summary>
    private static readonly IReadOnlyList<(string Email, string PublicName, string Joined, string Community, string Status, string? Line)> AccountRows =
    [
        ("bo@example.com", "Bo", "Oct 2026", "Taking part", "Active", null),
        ("demo19@example.com", "—", "Nov 2026", "—", "Deactivated", "4 Dec 2026 · Demo: misuse of the community display name."),
        ("demo20@example.com", "—", "Nov 2026", "Not taking part", "Active", null),
        ("demo21@example.com", "—", "Nov 2026", "Not taking part", "Active", null),
        ("demo22@example.com", "—", "Nov 2026", "Not taking part", "Active", null),
    ];

    /// <summary>The goal page paths of "Reading" and "Yoga" on the good site, as <see cref="GoalsPage"/> links them.</summary>
    private static readonly string ReadingPath = GoalPath(DemoGoalNames.Count);

    private static readonly string YogaPath = GoalPath(DemoGoalNames.Count + 2);

    /// <summary>The goal page path of "Strength training" on the good site.</summary>
    private static readonly string StrengthPath = GoalPath(DemoGoalNames.Count + HistoryGoalNames.Count + 1);

    /// <summary>The goal page path of "Meditation, 10 min daily" on the good site (slice 7).</summary>
    private static readonly string MeditationPath = GoalPath(DemoGoalNames.Count + HistoryGoalNames.Count + ReportGoalNames.Count);

    /// <summary>The goal page path of demo7's "Meditation, 5 min daily" on the good site (slice 8).</summary>
    private static readonly string RestartedMeditationPath = GoalPath(AllGoalNames.ToList().IndexOf(GoalChangeGoalNames[1]));

    /// <summary>
    /// The good site: the visitor Home, the redirect, the catalog with every Published seed habit, the sign-in form
    /// (every sign-in is accepted), the admin page, a custom-habits page with every demo custom habit that links one
    /// stylesheet and one script, a Goals page with every demo goal, demo4's and demo5's included, and a reviewer's goal, a
    /// Profile page whose first heading is "Demo One", the goal pages of "Reading" and "Yoga" with their History cards after
    /// a Settings card, "Reading"'s with its GoalStats stat labels, the goal page of "Strength training" with its stat
    /// labels (slice 6), and the goal page of "Meditation" with an "Excused" status chip in its History card, while the
    /// Goals page, which also answers <c>?tab=paused</c> (the script ignores the query), shows "Drinking water" with the
    /// meta "Paused until Sun 22 Nov" (slice 7). Slice 8: the Goals page, which also answers <c>?tab=ended</c>, shows demo7's
    /// goals, the ended "Sugar" among them; "Reading"'s Settings card has the row "From Mon 23 Nov" with "25 min daily"; the
    /// goal page of demo7's "Meditation" has the attempt line "Attempt 2 · started 8 Nov"; and the Profile page, which also
    /// answers <c>?tab=history</c>, has the Goal history table with "Achieved" and "Abandoned". Slice 9: the Community page
    /// shows <see cref="CommunityBands"/> and <see cref="PerformanceRows"/>, and the Profile page, which also answers
    /// <c>?tab=community</c>, has the "What others can see" card with "90%+" after "Your band now". Slice 10: the catalog
    /// also lists the published demo suggestion "Stretch breaks", the custom-habits page also shows
    /// <see cref="SuggestionCards"/>, and the Suggestions page, which also answers <c>?suggestion=…</c>, shows
    /// <see cref="SuggestionQueue"/>, the review of "Cold shower" and <see cref="DecidedRows"/>. Slice 11: a sign-in as
    /// <c>demo19@example.com</c> answers the sign-in page with the deactivated Notice and no cookie, every other sign-in is
    /// accepted; the Feedback tab, which also answers <c>?feedback=…</c>, shows <see cref="FeedbackRows"/> and the detail card
    /// of the Resolved item with its note, and the Accounts tab shows <see cref="AccountRows"/>. Slice 12: the Goals page also lists
    /// <see cref="ShowcaseGoalNames"/>, the "90%+" row of the Community page also holds "John Doe", and "Yoga" has 6
    /// contributors, the whole demo data's figure.
    /// </summary>
    private static ScriptedHandler GoodSite() => new ScriptedHandler()
        .On(HttpMethod.Get, Https, ScriptedHandler.Html(VisitorHome))
        .On(HttpMethod.Get, Http, ScriptedHandler.Redirect(HttpStatusCode.MovedPermanently, Https))
        .On(HttpMethod.Get, Https + "catalog", ScriptedHandler.Html(CardsPage([.. PublishedNames, "A reviewer's habit", "Stretch breaks"])))
        .On(HttpMethod.Get, Https + "sign-in", ScriptedHandler.Html(SignInPage))
        .OnForm(HttpMethod.Post, Https + "sign-in", fields => SignInAnswer(fields, DeactivatedSignInAnswer))
        .On(HttpMethod.Get, Https + "admin", ScriptedHandler.Html("<!DOCTYPE html><html><body><h1>Admin</h1></body></html>"))
        .On(HttpMethod.Get, Https + "admin/suggestions", ScriptedHandler.Html(SuggestionsPage()))
        .On(HttpMethod.Get, Https + "admin/feedback", ScriptedHandler.Html(FeedbackPage()))
        .On(HttpMethod.Get, Https + "admin/accounts", ScriptedHandler.Html(AccountsPage()))
        .On(HttpMethod.Get, Https + "custom-habits", ScriptedHandler.Html(CardsPage(DemoHabitNames, SuggestionCards)))
        .On(HttpMethod.Get, Https + "goals", ScriptedHandler.Html(GoalsPage(AllGoalNames)))
        .On(HttpMethod.Get, Https + "profile", ScriptedHandler.Html(ProfilePage("Demo One")))
        .On(HttpMethod.Get, Https + "community", ScriptedHandler.Html(CommunityPage(CommunityBands, PerformanceRows)))
        .On(HttpMethod.Get, Https + ReadingPath[1..], ScriptedHandler.Html(GoalPage(
            ["Sat 7", "20 min", .. ReadingTexts, "Show all 28 →"], statLabels: ReadingStatLabels, settingsRows: LaterSettingsRows)))
        .On(HttpMethod.Get, Https + YogaPath[1..], ScriptedHandler.Html(GoalPage(["Mon 2", "Yes", .. YogaTexts])))
        .On(HttpMethod.Get, Https + StrengthPath[1..], ScriptedHandler.Html(GoalPage(["Mon 9", "Yes"], statLabels: StrengthStatLabels)))
        .On(HttpMethod.Get, Https + MeditationPath[1..], ScriptedHandler.Html(GoalPage(["Mon 16", "—"], statusChips: ["Due today", "Pending", "Excused", "Met"])))
        .On(HttpMethod.Get, Https + RestartedMeditationPath[1..], ScriptedHandler.Html(GoalPage(["Sun 22", "5 min"], attemptLine: RestartedAttemptLine)))
        .On(HttpMethod.Get, Stylesheet, ScriptedHandler.Html("body {}"))
        .On(HttpMethod.Get, Script, ScriptedHandler.Html("// script"));

    [Fact]
    public async Task A_good_site_passes_every_check_and_exits_with_0()
    {
        var site = GoodSite();

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(0, exitCode);
        Assert.Equal(
            [
                "PASS home",
                "PASS https-redirect",
                $"PASS catalog ({PublishedNames.Count} of {PublishedNames.Count})",
                "PASS administrator",

                // Slice 4 HP-018: 2 custom habits, 2 goals and the account name; 2 and 2; 2 and 3.
                "PASS demo demo1@example.com (5 of 5)",
                "PASS demo demo2@example.com (4 of 4)",
                "PASS demo demo3@example.com (5 of 5)",

                // Slice 5 HP-008, SC-005: 3 goal names, 6 texts on Reading's page and 2 on Yoga's; slice 6 HP-008: 2 stat
                // labels on Reading's page and the "Due now" tile label on the Home.
                "PASS demo history demo4@example.com (14 of 14)",

                // Slice 6 HP-008: 3 goal names, "Streak, weeks" on Strength training's page, and on the Home the "Missed
                // this week" tile label and the "Missed" status chip.
                "PASS demo report demo5@example.com (6 of 6)",

                // Slice 7 HP-011: "Excused" on Meditation's page, and on the Paused tab the paused goal with its meta.
                "PASS demo pause demo6@example.com (3 of 3)",

                // Slice 8 HP-012: the ended goal on the Ended tab, Meditation's attempt line, Reading's later settings row
                // and "Abandoned" in the Goal history.
                "PASS demo goal changes demo7@example.com (4 of 4)",

                // Slice 9 HP-012: the four demo names in their bands and the three catalog habit rows on the Community
                // page, and demo8's band on the Profile's Community tab.
                "PASS demo community demo8@example.com (8 of 8)",

                // Slice 10 HP-009: the catalog, the suggestion states of demo16 to demo18, and the queue, review and
                // Decided history on /admin/suggestions.
                "PASS demo suggestions demo16@example.com (3 of 3)",

                // Slice 11 HP-008: the refused sign-in of demo19, the four demo items with the Resolved one's note, and the
                // demo accounts' states.
                GoodAdministrationLine,

                // Slice 12 HP-004: demo23's five goal names on Goals and its public display name in its band on the
                // Community page.
                GoodShowcaseLine,
            ],
            lines.Take(15));
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT PASS", lines[16]);
        Assert.Equal(17, lines.Count);
        Assert.Single(site.Requests, r => r == "GET " + Stylesheet);
        Assert.Single(site.Requests, r => r == "GET " + Script);
        Assert.Equal(8, site.Requests.Count(r => r == "GET " + Https + "goals"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=paused");
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=ended");
        Assert.Equal(1, site.Requests.Count(r => r == "GET " + Https + "profile"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=history");

        // Checks 6 and 9 both reach "Reading, 20 min daily", which on this one-page site is one goal page.
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + ReadingPath[1..]));
        Assert.Single(site.Requests, r => r == "GET " + Https + YogaPath[1..]);
        Assert.Single(site.Requests, r => r == "GET " + Https + StrengthPath[1..]);
        Assert.Single(site.Requests, r => r == "GET " + Https + MeditationPath[1..]);
        Assert.Single(site.Requests, r => r == "GET " + Https + RestartedMeditationPath[1..]);
        Assert.Equal(3, site.Requests.Count(r => r == "GET " + Https));
        Assert.All(
            DemoHabitNames.Concat(PublishedNames).Concat(DemoGoalNames).Append("Demo One"),
            name => Assert.DoesNotContain(name, string.Join('\n', lines), StringComparison.Ordinal));
        AssertNoDemoHistoryContent(lines);
        AssertNoDemoReportContent(lines);
        AssertNoDemoPauseContent(lines);
        AssertNoDemoGoalChangeContent(lines);
        AssertNoDemoCommunityContent(lines);

        // Slice 9: check 10 reads the Community page once, as an anonymous visitor, and the Profile's Community tab once;
        // slice 12: check 13 reads the Community page once more, signed in as demo23.
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + "community"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=community");

        // Slice 10: check 11 reads the catalog after check 3, the custom habits of its three accounts after check 5's, the
        // Suggestions page once and the review of "Cold shower" through its link.
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + "catalog"));
        Assert.Equal(6, site.Requests.Count(r => r == "GET " + Https + "custom-habits"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "admin/suggestions");
        Assert.Single(site.Requests, r => r == "GET " + Https + ColdShowerReview[1..]);
        AssertNoDemoSuggestionContent(lines);

        // Slice 11: check 12 reads the Feedback tab with the filter All once, the Resolved item through its anchor once and
        // the Accounts tab once.
        Assert.Single(site.Requests, r => r == "GET " + Https + "admin/feedback?filter=all");
        Assert.Single(site.Requests, r => r == "GET " + Https + ResolvedAnchor[1..]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "admin/accounts");
        AssertNoDemoAdministrationContent(lines);
        AssertNoDemoShowcaseContent(lines);
    }

    [Fact]
    public async Task Demo_administration_signs_in_as_demo19_once_with_the_demo_password_and_only_active_accounts_otherwise()
    {
        var signIns = new List<(string Email, string Password)>();
        var site = GoodSite().OnForm(HttpMethod.Post, Https + "sign-in", fields =>
        {
            lock (signIns)
            {
                signIns.Add((fields["Input.Email"], fields["Input.Password"]));
            }

            return SignInAnswer(fields, DeactivatedSignInAnswer);
        });

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(0, exitCode);
        Assert.Equal(GoodAdministrationLine, lines[13]);
        Assert.Equal([("demo19@example.com", DemoPassword)], signIns.Where(s => s.Email == "demo19@example.com"));
        Assert.DoesNotContain(signIns, s => s.Email is "demo20@example.com" or "demo21@example.com" or "demo22@example.com");
        Assert.Equal(AdministratorEmail, signIns[^2].Email);

        // Slice 12: check 13's sign-in, as demo23 with the demo password, comes after check 12's.
        Assert.Equal((DemoShowcaseService.DemoEmail, DemoPassword), signIns[^1]);
    }

    public static TheoryData<string, string> DemoAdministrationFailures => new()
    {
        { "accepted", RefusedAdministrationLine },
        { "cookie", RefusedAdministrationLine },
        { "no notice", RefusedAdministrationLine },
        { "missing item", "FAIL demo administration demo19@example.com: feedback does not hold the demo items" },
        { "wrong state", "FAIL demo administration demo19@example.com: feedback does not hold the demo items" },
        { "wrong sender", "FAIL demo administration demo19@example.com: feedback does not hold the demo items" },
        { "dates", "FAIL demo administration demo19@example.com: feedback dates do not match the demo items" },
        { "order", "FAIL demo administration demo19@example.com: feedback dates do not match the demo items" },
        { "no note", "FAIL demo administration demo19@example.com: resolved demo item has no note" },
        { "no anchor", "FAIL demo administration demo19@example.com: resolved demo item has no note" },
        { "feedback status", "FAIL demo administration demo19@example.com: GET /admin/feedback?filter=all gave status 500" },
        { "active demo19", "FAIL demo administration demo19@example.com: accounts do not show the demo states" },
        { "no reason", "FAIL demo administration demo19@example.com: accounts do not show the demo states" },
        { "taking part", "FAIL demo administration demo19@example.com: accounts do not show the demo states" },
        { "joined", "FAIL demo administration demo19@example.com: accounts do not show the demo states" },
        { "missing account", "FAIL demo administration demo19@example.com: accounts do not show the demo states" },
        { "accounts status", "FAIL demo administration demo19@example.com: GET /admin/accounts gave status 404" },
        { "admin refused", "FAIL demo administration demo19@example.com: the sign-in was refused" },
    };

    [Theory]
    [MemberData(nameof(DemoAdministrationFailures))]
    public async Task Demo_administration_fails_with_the_first_failing_part_and_names_no_demo_content(string failure, string expected)
    {
        Func<HttpResponseMessage> deactivated = failure switch
        {
            "accepted" => ScriptedHandler.Redirect(HttpStatusCode.Found, "/"),
            "cookie" => () =>
            {
                var response = DeactivatedSignInAnswer();
                response.Headers.Add("Set-Cookie", ".AspNetCore.Identity.Application=chunk; path=/; secure; httponly");
                return response;
            },
            "no notice" => ScriptedHandler.Html(SignInPage),
            _ => DeactivatedSignInAnswer,
        };
        IReadOnlyList<(string Date, string Topic, string From, string Message, string Status, string Href)> feedback = failure switch
        {
            "missing item" => FeedbackRows.Where(r => r.From != "demo22@example.com").ToList(),
            "wrong state" => [.. FeedbackRows.Select(r => r.Status == "Resolved" ? r with { Status = "Open" } : r)],
            "wrong sender" => [.. FeedbackRows.Select(r => r.From == "demo21@example.com" ? r with { From = "demo22@example.com" } : r)],
            "dates" => [.. FeedbackRows.Select(r => r.From == "demo22@example.com" ? r with { Date = "1 Dec" } : r)],
            "order" => [FeedbackRows[2], FeedbackRows[1], FeedbackRows[0], FeedbackRows[3], FeedbackRows[4]],
            "no anchor" => [.. FeedbackRows.Select(r => r.Status == "Resolved" ? r with { Href = "https://elsewhere.example/x" } : r)],
            _ => FeedbackRows,
        };
        IReadOnlyList<(string Email, string PublicName, string Joined, string Community, string Status, string? Line)> accounts = failure switch
        {
            "active demo19" => [.. AccountRows.Select(r => r.Email == "demo19@example.com" ? r with { Status = "Active", Line = null } : r)],
            "no reason" => [.. AccountRows.Select(r => r.Email == "demo19@example.com" ? r with { Line = "4 Dec 2026" } : r)],
            "taking part" => [.. AccountRows.Select(r => r.Email == "demo21@example.com" ? r with { Community = "Taking part" } : r)],
            "joined" => [.. AccountRows.Select(r => r.Email == "demo22@example.com" ? r with { Joined = "Dec 2026" } : r)],
            "missing account" => AccountRows.Where(r => r.Email != "demo20@example.com").ToList(),
            _ => AccountRows,
        };
        var site = GoodSite()
            .OnForm(HttpMethod.Post, Https + "sign-in", fields => SignInAnswer(fields, deactivated, refuseAdministrator: failure == "admin refused"))
            .On(HttpMethod.Get, Https + "admin/feedback", failure == "feedback status"
                ? ScriptedHandler.Status(HttpStatusCode.InternalServerError)
                : ScriptedHandler.Html(FeedbackPage(feedback, failure == "no note" ? null : ResolvedNote)))
            .On(HttpMethod.Get, Https + "admin/accounts", failure == "accounts status"
                ? ScriptedHandler.Status(HttpStatusCode.NotFound)
                : ScriptedHandler.Html(AccountsPage(accounts)));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal(failure == "admin refused" ? "FAIL administrator: the sign-in was refused" : "PASS administrator", lines[3]);
        Assert.Equal(expected, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        AssertNoDemoAdministrationContent(lines);
    }

    [Fact]
    public async Task Demo_showcase_fails_when_its_sign_in_is_refused_and_the_other_checks_pass()
    {
        var site = GoodSite().OnForm(HttpMethod.Post, Https + "sign-in", fields =>
            fields.GetValueOrDefault("Input.Email") == DemoShowcaseService.DemoEmail
                ? ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in")()
                : SignInAnswer(fields, DeactivatedSignInAnswer));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.All(lines.Take(14), line => Assert.StartsWith("PASS ", line, StringComparison.Ordinal));
        Assert.Equal("FAIL demo showcase demo23@example.com: the sign-in was refused", lines[14]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);

        // Check 10 still reads the Community page; check 13 reads neither Goals nor Community without a sign-in.
        Assert.Single(site.Requests, r => r == "GET " + Https + "community");
        Assert.Equal(7, site.Requests.Count(r => r == "GET " + Https + "goals"));
        AssertNoDemoShowcaseContent(lines);
    }

    public static TheoryData<string, string> DemoShowcaseFailures => new()
    {
        { "goals status", "FAIL demo showcase demo23@example.com: GET /goals gave status 500" },
        { "goal missing", "FAIL demo showcase demo23@example.com: 4 of 5 goal names shown" },
        { "community status", "FAIL demo showcase demo23@example.com: GET /community gave status 500" },
        { "name missing", "FAIL demo showcase demo23@example.com: 0 of 1 band names on the Community page shown" },
        { "other band", "FAIL demo showcase demo23@example.com: 0 of 1 band names on the Community page shown" },
        { "name in other case", "FAIL demo showcase demo23@example.com: 0 of 1 band names on the Community page shown" },
    };

    [Theory]
    [MemberData(nameof(DemoShowcaseFailures))]
    public async Task Demo_showcase_fails_with_the_first_failing_part_and_still_reads_the_Community_page(string failure, string expected)
    {
        // Check 13 makes the last request to Goals (the script ignores the query: checks 5 to 9 make nine before it) and the
        // second to Community (check 10 makes the first).
        var goodGoals = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var goodCommunity = ScriptedHandler.Html(CommunityPage(CommunityBands, PerformanceRows));
        Func<HttpResponseMessage>? badGoals = failure switch
        {
            "goals status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "goal missing" => ScriptedHandler.Html(GoalsPage(AllGoalNames.Where(n => n != ShowcaseGoalNames[2]))),
            _ => null,
        };
        Func<HttpResponseMessage>? badCommunity = failure switch
        {
            "community status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "name missing" => ScriptedHandler.Html(CommunityPage(WithJohn(null), PerformanceRows)),
            "other band" => ScriptedHandler.Html(CommunityPage(WithJohn("70%+"), PerformanceRows)),
            "name in other case" => ScriptedHandler.Html(CommunityPage(WithJohn("90%+", "john doe"), PerformanceRows)),
            _ => null,
        };
        var site = GoodSite();
        if (badGoals is not null)
        {
            site.On(HttpMethod.Get, Https + "goals", [.. Enumerable.Repeat(goodGoals, 9), badGoals]);
        }

        if (badCommunity is not null)
        {
            site.On(HttpMethod.Get, Https + "community", goodCommunity, badCommunity);
        }

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.All(lines.Take(14), line => Assert.StartsWith("PASS ", line, StringComparison.Ordinal));
        Assert.Equal(expected, lines[14]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + "community"));
        AssertNoDemoShowcaseContent(lines);
    }

    /// <summary>The good site's bands with "John Doe" (as <paramref name="name"/>) in the row <paramref name="band"/>, or in none.</summary>
    private static List<(string Label, IReadOnlyList<string> Names)> WithJohn(string? band, string name = "John Doe")
    {
        List<(string Label, IReadOnlyList<string> Names)> bands = [];
        foreach (var (label, names) in CommunityBands)
        {
            List<string> kept = [.. names.Where(n => n != "John Doe")];
            if (label == band)
            {
                kept.Add(name);
            }

            bands.Add((label, kept));
        }

        return bands;
    }

    /// <summary>
    /// No line holds a showcase goal name, note, reason, bare habit name, band or the public display name "John Doe"
    /// (slice 12 HP-004, tasks.md "Conventions" content scan).
    /// </summary>
    private static void AssertNoDemoShowcaseContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                DemoShowcase.DentistReason, DemoShowcase.WorkTripReason, DemoShowcase.VacationReason, DemoShowcase.BackPainNote,
                DemoShowcase.TiredNote, DemoShowcase.ForgotNote, DemoShowcase.BonusMonthNote, DemoShowcase.CarRepairNote,
                DemoShowcase.VacationNote, DemoShowcase.BirthdayNote, DemoShowcase.DryWeekNote, DemoShowcase.NoTvNote,
                DemoShowcase.FootballNote, DemoShowcase.MovieMarathonNote, .. ShowcaseGoalNames,
                "Yoga", "Language practice", "Saving money", "Alcohol", "Watching TV", DemoShowcase.PublicName.Value, "90%+",
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Demo_administration_passes_across_New_Year()
    {
        // FR-050's relative dates when the run time is early in January: a step across New Year is one year forward.
        IReadOnlyList<(string Date, string Topic, string From, string Message, string Status, string Href)> rows =
        [
            FeedbackRows[0] with { Date = "2 Jan" },
            FeedbackRows[2] with { Date = "1 Jan" },
            FeedbackRows[3] with { Date = "31 Dec" },
            FeedbackRows[4] with { Date = "26 Dec" },
        ];
        var site = GoodSite().On(HttpMethod.Get, Https + "admin/feedback", ScriptedHandler.Html(FeedbackPage(rows)));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(0, exitCode);
        Assert.Equal(GoodAdministrationLine, lines[13]);
    }

    /// <summary>
    /// The answer to a sign-in post: <paramref name="deactivated"/> for <c>demo19@example.com</c>, a redirect back to Sign in
    /// for the administrator when <paramref name="refuseAdministrator"/>, and a redirect to the Home for every other account.
    /// </summary>
    private static HttpResponseMessage SignInAnswer(
        IReadOnlyDictionary<string, string> fields, Func<HttpResponseMessage> deactivated, bool refuseAdministrator = false)
    {
        var email = fields.GetValueOrDefault("Input.Email");
        if (email == "demo19@example.com")
        {
            return deactivated();
        }

        return refuseAdministrator && email == AdministratorEmail
            ? ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in")()
            : ScriptedHandler.Redirect(HttpStatusCode.Found, "/")();
    }

    /// <summary>The sign-in page again with the deactivated Notice, as <c>SignInForm.razor</c> renders it, and no cookie (slice 11 HP-007).</summary>
    private static HttpResponseMessage DeactivatedSignInAnswer() => ScriptedHandler.Html("""
        <!DOCTYPE html><html><body><form method="post" action="/sign-in" class="ht-card ht-stack">
        <div class="ht-notice ht-notice--neutral" role="alert">This account is deactivated. Contact the administrators.</div>
        <input type="hidden" name="_handler" value="sign-in" />
        </form></body></html>
        """)();

    /// <summary>
    /// The Feedback tab as <c>AdminFeedback.razor</c> renders it (slice 11 HP-003): the DataTable "Feedback" with the
    /// rows, each Topic a row anchor, and the detail card of the Resolved item "Other" with its note in the note field,
    /// or an empty note field.
    /// </summary>
    private static string FeedbackPage(
        IReadOnlyList<(string Date, string Topic, string From, string Message, string Status, string Href)>? rows = null, string? note = ResolvedNote) =>
        $"""
         <!DOCTYPE html><html><body><div class="ht-container"><div class="ht-page-head"><h1>Administration</h1></div>
         <nav class="ht-tabs"><a href="/admin/feedback">Feedback <span class="ht-count">3</span></a></nav>
         <div class="ht-table-wrap"><table class="ht-table" aria-label="Feedback"><thead><tr><th scope="col">Date</th><th scope="col">Topic</th><th scope="col">From</th><th scope="col">Message</th><th scope="col">Status</th><th scope="col"></th></tr></thead><tbody>
         {string.Concat((rows ?? FeedbackRows).Select(r => $"<tr><td><b>{r.Date}</b></td>\n<td><a class=\"ht-row-link\" href=\"{WebUtility.HtmlEncode(r.Href)}\">{WebUtility.HtmlEncode(r.Topic)}</a></td>\n<td class=\"ht-muted\">{WebUtility.HtmlEncode(r.From)}</td>\n<td class=\"ht-cell--clip\">{WebUtility.HtmlEncode(r.Message)}</td>\n<td><span class=\"{(r.Status == "Open" ? "ht-chip ht-chip--strong" : "ht-chip")}\">{r.Status}</span></td>\n<td class=\"ht-actions\"><button type=\"button\" class=\"ht-btn ht-btn--sm\">Mark resolved</button></td></tr>"))}
         </tbody></table></div>
         <section class="ht-card" aria-label="Selected feedback"><div class="ht-card__head"><h2 class="ht-card__title">Other</h2><span class="ht-spacer"></span><span class="ht-muted">demo20@example.com · 27 Nov, 10:00</span></div>
         <div class="ht-stack"><blockquote class="ht-quote">Thanks, a calm and clear app.</blockquote>
         <label class="ht-field"><span class="ht-field__label">Internal note</span><textarea class="ht-input" id="feedback-note">{WebUtility.HtmlEncode(note ?? string.Empty)}</textarea></label></div></section>
         </div></body></html>
         """;

    /// <summary>The Accounts tab as <c>AdminAccounts.razor</c> renders it (slice 11 HP-004): the DataTable "Registered accounts" with the rows.</summary>
    private static string AccountsPage(
        IReadOnlyList<(string Email, string PublicName, string Joined, string Community, string Status, string? Line)>? rows = null) =>
        $"""
         <!DOCTYPE html><html><body><div class="ht-container"><div class="ht-page-head"><h1>Administration</h1></div>
         <div class="ht-table-wrap"><table class="ht-table" aria-label="Registered accounts"><thead><tr><th scope="col">Account</th><th scope="col">Public name</th><th scope="col">Joined</th><th scope="col">Community</th><th scope="col">Status</th><th scope="col"></th></tr></thead><tbody>
         {string.Concat((rows ?? AccountRows).Select(r => $"<tr><td><b>{WebUtility.HtmlEncode(r.Email)}</b></td>\n<td>{WebUtility.HtmlEncode(r.PublicName)}</td>\n<td>{r.Joined}</td>\n<td class=\"ht-muted\">{r.Community}</td>\n<td><span class=\"{(r.Status == "Deactivated" ? "ht-chip ht-chip--strong" : "ht-chip")}\">{r.Status}</span>{(r.Line is null ? string.Empty : $"\n<div class=\"ht-muted\">{WebUtility.HtmlEncode(r.Line)}</div>")}</td>\n<td class=\"ht-actions\"><button type=\"button\" class=\"ht-btn ht-btn--sm\">Deactivate</button></td></tr>"))}
         </tbody></table></div><p class="ht-footnote">Deactivation keeps all data.</p></div></body></html>
         """;

    /// <summary>
    /// No line holds a demo feedback message, topic, the internal note, the deactivation reason, a sender or listed email
    /// other than check 12's own name, a state word, a date or an anchor (slice 11 HP-008, HP-010).
    /// </summary>
    private static void AssertNoDemoAdministrationContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                .. FeedbackRows.Select(r => r.Message), .. FeedbackRows.Select(r => r.Topic), ResolvedNote,
                "Demo: misuse of the community display name.", "misuse", "demo20@example.com", "demo21@example.com",
                "demo22@example.com", "bo@example.com", "Resolved", "Deactivated", "Not taking part", "Nov 2026", "feedback=",
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Demo_suggestions_passes_across_New_Year()
    {
        // FR-030's relative dates when the run time is early in January: a step across New Year is one year forward.
        var site = GoodSite().On(HttpMethod.Get, Https + "admin/suggestions", ScriptedHandler.Html(SuggestionsPage(
            queue: [.. SuggestionQueue.Select((row, i) => row with { Meta = i switch { 0 => "Health · Reduce · suggested 31 Dec", 1 => "Mind · Build · suggested 1 Jan", 2 => "Body · Build · suggested 2 Jan", _ => row.Meta } })],
            decided:
            [
                ("Night jogging", "Demo Ivo", "1 Jan", "Not accepted", "2 Jan", "Too close to Walking."),
                ("Plant care", "demo17@example.com", "30 Dec", "Accepted", "31 Dec", "—"),
                ("Stretch breaks", "Demo Hana", "28 Dec", "Published in catalog", "29 Dec", "—"),
            ])));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(0, exitCode);
        Assert.Equal("PASS demo suggestions demo16@example.com (3 of 3)", lines[12]);
    }

    public static TheoryData<string, string> DemoSuggestionsCatalogFailures => new()
    {
        { "status", "FAIL demo suggestions demo16@example.com: GET /catalog gave status 500" },
        { "published missing", "FAIL demo suggestions demo16@example.com: catalog does not list the published demo suggestion" },
        { "draft listed", "FAIL demo suggestions demo16@example.com: catalog lists an unpublished demo suggestion" },
        { "rejected listed", "FAIL demo suggestions demo16@example.com: catalog lists an unpublished demo suggestion" },
    };

    [Theory]
    [MemberData(nameof(DemoSuggestionsCatalogFailures))]
    public async Task Demo_suggestions_fails_when_the_catalog_misses_the_published_habit_or_lists_an_unpublished_one(string failure, string expected)
    {
        // The catalog of checks 3 and 11 in turn: only check 11's answer is changed, and the other parts are still read.
        var bad = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "published missing" => ScriptedHandler.Html(CardsPage(PublishedNames)),
            "draft listed" => ScriptedHandler.Html(CardsPage([.. PublishedNames, "Stretch breaks", "Plant care"])),
            _ => ScriptedHandler.Html(CardsPage([.. PublishedNames, "Stretch breaks", "Night jogging"])),
        };
        var site = GoodSite().On(HttpMethod.Get, Https + "catalog", ScriptedHandler.Html(CardsPage([.. PublishedNames, "Stretch breaks"])), bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal($"PASS catalog ({PublishedNames.Count} of {PublishedNames.Count})", lines[2]);
        Assert.Equal(expected, lines[12]);
        Assert.Single(site.Requests, r => r == "GET " + Https + ColdShowerReview[1..]);
        AssertNoDemoSuggestionContent(lines);
    }

    public static TheoryData<string, string> DemoSuggestionsCustomHabitFailures => new()
    {
        { "status", "FAIL demo suggestions demo16@example.com: GET /custom-habits gave status 500" },
        { "no reason", "FAIL demo suggestions demo16@example.com: custom habits do not show the expected suggestion states" },
        { "other state", "FAIL demo suggestions demo16@example.com: custom habits do not show the expected suggestion states" },
        { "no state", "FAIL demo suggestions demo16@example.com: custom habits do not show the expected suggestion states" },
        { "sign-in", "FAIL demo suggestions demo16@example.com: the sign-in was refused" },
    };

    [Theory]
    [MemberData(nameof(DemoSuggestionsCustomHabitFailures))]
    public async Task Demo_suggestions_fails_when_a_demo_suggesters_custom_habits_miss_a_state_and_still_reads_every_page(string failure, string expected)
    {
        // Custom habits is one page on this site: check 5 reads it 3 times, then demo16, demo17 and demo18 in turn; only
        // demo18's answer is changed. The sign-ins: the administrator, demo1 to demo8, then demo16 is refused.
        var good = ScriptedHandler.Html(CardsPage(DemoHabitNames, SuggestionCards));
        var bad = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "no reason" => ScriptedHandler.Html(CardsPage(DemoHabitNames, [.. SuggestionCards.Select(c => c with { Reason = null })])),
            "other state" => ScriptedHandler.Html(CardsPage(DemoHabitNames, [.. SuggestionCards.Select(c => c.Habit == "No phone in bed" ? c with { Tag = "Accepted" } : c)])),
            _ => ScriptedHandler.Html(CardsPage(DemoHabitNames, [.. SuggestionCards.Select(c => c.Habit == "Night jogging" ? c with { Tag = null, Reason = null } : c)])),
        };
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = failure == "sign-in"
            ? GoodSite().On(HttpMethod.Post, Https + "sign-in",
                accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"), accepted)
            : GoodSite().On(HttpMethod.Get, Https + "custom-habits", good, good, good, good, good, bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo community demo8@example.com (8 of 8)", lines[11]);
        Assert.Equal(expected, lines[12]);
        Assert.Equal(failure == "sign-in" ? 5 : 6, site.Requests.Count(r => r == "GET " + Https + "custom-habits"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "admin/suggestions");
        AssertNoDemoSuggestionContent(lines);
    }

    public static TheoryData<string, string> DemoSuggestionsSuggestionsPageFailures => new()
    {
        { "sign-in", "FAIL demo suggestions demo16@example.com: the sign-in was refused" },
        { "status", "FAIL demo suggestions demo16@example.com: GET /admin/suggestions gave status 404" },
        { "queue order", "FAIL demo suggestions demo16@example.com: queue does not hold the demo suggestions" },
        { "queue missing", "FAIL demo suggestions demo16@example.com: queue does not hold the demo suggestions" },
        { "queue link elsewhere", "FAIL demo suggestions demo16@example.com: queue does not hold the demo suggestions" },
        { "queue dates", "FAIL demo suggestions demo16@example.com: queue dates do not match the demo suggestions" },
        { "queue and history", "FAIL demo suggestions demo16@example.com: queue does not hold the demo suggestions" },
        { "review status", "FAIL demo suggestions demo16@example.com: GET the review page gave status 404" },
        { "review sender", "FAIL demo suggestions demo16@example.com: review does not show the demo sender" },
        { "review quote", "FAIL demo suggestions demo16@example.com: review does not show the demo sender" },
        { "history order", "FAIL demo suggestions demo16@example.com: history does not hold the demo decisions" },
        { "history decision", "FAIL demo suggestions demo16@example.com: history does not hold the demo decisions" },
        { "history reason", "FAIL demo suggestions demo16@example.com: history does not hold the demo decisions" },
        { "history decided", "FAIL demo suggestions demo16@example.com: history dates do not match the demo decisions" },
        { "history rows", "FAIL demo suggestions demo16@example.com: history dates do not match the demo decisions" },
    };

    [Theory]
    [MemberData(nameof(DemoSuggestionsSuggestionsPageFailures))]
    public async Task Demo_suggestions_fails_with_the_first_failing_part_of_the_suggestions_page(string failure, string expected)
    {
        // The Suggestions page answers both its GETs (the script ignores the query): the first is the queue and history, the
        // second the review of "Cold shower".
        IReadOnlyList<(string Name, string Meta, string Href)> queue = failure switch
        {
            "queue order" or "queue and history" => [SuggestionQueue[1], SuggestionQueue[0], SuggestionQueue[2], SuggestionQueue[3]],
            "queue missing" => [SuggestionQueue[0], SuggestionQueue[2], SuggestionQueue[3]],
            "queue link elsewhere" => [SuggestionQueue[0], SuggestionQueue[1], SuggestionQueue[2] with { Href = "//elsewhere.example.net/admin/suggestions" }, SuggestionQueue[3]],
            "queue dates" => [SuggestionQueue[0], SuggestionQueue[1] with { Meta = "Mind · Build · suggested 3 Dec" }, SuggestionQueue[2], SuggestionQueue[3]],
            _ => SuggestionQueue,
        };
        IReadOnlyList<(string Habit, string Sender, string Sent, string Decision, string Decided, string Reason)> decided = failure switch
        {
            "history order" or "queue and history" => [DecidedRows[0], DecidedRows[2], DecidedRows[1], DecidedRows[3]],
            "history decision" => [DecidedRows[0], DecidedRows[1], DecidedRows[2] with { Decision = "Published in catalog" }, DecidedRows[3]],
            "history reason" => [DecidedRows[0], DecidedRows[1] with { Reason = "—" }, DecidedRows[2], DecidedRows[3]],
            "history decided" => [DecidedRows[0], DecidedRows[1], DecidedRows[2] with { Decided = "28 Nov" }, DecidedRows[3]],
            "history rows" => [DecidedRows[0], DecidedRows[1] with { Sent = "27 Nov", Decided = "28 Nov" }, DecidedRows[2], DecidedRows[3]],
            _ => DecidedRows,
        };
        var list = ScriptedHandler.Html(SuggestionsPage(queue: queue, decided: decided));
        var review = failure switch
        {
            "review status" => ScriptedHandler.Status(HttpStatusCode.NotFound),
            "review sender" => ScriptedHandler.Html(SuggestionsPage(reviewLine: "from Demo Ivo · 3 Dec")),
            "review quote" => ScriptedHandler.Html(SuggestionsPage(quote: null)),
            _ => list,
        };
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = failure switch
        {
            "sign-in" => GoodSite().On(HttpMethod.Post, Https + "sign-in",
                accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in")),
            "status" => GoodSite().On(HttpMethod.Get, Https + "admin/suggestions", ScriptedHandler.Status(HttpStatusCode.NotFound)),
            _ => GoodSite().On(HttpMethod.Get, Https + "admin/suggestions", list, review),
        };

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo community demo8@example.com (8 of 8)", lines[11]);
        Assert.Equal(expected, lines[12]);
        // Check 12 passes, except after a refused administrator sign-in, whose last scripted answer repeats for check 12's.
        Assert.Equal(failure == "sign-in" ? RefusedAdministrationLine : GoodAdministrationLine, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        AssertNoDemoSuggestionContent(lines);
        if (failure is "queue missing" or "queue link elsewhere")
        {
            // Without the link of "Cold shower" no review is opened.
            Assert.DoesNotContain(site.Requests, r => r.Contains("suggestion=", StringComparison.Ordinal));
        }
    }

    [Fact]
    public async Task Demo_community_fails_when_its_sign_in_is_refused_after_reading_the_Community_page()
    {
        // The administrator and demo1 to demo7 sign in; demo8 goes back to Sign in, and so do check 11's and check 13's
        // sign-ins, after the last scripted answer (slices 10 and 12).
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            accepted, accepted, accepted, accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo goal changes demo7@example.com (4 of 4)", lines[10]);
        Assert.Equal("FAIL demo community demo8@example.com: the sign-in was refused", lines[11]);
        Assert.Equal("FAIL demo suggestions demo16@example.com: the sign-in was refused", lines[12]);
        Assert.Equal(RefusedAdministrationLine, lines[13]);
        Assert.Equal("FAIL demo showcase demo23@example.com: the sign-in was refused", lines[14]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "community");
        Assert.DoesNotContain(site.Requests, r => r == "GET " + Https + "profile?tab=community");
        AssertNoDemoCommunityContent(lines);
    }

    public static TheoryData<string, string> DemoCommunityPageFailures => new()
    {
        { "status", "FAIL demo community demo8@example.com: GET /community gave status 500" },
        { "band moved", "FAIL demo community demo8@example.com: 3 of 4 band names on the Community page shown" },
        { "name missing", "FAIL demo community demo8@example.com: 3 of 4 band names on the Community page shown" },
        { "name in other case", "FAIL demo community demo8@example.com: 3 of 4 band names on the Community page shown" },
        { "contributors", "FAIL demo community demo8@example.com: 2 of 3 catalog habit rows on the Community page shown" },
        { "insufficient shown with a band", "FAIL demo community demo8@example.com: 2 of 3 catalog habit rows on the Community page shown" },
        { "habit missing", "FAIL demo community demo8@example.com: 2 of 3 catalog habit rows on the Community page shown" },
        { "band and rows", "FAIL demo community demo8@example.com: 3 of 4 band names on the Community page shown" },
    };

    [Theory]
    [MemberData(nameof(DemoCommunityPageFailures))]
    public async Task Demo_community_fails_with_the_first_failing_part_of_the_Community_page_and_still_reads_the_Profile(string failure, string expected)
    {
        IReadOnlyList<(string Label, IReadOnlyList<string> Names)> bands = failure switch
        {
            "band moved" or "band and rows" =>
                [("90%+", ["Demo Ada", "Demo Ben"]), ("70%+", ["Demo Cleo", "Demo Eva"]), ("50%+", []), ("Below 50%", ["Demo Finn"])],
            "name missing" => [("90%+", ["Demo Ada"]), ("70%+", ["Demo Cleo"]), ("50%+", ["Demo Eva"]), ("Below 50%", [])],
            "name in other case" => [("90%+", ["demo ada"]), ("70%+", ["Demo Cleo"]), ("50%+", ["Demo Eva"]), ("Below 50%", ["Demo Finn"])],
            _ => CommunityBands,
        };
        IReadOnlyList<(string Habit, string Band, string Contributors)> rows = failure switch
        {
            "contributors" or "band and rows" =>
                [("Reading", "50%+", "6 contributors"), ("Walking", "Insufficient community data", "fewer than 5"), ("Yoga", "90%+", "5 contributors")],
            "insufficient shown with a band" =>
                [("Reading", "50%+", "6 contributors"), ("Walking", "Below 50%", "fewer than 5"), ("Yoga", "90%+", "6 contributors")],
            "habit missing" => [("Reading", "50%+", "6 contributors"), ("Yoga", "90%+", "6 contributors")],
            _ => PerformanceRows,
        };
        var page = failure == "status"
            ? ScriptedHandler.Status(HttpStatusCode.InternalServerError)
            : ScriptedHandler.Html(CommunityPage(bands, rows));
        var site = GoodSite().On(HttpMethod.Get, Https + "community", page);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo goal changes demo7@example.com (4 of 4)", lines[10]);
        Assert.Equal(expected, lines[11]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=community");
        AssertNoDemoCommunityContent(lines);
    }

    public static TheoryData<string, string> DemoCommunityProfileFailures => new()
    {
        { "status", "FAIL demo community demo8@example.com: GET /profile?tab=community gave status 500" },
        { "not in a band", "FAIL demo community demo8@example.com: 0 of 1 band lines on the Profile shown" },
        { "other band", "FAIL demo community demo8@example.com: 0 of 1 band lines on the Profile shown" },
        { "not taking part", "FAIL demo community demo8@example.com: 0 of 1 band lines on the Profile shown" },
    };

    [Theory]
    [MemberData(nameof(DemoCommunityProfileFailures))]
    public async Task Demo_community_fails_when_the_Profiles_Community_tab_does_not_show_demo8s_band(string failure, string expected)
    {
        // The Profile answers every tab (the script ignores the query): checks 5 and 9 read it too, so only check 10's line is
        // asserted.
        var page = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "not in a band" => ScriptedHandler.Html(ProfilePage("Demo One", bandNow: null)),
            "other band" => ScriptedHandler.Html(ProfilePage("Demo One", bandNow: "70%+")),
            _ => ScriptedHandler.Html(ProfilePage("Demo One", takesPart: false)),
        };
        var site = GoodSite().On(HttpMethod.Get, Https + "profile", page);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal(expected, lines[11]);
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + "community"));
        AssertNoDemoCommunityContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_when_Readings_page_misses_a_stat_label()
    {
        // "Streak, commitments" only as a part of a longer label and in the History card: neither counts.
        var site = GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..], ScriptedHandler.Html(GoalPage(
            [.. ReadingTexts, "Streak, commitments"], statLabels: ["Consistency", "Streak, commitments so far"])));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: 1 of 2 stat labels on goal page 1 shown", lines[7]);
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", lines[8]);
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_when_the_Home_has_no_Due_now_tile_label()
    {
        // The Home of checks 1, 6 and 7 in turn: check 6's has the words only in plain chips, not as tile labels.
        var site = GoodSite().On(HttpMethod.Get, Https,
            ScriptedHandler.Html(VisitorHome), ScriptedHandler.Html(HeroOnlyHome), ScriptedHandler.Html(VisitorHome));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS home", lines[0]);
        Assert.Equal("FAIL demo history demo4@example.com: 0 of 1 tile labels on the Home shown", lines[7]);
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", lines[8]);
    }

    [Fact]
    public async Task Demo_report_fails_when_its_sign_in_is_refused_and_the_other_checks_pass()
    {
        // The administrator and demo1 to demo4 sign in; demo5 goes back to Sign in; demo6, demo7, demo8 and check 11's accounts,
        // after the last scripted answer, sign in.
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"), accepted);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo history demo4@example.com (14 of 14)", lines[7]);
        Assert.Equal("FAIL demo report demo5@example.com: the sign-in was refused", lines[8]);
        Assert.Equal("PASS demo pause demo6@example.com (3 of 3)", lines[9]);
        Assert.Equal("PASS demo goal changes demo7@example.com (4 of 4)", lines[10]);
        Assert.Equal("PASS demo community demo8@example.com (8 of 8)", lines[11]);
        Assert.Equal("PASS demo suggestions demo16@example.com (3 of 3)", lines[12]);
        Assert.Equal(RefusedAdministrationLine, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    public static TheoryData<string, string> DemoReportGoalsFailures => new()
    {
        { "names", "FAIL demo report demo5@example.com: 2 of 3 goal names shown" },
        { "no link", "FAIL demo report demo5@example.com: no link for goal page 2" },
        { "status", "FAIL demo report demo5@example.com: GET /goals gave status 500" },
    };

    [Theory]
    [MemberData(nameof(DemoReportGoalsFailures))]
    public async Task Demo_report_fails_when_its_goals_page_misses_a_goal_or_a_link_or_is_not_shown(string failure, string expected)
    {
        // Goals is one page on this site: checks 5 and 6 read it first (4 times), then check 7 reads the 5th answer.
        var good = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var bad = failure switch
        {
            "names" => ScriptedHandler.Html(GoalsPage([.. AllGoalNames.Where(n => n != ReportGoalNames[2])])),
            "no link" => ScriptedHandler.Html(GoalsPage(AllGoalNames).Replace($" href=\"{StrengthPath}\"", string.Empty, StringComparison.Ordinal)),
            _ => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
        };
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo history demo4@example.com (14 of 14)", lines[7]);
        Assert.Equal(expected, lines[8]);
        AssertNoDemoReportContent(lines);
    }

    [Fact]
    public async Task Demo_report_fails_with_the_status_of_Strength_trainings_page()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + StrengthPath[1..], ScriptedHandler.Status(HttpStatusCode.NotFound));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo report demo5@example.com: GET goal page 2 gave status 404", lines[8]);
        Assert.Equal(3, site.Requests.Count(r => r == "GET " + Https));
        AssertNoDemoReportContent(lines);
    }

    [Fact]
    public async Task Demo_report_fails_when_weeks_is_only_in_the_trend_and_not_a_stat_label()
    {
        // The trend's "last 12 weeks" and a part of a label do not count (slice 6 research R-11).
        var site = GoodSite().On(HttpMethod.Get, Https + StrengthPath[1..], ScriptedHandler.Html(GoalPage(
            ["last 12 weeks", "Streak, weeks"], statLabels: ["Consistency", "Streak, weeks so far", "Longest, weeks"])));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo report demo5@example.com: 0 of 1 stat labels on goal page 2 shown", lines[8]);
        AssertNoDemoReportContent(lines);
    }

    public static TheoryData<string, string> DemoReportHomeFailures => new()
    {
        { "status", "FAIL demo report demo5@example.com: GET / gave status 500" },
        { "tile", "FAIL demo report demo5@example.com: 0 of 1 tile labels on the Home shown" },
        { "chip", "FAIL demo report demo5@example.com: 0 of 1 status chips on the Home shown" },
    };

    [Theory]
    [MemberData(nameof(DemoReportHomeFailures))]
    public async Task Demo_report_fails_when_the_Home_misses_the_tile_label_or_the_Missed_chip_or_is_not_shown(string failure, string expected)
    {
        // The Home of checks 1, 6 and 7 in turn: only check 7's answer is changed.
        var bad = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "tile" => ScriptedHandler.Html(VisitorHome.Replace("<span class=\"ht-tile__label\">Missed this week</span>", "<span class=\"ht-tile__label\">Missed</span>", StringComparison.Ordinal)),
            _ => ScriptedHandler.Html(VisitorHome.Replace("ht-chip ht-status ht-status--missed\">Missed", "ht-chip ht-status ht-status--pending\">Pending", StringComparison.Ordinal)),
        };
        var site = GoodSite().On(HttpMethod.Get, Https, ScriptedHandler.Html(VisitorHome), ScriptedHandler.Html(VisitorHome), bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS home", lines[0]);
        Assert.Equal("PASS demo history demo4@example.com (14 of 14)", lines[7]);
        Assert.Equal(expected, lines[8]);
        AssertNoDemoReportContent(lines);
    }

    [Fact]
    public async Task Demo_pause_fails_when_its_sign_in_is_refused_and_the_other_checks_pass()
    {
        // The administrator and demo1 to demo5 sign in; demo6 goes back to Sign in, and so do demo7, demo8 and check 11's
        // accounts, after the last scripted answer.
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            accepted, accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", lines[8]);
        Assert.Equal("FAIL demo pause demo6@example.com: the sign-in was refused", lines[9]);
        Assert.Equal("FAIL demo goal changes demo7@example.com: the sign-in was refused", lines[10]);
        Assert.Equal("FAIL demo community demo8@example.com: the sign-in was refused", lines[11]);
        Assert.Equal("FAIL demo suggestions demo16@example.com: the sign-in was refused", lines[12]);
        Assert.Equal(RefusedAdministrationLine, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        Assert.DoesNotContain(site.Requests, r => r == "GET " + Https + "goals?tab=paused");
    }

    public static TheoryData<string, string> DemoPauseGoalPageFailures => new()
    {
        { "goals status", "FAIL demo pause demo6@example.com: GET /goals gave status 500" },
        { "no link", "FAIL demo pause demo6@example.com: no link for goal page 1" },
        { "page status", "FAIL demo pause demo6@example.com: GET goal page 1 gave status 404" },
        { "plain chip", "FAIL demo pause demo6@example.com: 0 of 1 status chips on goal page 1 shown" },
    };

    [Theory]
    [MemberData(nameof(DemoPauseGoalPageFailures))]
    public async Task Demo_pause_fails_when_Meditations_page_has_no_Excused_chip_or_cannot_be_reached_and_still_reads_the_Paused_tab(
        string failure, string expected)
    {
        // Goals is one page on this site, which also answers ?tab=paused: checks 5 to 7 read it first (5 times), then
        // check 8 reads the 6th answer for its Goals page and the 7th for its Paused tab.
        var good = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var site = failure switch
        {
            "goals status" => GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good, ScriptedHandler.Status(HttpStatusCode.InternalServerError), good),
            "no link" => GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good,
                ScriptedHandler.Html(GoalsPage(AllGoalNames).Replace($" href=\"{MeditationPath}\"", string.Empty, StringComparison.Ordinal)), good),
            "page status" => GoodSite().On(HttpMethod.Get, Https + MeditationPath[1..], ScriptedHandler.Status(HttpStatusCode.NotFound)),

            // "Excused" only in a plain chip and as a part of a longer chip word: neither counts.
            _ => GoodSite().On(HttpMethod.Get, Https + MeditationPath[1..], ScriptedHandler.Html(GoalPage(["Excused"], statusChips: ["Met", "Excused today"]))),
        };

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", lines[8]);
        Assert.Equal(expected, lines[9]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=paused");
        AssertNoDemoPauseContent(lines);
    }

    public static TheoryData<string, string> DemoPauseTabFailures => new()
    {
        { "status", "FAIL demo pause demo6@example.com: GET /goals?tab=paused gave status 500" },
        { "name", "FAIL demo pause demo6@example.com: 0 of 1 goal names on the Paused tab shown" },
        { "meta", "FAIL demo pause demo6@example.com: 0 of 1 paused goal metas on the Paused tab shown" },
        { "other item", "FAIL demo pause demo6@example.com: 0 of 1 paused goal metas on the Paused tab shown" },
    };

    [Theory]
    [MemberData(nameof(DemoPauseTabFailures))]
    public async Task Demo_pause_fails_when_the_Paused_tab_misses_the_paused_goal_or_its_meta_or_is_not_shown(string failure, string expected)
    {
        // Only the 7th answer of Goals, check 8's Paused tab, is changed.
        var good = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var bad = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "name" => ScriptedHandler.Html(GoalsPage([.. AllGoalNames.Where(n => n != PauseGoalNames[1])])),

            // The meta of the paused goal is slice 6's text; and "Paused until" on another item does not count.
            "meta" => ScriptedHandler.Html(GoalsPage(AllGoalNames).Replace(PausedMeta, "Every day · next today", StringComparison.Ordinal)),
            _ => ScriptedHandler.Html(GoalsPage(AllGoalNames)
                .Replace(PausedMeta, "Every day", StringComparison.Ordinal)
                .Replace("<span>Every day</span>", $"<span>{PausedMeta}</span>", StringComparison.Ordinal)
                .Replace($"{WebUtility.HtmlEncode(PauseGoalNames[1])}</a><div class=\"ht-goalitem__meta\"><span class=\"ht-chip\">Build</span><span>{PausedMeta}</span>",
                    $"{WebUtility.HtmlEncode(PauseGoalNames[1])}</a><div class=\"ht-goalitem__meta\"><span class=\"ht-chip\">Build</span><span>Every day</span>", StringComparison.Ordinal)),
        };
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good, good, bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", lines[8]);
        Assert.Equal(expected, lines[9]);
        Assert.Single(site.Requests, r => r == "GET " + Https + MeditationPath[1..]);
        AssertNoDemoPauseContent(lines);
    }

    [Fact]
    public async Task Demo_goal_changes_fails_when_its_sign_in_is_refused_and_the_other_checks_pass()
    {
        // The administrator and demo1 to demo6 sign in; demo7 goes back to Sign in, and so do demo8 and check 11's accounts,
        // after the last scripted answer (slices 9 and 10).
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            accepted, accepted, accepted, accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo pause demo6@example.com (3 of 3)", lines[9]);
        Assert.Equal("FAIL demo goal changes demo7@example.com: the sign-in was refused", lines[10]);
        Assert.Equal("FAIL demo community demo8@example.com: the sign-in was refused", lines[11]);
        Assert.Equal("FAIL demo suggestions demo16@example.com: the sign-in was refused", lines[12]);
        Assert.Equal(RefusedAdministrationLine, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
        Assert.DoesNotContain(site.Requests, r => r == "GET " + Https + "goals?tab=ended");
        Assert.DoesNotContain(site.Requests, r => r == "GET " + Https + "profile?tab=history");
    }

    public static TheoryData<string, string> DemoGoalChangesEndedTabFailures => new()
    {
        { "status", "FAIL demo goal changes demo7@example.com: GET /goals?tab=ended gave status 500" },
        { "name", "FAIL demo goal changes demo7@example.com: 0 of 1 goal names on the Ended tab shown" },
    };

    [Theory]
    [MemberData(nameof(DemoGoalChangesEndedTabFailures))]
    public async Task Demo_goal_changes_fails_when_the_Ended_tab_misses_the_ended_goal_or_is_not_shown_and_still_reads_every_page(
        string failure, string expected)
    {
        // Goals is one page on this site, which also answers ?tab=ended: checks 5 to 8 read it first (7 times), then check 9
        // reads the 8th answer for its Ended tab and the 9th for its Goals page.
        var good = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var bad = failure == "status"
            ? ScriptedHandler.Status(HttpStatusCode.InternalServerError)
            : ScriptedHandler.Html(GoalsPage([.. AllGoalNames.Where(n => n != GoalChangeGoalNames[2])]));
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good, good, good, bad, good);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo pause demo6@example.com (3 of 3)", lines[9]);
        Assert.Equal(expected, lines[10]);
        Assert.Single(site.Requests, r => r == "GET " + Https + RestartedMeditationPath[1..]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=history");
        AssertNoDemoGoalChangeContent(lines);
    }

    public static TheoryData<string, string> DemoGoalChangesGoalPageFailures => new()
    {
        { "goals status", "FAIL demo goal changes demo7@example.com: GET /goals gave status 500" },
        { "no link", "FAIL demo goal changes demo7@example.com: no link for goal page 2" },
        { "page status", "FAIL demo goal changes demo7@example.com: GET goal page 2 gave status 404" },
        { "attempt line", "FAIL demo goal changes demo7@example.com: 0 of 1 attempt lines on goal page 2 shown" },
        { "reading status", "FAIL demo goal changes demo7@example.com: GET goal page 1 gave status 404" },
        { "no later row", "FAIL demo goal changes demo7@example.com: 0 of 1 later settings rows on goal page 1 shown" },
        { "target before From", "FAIL demo goal changes demo7@example.com: 0 of 1 later settings rows on goal page 1 shown" },
    };

    [Theory]
    [MemberData(nameof(DemoGoalChangesGoalPageFailures))]
    public async Task Demo_goal_changes_fails_when_a_goal_page_misses_its_text_or_cannot_be_reached_and_still_reads_the_Goal_history(
        string failure, string expected)
    {
        var good = ScriptedHandler.Html(GoalsPage(AllGoalNames));
        var site = failure switch
        {
            // Only the 9th answer of Goals, check 9's Goals page, is changed.
            "goals status" => GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good, good, good, good, ScriptedHandler.Status(HttpStatusCode.InternalServerError)),
            "no link" => GoodSite().On(HttpMethod.Get, Https + "goals", good, good, good, good, good, good, good, good,
                ScriptedHandler.Html(GoalsPage(AllGoalNames).Replace($" href=\"{RestartedMeditationPath}\"", string.Empty, StringComparison.Ordinal))),
            "page status" => GoodSite().On(HttpMethod.Get, Https + RestartedMeditationPath[1..], ScriptedHandler.Status(HttpStatusCode.NotFound)),

            // An attempt line of attempt 1, and "Attempt 2 · started" only in a plain chip and the History card: none counts.
            "attempt line" => GoodSite().On(HttpMethod.Get, Https + RestartedMeditationPath[1..], ScriptedHandler.Html(GoalPage(
                ["Attempt 2 · started 8 Nov"], settings: ["Attempt 2 · started 8 Nov"], attemptLine: "Attempt 1 · started 2 Nov"))),

            // Reading's page is check 6's too: its 2nd answer is check 9's.
            "reading status" => GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..],
                ScriptedHandler.Html(GoalPage(["Sat 7", "20 min", .. ReadingTexts], statLabels: ReadingStatLabels)), ScriptedHandler.Status(HttpStatusCode.NotFound)),

            // "From …" and the later target only outside the Settings card, in the History card and after every card.
            "no later row" => GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..], ScriptedHandler.Html(GoalPage(
                ["Sat 7", "20 min", .. ReadingTexts, "From Mon 23 Nov", "25 min daily"], statLabels: ReadingStatLabels,
                settingsRows: [("Target", "20 min daily")], after: ["From Mon 23 Nov", "25 min daily"]))),

            // The later target in the Target row, before a "From …" row with another target, does not count.
            _ => GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..], ScriptedHandler.Html(GoalPage(
                ["Sat 7", "20 min", .. ReadingTexts], statLabels: ReadingStatLabels,
                settingsRows: [("Target", "25 min daily"), ("From Mon 23 Nov", "30 min daily")]))),
        };

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo pause demo6@example.com (3 of 3)", lines[9]);
        Assert.Equal(expected, lines[10]);
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=ended");
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=history");
        AssertNoDemoGoalChangeContent(lines);
    }

    public static TheoryData<string, string> DemoGoalChangesGoalHistoryFailures => new()
    {
        { "status", "FAIL demo goal changes demo7@example.com: GET /profile?tab=history gave status 500" },
        { "no outcome", "FAIL demo goal changes demo7@example.com: 0 of 1 outcomes in the Goal history shown" },
        { "other table", "FAIL demo goal changes demo7@example.com: 0 of 1 outcomes in the Goal history shown" },
    };

    [Theory]
    [MemberData(nameof(DemoGoalChangesGoalHistoryFailures))]
    public async Task Demo_goal_changes_fails_when_the_Goal_history_misses_Abandoned_or_is_not_shown(string failure, string expected)
    {
        // Profile is one page on this site, which also answers ?tab=history: check 5 reads it first for demo1, then check 9
        // reads the 2nd answer.
        var good = ScriptedHandler.Html(ProfilePage("Demo One"));
        var bad = failure switch
        {
            "status" => ScriptedHandler.Status(HttpStatusCode.InternalServerError),
            "no outcome" => ScriptedHandler.Html(ProfilePage("Demo One", ["Achieved"])),

            // "Abandoned" only in another table and outside every table does not count.
            _ => ScriptedHandler.Html(ProfilePage("Demo One", ["Achieved"])
                .Replace("</body>", GoalHistoryTable("Custom habits", ["Abandoned"]) + "<span class=\"ht-chip\">Abandoned</span></body>", StringComparison.Ordinal)),
        };
        var site = GoodSite().On(HttpMethod.Get, Https + "profile", good, bad);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo demo1@example.com (5 of 5)", lines[4]);
        Assert.Equal(expected, lines[10]);
        AssertNoDemoGoalChangeContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_when_its_sign_in_is_refused_and_the_other_checks_pass()
    {
        // The administrator and demo1 to demo3 sign in; demo4, the last scripted answer, goes back to Sign in.
        var accepted = ScriptedHandler.Redirect(HttpStatusCode.Found, "/");
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            accepted, accepted, accepted, accepted, ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS demo demo3@example.com (5 of 5)", lines[6]);
        Assert.Equal("FAIL demo history demo4@example.com: the sign-in was refused", lines[7]);

        // The last scripted answer repeats, so the sign-ins of demo5 to demo8 and of check 11, after it, are refused too.
        Assert.Equal("FAIL demo report demo5@example.com: the sign-in was refused", lines[8]);
        Assert.Equal("FAIL demo pause demo6@example.com: the sign-in was refused", lines[9]);
        Assert.Equal("FAIL demo goal changes demo7@example.com: the sign-in was refused", lines[10]);
        Assert.Equal("FAIL demo community demo8@example.com: the sign-in was refused", lines[11]);
        Assert.Equal("FAIL demo suggestions demo16@example.com: the sign-in was refused", lines[12]);
        Assert.Equal(RefusedAdministrationLine, lines[13]);
        Assert.Matches(FirstTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    [Fact]
    public async Task Demo_history_fails_with_the_status_when_its_goals_page_is_not_shown()
    {
        // Goals is one page on this site, so checks 5 fail too; check 6 names the status, not a goal.
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", ScriptedHandler.Status(HttpStatusCode.InternalServerError));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: GET /goals gave status 500", lines[7]);
        Assert.DoesNotContain(site.Requests, r => r == "GET " + Https + ReadingPath[1..]);
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_when_its_goals_page_misses_a_goal_name_and_still_reads_both_goal_pages()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "goals",
            ScriptedHandler.Html(GoalsPage([.. AllGoalNames.Select(n => n == HistoryGoalNames[1] ? "Another goal" : n)])));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: 2 of 3 goal names shown", lines[7]);

        // Check 9 reaches "Reading, 20 min daily" too, which on this one-page site is demo4's goal page (slice 8).
        Assert.Equal(2, site.Requests.Count(r => r == "GET " + Https + ReadingPath[1..]));
        Assert.Single(site.Requests, r => r == "GET " + Https + YogaPath[1..]);
        AssertNoDemoHistoryContent(lines);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("https://elsewhere.example.net/goals/1")]
    [InlineData("//elsewhere.example.net/goals/1")]
    public async Task Demo_history_fails_when_a_goal_page_has_no_link_on_its_own_site(string href)
    {
        var yogaAnchor = $" href=\"{YogaPath}\"";
        var goals = GoalsPage(AllGoalNames).Replace(yogaAnchor, href == "none" ? string.Empty : $" href=\"{href}\"", StringComparison.Ordinal);
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", ScriptedHandler.Html(goals));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: no link for goal page 3", lines[7]);
        Assert.DoesNotContain(site.Requests, r => r.Contains("elsewhere", StringComparison.Ordinal));
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_with_the_status_of_a_goal_page_that_is_not_shown()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..], ScriptedHandler.Status(HttpStatusCode.NotFound));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: GET goal page 1 gave status 404", lines[7]);
        Assert.Single(site.Requests, r => r == "GET " + Https + YogaPath[1..]);
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task Demo_history_fails_when_the_history_card_misses_the_note()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + ReadingPath[1..],
            ScriptedHandler.Html(GoalPage([.. ReadingTexts.Where(t => t != DemoHistory.ReadingNote)])));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: 5 of 6 texts on goal page 1 shown", lines[7]);
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task Demo_history_does_not_count_texts_outside_the_history_card()
    {
        // Yoga's states only in the Settings card and after the History card: none of them counts.
        var site = GoodSite().On(HttpMethod.Get, Https + YogaPath[1..],
            ScriptedHandler.Html(GoalPage(["Mon 2", "Yes"], settings: YogaTexts, after: YogaTexts)));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo history demo4@example.com: 0 of 2 texts on goal page 3 shown", lines[7]);
        AssertNoDemoHistoryContent(lines);
    }

    [Fact]
    public async Task A_demo_account_fails_when_its_goals_page_misses_a_goal_name()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", ScriptedHandler.Html(GoalsPage(DemoGoalNames.Skip(1))));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo demo1@example.com: 1 of 2 goals shown", lines[4]);
        Assert.Equal("PASS demo demo2@example.com (4 of 4)", lines[5]);
        Assert.Equal("PASS demo demo3@example.com (5 of 5)", lines[6]);
        Assert.DoesNotContain(DemoGoalNames[0], string.Join('\n', lines), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Demo1_fails_when_its_profile_does_not_show_the_account_name_and_the_others_pass()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "profile", ScriptedHandler.Html(ProfilePage("demo1@example.com")));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo demo1@example.com: account name not shown", lines[4]);
        Assert.Equal("PASS demo demo2@example.com (4 of 4)", lines[5]);
        Assert.Equal("PASS demo demo3@example.com (5 of 5)", lines[6]);
    }

    [Fact]
    public async Task The_first_part_that_misses_is_named_and_every_page_is_still_read()
    {
        var site = GoodSite()
            .On(HttpMethod.Get, Https + "custom-habits", ScriptedHandler.Html(CardsPage([])))
            .On(HttpMethod.Get, Https + "goals", ScriptedHandler.Html(GoalsPage([])))
            .On(HttpMethod.Get, Https + "profile", ScriptedHandler.Html(ProfilePage("Someone else")));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo demo1@example.com: 0 of 2 custom habits shown", lines[4]);
        Assert.Equal("FAIL demo demo2@example.com: 0 of 2 custom habits shown", lines[5]);
        Assert.Equal(8, site.Requests.Count(r => r == "GET " + Https + "goals"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=paused");
        Assert.Single(site.Requests, r => r == "GET " + Https + "goals?tab=ended");
        Assert.Equal(1, site.Requests.Count(r => r == "GET " + Https + "profile"));
        Assert.Single(site.Requests, r => r == "GET " + Https + "profile?tab=history");
    }

    [Fact]
    public async Task A_goals_page_that_is_not_shown_fails_with_its_status()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "goals", ScriptedHandler.Status(HttpStatusCode.NotFound));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo demo1@example.com: GET /goals gave status 404", lines[4]);
    }

    [Fact]
    public async Task The_catalog_fails_when_a_published_seed_habit_is_missing()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "catalog", ScriptedHandler.Html(CardsPage(PublishedNames.Skip(1))));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal(
            $"FAIL catalog: {PublishedNames.Count - 1} of {PublishedNames.Count} Published seed habits shown",
            Assert.Single(lines, l => l.StartsWith("FAIL catalog", StringComparison.Ordinal)));
        Assert.DoesNotContain(PublishedNames[0], string.Join('\n', lines), StringComparison.Ordinal);
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    [Fact]
    public async Task The_administrator_fails_when_the_admin_page_is_not_shown()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "admin", ScriptedHandler.Status(HttpStatusCode.NotFound));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL administrator: GET /admin gave status 404", lines[3]);
    }

    [Fact]
    public async Task Demo_checks_fail_and_later_is_n_a_when_every_demo_sign_in_returns_to_sign_in()
    {
        // The administrator signs in first (check 4); every later sign-in, the demo accounts', goes back to Sign in.
        var site = GoodSite().On(HttpMethod.Post, Https + "sign-in",
            ScriptedHandler.Redirect(HttpStatusCode.Found, "/"),
            ScriptedHandler.Redirect(HttpStatusCode.Found, "/sign-in"));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS administrator", lines[3]);
        Assert.Equal(
            [
                .. DemoDataService.DemoEmails.Select(e => $"FAIL demo {e}: the sign-in was refused"),
                "FAIL demo history demo4@example.com: the sign-in was refused",
                "FAIL demo report demo5@example.com: the sign-in was refused",
                "FAIL demo pause demo6@example.com: the sign-in was refused",
                "FAIL demo goal changes demo7@example.com: the sign-in was refused",
                "FAIL demo community demo8@example.com: the sign-in was refused",
                "FAIL demo suggestions demo16@example.com: the sign-in was refused",
                RefusedAdministrationLine,
            ],
            lines.Skip(4).Take(10));
        Assert.Matches(NoLaterTiming, lines[15]);
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    [Fact]
    public async Task A_demo_account_fails_when_its_custom_habits_page_misses_a_name()
    {
        var site = GoodSite().On(HttpMethod.Get, Https + "custom-habits", ScriptedHandler.Html(CardsPage(DemoHabitNames.Skip(1))));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("FAIL demo demo1@example.com: 1 of 2 custom habits shown", lines[4]);
        Assert.Equal("PASS demo demo2@example.com (4 of 4)", lines[5]);
    }

    [Fact]
    public async Task Home_is_retried_after_a_503_and_the_first_timing_says_retried()
    {
        var site = GoodSite()
            .On(HttpMethod.Get, Https, ScriptedHandler.Status(HttpStatusCode.ServiceUnavailable), ScriptedHandler.Html(VisitorHome));

        var (exitCode, lines) = await RunAsync(site, "--warm-up-seconds", "2");

        Assert.Equal(0, exitCode);
        Assert.Equal("PASS home", lines[0]);
        Assert.Matches(RetriedTiming, Assert.Single(lines, l => l.StartsWith("TIMING ", StringComparison.Ordinal)));

        // Check 1's two tries, then the Homes of checks 6 and 7 (slice 6).
        Assert.Equal(4, site.Requests.Count(r => r == "GET " + Https));
    }

    [Fact]
    public async Task Home_fails_when_the_site_never_answers_within_the_warm_up_time()
    {
        var site = GoodSite()
            .On(HttpMethod.Get, Https, ScriptedHandler.Status(HttpStatusCode.ServiceUnavailable));

        var (exitCode, lines) = await RunAsync(site, "--warm-up-seconds", "1");

        Assert.Equal(1, exitCode);
        Assert.StartsWith("FAIL home: ", lines[0], StringComparison.Ordinal);
        Assert.Matches(RetriedTiming, Assert.Single(lines, l => l.StartsWith("TIMING ", StringComparison.Ordinal)));
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    [Fact]
    public async Task Home_fails_when_the_page_is_not_the_visitor_home()
    {
        var site = GoodSite().On(HttpMethod.Get, Https, ScriptedHandler.Html(SignedInHome));

        var (exitCode, lines) = await RunAsync(site, "--warm-up-seconds", "1");

        Assert.Equal(1, exitCode);
        Assert.StartsWith("FAIL home: ", lines[0], StringComparison.Ordinal);
        Assert.DoesNotContain("Today", lines[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HttpStatusCode.MovedPermanently)]
    [InlineData(HttpStatusCode.Found)]
    [InlineData(HttpStatusCode.TemporaryRedirect)]
    [InlineData(HttpStatusCode.PermanentRedirect)]
    public async Task The_http_address_passes_when_it_redirects_to_the_https_address(HttpStatusCode status)
    {
        var site = GoodSite().On(HttpMethod.Get, Http, ScriptedHandler.Redirect(status, Https));

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(0, exitCode);
        Assert.Equal("PASS https-redirect", lines[1]);
    }

    [Theory]
    [InlineData("200")]
    [InlineData("another host")]
    [InlineData("still http")]
    [InlineData("relative")]
    public async Task The_http_address_fails_without_a_redirect_to_the_https_address(string answer)
    {
        var response = answer switch
        {
            "200" => ScriptedHandler.Html(VisitorHome),
            "another host" => ScriptedHandler.Redirect(HttpStatusCode.MovedPermanently, "https://elsewhere.example.net/"),
            "still http" => ScriptedHandler.Redirect(HttpStatusCode.MovedPermanently, Http),
            _ => ScriptedHandler.Redirect(HttpStatusCode.MovedPermanently, "/"),
        };
        var site = GoodSite().On(HttpMethod.Get, Http, response);

        var (exitCode, lines) = await RunAsync(site);

        Assert.Equal(1, exitCode);
        Assert.Equal("PASS home", lines[0]);
        Assert.StartsWith("FAIL https-redirect: ", lines[1], StringComparison.Ordinal);
        Assert.Equal("RESULT FAIL", lines[^1]);
    }

    [Fact]
    public async Task Skip_http_redirect_skips_check_2_without_a_request()
    {
        var site = GoodSite();

        var (exitCode, lines) = await RunAsync(site, "--skip-http-redirect");

        Assert.Equal(0, exitCode);
        Assert.Equal("SKIP https-redirect", lines[1]);
        Assert.DoesNotContain(site.Requests, r => r.Contains("http://", StringComparison.Ordinal));
    }

    /// <summary>
    /// A page with one habit card per name, as <c>HabitCard</c> renders it, linking one stylesheet and one script; then one
    /// custom-habit card per entry of <paramref name="suggestions"/>, with the "Private" Tag, the suggestion Tag after it
    /// and the reason line under the Tags, as <c>HabitCard</c> and <c>SuggestionStateTag</c> render them (slice 10).
    /// </summary>
    private static string CardsPage(IEnumerable<string> names, IEnumerable<(string Habit, string? Tag, string? Reason)>? suggestions = null) =>
        $"""
         <!DOCTYPE html><html><head><base href="/" /><link rel="stylesheet" href="app.css" /></head><body>
         {string.Concat(names.Select(n => $"<article class=\"ht-habit\"><div class=\"ht-habit__head\"><h3 class=\"ht-habit__name\">{WebUtility.HtmlEncode(n)}</h3></div></article>"))}
         {string.Concat((suggestions ?? []).Select(SuggestionCard))}
         <script src="_framework/blazor.web.js"></script><script>/* inline */</script>
         </body></html>
         """;

    private static string SuggestionCard((string Habit, string? Tag, string? Reason) card) =>
        $"""
         <article class="ht-card ht-habit"><div class="ht-habit__head"><h3 class="ht-habit__name">{WebUtility.HtmlEncode(card.Habit)}</h3></div>
         <div class="ht-habit__tags"><span class="ht-chip">Body</span><span class="ht-chip">Build</span><span class="ht-chip ht-chip--strong">Private</span>{(card.Tag is null ? string.Empty : $"<span class=\"ht-chip\" tabindex=\"-1\">{WebUtility.HtmlEncode(card.Tag)}</span>")}</div>{(card.Reason is null ? string.Empty : $"<p class=\"ht-muted ht-card__sub\">{WebUtility.HtmlEncode(card.Reason)}</p>")}<p class="ht-habit__desc">A description.</p></article>
         """;

    /// <summary>
    /// The Suggestions page as <c>AdminSuggestions.razor</c> renders it (slice 10 HP-005): the queue rows with their links
    /// and meta lines, the review card with its sender line and the message as a quote, and the Decided DataTable.
    /// </summary>
    private static string SuggestionsPage(
        IReadOnlyList<(string Name, string Meta, string Href)>? queue = null,
        string reviewLine = "from Demo Hana · 3 Dec",
        string? quote = ColdShowerMessage,
        IReadOnlyList<(string Habit, string Sender, string Sent, string Decision, string Decided, string Reason)>? decided = null) =>
        $"""
         <!DOCTYPE html><html><body><div class="ht-container"><div class="ht-page-head"><h1>Administration</h1></div>
         <div class="ht-grid-2 ht-grid-2--list"><section class="ht-card"><h2 class="ht-eyebrow">Waiting for review &#xB7; oldest first</h2>
         {string.Concat((queue ?? SuggestionQueue).Select(r => $"<a class=\"ht-select-row\" href=\"{WebUtility.HtmlEncode(r.Href)}\"><span class=\"ht-row__main\"><span class=\"ht-row__name\">{WebUtility.HtmlEncode(r.Name)}</span>\n<span class=\"ht-row__meta\">{WebUtility.HtmlEncode(r.Meta)}</span></span></a>"))}
         </section><section class="ht-card"><div class="ht-card__head"><h2 class="ht-card__title">Review suggestion</h2>
         <span class="ht-spacer"></span><span class="ht-muted">{WebUtility.HtmlEncode(reviewLine)}</span></div>{(quote is null ? string.Empty : $"<blockquote class=\"ht-quote\">{WebUtility.HtmlEncode(quote)}</blockquote>")}
         <form method="post" action="/admin/suggestions"><label class="ht-field"><span class="ht-field__label">Name</span><input class="ht-input" value="Cold shower" /></label></form></section></div>
         <section class="ht-section"><h2 class="ht-card__title">Decided</h2><div class="ht-table-wrap"><table class="ht-table" aria-label="Decided suggestions"><thead><tr><th scope="col">Habit</th><th scope="col">From</th><th scope="col">Sent</th><th scope="col">Decision</th><th scope="col">Decided</th><th scope="col">Reason</th></tr></thead><tbody>
         {string.Concat((decided ?? DecidedRows).Select(r => $"<tr><td><b>{WebUtility.HtmlEncode(r.Habit)}</b></td>\n<td>{WebUtility.HtmlEncode(r.Sender)}</td>\n<td>{r.Sent}</td>\n<td><span class=\"ht-chip\">{WebUtility.HtmlEncode(r.Decision)}</span></td>\n<td>{r.Decided}</td>\n<td class=\"ht-muted\">{WebUtility.HtmlEncode(r.Reason)}</td></tr>"))}
         </tbody></table></div></section></div></body></html>
         """;

    /// <summary>
    /// No line holds a demo suggestion's habit name, message, reason, sender, state word, date or review link (slice 10
    /// HP-009, HP-013).
    /// </summary>
    private static void AssertNoDemoSuggestionContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                .. SuggestionCards.Select(c => c.Habit), ColdShowerMessage, "Too close to Walking.", "Demo Hana", "Demo Ivo",
                "demo17@example.com", "demo18@example.com", "Suggested", "Published in catalog", "Accepted", "Not accepted",
                "suggestion=", " Dec", " Nov", " Jan",
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>
    /// A Goals page with one goal item per name, as <c>GoalItem</c> renders it, the i-th linking <see cref="GoalPath"/>(i);
    /// the meta text is "Every day", or <see cref="PausedMeta"/> for demo6's paused goal (slice 7).
    /// </summary>
    private static string GoalsPage(IEnumerable<string> names) =>
        $"""
         <!DOCTYPE html><html><body><h1>Goals</h1>
         {string.Concat(names.Select((n, i) => $"<div class=\"ht-goalitem ht-goalitem--reduced\"><div><a class=\"ht-goalitem__name\" href=\"{GoalPath(i)}\">{WebUtility.HtmlEncode(n)}</a><div class=\"ht-goalitem__meta\"><span class=\"ht-chip\">Build</span><span>{(n == PauseGoalNames[1] ? PausedMeta : "Every day")}</span></div></div></div>"))}
         </body></html>
         """;

    private static string GoalPath(int index) => string.Create(CultureInfo.InvariantCulture, $"/goals/{index}");

    /// <summary>
    /// A goal page as <c>GoalDetail</c> renders it: the GoalStats card with <paramref name="statLabels"/>, each with a
    /// value (slice 6), a Settings card with <paramref name="settings"/>, then the History card (<c>HistoryCard</c>), one
    /// cell per text of <paramref name="history"/> and one StatusChip cell per word of <paramref name="statusChips"/>
    /// (slice 7), then <paramref name="after"/> outside every card. Slice 8: the attempt line <paramref name="attemptLine"/>
    /// under the title, and the Settings card's KeyValue rows <paramref name="settingsRows"/> before its other texts.
    /// </summary>
    private static string GoalPage(
        IEnumerable<string> history,
        IEnumerable<string>? settings = null,
        IEnumerable<string>? after = null,
        IEnumerable<string>? statLabels = null,
        IEnumerable<string>? statusChips = null,
        string? attemptLine = null,
        IEnumerable<(string Label, string Value)>? settingsRows = null) =>
        $"""
         <!DOCTYPE html><html><body><h1>Goal</h1>{(attemptLine is null ? string.Empty : $"<div class=\"ht-inline ht-head-tags\"><span class=\"ht-attempt\">{WebUtility.HtmlEncode(attemptLine)}</span></div>")}
         <section class="ht-card"><div class="ht-eyebrow">This attempt</div><h2 class="ht-card__title">Consistency and streaks</h2><div class="ht-stats">
         {string.Concat((statLabels ?? []).Select(l => $"<div class=\"ht-stat\"><div class=\"ht-stat__value\">3</div><div class=\"ht-stat__label\">{WebUtility.HtmlEncode(l)}</div></div>"))}
         </div></section>
         <section class="ht-card"><div class="ht-card__head"><h2 class="ht-card__title">Settings</h2></div>
         <dl class="ht-kv">{string.Concat((settingsRows ?? []).Select(r => $"<dt>{WebUtility.HtmlEncode(r.Label)}</dt><dd>{WebUtility.HtmlEncode(r.Value)}</dd>"))}</dl>
         {Cells(settings ?? ["Changes apply from the next commitment."])}
         </section>
         <section class="ht-card">
           <div class="ht-card__head"><h2 class="ht-card__title">History</h2><span class="ht-spacer"></span>
           <p class="ht-card__sub">Corrections are evaluated with the rules of that date.</p></div>
           <table><tr>{Cells(history)}{string.Concat((statusChips ?? []).Select(c => $"<td><span class=\"ht-chip ht-status\">{WebUtility.HtmlEncode(c)}</span></td>\n"))}</tr></table>
         </section>
         {Cells(after ?? [])}
         </body></html>
         """;

    private static string Cells(IEnumerable<string> texts) =>
        string.Concat(texts.Select(t => $"<td><span class=\"ht-chip\">{WebUtility.HtmlEncode(t)}</span></td>\n"));

    /// <summary>No line holds a demo4 goal name, note, amount or goal path (slice 5 HP-008, research R-10).</summary>
    private static void AssertNoDemoHistoryContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [.. HistoryGoalNames, DemoHistory.ReadingNote, "12 min", "20 min", ReadingPath, YogaPath, "Settings", "Show all"],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>No line holds a demo5 goal name, note, goal path or label read from a page (slice 6 HP-008, research R-11).</summary>
    private static void AssertNoDemoReportContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [.. ReportGoalNames, DemoReport.WalkingNote, DemoReport.StrengthNote, DemoReport.ScreenTimeNote, StrengthPath, "Streak, weeks", "Missed this week", "Due now", "Consistency"],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>No line holds a demo6 goal name, reason, note, date, goal path or text read from a page (slice 7 HP-011).</summary>
    private static void AssertNoDemoPauseContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                .. PauseGoalNames, DemoPauses.TravellingReason, DemoPauses.IllnessReason, DemoPauses.FamilyVisitReason,
                DemoPauses.OversleptNote, DemoPauses.BusyDayNote, MeditationPath, "Sun 22 Nov", "Excused", "Paused until",
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>
    /// No line holds a demo7 goal name, note, ending note, outcome, target, date, goal path or text read from a page
    /// (slice 8 HP-012).
    /// </summary>
    private static void AssertNoDemoGoalChangeContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                .. GoalChangeGoalNames, DemoGoalChanges.EarlierAttemptName, DemoGoalChanges.ShortOnTimeNote,
                DemoGoalChanges.TooBusyEndingNote, DemoGoalChanges.SugarEndingNote, .. GoalHistoryOutcomes, RestartedAttemptLine,
                "Attempt 2", "From ", "Mon 23 Nov", "25 min daily", "8 Nov", RestartedMeditationPath,
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>
    /// A Profile page whose header's <c>h1</c> is <paramref name="heading"/>, as <c>Profile</c> renders it, with the Goal
    /// history DataTable, one row per outcome of <paramref name="outcomes"/> (default <see cref="GoalHistoryOutcomes"/>), as
    /// its <c>?tab=history</c> shows it (slice 8 HP-006).
    /// </summary>
    private static string ProfilePage(
        string heading, IEnumerable<string>? outcomes = null, string? bandNow = SignInBand, bool takesPart = true) =>
        $"""
         <!DOCTYPE html><html><body><div class="ht-profile__head"><h1>{WebUtility.HtmlEncode(heading)}</h1><span class="ht-muted">member since November 2026</span></div>
         {GoalHistoryTable("Goal history", outcomes ?? GoalHistoryOutcomes)}
         {WhatOthersCanSeeCard(bandNow, takesPart)}
         </body></html>
         """;

    /// <summary>
    /// The Profile's "What others can see" card as <c>Profile.razor</c> writes it on its <c>?tab=community</c> (slice 9
    /// HP-003): the band after "Your band now" in a <c>.ht-num</c>, the not-in-a-band sentence when
    /// <paramref name="bandNow"/> is null, or "You do not take part." while off. A card before it holds a <c>.ht-num</c>
    /// of its own, which does not count.
    /// </summary>
    private static string WhatOthersCanSeeCard(string? bandNow, bool takesPart)
    {
        var last = !takesPart
            ? """<div class="ht-goal"><span class="ht-muted">You do not take part.</span></div>"""
            : bandNow is null
                ? """<div class="ht-goal"><span class="ht-muted">Your band now</span><p class="ht-card__sub">Not in a band yet: you need at least 10 finalized results in the last 30 days.</p></div>"""
                : $"""<div class="ht-goal ht-inline"><span class="ht-muted">Your band now</span><span class="ht-spacer"></span><span class="ht-num">{WebUtility.HtmlEncode(bandNow)}</span></div>""";
        return $"""
                <div class="ht-grid-2"><section class="ht-card"><h2 class="ht-card__title">Community</h2><span class="ht-num">{SignInBand}</span></section>
                <section class="ht-card"><h2 class="ht-card__title">What others can see</h2>
                <div class="ht-goal">Your public name in one Consistency Band</div>
                <div class="ht-goal">An anonymous share in catalog habit statistics</div>
                <div class="ht-goal">Never: your goals, records, notes or custom habits</div>
                {last}</section></div>
                """;
    }

    /// <summary>
    /// The Community page as <c>Community.razor</c> and the prerendered <c>BandList</c> write it (slice 9 HP-002): one
    /// <c>.ht-bandlist__row</c> per band with its label and names (after 6 names the rest in a hidden span and a "+ N more"
    /// button), then the "Catalog habit performance" DataTable, one row per habit.
    /// </summary>
    private static string CommunityPage(
        IReadOnlyList<(string Label, IReadOnlyList<string> Names)> bands,
        IReadOnlyList<(string Habit, string Band, string Contributors)> rows) =>
        $"""
         <!DOCTYPE html><html><body><div class="ht-container"><div class="ht-page-head"><div><h1>Community</h1></div></div>
         <div class="ht-grid-2"><section class="ht-card"><h2 class="ht-card__title">Consistency Bands</h2>
         <!--Blazor:{"{"}"type":"server","prerenderId":"p1"{"}"}-->{string.Concat(bands.Select(BandRow))}<!--Blazor:{"{"}"prerenderId":"p1"{"}"}--></section>
         <aside class="ht-card"><h2 class="ht-card__title">How bands work</h2><div class="ht-goal">No ranks: names are listed alphabetically.</div></aside></div>
         <section class="ht-section"><div class="ht-section__head"><h2>Catalog habit performance</h2></div>
         <div class="ht-table-wrap"><table class="ht-table" aria-label="Catalog habit performance"><thead><tr><th scope="col">Catalog habit</th><th scope="col">Band</th><th scope="col">Contributors</th></tr></thead><tbody>
         {string.Concat(rows.Select(r => $"<tr><td><b>{WebUtility.HtmlEncode(r.Habit)}</b></td><td><span class=\"ht-num\">{WebUtility.HtmlEncode(r.Band)}</span></td><td>{WebUtility.HtmlEncode(r.Contributors)}</td></tr>"))}
         </tbody></table></div></section></div></body></html>
         """;

    private static string BandRow((string Label, IReadOnlyList<string> Names) band)
    {
        var names = band.Names.Select(WebUtility.HtmlEncode).ToList();
        var body = names.Count == 0
            ? """<div class="ht-muted">No one in this band yet.</div>"""
            : names.Count <= 6
                ? $"<div>{string.Join(", ", names)}</div>"
                : $"<div>{string.Join(", ", names.Take(6))}<span id=\"rest\" hidden>, {string.Join(", ", names.Skip(6))}</span> <button type=\"button\" class=\"ht-btn ht-btn--ghost ht-btn--sm\" aria-expanded=\"false\">+ {names.Count - 6} more</button></div>";
        return $"<div class=\"ht-bandlist__row\"><b>{WebUtility.HtmlEncode(band.Label)}</b>{body}</div>";
    }

    /// <summary>
    /// No line holds a demo community public display name, catalog habit, band, contributors text or text read from a
    /// page (slice 9 HP-012).
    /// </summary>
    private static void AssertNoDemoCommunityContent(IReadOnlyList<string> lines)
    {
        var text = string.Join('\n', lines);
        Assert.All(
            [
                .. CommunityBands.SelectMany(b => b.Names).Where(n => n.StartsWith("Demo ", StringComparison.Ordinal)),
                .. CommunityBands.Select(b => b.Label), .. PerformanceRows.Select(r => r.Habit),
                "Insufficient community data", "contributors", "fewer than 5", "Your band now", "%",
            ],
            value => Assert.DoesNotContain(value, text, StringComparison.Ordinal));
    }

    /// <summary>A DataTable with this label and one row per outcome, the outcome as a Tag, as the Profile's Goal history renders it.</summary>
    private static string GoalHistoryTable(string label, IEnumerable<string> outcomes) =>
        $"""
         <div class="ht-table-wrap"><table class="ht-table" aria-label="{WebUtility.HtmlEncode(label)}"><thead><tr><th scope="col">Goal</th><th scope="col">Outcome</th></tr></thead><tbody>
         {string.Concat(outcomes.Select(o => $"<tr><td><a href=\"/goals/1\">A goal</a></td><td><span class=\"ht-chip\">{WebUtility.HtmlEncode(o)}</span></td></tr>"))}
         </tbody></table></div>
         """;

    private static async Task<(int ExitCode, IReadOnlyList<string> Lines)> RunAsync(ScriptedHandler site, params string[] options)
    {
        var environment = new Hashtable
        {
            ["HT_SMOKE_DEMO_PASSWORD"] = DemoPassword,
            ["HT_SMOKE_ADMIN_EMAIL"] = AdministratorEmail,
            ["HT_SMOKE_ADMIN_PASSWORD"] = AdministratorPassword,
        };
        using var output = new StringWriter();

        var exitCode = await SmokeCheckCommand.RunAsync(["https://" + Host, .. options], environment, output, () => site);

        var text = output.ToString();
        foreach (var secret in new[] { DemoPassword, AdministratorEmail, AdministratorPassword })
        {
            Assert.DoesNotContain(secret, text, StringComparison.Ordinal);
        }

        return (exitCode, text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }
}
