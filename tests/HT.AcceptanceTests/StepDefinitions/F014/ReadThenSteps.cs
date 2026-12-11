using System.Collections;
using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F014;
using HT.Application.Exemptions;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Evaluation;
using HT.Domain.Habits;
using HT.Domain.Reports;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.StepDefinitions.F014;

/// <summary>The Then steps of the personal reads (FR-012 to FR-023).</summary>
[Binding]
[Scope(Tag = "F014")]
public sealed class ReadThenSteps(F014Arrange arrange, F014Context context, F014Driver driver, F014Reads reads)
{
    private static readonly McpReadOutcome[] Refusals =
    [
        McpReadOutcome.NotSignedIn,
        McpReadOutcome.NotForAdministrators,
        McpReadOutcome.Deactivated,
    ];

    private const string C = @"\d+% \(\d+ of \d+\)|N/A";

    // ------------------------------------------------------------ "the result is …"

    [Then(@"^the result is (.+)$")]
    public async Task ThenTheResultIs(string result)
    {
        await arrange.FlushAsync();
        var text = result.Trim();

        if (context.Validated && (text == "no authenticated identity" || text.StartsWith("the account `", StringComparison.Ordinal)))
        {
            ValidationIs(text);
            return;
        }

        string? noData = null;
        var split = Regex.Match(text, "^(.+?) and contains no (goal name, date, state.*)$");
        if (split.Success)
        {
            text = split.Groups[1].Value;
            noData = split.Groups[2].Value;
        }

        var read = Read();
        Match match;
        if (text == "a successful empty list")
        {
            Assert.True(read.Outcome == McpReadOutcome.Found, $"The read gave {read.Outcome}: \"{read.Message}\".");
            var list = Assert.IsAssignableFrom<IEnumerable>(read.Value);
            Assert.Empty(list);
        }
        else if (text == "a successful result")
        {
            Assert.True(read.Outcome == McpReadOutcome.Found, $"The read gave {read.Outcome}: \"{read.Message}\".");
            Assert.NotNull(read.Value);
        }
        else if ((match = Regex.Match(text, "^the validation failure \"([^\"]+)\"$")).Success)
        {
            Assert.True(read.Outcome == McpReadOutcome.Invalid, $"The read gave {read.Outcome}: \"{read.Message}\".");
            Assert.Equal(match.Groups[1].Value, read.Message);
            Assert.Null(read.Value);
        }
        else if ((match = Regex.Match(text, "^\"([^\"]+)\"$")).Success)
        {
            Assert.True(read.Outcome is not McpReadOutcome.Found, $"The read gave {read.Outcome}, expected \"{match.Groups[1].Value}\".");
            Assert.Equal(match.Groups[1].Value, read.Message);
            Assert.Null(read.Value);
        }
        else if (TryConsistency(text, out var consistency))
        {
            Assert.True(read.Outcome == McpReadOutcome.Found, $"The read gave {read.Outcome}: \"{read.Message}\".");
            var value = Assert.IsType<McpRangeConsistency>(read.Value);
            F014Checks.Consistency(value.Consistency, consistency, "The range consistency");
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the result \"{result}\".");
        }

