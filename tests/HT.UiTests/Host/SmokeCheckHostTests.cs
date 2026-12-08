using System.Text.RegularExpressions;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Operator;
using HT.Application.Suggestions;
using HT.Domain.Community;
using HT.SmokeCheck;
using Microsoft.Data.SqlClient;

namespace HT.UiTests.Host;

/// <summary>
/// HP-017, SC-005 (research R-11): the smoke check in process against a real host on database <c>HT-UI-SMOKE</c>,
/// reset before each case, with check 2 skipped (no HTTP front end). A freshly seeded host passes every check; a
/// demo password that fails the password rule (no demo accounts, no seed catalog) fails <c>catalog</c>, every
/// <c>demo</c> check, <c>demo history</c>, <c>demo report</c>, <c>demo pause</c>, <c>demo goal changes</c>,
/// <c>demo community</c> and <c>demo suggestions</c>; a demo
/// account that lost a custom habit or a goal fails that account's check only. The output never contains a password, the
/// administrator email, a demo custom-habit name, a demo goal name, demo1's account name (slice 4 HP-018), demo4's goal
/// names, notes and amounts (slice 5 HP-008), demo5's goal names and notes (slice 6 HP-008), demo6's goal names, reasons
/// and notes (slice 7 HP-011), demo7's goal names, notes, ending notes, outcomes and later target (slice 8 HP-012), or the
/// demo community accounts' public display names, catalog habits, bands and figures (slice 9 HP-012), or the demo
/// suggestions' habit names, messages, reason, senders and state words (slice 10 HP-009, HP-013), or the demo feedback
/// messages, internal note, deactivation reason and the other demo administration accounts (slice 11 HP-008, HP-010). Slice
/// 11 adds check 12, <c>demo administration</c>, and slice 12 check 13, <c>demo showcase</c> (with demo23's goal names,
/// notes, reasons, habit names and "John Doe" never in the output, HP-004), which the rule-breaking demo password fails
/// too.
/// </summary>
[Collection(DerivedDatabaseHostCollection.Name)]
public sealed partial class SmokeCheckHostTests
{
    private const string DatabaseName = "HT-UI-SMOKE";
    private const string AdministratorEmail = "smoke-admin@example.com";
    private const string AdministratorPassword = "throwaway-admin-8";
    private const string DemoPassword = "throwaway-demo-8";

    /// <summary>Fails the password rule (no digit), and is distinctive enough to search the output for.</summary>
    private const string RuleBreakingDemoPassword = "nodigitsentinel";

