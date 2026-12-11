using System.Globalization;
using System.Text.RegularExpressions;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using GoalOutcome = HT.Domain.Goals.Outcome;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>Reads the phrases of the F014 Gherkin as acceptance.md's conventions define them.</summary>
public static class F014Text
{
    public const string RegisteredUserPassword = "walking42";
    public const string AdministratorPassword = "admin2026";
    public const string DefaultIcon = "book-open";
    public const string DeactivationReason = "Misuse";
    public const string AnonymousVisitor = "an anonymous visitor";

    /// <summary>A date as the Gherkin writes it.</summary>
    public const string D = @"\d{4}-\d{2}-\d{2}";

    /// <summary>An instant as the Gherkin writes it (UTC).</summary>
    public const string T = @"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z";

    public const string States = "Upcoming|Due|Pending|Met|Failed|Missed|Excused|Paused";

    public const string Outcomes = "Achieved|Abandoned|No longer relevant";

    public const string DayName = "(?:Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday)";

    /// <summary>A list of dates "D", "D and D", "D, D and D".</summary>
    public const string DateList = D + "(?:(?:, and |, | and | or |, or )" + D + ")*";

    /// <summary>The default instant of a When step (acceptance.md, "Time").</summary>
    public static readonly DateTimeOffset DefaultWhen = new(2026, 3, 11, 12, 0, 0, TimeSpan.Zero);

    public static DateOnly Date(string text) =>
        DateOnly.ParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateTimeOffset Instant(string text) =>
        DateTimeOffset.Parse(
            text.Trim().Trim('`'),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static int Int(string text) => int.Parse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture);

    public static List<DateOnly> Dates(string text) => Regex.Matches(text, D).Select(match => Date(match.Value)).ToList();

    public static List<DateOnly> Range(DateOnly first, DateOnly last)
    {
        var dates = new List<DateOnly>();
        for (var date = first; date <= last; date = date.AddDays(1))
        {
            dates.Add(date);
        }

        return dates;
    }

    /// <summary>An instant on a date at a time of day (UTC).</summary>
    public static DateTimeOffset On(DateOnly date, int hour, int minute = 0) =>
        new(date.Year, date.Month, date.Day, hour, minute, 0, TimeSpan.Zero);

    public static EvaluationState StateOf(string text) => Enum.Parse<EvaluationState>(text.Trim());

    public static GoalOutcome OutcomeOf(string text) => text.Trim() switch
    {
        "Achieved" => GoalOutcome.Achieved,
        "Abandoned" => GoalOutcome.Abandoned,
        "No longer relevant" => GoalOutcome.NoLongerRelevant,
        var other => throw new InvalidOperationException($"\"{other}\" is not an outcome."),
    };

    public static List<DayOfWeek> Days(string text) =>
        Regex.Matches(text, DayName).Select(match => Enum.Parse<DayOfWeek>(match.Value)).ToList();

    /// <summary>The quoted texts in a text, in order.</summary>
    public static List<string> Quoted(string text) =>
        Regex.Matches(text, "\"([^\"]*)\"").Select(match => match.Groups[1].Value).ToList();

    /// <summary>"`x`" → x.</summary>
    public static string Short(string token)
    {
        var match = Regex.Match(token.Trim(), "^`([^`]+)`$");
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException($"\"{token}\" names no account.");
    }

    // ------------------------------------------------------------ consistency figures

    /// <summary>A consistency as an item writes it: "66% (2 of 3)" or "N/A".</summary>
    public sealed record ConsistencySpec(string Text, int? Percent, int Met, int Final);

    public static bool TryConsistency(string text, out ConsistencySpec spec)
    {
        var trimmed = text.Trim();
        if (trimmed is "N/A" or "N/A, not 0%")
        {
            spec = new ConsistencySpec(trimmed, null, 0, 0);
            return true;
        }

        var match = Regex.Match(trimmed, @"^(\d+)% \((\d+) of (\d+)\)$");
        if (match.Success)
        {
            spec = new ConsistencySpec(trimmed, Int(match.Groups[1].Value), Int(match.Groups[2].Value), Int(match.Groups[3].Value));
            return true;
        }

        spec = null!;
        return false;
    }

    public static ConsistencySpec Consistency(string text) =>
        TryConsistency(text, out var spec) ? spec : throw new InvalidOperationException($"\"{text}\" is not a consistency.");