        if (noData is not null)
        {
            NoPrivateData(read);
        }
    }

    private void ValidationIs(string text)
    {
        if (text == "no authenticated identity")
        {
            Assert.True(context.Validation is null, $"Validation returned the account {context.Validation?.AccountId}.");
            return;
        }

        var account = Regex.Match(text, "^the account `([^`]+)`$");
        if (!account.Success)
        {
            throw new InvalidOperationException($"\"{text}\" is not a validation result.");
        }

        Assert.True(context.Validation is not null, $"Validation returned no authenticated identity, expected `{account.Groups[1].Value}`.");
        Assert.Equal(arrange.Account(account.Groups[1].Value).Id, context.Validation!.AccountId);
    }

    /// <summary>"contains no goal name, date, state, amount or figure": no goal or habit name of the item and no date text.</summary>
    private void NoPrivateData(F014Read read)
    {
        var names = context.Goals.Values.SelectMany(goal => new[] { goal.Name, goal.HabitName }).Distinct().ToList();
        F014Checks.ContainsNone(read.Value, "The result", names);
        F014Checks.ContainsNone(read.Message, "The result's message", names);
        Assert.DoesNotMatch(D, read.Message ?? string.Empty);
    }

    [Then(@"^the request is refused and returns no goal name, date, state, amount or figure$")]
    public void ThenReadRefused()
    {
        var read = Read();
        Assert.Contains(read.Outcome, Refusals);
        Assert.Null(read.Value);
        NoPrivateData(read);
    }

    // ------------------------------------------------------------ current goals (FR-012)

    [Then(@"^exactly the goals (.+) are returned$")]
    public void ThenExactlyTheGoals(string names)
    {
        var goals = CurrentGoals();
        var expected = Quoted(names).Select(name => arrange.GoalNamed(context.WhenActor, name).Id).OrderBy(id => id.Value).ToList();
        Assert.Equal(expected, goals.Select(goal => goal.GoalId).OrderBy(id => id.Value).ToList());
    }

    [Then(@"^the goals (.+) are returned$")]
    public void ThenTheGoals(string names)
    {
        var goals = CurrentGoals();
        foreach (var name in Quoted(names))
        {
            var id = arrange.GoalNamed(context.WhenActor, name).Id;
            Assert.True(goals.Any(goal => goal.GoalId == id), $"\"{name}\" is not returned.");
        }
    }

    [Then(@"^""([^""]+)"" is not returned$")]
    public void ThenGoalNotReturned(string name)
    {
        var id = arrange.GoalNamed(context.WhenActor, name).Id;
        Assert.DoesNotContain(CurrentGoals(), goal => goal.GoalId == id);
    }

    [Then(@"^""([^""]+)"" has the schedule (.+), the target done, its current commitment on (" + D + ") in the state (\\w+) with no progress, consistency (" + C + "), a current streak of (\\d+) (\\w+) and a longest streak of (\\d+) (\\w+)$")]
    public void ThenCommitmentGoal(
        string name, string days, string date, string state, string consistency, string current, string currentUnit, string longest, string longestUnit)
    {
        var goal = CurrentGoal(name);
        Assert.Equal(ScheduleKind.FixedDays, goal.Schedule.Kind);
        Assert.Equal(Days(days).OrderBy(day => day).ToList(), goal.Schedule.Days.OrderBy(day => day).ToList());
        Assert.Equal(Measurement.YesNo, goal.Target.Measurement);

        var result = goal.CurrentResult ?? throw new Xunit.Sdk.XunitException($"\"{name}\" has no current commitment.");
        Assert.Equal(McpEvaluationKind.Commitment, result.Kind);
        Assert.Equal(Date(date), result.FirstDate);
        Assert.Equal(Date(date), result.LastDate);
        Assert.Equal(StateOf(state), result.State);
        Assert.Null(result.Progress.Value);

        Figures(goal.Figures, consistency, current, currentUnit, longest, longestUnit, $"\"{name}\"");
    }

    [Then(@"^""([^""]+)"" has the target count (\d+) (\S+), (\d+) times per (week|day), its current evaluation period (" + D + ") to (" + D + ") in the state (\\w+) with a progress of (\\d+) against (\\d+), consistency (" + C + "), a current streak of (\\d+) (\\w+) and a longest streak of (\\d+) (\\w+)$")]
    public void ThenPeriodGoal(
        string name, string amount, string unit, string times, string period, string first, string last, string state, string value, string of,
        string consistency, string current, string currentUnit, string longest, string longestUnit)
    {
        var goal = CurrentGoal(name);
        Assert.Equal(Measurement.Count, goal.Target.Measurement);
        Assert.Equal(Int(amount), goal.Target.Amount);
        Assert.Equal(unit, goal.Target.CountUnit);
        Assert.Equal(ScheduleKind.Times, goal.Schedule.Kind);
        Assert.Equal(Int(times), goal.Schedule.Times);
        Assert.Equal(period == "week" ? SchedulePeriod.Week : SchedulePeriod.Day, goal.Schedule.Period);

        var result = goal.CurrentResult ?? throw new Xunit.Sdk.XunitException($"\"{name}\" has no current evaluation period.");
        Assert.Equal(McpEvaluationKind.EvaluationPeriod, result.Kind);
        Assert.Equal(Date(first), result.FirstDate);
        Assert.Equal(Date(last), result.LastDate);
        Assert.Equal(StateOf(state), result.State);
        Assert.Equal(Int(value), result.Progress.Value);
        Assert.Equal(Int(of), result.Progress.Of);

        Figures(goal.Figures, consistency, current, currentUnit, longest, longestUnit, $"\"{name}\"");
    }

    [Then(@"^exactly three goals are returned: (.+)$")]
    public void ThenThreeGoalsWithNames(string text)
    {
        var goals = CurrentGoals();
        var clauses = Regex.Split(text.Trim(), "; and |; ");
        Assert.Equal(3, clauses.Length);
        Assert.Equal(clauses.Length, goals.Count);
        foreach (var clause in clauses)
        {
            Match match;
            if ((match = Regex.Match(clause, "^the goal with the own name \"([^\"]+)\" and the habit name \"([^\"]+)\"$")).Success)
            {
                Assert.Single(goals, goal => goal.OwnGoalName == match.Groups[1].Value && goal.HabitName == match.Groups[2].Value);
            }
            else if ((match = Regex.Match(clause, "^the goal with the own name \"([^\"]+)\", the habit name \"([^\"]+)\" and the count unit (\\S+)$")).Success)
            {
                Assert.Single(goals, goal => goal.OwnGoalName == match.Groups[1].Value
                    && goal.HabitName == match.Groups[2].Value
                    && goal.Target.CountUnit == match.Groups[3].Value);
            }
            else if ((match = Regex.Match(clause, "^the goal on the habit \"([^\"]+)\", which has no own name$")).Success)
            {
                Assert.Single(goals, goal => goal.OwnGoalName == null && goal.HabitName == match.Groups[1].Value);
            }
            else
            {
                throw new InvalidOperationException($"Cannot read \"{clause}\".");
            }
        }
    }

    // ------------------------------------------------------------ results (FR-014, FR-015)

    [Then(@"^exactly (\w+) results? (?:is|are) returned, all of attempt (\d+), in date order: (.+)$")]
    public void ThenExactlyInDateOrder(string count, string attempt, string list)
    {
        var specs = Results(list).Select(spec => spec with { Attempt = Int(attempt) }).ToList();
        Assert.Equal(Count(count), specs.Count);
        F014Checks.ExactlyInOrder(Evaluations(), specs, GoalOf);
    }

    [Then(@"^exactly (\w+) commitments are returned, in date order: (.+)$")]
    public void ThenExactlyCommitmentsInDateOrder(string count, string list)
    {
        var specs = Results(list).Select(spec => spec with { IsPeriod = false }).ToList();
        Assert.Equal(Count(count), specs.Count);
        F014Checks.ExactlyInOrder(Evaluations(), specs, GoalOf);
    }

    [Then(@"^exactly these results are returned, all of attempt (\d+): (.+)$")]
    public void ThenExactlyTheseOfAttempt(string attempt, string list)
    {
        var specs = Results(list).Select(spec => spec with { Attempt = Int(attempt) }).ToList();
        F014Checks.ExactlyInAnyOrder(Evaluations(), specs, GoalOf);
    }

    [Then(@"^exactly these (\w+) results are returned, in any order: (.+)$")]
    public void ThenExactlyTheseInAnyOrder(string count, string list)
    {
        var specs = Results(list);
        Assert.Equal(Count(count), specs.Count);
        F014Checks.ExactlyInAnyOrder(Evaluations(), specs, GoalOf);
    }

    [Then(@"^exactly the results (.+) are returned$")]
    public void ThenExactlyTheResults(string list)
    {
        var filter = context.LastFilter;
        var specs = Results(list).Select(spec => spec with { State = spec.State ?? filter }).ToList();
        F014Checks.ExactlyInAnyOrder(Evaluations(), specs, GoalOf);
    }

    // Each step form has its own binding: Reqnroll passes no argument for an optional capture group that does not match.
    // The lookahead keeps the plain form from also matching the form with the names.
    [Then(@"^the results are (?!.*, each with its goal's own name and habit name$)(.+)$")]
    public void ThenTheResultsAre(string list) =>
        F014Checks.ExactlyInAnyOrder(Evaluations(), Results(list), GoalOf);

    [Then(@"^the results are (.+), each with its goal's own name and habit name$")]
    public void ThenTheResultsAreWithNames(string list)
    {
        var results = Evaluations();
        F014Checks.ExactlyInAnyOrder(results, Results(list), GoalOf);
        foreach (var result in results)
        {
            var goal = context.Goals.Values.Single(candidate => candidate.Id == result.GoalId);
            Assert.Equal(goal.OwnName, result.OwnGoalName);
            Assert.Equal(goal.HabitName, result.HabitName);
        }
    }

    [Then(@"^exactly the results dated (.+) are returned, each with the state (\w+)$")]
    public void ThenDatedWithState(string dates, string state)
    {
        var results = Evaluations();
        Assert.Equal(DatesOrNone(dates).OrderBy(date => date).ToList(), results.Select(result => result.FirstDate).OrderBy(date => date).ToList());
        Assert.All(results, result => Assert.Equal(StateOf(state), result.State));
    }

    [Then(@"^exactly the results dated (.+) are returned, each identifying attempt (\d+)$")]
    public void ThenDatedWithAttempt(string dates, string attempt)
    {
        var results = Evaluations();
        Assert.Equal(DatesOrNone(dates).OrderBy(date => date).ToList(), results.Select(result => result.FirstDate).OrderBy(date => date).ToList());
        Assert.All(results, result => Assert.Equal(Int(attempt), result.AttemptNumber));
    }

    [Then(@"^the commitment on (" + D + ") (?:has the state|is) (" + States + ")$")]
    public void ThenCommitmentState(string date, string state)
    {
        var result = Assert.Single(Evaluations(), candidate => candidate.FirstDate == Date(date));
        Assert.Equal(McpEvaluationKind.Commitment, result.Kind);
        Assert.Equal(StateOf(state), result.State);
    }

    [Then(@"^exactly one result is returned: the period from (" + D + ") to (" + D + "), with a progress of (\\d+) against a target of (\\d+) and the state (\\w+)$")]
    public void ThenOnePeriod(string first, string last, string value, string target, string state)
    {
        var result = Assert.Single(Evaluations());
        Assert.Equal(McpEvaluationKind.EvaluationPeriod, result.Kind);
        Assert.Equal(Date(first), result.FirstDate);
        Assert.Equal(Date(last), result.LastDate);
        Assert.Equal(Int(value), result.Progress.Value);
        Assert.Equal(Int(target), result.Progress.Of);
        Assert.Equal(StateOf(state), result.State);
    }

    [Then(@"^no result is returned for (.+)$")]
    public void ThenNoResultFor(string text)
    {
        var results = Evaluations();
        var parts = Regex.Matches(text, "\"([^\"]+)\"(?: from (" + D + ") to (" + D + ")| on (" + D + "))?").ToList();
        RequireOnlySeparators(Regex.Replace(text, "\"([^\"]+)\"(?: from (" + D + ") to (" + D + ")| on (" + D + "))?|\\bfor\\b", string.Empty), text);
        Assert.NotEmpty(parts);
        foreach (var part in parts)
        {
            var goal = arrange.GoalNamed(context.WhenActor, part.Groups[1].Value);
            DateOnly? from = part.Groups[2].Success ? Date(part.Groups[2].Value) : part.Groups[4].Success ? Date(part.Groups[4].Value) : null;
            DateOnly? through = part.Groups[3].Success ? Date(part.Groups[3].Value) : from;
            Assert.DoesNotContain(results, result => result.GoalId == goal.Id
                && (from is null || (result.FirstDate <= through && result.LastDate >= from)));
        }
    }

    // ------------------------------------------------------------ free text (FR-023)

    [Then(@"^none of the following reads contains any of the texts (.+): (.+)$")]
    public async Task ThenNoFreeText(string texts, string list)
    {
        var forbidden = Quoted(texts);
        Assert.NotEmpty(forbidden);
        var actor = context.WhenActor ?? throw new InvalidOperationException("The item's When step has no actor.");
        var user = arrange.Account(actor).ActingUser;
        var at = context.WhenTime ?? throw new InvalidOperationException("The item's When step has not run.");
        foreach (var phrase in list.Split("; ", StringSplitOptions.TrimEntries))
        {
            var read = await reads.ReadAsync(actor, user, phrase, at);
            Assert.True(read.Outcome == McpReadOutcome.Found, $"{phrase} gave {read.Outcome}: \"{read.Message}\".");
            Assert.NotNull(read.Value);
            F014Checks.ContainsNone(read.Value, phrase, forbidden);
        }
    }

    [Then(@"^no part of the result contains the text (.+)$")]
    public void ThenNoPartContains(string texts)
    {
        var read = Read();
        Assert.True(read.Outcome == McpReadOutcome.Found, $"The read gave {read.Outcome}: \"{read.Message}\".");
        var forbidden = Quoted(texts);
        Assert.NotEmpty(forbidden);
        F014Checks.ContainsNone(read.Value, "The result", forbidden);
        F014Checks.ContainsNone(read.Message, "The result's message", forbidden);
    }

    [Then(@"^it still returns the note ""([^""]*)"" on (" + D + @") and the excusal reason ""([^""]*)"" on (" + D + ")$")]
    public void ThenWebHistoryKeepsNotes(string note, string noteDate, string reason, string reasonDate)
    {
        var history = context.WebHistory ?? throw new InvalidOperationException("The existing web history was not read.");
        Assert.True(history.Outcome == HistoryOutcome.Found, $"The web history gave {history.Outcome}: \"{history.Message}\".");
        var entries = history.History!.Entries;
        Assert.Equal(note, Assert.Single(entries, entry => entry.FirstDate == Date(noteDate)).Note);
        Assert.Equal(reason, Assert.Single(entries, entry => entry.FirstDate == Date(reasonDate)).ExcusalReason);
    }

    [Then(@"^the existing pause list of ""([^""]+)"" still returns the reason ""([^""]*)""$")]
    public async Task ThenPauseListKeepsReason(string name, string reason)
    {
        var goal = arrange.GoalNamed(context.WhenActor, name);
        var pauses = await driver.GetPausesAsync(arrange.Account(goal.Owner).ActingUser, goal.Id);
        Assert.True(pauses.Outcome == PausesOutcome.Found, $"The pause list gave {pauses.Outcome}: \"{pauses.Message}\".");
        Assert.Contains(pauses.Pauses, pause => pause.Reason == reason);
    }

    // ------------------------------------------------------------ attempts, goal history and reports (FR-013, FR-017, FR-018)

    [Then(@"^attempt (\d+) is returned with the start date (" + D + "), the last date (" + D + "), the ending date (" + D + "), the outcome (" + Outcomes + ") and consistency (" + C + ")$")]
    public void ThenEndedAttempt(string number, string start, string last, string ending, string outcome, string consistency)
    {
        var attempt = Assert.Single(Attempts(), candidate => candidate.AttemptNumber == Int(number));
        Assert.Equal(Date(start), attempt.StartDate);
        Assert.Equal(Date(last), attempt.LastDate);
        Assert.Equal(Date(ending), attempt.EndingDate);
        Assert.Equal(OutcomeOf(outcome), attempt.Outcome);
        F014Checks.Consistency(attempt.Figures.Consistency, Consistency(consistency), $"Attempt {number}");
    }

    [Then(@"^attempt (\d+) is returned as the current attempt with the start date (" + D + ") and consistency (" + C + ")$")]
    public void ThenCurrentAttempt(string number, string start, string consistency)
    {
        var attempt = Assert.Single(Attempts(), candidate => candidate.AttemptNumber == Int(number));
        Assert.True(attempt.IsLatest, $"Attempt {number} is not the latest attempt.");
        Assert.Null(attempt.EndingDate);
        Assert.Null(attempt.Outcome);
        Assert.Equal(Date(start), attempt.StartDate);
        F014Checks.Consistency(attempt.Figures.Consistency, Consistency(consistency), $"Attempt {number}");
    }

    [Then(@"^exactly three ended attempts are returned, in this order \(the latest ending date first, then by name, then by attempt number, as in F009\):$")]
    public void ThenGoalHistory(Table table)
    {
        var entries = GoalHistory();
        var rows = table.Rows.Select(row => row["ended attempt"]).ToList();
        Assert.Equal(3, rows.Count);
        Assert.Equal(rows.Count, entries.Count);
        for (var index = 0; index < rows.Count; index++)
        {
            var match = Regex.Match(rows[index], "^\"([^\"]+)\" attempt (\\d+), ending date (" + D + "), outcome (" + Outcomes + "), consistency (" + C + ")$");
            if (!match.Success)
            {
                throw new InvalidOperationException($"Cannot read \"{rows[index]}\".");
            }

            var entry = entries[index];
            var goal = arrange.GoalNamed(context.WhenActor, match.Groups[1].Value);
            Assert.True(entry.GoalId == goal.Id, $"Entry {index + 1} is \"{entry.OwnGoalName ?? entry.HabitName}\", expected {rows[index]}.");
            Assert.Equal(Int(match.Groups[2].Value), entry.AttemptNumber);
            Assert.Equal(Date(match.Groups[3].Value), entry.EndingDate);
            Assert.Equal(OutcomeOf(match.Groups[4].Value), entry.Outcome);
            F014Checks.Consistency(entry.Figures.Consistency, Consistency(match.Groups[5].Value), rows[index]);
        }
    }

    [Then(@"^""([^""]+)"" and ""([^""]+)"" attempt (\d+) are not returned$")]
    public void ThenNotInGoalHistory(string goalName, string otherName, string attempt)
    {
        var entries = GoalHistory();
        var goal = arrange.GoalNamed(context.WhenActor, goalName);
        var other = arrange.GoalNamed(context.WhenActor, otherName);
        Assert.DoesNotContain(entries, entry => entry.GoalId == goal.Id);
        Assert.DoesNotContain(entries, entry => entry.GoalId == other.Id && entry.AttemptNumber == Int(attempt));
    }

    [Then(@"^it has consistency (" + C + "), a current streak of (\\d+) (\\w+) and a longest streak of (\\d+) (\\w+)$")]
    public void ThenReportFigures(string consistency, string current, string currentUnit, string longest, string longestUnit) =>
        Figures(Report().Figures, consistency, current, currentUnit, longest, longestUnit, "The report");

    [Then(@"^it covers attempt (\d+) only, with consistency (" + C + "), a current streak of (\\d+) (\\w+) and a longest streak of (\\d+) (\\w+)$")]
    public void ThenReportOfAttempt(string attempt, string consistency, string current, string currentUnit, string longest, string longestUnit)
    {
        var report = Report();
        Assert.Equal(Int(attempt), report.AttemptNumber);
        Figures(report.Figures, consistency, current, currentUnit, longest, longestUnit, "The report");
    }

    // ------------------------------------------------------------ range consistency (FR-017)

    [Then(@"^the range consistency is (" + C + ")$")]
    public void ThenRangeConsistencyIs(string consistency)
    {
        var result = context.RangeConsistency ?? throw new InvalidOperationException("No range consistency was read.");
        Assert.True(result.Outcome == McpReadOutcome.Found, $"The range consistency gave {result.Outcome}: \"{result.Message}\".");
        F014Checks.Consistency(result.Value!.Consistency, Consistency(consistency), "The range consistency");
    }

    [Then(@"^the range consistency of ""([^""]+)"" from (" + D + ") to (" + D + ") is (" + C + ")$")]
    public async Task ThenRangeConsistencyOf(string name, string from, string through, string consistency)
    {
        var actor = context.WhenActor ?? throw new InvalidOperationException("The item's When step has no actor.");
        var at = context.WhenTime ?? throw new InvalidOperationException("The item's When step has not run.");
        var read = await reads.ReadAsync(actor, arrange.Account(actor).ActingUser, $"the range consistency of \"{name}\" from {from} to {through}", at);
        Assert.True(read.Outcome == McpReadOutcome.Found, $"The range consistency gave {read.Outcome}: \"{read.Message}\".");
        F014Checks.Consistency(Assert.IsType<McpRangeConsistency>(read.Value).Consistency, Consistency(consistency), "The range consistency");
    }

    // ------------------------------------------------------------ helpers

    private F014Read Read() => context.Read ?? throw new InvalidOperationException("No personal read ran.");

    private IReadOnlyList<McpEvaluationResult> Evaluations()
    {
        var result = context.Evaluations ?? throw new InvalidOperationException("No results read ran.");
        Assert.True(result.Outcome == McpReadOutcome.Found, $"The results read gave {result.Outcome}: \"{result.Message}\".");
        return result.Value ?? throw new Xunit.Sdk.XunitException("The results read gave no results.");
    }

    private T FoundValue<T>()
        where T : class
    {
        var read = Read();
        Assert.True(read.Outcome == McpReadOutcome.Found, $"The read gave {read.Outcome}: \"{read.Message}\".");
        return Assert.IsAssignableFrom<T>(read.Value);
    }

    private IReadOnlyList<McpCurrentGoal> CurrentGoals() => FoundValue<IReadOnlyList<McpCurrentGoal>>();

    private IReadOnlyList<McpGoalAttempt> Attempts() => FoundValue<IReadOnlyList<McpGoalAttempt>>();

    private IReadOnlyList<McpEndedAttempt> GoalHistory() => FoundValue<IReadOnlyList<McpEndedAttempt>>();

    private McpPersonalReport Report() => FoundValue<McpPersonalReport>();

    private McpCurrentGoal CurrentGoal(string name)
    {
        var id = arrange.GoalNamed(context.WhenActor, name).Id;
        return Assert.Single(CurrentGoals(), goal => goal.GoalId == id);
    }

    private F014Goal? GoalOf(ResultSpec spec) => spec.Goal is null ? null : arrange.GoalNamed(context.WhenActor, spec.Goal);

    private static void Figures(
        McpFigures figures, string consistency, string current, string currentUnit, string longest, string longestUnit, string label)
    {
        F014Checks.Consistency(figures.Consistency, Consistency(consistency), label);
        Assert.Equal(Int(current), figures.Streaks.Current);
        Assert.Equal(Int(longest), figures.Streaks.Longest);
        Assert.Equal(StreakUnitOf(currentUnit), figures.Streaks.Unit);
        Assert.Equal(StreakUnitOf(longestUnit), figures.Streaks.Unit);
    }

    private static StreakUnit StreakUnitOf(string unit) => unit switch
    {
        "commitment" or "commitments" => StreakUnit.Commitments,
        "day" or "days" => StreakUnit.Days,
        "week" or "weeks" => StreakUnit.Weeks,
        _ => throw new InvalidOperationException($"\"{unit}\" is not a streak unit."),
    };

    private static int Count(string word) => word switch
    {
        "one" => 1,
        "two" => 2,
        "three" => 3,
        "four" => 4,
        "five" => 5,
        "six" => 6,
        _ => Int(word),
    };
}