    [Fact]
    public async Task A_freshly_seeded_host_passes_every_check()
    {
        var (result, _) = await RunAsync(DemoPassword);

        Assert.True(result.Passed, string.Join(Environment.NewLine, result.CheckLines));
        Assert.All(result.CheckLines, line => Assert.True(
            line.StartsWith("PASS ", StringComparison.Ordinal) || line == "SKIP https-redirect", line));
        Assert.Equal(
            [
                "home", "https-redirect", "catalog", "administrator", .. DemoDataService.DemoEmails.Select(e => "demo " + e),
                "demo history " + DemoHistoryService.DemoEmail, "demo report " + DemoReportService.DemoEmail,
                "demo pause " + DemoPauseService.DemoEmail, "demo goal changes " + DemoGoalChangeService.DemoEmail,
                "demo community " + DemoCommunity.FirstEmail, "demo suggestions " + DemoSuggestions.FirstEmail,
                "demo administration " + DemoAdministration.DeactivatedEmail, "demo showcase " + DemoShowcaseService.DemoEmail,
            ],
            result.CheckLines.Select(CheckName));

        // Slice 4 HP-018: each demo line counts its custom habits, its goal names and, for demo1, its account name.
        Assert.Equal("PASS demo demo1@example.com (5 of 5)", Line(result, "demo demo1@example.com"));
        Assert.Equal("PASS demo demo2@example.com (4 of 4)", Line(result, "demo demo2@example.com"));
        Assert.Equal("PASS demo demo3@example.com (5 of 5)", Line(result, "demo demo3@example.com"));

        // Slice 5 HP-008, SC-005: demo4's 3 goal names, 6 texts on Reading's History card and 2 on Yoga's; slice 6 HP-008:
        // Reading's 2 stat labels and the Home's "Due now" tile label.
        Assert.Equal("PASS demo history demo4@example.com (14 of 14)", Line(result, "demo history " + DemoHistoryService.DemoEmail));

        // Slice 6 HP-008: demo5's 3 goal names, "Streak, weeks" on Strength training's page, and on the Home the
        // "Missed this week" tile label and a "Missed" status chip.
        Assert.Equal("PASS demo report demo5@example.com (6 of 6)", Line(result, "demo report " + DemoReportService.DemoEmail));

        // Slice 7 HP-011: "Excused" on Meditation's page, and on the Paused tab the paused goal with its "Paused until" meta.
        Assert.Equal("PASS demo pause demo6@example.com (3 of 3)", Line(result, "demo pause " + DemoPauseService.DemoEmail));

        // Slice 8 HP-012: the ended goal on the Ended tab, "Attempt 2" on Meditation's page, the "From …" row with the later
        // target on Reading's page, and "Abandoned" in the Profile's Goal history.
        Assert.Equal("PASS demo goal changes demo7@example.com (4 of 4)", Line(result, "demo goal changes " + DemoGoalChangeService.DemoEmail));

        // Slice 9 HP-012: one demo participant in each band and the rows of Yoga, Reading and Walking on the Community page,
        // and demo8's band on the Profile's Community tab.
        Assert.Equal("PASS demo community demo8@example.com (8 of 8)", Line(result, "demo community " + DemoCommunity.FirstEmail));

        // Slice 10 HP-009: the published demo suggestion in the catalog, the suggestion states of demo16 to demo18, and the
        // queue, the review of "Cold shower" and the Decided history on /admin/suggestions.
        Assert.Equal("PASS demo suggestions demo16@example.com (3 of 3)", Line(result, "demo suggestions " + DemoSuggestions.FirstEmail));

        // Slice 11 HP-008: demo19's refused sign-in with the deactivated Notice, the four demo items on the Feedback tab with
        // the Resolved one's note, and the demo accounts' states on the Accounts tab.
        Assert.Equal("PASS demo administration demo19@example.com (3 of 3)", Line(result, "demo administration " + DemoAdministration.DeactivatedEmail));

        // Slice 12 HP-004: demo23's five goal names on Goals and "John Doe" in "90%+" on the Community page; check 10 above
        // stays 8 of 8 with "Yoga" at 6 contributors, the whole demo data's figure.
        Assert.Equal("PASS demo showcase demo23@example.com (6 of 6)", Line(result, "demo showcase " + DemoShowcaseService.DemoEmail));
        Assert.Matches(LaterTiming(), result.TimingLine);
        Assert.True(result.LaterRequests >= 1);
    }

    [Fact]
    public async Task A_demo_account_that_lost_a_goal_fails_only_its_own_check()
    {
        const string affected = "demo3@example.com";

        var (result, _) = await RunAsync(DemoPassword, host => DeleteOneGoalAsync(host.ConnectionString, affected));

        Assert.False(result.Passed);
        var failed = Assert.Single(result.CheckLines, line => line.StartsWith(SmokeCheckRunner.FailPrefix, StringComparison.Ordinal));
        Assert.Equal($"FAIL demo {affected}: 2 of 3 goals shown", failed);
    }