    // ------------------------------------------------------------ goal settings

    /// <summary>The settings a goal phrase gives (always Build in this feature).</summary>
    public sealed record SettingsSpec(
        BuildOrReduce BuildOrReduce,
        Measurement Measurement,
        int? Amount,
        string? CountUnit,
        DurationUnit? DurationUnit,
        ScheduleKind ScheduleKind,
        IReadOnlyList<DayOfWeek> Days,
        int? Times,
        SchedulePeriod? Period)
    {
        public GoalTargetFields ToFields() => new()
        {
            BuildOrReduce = BuildOrReduce,
            Measurement = Measurement,
            Amount = Amount,
            CountUnit = CountUnit,
            DurationUnit = DurationUnit,
            ScheduleKind = ScheduleKind,
            Days = ScheduleKind == ScheduleKind.FixedDays ? Days.ToHashSet() : null,
            Times = Times,
            Period = Period,
        };
    }

    private static readonly Regex SettingsPattern = new(
        "^(?:(?<bor>Build), )?" +
        "(?:(?<yn>yes/no)|count (?<camount>\\d+) (?<cunit>[^,]+)|(?<dur>duration)), " +
        "(?:commitment-based (?:(?<every>every day)|on (?<days>" + DayName + "(?:(?:, | and )" + DayName + ")*))" +
        "(?: with a target of (?<dmin>\\d+) minutes)?" +
        "|period-based (?<times>\\d+) times per (?<period>week|day)(?: \\(Monday-to-Sunday weeks\\))?)",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Reads the settings at the start of a goal phrase ("Build, yes/no, commitment-based on Monday, …") and returns
    /// the rest of the phrase. Without "Build, yes/no" the defaults of the item (a table header) apply.
    /// </summary>
    public static (SettingsSpec Settings, string Remainder) Settings(string text, bool defaultBuildYesNo = false)
    {
        var phrase = text.Trim();
        if (defaultBuildYesNo && phrase.StartsWith("commitment-based", StringComparison.Ordinal))
        {
            phrase = "Build, yes/no, " + phrase;
        }

        var match = SettingsPattern.Match(phrase);
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the goal settings \"{text}\".");
        }

        Measurement measurement;
        int? amount = null;
        string? countUnit = null;
        DurationUnit? durationUnit = null;
        if (match.Groups["yn"].Success)
        {
            measurement = Measurement.YesNo;
        }
        else if (match.Groups["camount"].Success)
        {
            measurement = Measurement.Count;
            amount = Int(match.Groups["camount"].Value);
            countUnit = match.Groups["cunit"].Value.Trim();
        }
        else
        {
            measurement = Measurement.Duration;
            if (!match.Groups["dmin"].Success)
            {
                throw new InvalidOperationException($"\"{text}\" gives a duration goal without its target.");
            }

            amount = Int(match.Groups["dmin"].Value);
            durationUnit = DurationUnit.Minutes;
        }

        ScheduleKind kind;
        IReadOnlyList<DayOfWeek> days = [];
        int? times = null;
        SchedulePeriod? period = null;
        if (match.Groups["every"].Success)
        {
            kind = ScheduleKind.FixedDays;
            days = Enum.GetValues<DayOfWeek>();
        }
        else if (match.Groups["days"].Success)
        {
            kind = ScheduleKind.FixedDays;
            days = Days(match.Groups["days"].Value);
        }
        else
        {
            kind = ScheduleKind.Times;
            times = Int(match.Groups["times"].Value);
            period = match.Groups["period"].Value == "week" ? SchedulePeriod.Week : SchedulePeriod.Day;
        }

