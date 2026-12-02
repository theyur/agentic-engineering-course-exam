using System.Globalization;
using System.Text.RegularExpressions;
using HT.Domain.Community;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.AcceptanceTests.Support.F010;

/// <summary>Reads the phrases of the F010 Gherkin as acceptance.md's conventions define them.</summary>
public static class F010Text
{
    public const string AdministratorPassword = "admin2026";
    public const string RegisteredUserPassword = "walking42";
    public const string DemoPassword = "example2026";
    public const string DefaultIcon = "book-open";
    public const string AnonymousVisitor = "the anonymous visitor";
    public const string ItemAdministrator = "the item's administrator";

    /// <summary>acceptance.md, "Goals and records": "and Yes on D1 to D2" records at this time.</summary>
    public static readonly DateTimeOffset DefaultRecordTime = new(2026, 11, 28, 9, 0, 0, TimeSpan.Zero);

    /// <summary>A date as the Gherkin writes it.</summary>
    public const string D = @"\d{4}-\d{2}-\d{2}";

    /// <summary>An instant as the Gherkin writes it (UTC).</summary>
    public const string T = @"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z";

    /// <summary>The acting user of a step: "`x`", "the anonymous visitor" or "the item's administrator".</summary>
    public const string Actor = "`[^`]+`|the anonymous visitor|the item's administrator";

    public const string Insufficient = "Insufficient community data";

    // ------------------------------------------------------------ simple values

    public static DateOnly Date(string text) =>
        DateOnly.ParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateTimeOffset Instant(string text) =>
        DateTimeOffset.Parse(
            text.Trim().Trim('`'),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    /// <summary>"D at 08:00 UTC": the default creation time of a goal started D.</summary>
    public static DateTimeOffset At0800(DateOnly date) => new(date.ToDateTime(new TimeOnly(8, 0)), TimeSpan.Zero);

    public static int Int(string text) => int.Parse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture);

    public static List<DateOnly> Range(DateOnly first, DateOnly last)
    {
        var dates = new List<DateOnly>();
        for (var date = first; date <= last; date = date.AddDays(1))
        {
            dates.Add(date);
        }

        return dates;
    }

    /// <summary>"D1 to D2" (every date of the range), or a list "D", "D and D", "D, D and D".</summary>
    public static List<DateOnly> DatesOf(string text)
    {
        var range = Regex.Match(text.Trim(), "^(" + D + ") to (" + D + ")$");
        if (range.Success)
        {
            return Range(Date(range.Groups[1].Value), Date(range.Groups[2].Value));
        }

        var dates = Regex.Matches(text, D).Select(match => Date(match.Value)).ToList();
        RequireOnlySeparators(Regex.Replace(text, D, string.Empty), text);
        return dates.Count > 0 ? dates : throw new InvalidOperationException($"\"{text}\" names no date.");
    }

    /// <summary>The quoted texts in a text, in order.</summary>
    public static List<string> Quoted(string text) =>
        Regex.Matches(text, "\"([^\"]*)\"").Select(match => match.Groups[1].Value).ToList();

    /// <summary>The backticked names in a text, in order.</summary>
    public static List<string> Backticked(string text) =>
        Regex.Matches(text, "`([^`]+)`").Select(match => match.Groups[1].Value).ToList();

    /// <summary>
    /// A list of demo emails: "`a`, `b` and `c`", or the range "`demo8@example.com` to `demo15@example.com`" (each demo
    /// email from the first number to the last).
    /// </summary>
    public static List<string> Emails(string text)
    {
        var range = Regex.Match(text.Trim(), @"^`demo(\d+)@example\.com` to `demo(\d+)@example\.com`$");
        if (range.Success)
        {
            var first = Int(range.Groups[1].Value);
            var last = Int(range.Groups[2].Value);
            return Enumerable.Range(first, last - first + 1).Select(number => $"demo{number}@example.com").ToList();
        }

        var emails = Backticked(text);
        RequireOnlySeparators(Regex.Replace(text, "`[^`]+`", string.Empty), text);
        return emails.Count > 0 ? emails : throw new InvalidOperationException($"\"{text}\" names no email.");
    }

    /// <summary>Fails when a phrase has more than the parts read from it (only list separators may remain).</summary>
    public static void RequireOnlySeparators(string rest, string text)
    {
        var leftover = Regex.Replace(rest, "(?:,|;|\\band\\b|\\s)+", string.Empty);
        if (leftover.Length > 0)
        {
            throw new InvalidOperationException($"Cannot read \"{leftover}\" in \"{text}\".");
        }
    }

    // ------------------------------------------------------------ bands

    /// <summary>The band a Gherkin band label names (spec, "Band limits").</summary>
    public static ConsistencyBand BandOf(string label) => label switch
    {
        "90%+" => ConsistencyBand.NinetyPlus,
        "70%+" => ConsistencyBand.SeventyPlus,
        "50%+" => ConsistencyBand.FiftyPlus,
        "Below 50%" => ConsistencyBand.BelowFifty,
        _ => throw new InvalidOperationException($"\"{label}\" is not a band."),
    };