    [Fact]
    public async Task A_demo_password_that_fails_the_password_rule_fails_the_catalog_and_every_demo_check()
    {
        var (result, _) = await RunAsync(RuleBreakingDemoPassword);

        Assert.False(result.Passed);
        Assert.StartsWith("FAIL catalog: ", Line(result, "catalog"), StringComparison.Ordinal);
        Assert.Equal("PASS administrator", Line(result, "administrator"));
        Assert.All(DemoDataService.DemoEmails, email =>
            Assert.StartsWith($"FAIL demo {email}: ", Line(result, "demo " + email), StringComparison.Ordinal));
        Assert.StartsWith("FAIL demo history demo4@example.com: ", Line(result, "demo history " + DemoHistoryService.DemoEmail), StringComparison.Ordinal);
        Assert.Equal("FAIL demo report demo5@example.com: the sign-in was refused", Line(result, "demo report " + DemoReportService.DemoEmail));
        Assert.Equal("FAIL demo pause demo6@example.com: the sign-in was refused", Line(result, "demo pause " + DemoPauseService.DemoEmail));
        Assert.Equal("FAIL demo goal changes demo7@example.com: the sign-in was refused", Line(result, "demo goal changes " + DemoGoalChangeService.DemoEmail));

        // Slice 9 HP-012: no demo participant is in a band on the Community page, which is read first.
        Assert.Equal(
            "FAIL demo community demo8@example.com: 0 of 4 band names on the Community page shown",
            Line(result, "demo community " + DemoCommunity.FirstEmail));

        // Slice 10 HP-009: no demo suggestion was published, so the catalog, which is read first, does not list it.
        Assert.Equal(
            "FAIL demo suggestions demo16@example.com: catalog does not list the published demo suggestion",
            Line(result, "demo suggestions " + DemoSuggestions.FirstEmail));

        // Slice 11 HP-008: demo19 does not exist, so its sign-in gives the failure text, not the deactivated Notice.
        Assert.Equal(
            "FAIL demo administration demo19@example.com: deactivated demo account is not refused at sign-in",
            Line(result, "demo administration " + DemoAdministration.DeactivatedEmail));

        // Slice 12 HP-004: demo23 does not exist, so its sign-in is refused.
        Assert.Equal(
            "FAIL demo showcase demo23@example.com: the sign-in was refused",
            Line(result, "demo showcase " + DemoShowcaseService.DemoEmail));
        Assert.EndsWith(", later n/a", result.TimingLine, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_demo_account_that_lost_a_custom_habit_fails_only_its_own_check()
    {
        const string affected = "demo2@example.com";

        var (result, _) = await RunAsync(DemoPassword, host => DeleteOneCustomHabitAsync(host.ConnectionString, affected));

        Assert.False(result.Passed);
        var failed = Assert.Single(result.CheckLines, line => line.StartsWith(SmokeCheckRunner.FailPrefix, StringComparison.Ordinal));
        Assert.StartsWith($"FAIL demo {affected}: ", failed, StringComparison.Ordinal);
    }

    /// <summary>
    /// Resets the database, starts a host with these operator values, lets <paramref name="prepare"/> change the seeded
    /// data, runs the smoke check with the host's browser factory and asserts that the output holds no secret or
    /// custom-habit name (case (d) of T022).
    /// </summary>
    private static async Task<(SmokeCheckResult Result, string Output)> RunAsync(
        string demoPassword, Func<DerivedDatabaseHost, Task>? prepare = null)
    {
        await DerivedDatabaseHost.ResetAsync(DatabaseName);
        await using var host = new DerivedDatabaseHost(DatabaseName, new Dictionary<string, string?>
        {
            ["Operator:AdministratorEmail"] = AdministratorEmail,
            ["Operator:AdministratorPassword"] = AdministratorPassword,
            ["Operator:DemoPassword"] = demoPassword,
        });
        // Starts the host, so the startup tasks have seeded the database before it is changed.
        _ = host.Services;
        if (prepare is not null)
        {
            await prepare(host);
        }

        var options = new SmokeCheckOptions(new Uri("https://localhost/"), demoPassword, AdministratorEmail, AdministratorPassword)
        {
            SkipHttpRedirect = true,
            WarmUp = TimeSpan.FromSeconds(5),
        };
        await using var output = new StringWriter();

        var result = await new SmokeCheckRunner(host.CreateBrowser, options, output).RunAsync();

        var text = output.ToString();
        string[] forbidden =
        [
            demoPassword,
            AdministratorEmail,
            AdministratorPassword,
            .. DemoDataService.DemoEmails.SelectMany(DemoCustomHabits.For).Select(h => h.Name.Value),
            .. DemoDataService.DemoEmails.SelectMany(DemoGoals.DisplayNames),
            DemoAccounts.Demo1Name,

            // Slice 5 HP-008: demo4's goal names, the four demo notes of FR-030 and the amounts its History cards show.
            .. DemoHistory.GoalNames,
            "Fell asleep early.",
            "Away for the weekend.",
            "Birthday cake at work.",
            "Knee was sore.",
            "12 min",
            "25 min",
            "3 sweet",

            // Slice 6 HP-008: demo5's goal names and the three demo notes of FR-032.
            .. DemoReport.GoalNames,
            DemoReport.WalkingNote,
            DemoReport.StrengthNote,
            DemoReport.ScreenTimeNote,

            // Slice 7 HP-011: demo6's goal names, the reasons and notes of FR-031, and the paused goal's meta text.
            .. DemoPauses.GoalNames,
            DemoPauses.TravellingReason,
            DemoPauses.IllnessReason,
            DemoPauses.FamilyVisitReason,
            DemoPauses.OversleptNote,
            DemoPauses.BusyDayNote,
            "Paused until",

            // Slice 8 HP-012: demo7's goal names, the earlier attempt's name, the note, the ending notes, the outcomes, the
            // later target and the texts check 9 finds.
            .. DemoGoalChanges.GoalNames,
            DemoGoalChanges.EarlierAttemptName,
            DemoGoalChanges.ShortOnTimeNote,
            DemoGoalChanges.TooBusyEndingNote,
            DemoGoalChanges.SugarEndingNote,
            DemoGoalChanges.WaitingTargetText,
            "Abandoned",
            "Achieved",
            "Attempt 2",

            // Slice 9 HP-012: the demo community accounts' public display names, the catalog habits of their goals, the band
            // labels and the performance texts check 10 finds.
            .. DemoCommunity.For(new DateOnly(2026, 11, 30)).Select(a => a.PublicDisplayName?.Value).OfType<string>(),
            .. DemoCommunity.ExpectedPerformance.Select(p => p.Habit.Value),
            .. Enum.GetValues<ConsistencyBand>().Select(CommunityTexts.BandLabel),
            CommunityTexts.InsufficientCommunityData,
            CommunityTexts.FewerThanFive,
            "contributors",
            CommunityTexts.YourBandNow,

            // Slice 10 HP-009, HP-013: the demo suggestions' habit names, messages, reason and senders, the demo suggester
            // accounts other than the check's own, and the state words check 11 finds.
            .. DemoSuggestions.For(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero)).SelectMany(a => a.Habits).Select(h => h.Habit.Name.Value),
            .. DemoSuggestions.ExpectedQueue.Select(q => q.Message).OfType<string>(),
            .. DemoSuggestions.ExpectedDecided.Select(d => d.Reason).OfType<string>(),
            .. DemoSuggestions.ExpectedQueue.Select(q => q.Sender),
            .. DemoSuggestions.Emails.Skip(1),
            SuggestionTexts.Suggested,
            SuggestionTexts.PublishedInCatalog,
            SuggestionTexts.Accepted,
            SuggestionTexts.NotAccepted,

            // Slice 11 HP-008, HP-010: the demo feedback messages, the internal note, the deactivation reason, the demo
            // administration accounts other than the check's own, and the community word check 12 finds. The state words
            // are left out: the failure reasons name the parts in plain words ("deactivated demo account", "resolved demo
            // item").
            .. DemoAdministration.Accounts.SelectMany(a => a.Feedback).Select(f => f.Message),
            DemoAdministration.ResolvedNote,
            DemoAdministration.DeactivationReasonText,
            .. DemoAdministration.Emails.Skip(1),
            AdministrationTexts.NotTakingPart,

            // Slice 12 HP-004, HP-005: demo showcase loading's notes, reasons and goal names, the five bare habit names and
            // the public display name "John Doe".
            DemoShowcase.DentistReason,
            DemoShowcase.WorkTripReason,
            DemoShowcase.VacationReason,
            DemoShowcase.BackPainNote,
            DemoShowcase.TiredNote,
            DemoShowcase.ForgotNote,
            DemoShowcase.BonusMonthNote,
            DemoShowcase.CarRepairNote,
            DemoShowcase.VacationNote,
            DemoShowcase.BirthdayNote,
            DemoShowcase.DryWeekNote,
            DemoShowcase.NoTvNote,
            DemoShowcase.FootballNote,
            DemoShowcase.MovieMarathonNote,
            .. DemoShowcase.GoalNames,
            "Yoga",
            "Language practice",
            "Saving money",
            "Alcohol",
            "Watching TV",
            DemoShowcase.PublicName.Value,
        ];
        Assert.All(forbidden, value => Assert.DoesNotContain(value, text, StringComparison.OrdinalIgnoreCase));
        return (result, text);
    }

    private static string Line(SmokeCheckResult result, string name) =>
        Assert.Single(result.CheckLines, line => CheckName(line) == name);

    /// <summary>The check's name: the line without its outcome word, its count and its reason.</summary>
    private static string CheckName(string line)
    {
        var name = line[(line.IndexOf(' ', StringComparison.Ordinal) + 1)..];
        var end = name.IndexOfAny([':', '(']);
        return (end < 0 ? name : name[..end]).TrimEnd();
    }

    private static async Task DeleteOneCustomHabitAsync(string connectionString, string email)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            """
            DELETE TOP (1) habit
            FROM [CustomHabits] AS habit
            JOIN [AspNetUsers] AS owner ON owner.[Id] = habit.[OwnerId]
            WHERE owner.[UserName] = @email
            """,
            connection);
        command.Parameters.AddWithValue("@email", email);
        Assert.Equal(1, await command.ExecuteNonQueryAsync());
    }

    private static async Task DeleteOneGoalAsync(string connectionString, string email)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            """
            DELETE TOP (1) goal
            FROM [Goals] AS goal
            JOIN [AspNetUsers] AS owner ON owner.[Id] = goal.[OwnerId]
            WHERE owner.[UserName] = @email
            """,
            connection);
        command.Parameters.AddWithValue("@email", email);
        Assert.Equal(1, await command.ExecuteNonQueryAsync());
    }

    [GeneratedRegex(@", later \d+ ms \(\d+ requests\)$")]
    private static partial Regex LaterTiming();
}