        var settings = new SettingsSpec(BuildOrReduce.Build, measurement, amount, countUnit, durationUnit, kind, days, times, period);
        return (settings, phrase[(match.Index + match.Length)..]);
    }

    // ------------------------------------------------------------ result lists

    /// <summary>
    /// One result as an item writes it. Every part is optional except the date or period: the goal (by its quoted
    /// name), the attempt, the state, "(done)" or "(no record)", a recorded amount ("with 25", "with 12 laps"), a
    /// progress ("with a progress of 1 against 3") or a target ("with the target 20").
    /// </summary>
    public sealed record ResultSpec(
        string Text,
        string? Goal,
        bool? IsPeriod,
        DateOnly First,
        DateOnly Last,
        int? Attempt,
        EvaluationState? State,
        bool Done,
        bool NoRecord,
        int? Amount,
        string? AmountUnit,
        int? ProgressValue,
        int? ProgressOf,
        int? Target)
    {
        /// <summary>Only a date (a state given later in the list applies to it).</summary>
        public bool IsBareDate => Goal is null && Attempt is null && State is null && !Done && !NoRecord
            && Amount is null && ProgressValue is null && Target is null;
    }

    private static readonly Regex ResultPattern = new(
        "^(?:\"(?<goal>[^\"]+)\" )?" +
        "(?:the commitment on (?<c>" + D + ")|the evaluation period (?<p1>" + D + ") to (?<p2>" + D + ")|(?<d>" + D + "))" +
        "(?: attempt (?<att>\\d+))?" +
        "(?: (?<state>" + States + "))?" +
        "(?: \\((?<mark>done|no record)\\))?" +
        "(?: with (?:a progress of (?<pv>\\d+) against (?<po>\\d+)|the target (?<target>\\d+)|(?<amount>\\d+)(?: (?<unit>[A-Za-z-]+))?))?$",
        RegexOptions.CultureInvariant);

    private static readonly Regex ResultSeparator = new(
        "(?:; and |; |, and |, | and )(?=\"|\\d{4}-\\d{2}-\\d{2}|the commitment|the evaluation period)",
        RegexOptions.CultureInvariant);

    public static ResultSpec Result(string text)
    {
        var trimmed = text.Trim();
        var match = ResultPattern.Match(trimmed);
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the result \"{text}\".");
        }

        bool? isPeriod = match.Groups["c"].Success ? false : match.Groups["p1"].Success ? true : null;
        var first = Date(match.Groups["c"].Success ? match.Groups["c"].Value : match.Groups["p1"].Success ? match.Groups["p1"].Value : match.Groups["d"].Value);
        var last = match.Groups["p2"].Success ? Date(match.Groups["p2"].Value) : first;
        return new ResultSpec(
            trimmed,
            match.Groups["goal"].Success ? match.Groups["goal"].Value : null,
            isPeriod,
            first,
            last,
            match.Groups["att"].Success ? Int(match.Groups["att"].Value) : null,
            match.Groups["state"].Success ? StateOf(match.Groups["state"].Value) : null,
            match.Groups["mark"].Value == "done",
            match.Groups["mark"].Value == "no record",
            match.Groups["amount"].Success ? Int(match.Groups["amount"].Value) : null,
            match.Groups["unit"].Success ? match.Groups["unit"].Value : null,
            match.Groups["pv"].Success ? Int(match.Groups["pv"].Value) : null,
            match.Groups["po"].Success ? Int(match.Groups["po"].Value) : null,
            match.Groups["target"].Success ? Int(match.Groups["target"].Value) : null);
    }

    /// <summary>
    /// A list of results in the order written. "none (a successful empty result)" is the empty list. Bare dates take
    /// the state of the next result that gives one ("2026-03-09, 2026-03-11 and 2026-03-13 Paused").
    /// </summary>
    public static List<ResultSpec> Results(string text)
    {
        var trimmed = text.Trim();
        if (trimmed == "none (a successful empty result)")
        {
            return [];
        }

        var specs = ResultSeparator.Split(trimmed).Select(Result).ToList();
        for (var index = specs.Count - 1; index >= 0; index--)
        {
            if (specs[index].IsBareDate)
            {
                var next = specs.Skip(index + 1).FirstOrDefault(spec => spec.State is not null)
                    ?? throw new InvalidOperationException($"The date {specs[index].Text} in \"{text}\" has no state.");
                specs[index] = specs[index] with { State = next.State };
            }
        }

        return specs;
    }

    /// <summary>"D, D and D" or "none (a successful empty result)".</summary>
    public static List<DateOnly> DatesOrNone(string text) =>
        text.Trim() == "none (a successful empty result)" ? [] : Dates(text);

    /// <summary>Fails when a phrase has more than the parts read from it (only list separators may remain).</summary>
    public static void RequireOnlySeparators(string rest, string text)
    {
        var leftover = Regex.Replace(rest, "(?:,|;|\\band\\b|\\bor\\b|\\s)+", string.Empty);
        if (leftover.Length > 0)
        {
            throw new InvalidOperationException($"Cannot read \"{leftover}\" in \"{text}\".");
        }
    }
}