    /// <summary>"90%+: 1, 70%+: 2, 50%+: 2, Below 50%: 2": the four counts in band order.</summary>
    public static List<(string Label, int Count)> SummaryOf(string text)
    {
        var pattern = new Regex(@"(90%\+|70%\+|50%\+|Below 50%): (\d+)", RegexOptions.CultureInvariant);
        var counts = pattern.Matches(text).Select(match => (match.Groups[1].Value, Int(match.Groups[2].Value))).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return counts.Count == 4 ? counts : throw new InvalidOperationException($"\"{text}\" does not give four counts.");
    }

    /// <summary>
    /// "\"90%+\" listing exactly \"A\", \"B\"; \"70%+\" exactly \"C\"; …": each band and the names it lists exactly, in
    /// that order.
    /// </summary>
    public static List<(string Label, List<string> Names)> ExactBandsOf(string text)
    {
        var bands = new List<(string, List<string>)>();
        foreach (var part in text.Split("; ", StringSplitOptions.TrimEntries))
        {
            var match = Regex.Match(part, "^\"([^\"]+)\" (?:listing )?exactly (.+)$");
            if (!match.Success)
            {
                throw new InvalidOperationException($"Cannot read the band \"{part}\" of \"{text}\".");
            }

            var names = Quoted(match.Groups[2].Value);
            RequireOnlySeparators(Regex.Replace(match.Groups[2].Value, "\"[^\"]*\"", string.Empty), part);
            bands.Add((match.Groups[1].Value, names));
        }

        return bands;
    }

    /// <summary>"\"A\" and \"B\" in \"90%+\", \"C\" in \"70%+\" and \"D\" in \"Below 50%\"": each name and its band.</summary>
    public static List<(string Name, string Label)> PlacementsOf(string text)
    {
        var pattern = new Regex("(?<names>\"[^\"]+\"(?:(?:, | and )\"[^\"]+\")*) in \"(?<band>[^\"]+)\"", RegexOptions.CultureInvariant);
        var placements = pattern.Matches(text)
            .SelectMany(match => Quoted(match.Groups["names"].Value).Select(name => (name, match.Groups["band"].Value)))
            .ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return placements.Count > 0 ? placements : throw new InvalidOperationException($"\"{text}\" names no placement.");
    }

    // ------------------------------------------------------------ participation

    /// <summary>
    /// A participation as acceptance.md writes it: "taking part" or "not taking part"; the public display name N or "no
    /// public display name"; then, while taking part, "the band now B" or a text.
    /// </summary>
    public sealed record ParticipationSpec(string Text, bool TakesPart, bool NameWritten, string? Name, string? BandNow, string? BandText);

    private static readonly Regex ParticipationPattern = new(
        "^\"(?<part>taking part|not taking part)\"" +
        "(?:(?<noname> and no public display name)" +
        "|(?: and|,) the public display name \"(?<name>[^\"]*)\"(?: and (?:the band now \"(?<band>[^\"]+)\"|\"(?<text>[^\"]+)\"))?)$",
        RegexOptions.CultureInvariant);

