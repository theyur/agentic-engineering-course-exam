using HT.Application.Community;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.UiTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace HT.UiTests.Operator;

/// <summary>
/// Slice 1 HP-021: demo loading runs at every start, right after administrator creation, and never logs the password.
/// Slice 2 HP-017: its custom-habit and catalog results are logged too, never with a custom-habit name. Slice 4
/// HP-013: the catalog line comes first, and each created account's goal line follows its custom-habit line; no line
/// holds a goal, habit or account name. Slice 5 HP-007, research R-09: demo history loading runs right after demo
/// loading, whose lines stay exactly as they are; its lines for <c>demo4@example.com</c> follow them, and none holds a
/// goal, habit, note, unit or amount (HP-006). Slice 6 HP-011, research R-10: demo report loading runs right after demo
/// history loading, whose lines stay exactly as they are; its lines for <c>demo5@example.com</c> follow them, also
/// after a fault in demo history loading, and none holds a goal, habit, note, unit or amount (HP-007). Slice 7 HP-010:
/// demo pause loading runs right after demo report loading, whose lines stay exactly as they are; its lines for
/// <c>demo6@example.com</c> follow them, also after a fault in demo report loading, and none holds a goal, habit, note,
/// reason, unit or amount (HP-009). Slice 8 HP-011: demo goal-change loading runs right after demo pause loading, whose
/// lines stay exactly as they are; its lines for <c>demo7@example.com</c> follow them, also after a fault in demo pause
/// loading, and none holds a goal, habit, note, outcome, unit or amount (HP-010). Slice 9 HP-009: demo community loading
/// runs right after demo goal-change loading, whose lines stay exactly as they are; its lines for
/// <c>demo8@example.com</c> to <c>demo15@example.com</c> follow them, in order, also after a fault in demo goal-change
/// loading, and none holds a public display name, goal, habit, band or record. Slice 10 HP-008: demo suggestion loading
/// runs right after demo community loading, whose lines stay exactly as they are; its lines for
/// <c>demo16@example.com</c> to <c>demo18@example.com</c> follow them, in order, also after a fault in demo community
/// loading; an account not created logs only its account line ("already exists", "catalog habit name already taken"), and
/// none holds a habit, message, reason or account name (HP-013). Slice 11 HP-008: demo administration loading runs right
/// after demo suggestion loading, whose lines stay exactly as they are; its account lines for <c>demo19@example.com</c> to
/// <c>demo22@example.com</c> follow them, in order, also after a fault in demo suggestion loading, and none holds a
/// feedback message, internal note or deactivation reason (HP-010). Slice 12 HP-001: demo showcase loading runs right
/// after demo administration loading, whose lines stay exactly as they are; its lines for <c>demo23@example.com</c> follow
/// them, also after a fault in demo administration loading, and none holds a goal, habit, note, reason or public display
/// name (HP-005).
/// </summary>
[Collection(StartupTasksCollection.Name)]
public sealed class StartupTasksDemoTests
{
    private const string DemoPassword = "startup-demo-7";
    private const string AdministratorLine = "Administrator creation:";
    private const string Demo4 = "demo4@example.com";
    private const string Demo5 = "demo5@example.com";
    private const string Demo6 = "demo6@example.com";
    private const string Demo7 = "demo7@example.com";
    private const string Demo23 = DemoShowcaseService.DemoEmail;

    /// <summary>Demo report loading's lines for a created <c>demo5@example.com</c>.</summary>
    private static readonly string[] Demo5CreatedLines =
    [
        $"Demo account {Demo5}: created",
        $"Demo goals {Demo5}: demo goals added",
        $"Demo records {Demo5}: demo records added",
    ];

    /// <summary>Demo pause loading's lines for a created <c>demo6@example.com</c>.</summary>
    private static readonly string[] Demo6CreatedLines =
    [
        $"Demo account {Demo6}: created",
        $"Demo goals {Demo6}: demo goals added",
        $"Demo records {Demo6}: demo records added",
    ];

    /// <summary>Demo goal-change loading's lines for a created <c>demo7@example.com</c>.</summary>
    private static readonly string[] Demo7CreatedLines =
    [
        $"Demo account {Demo7}: created",
        $"Demo goals {Demo7}: demo goals added",
        $"Demo records {Demo7}: demo records added",
    ];

    /// <summary>Demo community loading's lines for a created <c>demo8@example.com</c> to <c>demo15@example.com</c>, in order.</summary>
    private static readonly string[] CommunityCreatedLines =
    [
        .. DemoCommunity.Emails.SelectMany(email => new[]
        {
            $"Demo account {email}: created",
            $"Demo goals {email}: demo goals added",
            $"Demo records {email}: demo records added",
        }),
    ];

