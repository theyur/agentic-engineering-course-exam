using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F014;
using HT.Domain.Habits;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.StepDefinitions.F014;

/// <summary>The Given steps that arrange accounts, goals, records, endings, restarts, excusals and pauses.</summary>
[Binding]
[Scope(Tag = "F014")]
public sealed class GoalGivenSteps(F014Arrange arrange, F014Context context, F014Reads reads)
{
    [Given(@"^the registered user `([^`]+)` has no goals$")]
    public void GivenNoGoals(string user) => arrange.RegisteredUser(user);

    [Given(@"^the registered user `([^`]+)` has these goals:$")]
    public void GivenTheseGoals(string user, Table table)
    {
        arrange.RegisteredUser(user);
        foreach (var row in table.Rows)
        {
            arrange.GoalRow(user, row["goal"]);
        }
    }

    [Given(@"^the registered user `([^`]+)` has these goals, all Build, yes/no and starting (" + D + "):$")]
    public void GivenTheseGoalsStarting(string user, string start, Table table)
    {
        arrange.RegisteredUser(user);
        foreach (var row in table.Rows)
        {
            arrange.GoalRow(user, row["goal"], Date(start), defaultBuildYesNo: true);
        }
    }

    /// <summary>"the registered user `x` has the goal "G", settings[, starting D]" (without a start: "attempt 1 started on" follows).</summary>
    [Given(@"^the registered user `([^`]+)` has the goal ("".+)$")]
    public void GivenRegisteredUserHasGoal(string user, string goal)
    {
        arrange.RegisteredUser(user);
        arrange.GoalRow(user, goal);
    }

    /// <summary>"`x` has the goal "G", settings, starting D, …" (`x` a registered user of the item).</summary>
    [Given(@"^`([^`]+)` has the goal ("".+)$")]
    public void GivenUserHasGoal(string user, string goal) => arrange.GoalRow(user, goal);

    [Given(@"^the registered user `([^`]+)` created the goal ("".+), starting (" + D + "), at (" + T + ")$")]
    public void GivenCreatedGoalAt(string user, string goal, string start, string at)
    {
        arrange.RegisteredUser(user);
        var created = arrange.GoalRow(user, goal);
        arrange.Create(created, Date(start), Instant(at));
    }

    [Given(@"^`([^`]+)` is a registered user who has the goal ("".+), and who was deactivated at (" + T + ")$")]
    public void GivenDeactivatedUserWithGoal(string user, string goal, string at)
    {
        arrange.RegisteredUser(user);
        arrange.GoalRow(user, goal);
        arrange.Deactivated(user, Instant(at));
    }

    // ------------------------------------------------------------ "as in AC-NNN"

    [Given(@"^`([^`]+)`'s goal ""([^""]+)"" as in AC-(\d{3})(.*)$")]
    public void GivenGoalAsIn(string user, string goal, string item, string rest)
    {
        arrange.RegisteredUser(user);
        switch (item, goal)
        {
            case ("014", "Morning yoga" or "Weekly yoga"):
                arrange.Ac014Goals(user, goal);
                break;
            case ("024", "Push-ups"):
                arrange.Ac024PushUps(user);
                break;
            case ("025", "Running"):
                arrange.Ac025Running(user);
                break;
            case ("027", "Cold shower"):
                arrange.Ac027Full(user);
                break;
            case ("033", "Stretching"):
                arrange.Ac033Stretching(user);
                break;
            default:
                throw new InvalidOperationException($"AC-{item} has no goal \"{goal}\" of `{user}`.");
        }

        var tail = rest.Trim();
        if (tail.Length == 0 || tail == ", with no record on 2026-03-09")
        {
            // AC-014 already has no record on 2026-03-09.
            return;
        }

        var reads = Regex.Match(tail, "^, with reads at (" + T + ")$");
        if (!reads.Success)
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }

        context.ReadTime = Instant(reads.Groups[1].Value);
    }

    [Given(@"^`([^`]+)`'s goals as in AC-(\d{3})(?:, including the ended goal ""Flossing"")?$")]
    public void GivenGoalsAsIn(string user, string item)
    {
        arrange.RegisteredUser(user);
        switch (item)
        {
            case "014":
                arrange.Ac014Goals(user);
                break;
            case "032":
                arrange.Ac032Goals(user);
                break;
            default:
                throw new InvalidOperationException($"AC-{item} has no goals of `{user}`.");
        }
    }

    // ------------------------------------------------------------ AC-024: notes and reasons

    // Each step form has its own binding: Reqnroll passes no argument for an optional capture group that does not match.
    [Given(@"^a count of (\d+) push-ups was recorded on (" + D + @") with the note ""([^""]*)""$")]
    public void GivenCountRecordedWithNote(string amount, string date, string note) => RecordCount(amount, date, note);

    [Given(@"^a count of (\d+) push-ups was recorded on (" + D + ")$")]
    public void GivenCountRecorded(string amount, string date) => RecordCount(amount, date, null);

    private void RecordCount(string amount, string date, string? note)
    {
        var goal = CurrentGoal();
        Assert.Equal("push-ups", goal.Settings.CountUnit);
        arrange.Record(goal, Date(date), Int(amount), note);
    }

    [Given(@"^the commitment on (" + D + @") was excused with the reason ""([^""]*)""$")]
    public void GivenExcusedWithReason(string date, string reason) => arrange.Excuse(CurrentGoal(), Date(date), reason);

    [Given(@"^at (" + T + ") the goal was paused from (" + D + ") to (" + D + @") with the reason ""([^""]*)""$")]
    public void GivenPausedWithReason(string at, string first, string last, string reason) =>
        arrange.Pause(CurrentGoal(), Date(first), Date(last), reason, Instant(at));

    // ------------------------------------------------------------ AC-025 and AC-033: attempts

    [Given(@"^(attempt \d+ started on .+)$")]
    public void GivenAttempt(string text) => arrange.Clauses(CurrentGoal(), text);

    // ------------------------------------------------------------ AC-026: a settings change

    [Given(@"^at (" + T + @") `([^`]+)` changed the goal's settings to count (\d+) (\S+) on (.+), so that the new version is in effect from (" + D + ")$")]
    public void GivenSettingsChanged(string at, string user, string amount, string unit, string days, string effective)
    {
        var goal = arrange.OnlyGoalOf(user);
        var settings = goal.Settings with
        {
            Measurement = Measurement.Count,
            Amount = Int(amount),
            CountUnit = unit,
            ScheduleKind = ScheduleKind.FixedDays,
            Days = Days(days),
            Times = null,
            Period = null,
        };
        RequireOnlySeparators(Regex.Replace(days, DayName, string.Empty), days);

        // "so that the new version is in effect from D" states the existing settings-version rule (F009); the change
        // itself is made at the instant given.
        _ = Date(effective);
        arrange.ChangeSettings(goal, settings, Instant(at));
    }

    // ------------------------------------------------------------ AC-027 and AC-029: "Cold shower"

    [Given(@"^the registered user `([^`]+)`, who is not a community participant, has the goal ""Cold shower"" \(on the custom habit ""Cold shower"", as every goal here\), (.+), starting (" + D + ")$")]
    public void GivenColdShower(string user, string settings, string start)
    {
        arrange.RegisteredUser(user);
        Assert.Equal(F014Arrange.Ac027Settings, settings);
        arrange.Ac027ColdShower(user, start);
    }

    [Given(@"^it has these records: (.+)$")]
    public void GivenMinuteRecords(string records) => arrange.MinuteRecords(CurrentGoal(), records);

    [Given(@"^the commitment on (" + D + ") is excused, and the goal is paused from (" + D + ") to (" + D + ")$")]
    public void GivenExcusedAndPaused(string date, string first, string last)
    {
        var goal = CurrentGoal();
        arrange.Excuse(goal, Date(date), null);
        arrange.Pause(goal, Date(first), Date(last), null);
    }

    /// <summary>AC-029: the range consistency read before the correction, at the instant given (in the queue's time order).</summary>
    [Given(@"^the range consistency from (" + D + ") to (" + D + "), read at (" + T + ") before the correction below, is (.+)$")]
    public void GivenRangeConsistencyBefore(string from, string through, string at, string consistency)
    {
        var goal = CurrentGoal();
        var expected = Consistency(consistency);
        var instant = Instant(at);
        arrange.Schedule(instant, "read the range consistency before the correction", async () =>
        {
            var account = arrange.Account(goal.Owner);
            var read = await reads.ReadAsync(goal.Owner, account.ActingUser, $"the range consistency of \"{goal.Name}\" from {from} to {through}", instant);
            Assert.Equal(HT.Application.Mcp.McpReadOutcome.Found, read.Outcome);
            var value = Assert.IsType<HT.Application.Mcp.McpRangeConsistency>(read.Value);
            F014Checks.Consistency(value.Consistency, expected, "The range consistency before the correction");
        });
    }

    // ------------------------------------------------------------ AC-033: the supplied time of the reads

    [Given(@"^the supplied time of the reads is (" + T + ")$")]
    public void GivenReadTime(string at) => context.ReadTime = Instant(at);

    // ------------------------------------------------------------ AC-044: names and units

    [Given(@"^at (" + T + @") the administrator `([^`]+)` created the catalog habit ""([^""]+)"" with the intent Build, the category Other and the icon `book-open`, and published it$")]
    public void GivenCatalogHabit(string at, string administrator, string habit) =>
        arrange.CatalogHabitPublished(administrator, habit, Instant(at));

    [Given(@"^the registered user `([^`]+)` created a goal on the catalog habit ""([^""]+)"" with the own name ""([^""]+)"", (.+)$")]
    public void GivenCatalogGoal(string user, string habit, string ownName, string phrase)
    {
        arrange.RegisteredUser(user);
        var (settings, rest) = Settings(phrase);
        var start = Regex.Match(rest, "^, starting (" + D + ")$");
        if (!start.Success)
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }

        var goal = arrange.CatalogGoal(user, habit, ownName, settings);
        arrange.Create(goal, Date(start.Groups[1].Value));
    }

    [Given(@"^`([^`]+)` created the custom habit ""([^""]+)"" with the intent Build, the category Other and the icon `book-open`, and a goal on it with no own name, (.+)$")]
    public void GivenCustomHabitGoalWithoutName(string user, string habit, string phrase)
    {
        var (settings, rest) = Settings(phrase);
        var goal = arrange.CustomGoal(user, habit, settings, namedAfterHabit: false);
        arrange.Clauses(goal, rest);
    }

    private F014Goal CurrentGoal() =>
        context.CurrentGoal ?? throw new InvalidOperationException("No goal was arranged before this step.");
}