    public static ParticipationSpec Participation(string text)
    {
        var match = ParticipationPattern.Match(text.Trim());
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the participation \"{text}\".");
        }

        return new ParticipationSpec(
            text.Trim(),
            match.Groups["part"].Value == "taking part",
            true,
            match.Groups["noname"].Success ? null : match.Groups["name"].Value,
            match.Groups["band"].Success ? match.Groups["band"].Value : null,
            match.Groups["text"].Success ? match.Groups["text"].Value : null);
    }

    // ------------------------------------------------------------ goals

    public enum GoalKind
    {
        Daily,
        Weekly,
        FixedDays,
    }

    /// <summary>
    /// A goal as a Given step writes it: "a daily goal (on `H` | on the custom habit `C`) started D(, created at T)( and
    /// Yes on … | with no record | and no record)".
    /// </summary>
    public sealed record GoalSpec(
        string Text,
        GoalKind Kind,
        string? Habit,
        bool Custom,
        DateOnly Start,
        DateTimeOffset? CreatedAt,
        IReadOnlyList<DateOnly> YesDates)
    {
        /// <summary>When the goal is created: at the time given, or at D at 08:00 UTC.</summary>
        public DateTimeOffset Creation => CreatedAt ?? At0800(Start);
    }

    private static readonly Regex GoalPattern = new(
        "^a (?:second )?(?<kind>daily|weekly|fixed-days) goal" +
        "(?: on (?<custom>the custom habit )?`(?<habit>[^`]+)`)?" +
        " started (?<start>" + D + ")" +
        "(?:, created at (?<created>" + T + "))?" +
        "(?: (?:and|with) (?:(?<none>no record)|Yes on (?<yes>.+)))?$",
        RegexOptions.CultureInvariant);

    public static GoalSpec Goal(string text)
    {
        var match = GoalPattern.Match(text.Trim());
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the goal \"{text}\".");
        }

        var kind = match.Groups["kind"].Value switch
        {
            "daily" => GoalKind.Daily,
            "weekly" => GoalKind.Weekly,
            _ => GoalKind.FixedDays,
        };
        return new GoalSpec(
            text.Trim(),
            kind,
            match.Groups["habit"].Success ? match.Groups["habit"].Value : null,
            match.Groups["custom"].Success,
            Date(match.Groups["start"].Value),
            match.Groups["created"].Success ? Instant(match.Groups["created"].Value) : null,
            match.Groups["yes"].Success ? DatesOf(match.Groups["yes"].Value) : []);
    }

    /// <summary>Build, yes/no, 1 time per day (daily), 1 time per week (weekly), or fixed days on all seven days.</summary>
    public static GoalTargetFields Target(GoalKind kind) => kind switch
    {
        GoalKind.Daily => new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.YesNo,
            ScheduleKind = ScheduleKind.Times,
            Times = 1,
            Period = SchedulePeriod.Day,
        },
        GoalKind.Weekly => new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.YesNo,
            ScheduleKind = ScheduleKind.Times,
            Times = 1,
            Period = SchedulePeriod.Week,
        },
        _ => new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build,
            Measurement = Measurement.YesNo,
            ScheduleKind = ScheduleKind.FixedDays,
            Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
        },
    };

    private static readonly Regex SettingsPattern = new(
        "^(?<bor>Build|Reduce), (?:(?<yn>yes/no)|count (?<amount>\\d+) `(?<unit>[^`]+)`), (?<times>\\d+) times? per (?<period>day|week)$",
        RegexOptions.CultureInvariant);

    /// <summary>"Build, yes/no, 1 time per day" or "Build, count 10 `pages`, 1 time per day".</summary>
    public static GoalTargetFields Settings(string text)
    {
        var match = SettingsPattern.Match(text.Trim());
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the settings \"{text}\".");
        }

        var yesNo = match.Groups["yn"].Success;
        return new GoalTargetFields
        {
            BuildOrReduce = Enum.Parse<BuildOrReduce>(match.Groups["bor"].Value),
            Measurement = yesNo ? Measurement.YesNo : Measurement.Count,
            Amount = yesNo ? null : Int(match.Groups["amount"].Value),
            CountUnit = yesNo ? null : match.Groups["unit"].Value,
            ScheduleKind = ScheduleKind.Times,
            Times = Int(match.Groups["times"].Value),
            Period = match.Groups["period"].Value == "day" ? SchedulePeriod.Day : SchedulePeriod.Week,
        };
    }

    /// <summary>A record value: `Yes` or `No`, or a whole number for a count goal.</summary>
    public static (YesNoAnswer? Answer, int? Amount) ValueOf(string text)
    {
        var value = text.Trim().Trim('`');
        if (value is "Yes" or "No")
        {
            return (Enum.Parse<YesNoAnswer>(value), null);
        }

        return Regex.IsMatch(value, @"^\d+$")
            ? (null, Int(value))
            : throw new InvalidOperationException($"Cannot read the value \"{text}\".");
    }

    // ------------------------------------------------------------ history entries

    /// <summary>One history entry as an item writes it: its date, its state and its record ("no record" is none).</summary>
    public sealed record HistorySpec(DateOnly Date, EvaluationState State, YesNoAnswer? Record);

    private static readonly Regex HistoryPart = new(
        "^(?:each date from (?<a>" + D + ") to (?<b>" + D + ")|(?<d>" + D + ")) (?<state>\\w+), (?:(?<none>no record)|record (?<value>Yes|No))$",
        RegexOptions.CultureInvariant);

    /// <summary>"each date from D1 to D2 Met, record Yes; D Missed, no record; …".</summary>
    public static List<HistorySpec> History(string text)
    {
        var entries = new List<HistorySpec>();
        foreach (var part in text.Split("; ", StringSplitOptions.TrimEntries))
        {
            var match = HistoryPart.Match(part);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Cannot read the history entry \"{part}\".");
            }

            var dates = match.Groups["d"].Success
                ? [Date(match.Groups["d"].Value)]
                : Range(Date(match.Groups["a"].Value), Date(match.Groups["b"].Value));
            var state = Enum.Parse<EvaluationState>(match.Groups["state"].Value);
            YesNoAnswer? record = match.Groups["value"].Success ? Enum.Parse<YesNoAnswer>(match.Groups["value"].Value) : null;
            entries.AddRange(dates.Select(date => new HistorySpec(date, state, record)));
        }

        return entries;
    }

    // ------------------------------------------------------------ demo results

    /// <summary>"(email, created), (email, demo goals added) and (email, demo records added)": the texts, in order.</summary>
    public static List<string> EmailTuples(string text)
    {
        var pattern = new Regex(@"\(email, ([^()]+)\)", RegexOptions.CultureInvariant);
        var texts = pattern.Matches(text).Select(match => match.Groups[1].Value).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return texts.Count > 0 ? texts : throw new InvalidOperationException($"\"{text}\" names no result.");
    }
}