    /// <summary>Demo suggestion loading's lines for a created <c>demo16@example.com</c> to <c>demo18@example.com</c>, in order (slice 10 HP-008).</summary>
    private static readonly string[] SuggestionCreatedLines =
    [
        .. DemoSuggestions.Emails.SelectMany(email => new[]
        {
            $"Demo account {email}: created",
            $"Demo custom habits {email}: demo custom habits added",
            $"Demo suggestions {email}: demo suggestions added",
        }),
    ];

    /// <summary>The four demo emails of demo administration loading, in order (slice 11 FR-050).</summary>
    private static readonly string[] AdministrationEmails =
        ["demo19@example.com", "demo20@example.com", "demo21@example.com", "demo22@example.com"];

    /// <summary>Demo administration loading's lines for a created <c>demo19@example.com</c> to <c>demo22@example.com</c>, in order (slice 11 HP-008).</summary>
    private static readonly string[] AdministrationCreatedLines =
        [.. AdministrationEmails.Select(email => $"Demo account {email}: created")];

    /// <summary>Demo showcase loading's lines for a created <c>demo23@example.com</c> (slice 12 HP-001).</summary>
    private static readonly string[] ShowcaseCreatedLines =
    [
        $"Demo account {Demo23}: created",
        $"Demo goals {Demo23}: demo goals added",
        $"Demo records {Demo23}: demo records added",
    ];

    private static readonly string[] Emails =["demo1@example.com", "demo2@example.com", "demo3@example.com"];

    /// <summary>Demo loading's lines of a first start, exactly as slice 4 logs them.</summary>
    private static readonly string[] DemoLoadingCreatedLines =
    [
        "Demo catalog: seed catalog loaded",
        .. Emails.SelectMany(email => new[]
        {
            $"Demo account {email}: created",
            $"Demo custom habits {email}: demo custom habits added",
            $"Demo goals {email}: demo goals added",
        }),
    ];

    [Fact]
    public async Task A_demo_password_logs_created_for_each_demo_email_after_administrator_creation()
    {
        var log = await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));

        // Slice 4 HP-013: the catalog line once, first; then each account line, its custom-habit line and its goal line.
        // Slice 5 HP-007: then demo4's account line, its goal line and its record line; no custom-habit line.
        // Slice 6 HP-011: then demo5's, in the same form. Slice 7 HP-010: then demo6's, in the same form. Slice 8 HP-011:
        // then demo7's, in the same form. Slice 9 HP-009: then demo8's to demo15's, in order, in the same form.
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ]);
    }

    [Fact]
    public async Task A_second_start_logs_already_exists_for_each_demo_email()
    {
        await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));

        var log = await StartupTasksHarness.RunWithoutDropAsync("Development", Configured(DemoPassword));

        // An existing account has no custom-habit line, no goal line and no record line; the catalog is not empty any
        // more and comes first; demo4's account line, then demo5's, demo6's, demo7's, demo8's to demo15's and demo16's to
        // demo18's, come last; "already exists" has no custom-habit line and no suggestion line (slice 10 HP-008).
        AssertDemoLines(
            log,
            [
                "Demo catalog: catalog not empty",
                .. Emails.Select(email => $"Demo account {email}: already exists"),
                $"Demo account {Demo4}: already exists",
                $"Demo account {Demo5}: already exists",
                $"Demo account {Demo6}: already exists",
                $"Demo account {Demo7}: already exists",
                .. DemoCommunity.Emails.Select(email => $"Demo account {email}: already exists"),
                .. DemoSuggestions.Emails.Select(email => $"Demo account {email}: already exists"),
                .. AdministrationEmails.Select(email => $"Demo account {email}: already exists"),
                $"Demo account {Demo23}: already exists",
            ]);
    }

    [Fact]
    public async Task Every_demo_records_line_holds_the_demo_email_and_the_result_text_only()
    {
        var log = await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));

        var lines = log.Where(e => e.Message.StartsWith("Demo records ", StringComparison.Ordinal)).Select(e => e.Message).ToList();
        Assert.Equal(
            [
                $"Demo records {Demo4}: {OperatorTexts.DemoRecordsAdded}",
                $"Demo records {Demo5}: {OperatorTexts.DemoRecordsAdded}",
                $"Demo records {Demo6}: {OperatorTexts.DemoRecordsAdded}",
                $"Demo records {Demo7}: {OperatorTexts.DemoRecordsAdded}",
                .. DemoCommunity.Emails.Select(email => $"Demo records {email}: {OperatorTexts.DemoRecordsAdded}"),
                $"Demo records {Demo23}: {OperatorTexts.DemoRecordsAdded}",
            ],
            lines);
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo custom habits {Demo4}", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo custom habits {Demo5}", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo custom habits {Demo6}", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo custom habits {Demo7}", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo custom habits demo8", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo custom habits {Demo23}", StringComparison.Ordinal));
    }

    [Fact]
    public async Task No_log_entry_contains_a_demo_custom_habit_goal_or_account_name()
    {
        var first = await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));
        var second = await StartupTasksHarness.RunWithoutDropAsync("Development", Configured(DemoPassword));

        // "Reading" alone is left out: framework messages may contain the word; the goal names that hold it are in.
        // Slice 5 (HP-006): demo history loading's goal names and the four demo notes of FR-030 too.
        var names = Emails.SelectMany(DemoCustomHabits.For).Select(h => h.Name.Value)
            .Concat(Emails.SelectMany(DemoGoals.DisplayNames))
            .Concat(DemoHistory.GoalNames)
            .Concat([DemoHistory.ReadingNote, "Away for the weekend.", "Birthday cake at work.", "Knee was sore."])
            // Slice 6 (HP-007): demo report loading's goal names and the three demo notes of FR-032 too.
            .Concat(DemoReport.GoalNames)
            .Concat([DemoReport.WalkingNote, DemoReport.StrengthNote, DemoReport.ScreenTimeNote])
            // Slice 7 (HP-009): demo pause loading's goal names, reasons and notes of FR-031 too.
            .Concat(DemoPauses.GoalNames)
            .Concat([DemoPauses.TravellingReason, DemoPauses.IllnessReason, DemoPauses.FamilyVisitReason])
            .Concat([DemoPauses.OversleptNote, DemoPauses.BusyDayNote, "Drinking water", "glasses"])
            // Slice 8 (HP-010): demo goal-change loading's goal names, the earlier attempt's name, the later target, the
            // note, the ending notes and the outcomes of FR-031 too.
            .Concat(DemoGoalChanges.GoalNames)
            .Concat([DemoGoalChanges.EarlierAttemptName, DemoGoalChanges.WaitingTargetText])
            .Concat([DemoGoalChanges.ShortOnTimeNote, DemoGoalChanges.TooBusyEndingNote, DemoGoalChanges.SugarEndingNote])
            .Concat(["Achieved", "Abandoned", "No longer relevant"])
            .Concat(["Yoga", "Meditation", "Sugar", "Coffee", DemoAccounts.Demo1Name, "sweet", "cups"])
            // Slice 9 (HP-009): demo community loading's public display names, its third catalog habit and the band labels.
            .Concat(DemoCommunity.For(new DateOnly(2026, 11, 30)).Select(a => a.PublicDisplayName?.Value).OfType<string>())
            .Concat(["Walking", .. Enum.GetValues<ConsistencyBand>().Select(CommunityTexts.BandLabel)])
            // Slice 10 (HP-013): demo suggestion loading's habit names and descriptions, messages, reason and account names.
            .Concat(DemoSuggestedTexts())
            // Slice 11 (HP-010): demo administration loading's feedback messages, internal note and deactivation reason.
            .Concat(DemoAdministrationTexts())
            // Slice 12 (HP-005): demo showcase loading's notes, reasons, goal names, habit names and public display name.
            .Concat(DemoShowcaseTexts())
            .ToList();

        Assert.All(first.Concat(second), e => Assert.DoesNotContain(
            names, name => (e.Message + e.Exception).Contains(name, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public async Task Every_demo_goals_line_holds_the_demo_email_and_the_result_text_only()
    {
        var log = await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));

        var lines = log.Where(e => e.Message.StartsWith("Demo goals ", StringComparison.Ordinal)).Select(e => e.Message).ToList();
        Assert.Equal(
            [.. Emails.Append(Demo4).Append(Demo5).Append(Demo6).Append(Demo7).Concat(DemoCommunity.Emails).Append(Demo23).Select(email => $"Demo goals {email}: {OperatorTexts.DemoGoalsAdded}")],
            lines);
    }

    [Fact]
    public async Task No_demo_password_logs_no_demo_password_configured()
    {
        var log = await StartupTasksHarness.RunAsync("Development", new Dictionary<string, string?>());

        // Demo loading's one line, then demo history loading's, demo report loading's, demo pause loading's and demo
        // goal-change loading's and demo community loading's one line each.
        var lines = log.Where(e => e.Message.StartsWith("Demo ", StringComparison.Ordinal)).ToList();
        Assert.Equal(
            [
                "Demo loading: no demo password configured",
                "Demo history loading: no demo password configured",
                "Demo report loading: no demo password configured",
                "Demo pause loading: no demo password configured",
                "Demo goal-change loading: no demo password configured",
                "Demo community loading: no demo password configured",
                "Demo suggestion loading: no demo password configured",
                "Demo administration loading: no demo password configured",
                "Demo showcase loading: no demo password configured",
            ],
            lines.Select(e => e.Message));
        Assert.All(lines, line => Assert.Equal(LogLevel.Information, line.Level));
    }

    [Fact]
    public async Task A_password_that_fails_the_rule_logs_its_refusal_and_creates_nothing()
    {
        var log = await StartupTasksHarness.RunAsync("Development", Configured("startup-demo"));

        Assert.Contains(log, e => e.Message == "Demo loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo history loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo history loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo report loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo report loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo pause loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo pause loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo goal-change loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo goal-change loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo community loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo community loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo suggestion loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo suggestion loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo administration loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo administration loading: demo password does not meet the password rule");
        Assert.Single(log, e => e.Message.StartsWith("Demo showcase loading", StringComparison.Ordinal));
        Assert.Contains(log, e => e.Message == "Demo showcase loading: demo password does not meet the password rule");
        Assert.Equal(
            [
                "Demo loading: demo password does not meet the password rule",
                "Demo history loading: demo password does not meet the password rule",
                "Demo report loading: demo password does not meet the password rule",
                "Demo pause loading: demo password does not meet the password rule",
                "Demo goal-change loading: demo password does not meet the password rule",
                "Demo community loading: demo password does not meet the password rule",
                "Demo suggestion loading: demo password does not meet the password rule",
                "Demo administration loading: demo password does not meet the password rule",
                "Demo showcase loading: demo password does not meet the password rule",
            ],
            log.Where(e => e.Message.StartsWith("Demo ", StringComparison.Ordinal)).Select(e => e.Message));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo account ", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo suggestions ", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo custom habits ", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo goals ", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo records ", StringComparison.Ordinal));
        Assert.DoesNotContain(log, e => e.Message.StartsWith("Demo catalog", StringComparison.Ordinal));
        foreach (var email in Emails.Append(Demo4).Append(Demo5).Append(Demo6).Append(Demo7).Concat(DemoCommunity.Emails).Concat(DemoSuggestions.Emails).Concat(AdministrationEmails).Append(Demo23))
        {
            Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, email));
        }
    }

    [Fact]
    public async Task No_log_entry_contains_the_demo_password()
    {
        var first = await StartupTasksHarness.RunAsync("Development", Configured(DemoPassword));
        var second = await StartupTasksHarness.RunWithoutDropAsync("Development", Configured(DemoPassword));
        var refused = await StartupTasksHarness.RunWithoutDropAsync("Development", Configured("startup-demo"));

        Assert.All(first.Concat(second).Concat(refused), e =>
        {
            Assert.DoesNotContain(DemoPassword, e.Message, StringComparison.Ordinal);
            Assert.DoesNotContain("startup-demo", e.Message, StringComparison.Ordinal);
            Assert.DoesNotContain("startup-demo", e.Exception?.ToString() ?? string.Empty, StringComparison.Ordinal);
        });
    }

    [Fact]
    public async Task A_fault_in_demo_loading_is_logged_as_an_error_and_the_start_goes_on()
    {
        const string unreachable =
            "Server=ht-no-such-server.invalid;Database=HT-UI-MIGRATE;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2";

        // Testing applies no migration and, with no administrator values, administrator creation never touches
        // the store, so the demo step is the one that meets the unreachable database.
        var log = await StartupTasksHarness.RunWithoutDropAsync("Testing", Configured(DemoPassword), unreachable);

        Assert.Contains(log, e => e.Message == "Administrator creation: no administrator configured");
        var error = Assert.Single(log, e => e.Message == "Demo loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.NotNull(error.Exception);
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));

        // Slice 5 HP-007: demo history loading still runs, after it, and meets the same database.
        var historyError = Assert.Single(log, e => e.Message == "Demo history loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, historyError.Level);
        Assert.True(IndexOf(log, error) < IndexOf(log, historyError));

        // Slice 6 HP-011: demo report loading still runs, after both, and meets the same database.
        var reportError = Assert.Single(log, e => e.Message == "Demo report loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, reportError.Level);
        Assert.True(IndexOf(log, historyError) < IndexOf(log, reportError));

        // Slice 7 HP-010: demo pause loading still runs, after all three, and meets the same database.
        var pauseError = Assert.Single(log, e => e.Message == "Demo pause loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, pauseError.Level);
        Assert.True(IndexOf(log, reportError) < IndexOf(log, pauseError));

        // Slice 8 HP-011: demo goal-change loading still runs, after all four, and meets the same database.
        var goalChangeError = Assert.Single(log, e => e.Message == "Demo goal-change loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, goalChangeError.Level);
        Assert.True(IndexOf(log, pauseError) < IndexOf(log, goalChangeError));

        // Slice 9 HP-009: demo community loading still runs, after all five, and meets the same database.
        var communityError = Assert.Single(log, e => e.Message == "Demo community loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, communityError.Level);
        Assert.True(IndexOf(log, goalChangeError) < IndexOf(log, communityError));

        // Slice 10 HP-008: demo suggestion loading still runs, after all six, and meets the same database.
        var suggestionError = Assert.Single(log, e => e.Message == "Demo suggestion loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, suggestionError.Level);
        Assert.True(IndexOf(log, communityError) < IndexOf(log, suggestionError));

        // Slice 11 HP-008: demo administration loading still runs, after all seven, and meets the same database.
        var administrationError = Assert.Single(log, e => e.Message == "Demo administration loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, administrationError.Level);
        Assert.True(IndexOf(log, suggestionError) < IndexOf(log, administrationError));

        // Slice 12 HP-001: demo showcase loading still runs, after all eight, and meets the same database.
        var showcaseError = Assert.Single(log, e => e.Message == "Demo showcase loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, showcaseError.Level);
        Assert.True(IndexOf(log, administrationError) < IndexOf(log, showcaseError));
    }

    [Fact]
    public async Task A_fault_in_demo_history_loading_is_logged_as_an_error_after_demo_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoHistoryStore, FaultingDemoHistoryStore>()));

        // Demo loading's lines are unchanged; the fault's line follows them, and demo5's, demo6's and demo7's lines follow
        // the fault, then demo8's to demo15's: the start went on past it (slice 6 HP-011, slice 7 HP-010, slice 8 HP-011,
        // slice 9 HP-009).
        AssertDemoLines(
            log,
            [.. DemoLoadingCreatedLines, .. Demo5CreatedLines, .. Demo6CreatedLines, .. Demo7CreatedLines, .. CommunityCreatedLines, .. SuggestionCreatedLines, .. AdministrationCreatedLines, .. ShowcaseCreatedLines],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo history loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        var demo5 = log.First(e => e.Message == Demo5CreatedLines[0]);
        Assert.True(IndexOf(log, log.Last(e => e.Message == DemoLoadingCreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, demo5));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {Demo4}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo4));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo5));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo6));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo7));
    }

    [Fact]
    public async Task A_fault_in_demo_report_loading_is_logged_as_an_error_after_demo_history_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoReportStore, FaultingDemoReportStore>()));

        // Demo loading's and demo history loading's lines are unchanged; the fault's line follows them, and demo6's and
        // demo7's lines, then demo8's to demo15's, follow the fault: the start went on past it (slice 7 HP-010, slice 8
        // HP-011, slice 9 HP-009).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo report loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == $"Demo records {Demo4}: demo records added")) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == Demo6CreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {Demo5}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo5));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo6));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo7));
    }

    [Fact]
    public async Task A_fault_in_demo_pause_loading_is_logged_as_an_error_after_demo_report_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoPauseStore, FaultingDemoPauseStore>()));

        // The earlier tasks' lines are unchanged; the fault's line, with no secret or value, follows them, and demo7's lines
        // follow the fault, then demo8's to demo15's: the start went on past it (slice 8 HP-011, slice 9 HP-009).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo pause loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == Demo5CreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == Demo7CreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {Demo6}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo5));
        Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo6));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo7));
    }

    [Fact]
    public async Task A_fault_in_demo_goal_change_loading_is_logged_as_an_error_after_demo_pause_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoGoalChangeStore, FaultingDemoGoalChangeStore>()));

        // The earlier tasks' lines are unchanged; the fault's line, with no secret or value, follows them, and demo8's to
        // demo15's lines follow the fault: the start went on past it (slice 9 HP-009).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo goal-change loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == Demo6CreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == CommunityCreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {Demo7}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo6));
        Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo7));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, DemoCommunity.FirstEmail));
    }

    [Fact]
    public async Task A_fault_in_demo_community_loading_is_logged_as_an_error_after_demo_goal_change_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoCommunityStore, FaultingDemoCommunityStore>()));

        // The earlier tasks' lines are unchanged; the fault's line, with no secret or value, follows them, and demo16's to
        // demo18's lines follow the fault: the start went on past it (slice 10 HP-008).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo community loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == Demo7CreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == SuggestionCreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {DemoCommunity.FirstEmail}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo7));
        foreach (var email in DemoCommunity.Emails)
        {
            Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, email));
        }

        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, DemoSuggestions.FirstEmail));
    }

    [Fact]
    public async Task A_fault_in_demo_suggestion_loading_is_logged_as_an_error_after_demo_community_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoSuggestionStore, FaultingDemoSuggestionStore>()));

        // The earlier tasks' lines are unchanged; the fault's line, with no secret or value, follows them, and demo19's to
        // demo22's lines follow the fault: the start went on past it (ADR 0007, slice 10 HP-008, slice 11 HP-008).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo suggestion loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == CommunityCreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == AdministrationCreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {DemoSuggestions.FirstEmail}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoSuggestedTexts(), text => (e.Message + e.Exception).Contains(text, StringComparison.OrdinalIgnoreCase)));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, DemoCommunity.Emails[^1]));
        foreach (var email in DemoSuggestions.Emails)
        {
            Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, email));
        }

        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, AdministrationEmails[0]));
    }

    [Fact]
    public async Task A_fault_in_demo_administration_loading_is_logged_as_an_error_after_demo_suggestion_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoAdministrationStore, FaultingDemoAdministrationStore>()));

        // The earlier tasks' lines are unchanged; the fault's line, with no secret, message, note or reason, follows them,
        // and demo23's lines follow the fault: the start went on past it (ADR 0007, slice 11 HP-008, HP-010, slice 12
        // HP-001).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. ShowcaseCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo administration loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == SuggestionCreatedLines[^1])) < IndexOf(log, error));
        Assert.True(IndexOf(log, error) < IndexOf(log, log.First(e => e.Message == ShowcaseCreatedLines[0])));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {AdministrationEmails[0]}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoAdministrationTexts(), text => (e.Message + e.Exception).Contains(text, StringComparison.OrdinalIgnoreCase)));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, DemoSuggestions.Emails[^1]));
        foreach (var email in AdministrationEmails)
        {
            Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, email));
        }

        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo23));
    }

    [Fact]
    public async Task A_fault_in_demo_showcase_loading_is_logged_as_an_error_after_demo_administration_loadings_lines_and_the_start_goes_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoShowcaseStore, FaultingDemoShowcaseStore>()));

        // The earlier tasks' lines are unchanged, and the fault's line, with no secret, goal, habit, note, reason or
        // public display name, is the last demo line; RunAsync returns, so the start goes on (ADR 0007, slice 12 HP-001,
        // HP-005).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
            ],
            allInformation: false);
        var error = Assert.Single(log, e => e.Message == "Demo showcase loading failed; the app starts without it");
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.IsType<InvalidOperationException>(error.Exception);
        Assert.True(IndexOf(log, log.Last(e => e.Message == AdministrationCreatedLines[^1])) < IndexOf(log, error));
        Assert.Equal(error, log.Last(e => e.Message.StartsWith("Demo ", StringComparison.Ordinal)));
        Assert.DoesNotContain(log, e => e.Message.StartsWith($"Demo account {Demo23}", StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoPassword, e.Message + e.Exception, StringComparison.Ordinal));
        Assert.All(log, e => Assert.DoesNotContain(DemoShowcaseTexts(), text => (e.Message + e.Exception).Contains(text, StringComparison.OrdinalIgnoreCase)));
        Assert.Equal(1, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, AdministrationEmails[^1]));
        Assert.Equal(0, await Host.HostClient.CountUsersAsync(StartupTasksHarness.ConnectionString, Demo23));
    }

    [Fact]
    public async Task A_taken_showcase_public_display_name_logs_its_account_line_with_no_further_line()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoShowcaseStore, NameTakenDemoShowcaseStore>()));

        // contracts/host.md "Log lines": "public display name already taken" has no goal line and no record line (slice 12
        // FR-001, HP-001).
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                $"Demo account {Demo23}: {OperatorTexts.DemoDisplayNameTaken}",
            ]);
        Assert.Contains(log, e => e.Message == "Demo account demo23@example.com: public display name already taken");
        Assert.All(log, e => Assert.DoesNotContain(DemoShowcaseTexts(), text => (e.Message + e.Exception).Contains(text, StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>A demo showcase port that gives <c>DisplayNameTaken</c>, as when another account holds "John Doe", writing nothing.</summary>
    private sealed class NameTakenDemoShowcaseStore : IDemoShowcaseStore
    {
        public Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            PublicDisplayName publicDisplayName,
            IReadOnlyList<DemoPauseGoal> goals,
            CancellationToken cancellationToken) =>
            Task.FromResult(CreateDemoCommunityAccountOutcome.DisplayNameTaken);
    }

    /// <summary>A demo showcase port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoShowcaseStore : IDemoShowcaseStore
    {
        public Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            PublicDisplayName publicDisplayName,
            IReadOnlyList<DemoPauseGoal> goals,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo showcase store failed.");
    }

    /// <summary>
    /// The content scan of slice 12 (tasks.md "Conventions"): demo showcase loading's notes and reasons, its goal names,
    /// the five bare habit names and the public display name "John Doe" (HP-005).
    /// </summary>
    private static List<string> DemoShowcaseTexts() =>
    [
        DemoShowcase.DentistReason, DemoShowcase.WorkTripReason, DemoShowcase.VacationReason, DemoShowcase.BackPainNote,
        DemoShowcase.TiredNote, DemoShowcase.ForgotNote, DemoShowcase.BonusMonthNote, DemoShowcase.CarRepairNote,
        DemoShowcase.VacationNote, DemoShowcase.BirthdayNote, DemoShowcase.DryWeekNote, DemoShowcase.NoTvNote,
        DemoShowcase.FootballNote, DemoShowcase.MovieMarathonNote, .. DemoShowcase.GoalNames,
        "Yoga", "Language practice", "Saving money", "Alcohol", "Watching TV", DemoShowcase.PublicName.Value,
    ];

    /// <summary>A demo administration port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoAdministrationStore : IDemoAdministrationStore
    {
        public Task<CreateDemoAdministrationAccountOutcome> CreateDemoAdministrationAccountAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            DemoDeactivation? deactivation,
            IReadOnlyList<DemoFeedback> feedback,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo administration store failed.");
    }

    /// <summary>The feedback messages, internal note and deactivation reason of demo administration loading (HP-010).</summary>
    private static List<string> DemoAdministrationTexts() =>
    [
        DemoAdministration.DeactivationReasonText,
        DemoAdministration.ResolvedNote,
        .. DemoAdministration.Accounts.SelectMany(a => a.Feedback).Select(f => f.Message),
    ];

    [Fact]
    public async Task A_taken_catalog_habit_name_logs_its_account_line_with_no_further_line_and_the_other_accounts_go_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoSuggestionStore, SecondNameTakenDemoSuggestionStore>()));

        // contracts/host.md "Startup task": "catalog habit name already taken" has no custom-habit line and no suggestion
        // line; the next account's lines follow it.
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                .. CommunityCreatedLines,
                .. SuggestionCreatedLines.Take(3),
                $"Demo account demo17@example.com: {OperatorTexts.DemoCatalogHabitNameTaken}",
                .. SuggestionCreatedLines.Skip(6),
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ]);
        Assert.Contains(log, e => e.Message == "Demo account demo17@example.com: catalog habit name already taken");
    }

    /// <summary>A demo suggestion port that gives <c>CatalogHabitNameTaken</c> for <c>demo17@example.com</c> and <c>Created</c>, writing nothing, for the others.</summary>
    private sealed class SecondNameTakenDemoSuggestionStore : IDemoSuggestionStore
    {
        public Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            IReadOnlyList<DemoSuggestedHabit> habits,
            CancellationToken cancellationToken) =>
            Task.FromResult(email.Value == DemoSuggestions.Emails[1]
                ? CreateDemoSuggesterOutcome.CatalogHabitNameTaken
                : CreateDemoSuggesterOutcome.Created);
    }

    /// <summary>A demo suggestion port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoSuggestionStore : IDemoSuggestionStore
    {
        public Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            IReadOnlyList<DemoSuggestedHabit> habits,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo suggestion store failed.");
    }

    /// <summary>The habit names, descriptions, messages, reason and account names of demo suggestion loading (HP-013).</summary>
    private static List<string> DemoSuggestedTexts()
    {
        var accounts = DemoSuggestions.For(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero));
        return
        [
            .. accounts.SelectMany(a => a.Habits)
                .SelectMany(h => new[] { h.Habit.Name.Value, h.Habit.Description, h.Suggestion.Message?.Value, h.Suggestion.Reason?.Value })
                .Concat(accounts.Select(a => a.Name))
                .OfType<string>(),
        ];
    }

    [Fact]
    public async Task A_taken_public_display_name_logs_its_account_line_with_no_further_line_and_the_other_accounts_go_on()
    {
        var log = await StartupTasksHarness.RunAsync(
            "Development",
            Configured(DemoPassword),
            configure: services => services.Replace(ServiceDescriptor.Scoped<IDemoCommunityStore, FirstNameTakenDemoCommunityStore>()));

        // contracts/host.md "Operator log": "public display name already taken" has no goal line and no record line; the
        // next accounts' lines follow it.
        AssertDemoLines(
            log,
            [
                .. DemoLoadingCreatedLines,
                $"Demo account {Demo4}: created",
                $"Demo goals {Demo4}: demo goals added",
                $"Demo records {Demo4}: demo records added",
                .. Demo5CreatedLines,
                .. Demo6CreatedLines,
                .. Demo7CreatedLines,
                $"Demo account {DemoCommunity.FirstEmail}: {OperatorTexts.DemoDisplayNameTaken}",
                .. CommunityCreatedLines.Skip(3),
                .. SuggestionCreatedLines,
                .. AdministrationCreatedLines,
                .. ShowcaseCreatedLines,
            ]);
        Assert.Contains(log, e => e.Message == "Demo account demo8@example.com: public display name already taken");
    }

    /// <summary>A demo community port that gives <c>DisplayNameTaken</c> for the first demo community email and <c>Created</c>, writing nothing, for the others.</summary>
    private sealed class FirstNameTakenDemoCommunityStore : IDemoCommunityStore
    {
        public Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            PublicDisplayName? publicDisplayName,
            IReadOnlyList<DemoHistoryGoal> goals,
            CancellationToken cancellationToken) =>
            Task.FromResult(email.Value == DemoCommunity.FirstEmail
                ? CreateDemoCommunityAccountOutcome.DisplayNameTaken
                : CreateDemoCommunityAccountOutcome.Created);
    }

    /// <summary>A demo community port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoCommunityStore : IDemoCommunityStore
    {
        public Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
            Email email,
            string password,
            DemoAccountProfile profile,
            PublicDisplayName? publicDisplayName,
            IReadOnlyList<DemoHistoryGoal> goals,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo community store failed.");
    }

    private static int IndexOf(IReadOnlyList<LogEntry> log, LogEntry entry) =>
        log.Select((e, i) => (e, i)).First(pair => ReferenceEquals(pair.e, entry)).i;

    /// <summary>
    /// The demo lines after administrator creation are <paramref name="expected"/>, in order, all at Information level;
    /// with <paramref name="allInformation"/> false, they start with <paramref name="expected"/> and may go on with an
    /// error line.
    /// </summary>
    private static void AssertDemoLines(IReadOnlyList<LogEntry> log, IReadOnlyList<string> expected, bool allInformation = true)
    {
        var messages = log.Select(e => e.Message).ToList();
        var administrator = messages.FindIndex(m => m.StartsWith(AdministratorLine, StringComparison.Ordinal));
        Assert.True(administrator >= 0, "No administrator creation line.");

        var demoLines = log.Skip(administrator + 1).Where(e => e.Message.StartsWith("Demo ", StringComparison.Ordinal)).ToList();
        var information = allInformation ? demoLines : [.. demoLines.Where(e => e.Level == LogLevel.Information)];
        Assert.Equal(expected, information.Select(e => e.Message));
        Assert.All(information, e => Assert.Equal(LogLevel.Information, e.Level));
        Assert.DoesNotContain(log.Take(administrator), e => e.Message.StartsWith("Demo ", StringComparison.Ordinal));
    }

    /// <summary>A demo history port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoHistoryStore : IDemoHistoryStore
    {
        public Task<CreateDemoAccountOutcome> CreateDemoHistoryAccountAsync(
            Email email, string password, DemoAccountProfile profile, IReadOnlyList<DemoHistoryGoal> goals, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo history store failed.");
    }

    /// <summary>A demo report port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoReportStore : IDemoReportStore
    {
        public Task<CreateDemoAccountOutcome> CreateDemoReportAccountAsync(
            Email email, string password, DemoAccountProfile profile, IReadOnlyList<DemoHistoryGoal> goals, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo report store failed.");
    }

    /// <summary>A demo pause port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoPauseStore : IDemoPauseStore
    {
        public Task<CreateDemoAccountOutcome> CreateDemoPauseAccountAsync(
            Email email, string password, DemoAccountProfile profile, IReadOnlyList<DemoPauseGoal> goals, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo pause store failed.");
    }

    /// <summary>A demo goal-change port that fails, as an unreachable or broken database would (ADR 0006: no mocking library).</summary>
    private sealed class FaultingDemoGoalChangeStore : IDemoGoalChangeStore
    {
        public Task<CreateDemoAccountOutcome> CreateDemoGoalChangeAccountAsync(
            Email email, string password, DemoAccountProfile profile, IReadOnlyList<DemoGoalChangeGoal> goals, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("The demo goal-change store failed.");
    }

    private static Dictionary<string, string?> Configured(string demoPassword) => new()
    {
        ["Operator:DemoPassword"] = demoPassword,
    };
}
