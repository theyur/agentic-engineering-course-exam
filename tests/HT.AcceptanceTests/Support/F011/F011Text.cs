using System.Globalization;
using System.Text.RegularExpressions;
using HT.Application.Habits;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.AcceptanceTests.Support.F011;

/// <summary>Reads the phrases of the F011 Gherkin as acceptance.md's conventions define them.</summary>
public static class F011Text
{
    public const string AdministratorPassword = "admin2026";
    public const string RegisteredUserPassword = "walking42";
    public const string DemoPassword = "example2026";
    public const string DefaultIcon = "book-open";
    public const string AnonymousVisitor = "the anonymous visitor";
    public const string ItemAdministrator = "the item's administrator";
    public const string Insufficient = "Insufficient community data";

    /// <summary>acceptance.md, "Time": setup that gives no time runs at the setup time.</summary>
    public static readonly DateTimeOffset SetupTime = new(2026, 11, 1, 8, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Time": every other step that gives no time runs at the read time.</summary>
    public static readonly DateTimeOffset ReadTime = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

    /// <summary>An instant as the Gherkin writes it (UTC).</summary>
    public const string T = @"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z";

    /// <summary>A date as the Gherkin writes it.</summary>
    public const string D = @"\d{4}-\d{2}-\d{2}";

    /// <summary>The acting user of a step: "`x`", "the anonymous visitor" or "the item's administrator".</summary>
    public const string Actor = "`[^`]+`|the anonymous visitor|the item's administrator";

    /// <summary>A text value: "exact", two spaces, `a`×N, two spaces, `a`×N, or a `name`.</summary>
    public const string Value = "\"[^\"]*\"|two spaces, `a`×\\d+, two spaces|`a`×\\d+|`[^`]+`";

    // ------------------------------------------------------------ simple values

    public static DateOnly Date(string text) =>
        DateOnly.ParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateTimeOffset Instant(string text) =>
        DateTimeOffset.Parse(
            text.Trim().Trim('`'),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static int Int(string text) => int.Parse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture);

    /// <summary>
    /// acceptance.md, "Texts": "`a`×N" is N letters a; "two spaces, `a`×N, two spaces" has two spaces before and after;
    /// a double-quoted text is meant exactly; a backticked name is that name.
    /// </summary>
    public static string TextOf(string value)
    {
        var text = value.Trim();
        var quoted = Regex.Match(text, "^\"(.*)\"$", RegexOptions.Singleline);
        if (quoted.Success)
        {
            return quoted.Groups[1].Value;
        }

        var padded = Regex.Match(text, "^two spaces, `a`×(\\d+), two spaces$");
        if (padded.Success)
        {
            return "  " + new string('a', Int(padded.Groups[1].Value)) + "  ";
        }

        var letters = Regex.Match(text, "^`a`×(\\d+)$");
        if (letters.Success)
        {
            return new string('a', Int(letters.Groups[1].Value));
        }

        var named = Regex.Match(text, "^`([^`]+)`$");
        return named.Success ? named.Groups[1].Value : throw new InvalidOperationException($"Cannot read the text \"{value}\".");
    }

    /// <summary>"with no message" gives none; "with the message M" gives M.</summary>
    public static string? MessageOf(string phrase)
    {
        var text = phrase.Trim();
        if (text == "with no message")
        {
            return null;
        }

        var match = Regex.Match(text, "^with the message (.+)$");
        return match.Success ? TextOf(match.Groups[1].Value) : throw new InvalidOperationException($"\"{phrase}\" gives no message.");
    }

    /// <summary>"with the demo password `P`" gives P; "with no demo password" gives none.</summary>
    public static string? PasswordOf(string phrase)
    {
        var text = phrase.Trim();
        if (text == "with no demo password")
        {
            return null;
        }

        var match = Regex.Match(text, "^with the demo password `([^`]*)`$");
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException($"\"{phrase}\" gives no demo password.");
    }

    /// <summary>The quoted texts in a text, in order.</summary>
    public static List<string> Quoted(string text) =>
        Regex.Matches(text, "\"([^\"]*)\"").Select(match => match.Groups[1].Value).ToList();

    /// <summary>The backticked names in a text, in order.</summary>
    public static List<string> Backticked(string text) =>
        Regex.Matches(text, "`([^`]+)`").Select(match => match.Groups[1].Value).ToList();

    /// <summary>A list of backticked names: "`a`", "`a` and `b`", "`a`, `b` or `c`".</summary>
    public static List<string> Names(string text)
    {
        var names = Backticked(text);
        RequireOnlySeparators(Regex.Replace(text, "`[^`]+`", string.Empty), text);
        return names.Count > 0 ? names : throw new InvalidOperationException($"\"{text}\" names nothing.");
    }

    /// <summary>A list of quoted or backticked texts: "\"A\", \"B\" or `c`".</summary>
    public static List<string> Texts(string text)
    {
        var pattern = new Regex("\"[^\"]*\"|`[^`]+`", RegexOptions.CultureInvariant);
        var texts = pattern.Matches(text).Select(match => TextOf(match.Value)).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return texts.Count > 0 ? texts : throw new InvalidOperationException($"\"{text}\" gives no text.");
    }

    /// <summary>
    /// A list of emails: "`a`, `b` and `c`", or the range "`demo1@example.com` to `demo15@example.com`" (each demo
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

        return Names(text);
    }

    /// <summary>A backticked literal that is an email ("`bohdan-X044@example.com`").</summary>
    public static bool IsEmailLiteral(string value) =>
        Regex.IsMatch(value.Trim(), "^`[^`@\\s]+@[^`@\\s]+`$", RegexOptions.CultureInvariant);

    /// <summary>
    /// How a text the Gherkin names is compared: F001 FR-003 keeps an account's email trimmed and in lower case and
    /// treats emails that differ only in case as the same email, so an email literal compares ignoring case; every
    /// other text (a double-quoted name, note or message) is meant exactly.
    /// </summary>
    public static StringComparison ComparisonOf(string value) =>
        IsEmailLiteral(value) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    /// <summary>One text of a list with the way it is compared.</summary>
    public sealed record ComparedText(string Text, StringComparison Comparison)
    {
        public bool Matches(string? actual) => actual is not null && string.Equals(Text, actual, Comparison);
    }

    /// <summary>A list of quoted or backticked texts, each with its comparison (an email literal ignores case).</summary>
    public static List<ComparedText> ComparedTexts(string text)
    {
        var pattern = new Regex("\"[^\"]*\"|`[^`]+`", RegexOptions.CultureInvariant);
        var texts = pattern.Matches(text).Select(match => new ComparedText(TextOf(match.Value), ComparisonOf(match.Value))).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return texts.Count > 0 ? texts : throw new InvalidOperationException($"\"{text}\" gives no text.");
    }

    /// <summary>Fails when a phrase has more than the parts read from it (only list separators may remain).</summary>
    public static void RequireOnlySeparators(string rest, string text)
    {
        var leftover = Regex.Replace(rest, "(?:,|;|\\band\\b|\\bor\\b|\\s)+", string.Empty);
        if (leftover.Length > 0)
        {
            throw new InvalidOperationException($"Cannot read \"{leftover}\" in \"{text}\".");
        }
    }

    /// <summary>"one", "two", … as a number.</summary>
    public static int Count(string word) => word switch
    {
        "one" => 1,
        "two" => 2,
        "three" => 3,
        "four" => 4,
        "five" => 5,
        _ => Int(word),
    };

    /// <summary>"first", "second", … as a position counted from 1.</summary>
    public static int Ordinal(string word) => word switch
    {
        "first" => 1,
        "second" => 2,
        "third" => 3,
        "fourth" => 4,
        "fifth" => 5,
        _ => throw new InvalidOperationException($"\"{word}\" is not an ordinal."),
    };

    // ------------------------------------------------------------ suggestion states and decisions (FR-006, FR-017)

    public static HabitSuggestionStatusKind StatusKindOf(string text) => text switch
    {
        "Suggested" => HabitSuggestionStatusKind.Suggested,
        "Published in catalog" => HabitSuggestionStatusKind.PublishedInCatalog,
        "Accepted" => HabitSuggestionStatusKind.Accepted,
        "Not accepted" => HabitSuggestionStatusKind.NotAccepted,
        _ => throw new InvalidOperationException($"\"{text}\" is not a suggestion state."),
    };

    public static HabitSuggestionDecision DecisionOf(string text) => text switch
    {
        "Published in catalog" => HabitSuggestionDecision.Published,
        "Accepted" => HabitSuggestionDecision.SavedAsDraft,
        "Not accepted" => HabitSuggestionDecision.Rejected,
        _ => throw new InvalidOperationException($"\"{text}\" is not a decision."),
    };

    // ------------------------------------------------------------ fields of an entry, a read or a custom habit

    /// <summary>One field a step names, with its value (none for "no description", "no message", "no reason").</summary>
    public sealed record Field(string Key, string? Value);

    private static readonly Regex FieldPattern = new(
        "the name (?<name>" + Value + ")" +
        "|the category (?<category>\\w+)" +
        "|the intent (?<intent>\\w+)" +
        "|the icon `(?<icon>[^`]+)`" +
        "|the description (?<description>" + Value + ")" +
        "|(?<nodescription>no description)" +
        "|the message (?<message>" + Value + ")" +
        "|(?<nomessage>no message)" +
        "|the date sent `(?<sent>" + T + ")`" +
        "|the date decided `(?<decided>" + T + ")`" +
        "|the date `(?<date>" + T + ")`" +
        "|the sender (?<sender>\"[^\"]*\"|`[^`]+`)" +
        "|the decision \"(?<decision>[^\"]*)\"" +
        "|the suggestion state \"(?<state>[^\"]*)\"(?<statereason> with (?:the reason (?:" + Value + ")|no reason))?" +
        "|(?<nostate>no suggestion state)" +
        "|the reason (?<reason>" + Value + ")" +
        "|(?<noreason>no reason)",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// The fields a phrase names ("the category Body, the intent Build, the icon `droplet`, no description and …"), in
    /// order. A suggestion state with "with the reason R" adds the field "state reason" R; "with no reason" adds it with
    /// no value.
    /// </summary>
    public static List<Field> Fields(string text)
    {
        var fields = new List<Field>();
        foreach (Match match in FieldPattern.Matches(text))
        {
            fields.AddRange(FieldsOf(match));
        }

        RequireOnlySeparators(FieldPattern.Replace(text, string.Empty), text);
        return fields.Count > 0 ? fields : throw new InvalidOperationException($"\"{text}\" names no field.");
    }

    private static IEnumerable<Field> FieldsOf(Match match)
    {
        string? Group(string name) => match.Groups[name].Success ? match.Groups[name].Value : null;

        if (Group("name") is { } name)
        {
            yield return new Field("name", TextOf(name));
        }
        else if (Group("category") is { } category)
        {
            yield return new Field("category", category);
        }
        else if (Group("intent") is { } intent)
        {
            yield return new Field("intent", intent);
        }
        else if (Group("icon") is { } icon)
        {
            yield return new Field("icon", icon);
        }
        else if (Group("description") is { } description)
        {
            yield return new Field("description", TextOf(description));
        }
        else if (Group("nodescription") is not null)
        {
            yield return new Field("description", null);
        }
        else if (Group("message") is { } message)
        {
            yield return new Field("message", TextOf(message));
        }
        else if (Group("nomessage") is not null)
        {
            yield return new Field("message", null);
        }
        else if (Group("sent") is { } sent)
        {
            yield return new Field("sent", sent);
        }
        else if (Group("decided") is { } decided)
        {
            yield return new Field("decided", decided);
        }
        else if (Group("date") is { } date)
        {
            yield return new Field("sent", date);
        }
        else if (Group("sender") is { } sender)
        {
            // A backticked sender is an email; a double-quoted sender is an account name (meant exactly).
            yield return new Field(IsEmailLiteral(sender) ? "sender email" : "sender", TextOf(sender));
        }
        else if (Group("decision") is { } decision)
        {
            yield return new Field("decision", decision);
        }
        else if (Group("state") is { } state)
        {
            yield return new Field("state", state);
            if (Group("statereason") is { } reason)
            {
                var given = Regex.Match(reason, "^ with the reason (.+)$");
                yield return new Field("state reason", given.Success ? TextOf(given.Groups[1].Value) : null);
            }
        }
        else if (Group("nostate") is not null)
        {
            yield return new Field("no state", null);
        }
        else if (Group("reason") is { } reason)
        {
            yield return new Field("reason", TextOf(reason));
        }
        else if (Group("noreason") is not null)
        {
            yield return new Field("reason", null);
        }
    }

    // ------------------------------------------------------------ decisions (FR-012)

    public enum DecisionKind
    {
        Approve,
        SaveAsDraft,
        Reject,
    }

    public enum TargetKind
    {
        /// <summary>"`C`": the queue entry `C`.</summary>
        Entry,

        /// <summary>"the first queue entry `C`": the first entry of that name in the queue's order.</summary>
        FirstEntry,

        /// <summary>"the queue entry `C` that is still waiting": the one entry of that name now in the queue.</summary>
        StillWaitingEntry,

        /// <summary>"that identifier": the identifier taken from the queue earlier in the item.</summary>
        ThatIdentifier,

        /// <summary>"an unknown identifier": an identifier the test creates that belongs to no suggestion.</summary>
        UnknownIdentifier,
    }

    /// <summary>
    /// A decision as a step writes it: Approve and publish, Save as draft or Reject; which suggestion; the changes of
    /// the review form's starting values (acceptance.md, "Deciding"); and Reject's reason.
    /// </summary>
    public sealed record DecisionSpec(
        DecisionKind Kind,
        TargetKind Target,
        string? Name,
        string? ExpectedSender,
        bool NameChanged,
        string? NewName,
        bool DescriptionChanged,
        string? NewDescription,
        bool IconChanged,
        string? NewIcon,
        IReadOnlyList<SuggestedStartingGoalInput>? SuggestedStartingGoals,
        string? Reason)
    {
        /// <summary>The review form's values: the starting values with the step's changes.</summary>
        public CatalogHabitInput InputFrom(F011Copy start) => new()
        {
            Name = NameChanged ? NewName : start.Name,
            Description = DescriptionChanged ? NewDescription : start.Description,
            Category = start.Category,
            Intent = start.Intent,
            Icon = IconChanged ? NewIcon : start.Icon,
            SuggestedStartingGoals = SuggestedStartingGoals ?? [],
        };
    }

    private static readonly Regex ChangePattern = new(
        "the name changed to (?<name>" + Value + ")" +
        "|the name (?<name>" + Value + ")" +
        "|the description changed to (?<description>" + Value + ")" +
        "|the icon changed to (?<icon>" + Value + ")" +
        "|the suggested starting goals \\((?<goals>\\(.*\\))\\)(?:, none marked)?",
        RegexOptions.CultureInvariant);

    /// <summary>Reads "approves `C` with …", "saved `C` as a draft", "rejects that identifier with the reason R", ….</summary>
    public static DecisionSpec Decision(string verb, string phrase)
    {
        var kind = verb switch
        {
            "approves" or "approved" => DecisionKind.Approve,
            "saves" or "saved" => DecisionKind.SaveAsDraft,
            "rejects" or "rejected" => DecisionKind.Reject,
            _ => throw new InvalidOperationException($"\"{verb}\" is not a decision."),
        };

        var rest = phrase.Trim();
        TargetKind target;
        string? name = null;
        string? sender = null;
        Match match;
        if (rest.EndsWith(" with that identifier", StringComparison.Ordinal) || rest == "with that identifier")
        {
            target = TargetKind.ThatIdentifier;
            rest = rest[..^"with that identifier".Length].Trim();
        }
        else if (rest.StartsWith("that identifier", StringComparison.Ordinal))
        {
            target = TargetKind.ThatIdentifier;
            rest = rest["that identifier".Length..].Trim();
        }
        else if (rest.StartsWith("an unknown identifier", StringComparison.Ordinal))
        {
            target = TargetKind.UnknownIdentifier;
            rest = rest["an unknown identifier".Length..].Trim();
        }
        else if ((match = Regex.Match(rest, "^the first queue entry `([^`]+)`(?:, whose sender is \"([^\"]*)\")?")).Success)
        {
            target = TargetKind.FirstEntry;
            name = match.Groups[1].Value;
            sender = match.Groups[2].Success ? match.Groups[2].Value : null;
            rest = rest[match.Length..].Trim();
        }
        else if ((match = Regex.Match(rest, "^the queue entry `([^`]+)` that is still waiting,?")).Success)
        {
            target = TargetKind.StillWaitingEntry;
            name = match.Groups[1].Value;
            rest = rest[match.Length..].Trim();
        }
        else if ((match = Regex.Match(rest, "^`([^`]+)`")).Success)
        {
            target = TargetKind.Entry;
            name = match.Groups[1].Value;
            rest = rest[match.Length..].Trim();
        }
        else
        {
            throw new InvalidOperationException($"\"{verb} {phrase}\" names no suggestion.");
        }

        if (rest.StartsWith("as a draft", StringComparison.Ordinal))
        {
            if (kind != DecisionKind.SaveAsDraft)
            {
                throw new InvalidOperationException($"\"{verb} {phrase}\": only Save as draft is \"as a draft\".");
            }

            rest = rest["as a draft".Length..].Trim();
        }

        if (kind == DecisionKind.Reject)
        {
            string? reason;
            if (rest == "with no reason")
            {
                reason = null;
            }
            else if ((match = Regex.Match(rest, "^with the reason (" + Value + ")$")).Success)
            {
                reason = TextOf(match.Groups[1].Value);
            }
            else
            {
                throw new InvalidOperationException($"Cannot read the reason of \"{verb} {phrase}\".");
            }

            return new DecisionSpec(kind, target, name, sender, false, null, false, null, false, null, null, reason);
        }

        if (rest.Length == 0 || rest == "with the starting values")
        {
            return new DecisionSpec(kind, target, name, sender, false, null, false, null, false, null, null, null);
        }

        if (!rest.StartsWith("with ", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\" in \"{verb} {phrase}\".");
        }

        var changes = rest["with ".Length..];
        bool nameChanged = false, descriptionChanged = false, iconChanged = false;
        string? newName = null, newDescription = null, newIcon = null;
        List<SuggestedStartingGoalInput>? goals = null;
        foreach (Match change in ChangePattern.Matches(changes))
        {
            if (change.Groups["name"].Success)
            {
                nameChanged = true;
                newName = TextOf(change.Groups["name"].Value);
            }
            else if (change.Groups["description"].Success)
            {
                descriptionChanged = true;
                newDescription = TextOf(change.Groups["description"].Value);
            }
            else if (change.Groups["icon"].Success)
            {
                iconChanged = true;
                newIcon = TextOf(change.Groups["icon"].Value);
            }
            else
            {
                goals = Regex.Matches(change.Groups["goals"].Value, "\\(([^()]*)\\)")
                    .Select(item => SuggestedStartingGoal(item.Groups[1].Value))
                    .ToList();
            }
        }

        RequireOnlySeparators(ChangePattern.Replace(changes, string.Empty), phrase);
        return new DecisionSpec(kind, target, name, sender, nameChanged, newName, descriptionChanged, newDescription, iconChanged, newIcon, goals, null);
    }

    private static readonly Regex GoalPattern = new(
        "^(?<bor>Build|Reduce), (?<m>yes/no|count|duration)" +
        "(?:, amount (?<amount>\\d+))?" +
        "(?:, (?:unit \"(?<unit>[^\"]*)\"|(?<nounit>no unit)))?" +
        "(?:, (?<du>minutes|hours))?" +
        ", (?:(?<all>fixed days on all seven days)|(?<times>\\d+) times? per (?<period>day|week)|fixed days (?<days>[A-Za-z, ]+?))" +
        "(?<marked>, marked)?$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// A suggested starting goal as acceptance.md writes it: (intent, measurement, amount and unit if any, schedule,
    /// "marked" when it is marked for the card).
    /// </summary>
    public static SuggestedStartingGoalInput SuggestedStartingGoal(string text)
    {
        var match = GoalPattern.Match(text.Trim());
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the suggested starting goal \"({text})\".");
        }

        var measurement = match.Groups["m"].Value switch
        {
            "yes/no" => Measurement.YesNo,
            "count" => Measurement.Count,
            _ => Measurement.Duration,
        };
        IReadOnlySet<DayOfWeek> days = new HashSet<DayOfWeek>();
        ScheduleKind kind;
        int? times = null;
        SchedulePeriod? period = null;
        if (match.Groups["all"].Success)
        {
            kind = ScheduleKind.FixedDays;
            days = Enum.GetValues<DayOfWeek>().ToHashSet();
        }
        else if (match.Groups["times"].Success)
        {
            kind = ScheduleKind.Times;
            times = Int(match.Groups["times"].Value);
            period = match.Groups["period"].Value == "day" ? SchedulePeriod.Day : SchedulePeriod.Week;
        }
        else
        {
            kind = ScheduleKind.FixedDays;
            days = Regex.Split(match.Groups["days"].Value.Trim(), ", | and ")
                .Select(day => Enum.Parse<DayOfWeek>(day.Trim()))
                .ToHashSet();
        }

        return new SuggestedStartingGoalInput
        {
            BuildOrReduce = Enum.Parse<BuildOrReduce>(match.Groups["bor"].Value),
            Measurement = measurement,
            Amount = match.Groups["amount"].Success ? Int(match.Groups["amount"].Value) : null,
            CountUnit = match.Groups["unit"].Success ? match.Groups["unit"].Value : null,
            DurationUnit = match.Groups["du"].Success
                ? (match.Groups["du"].Value == "minutes" ? DurationUnit.Minutes : DurationUnit.Hours)
                : null,
            ScheduleKind = kind,
            Days = days,
            Times = times,
            Period = period,
            IsMarked = match.Groups["marked"].Success,
        };
    }

    // ------------------------------------------------------------ demo results

    /// <summary>"(email, created), (email, demo custom habits added) and (email, demo suggestions added)": the texts.</summary>
    public static List<string> EmailTuples(string text)
    {
        var pattern = new Regex(@"\(email, ([^()]+)\)", RegexOptions.CultureInvariant);
        var texts = pattern.Matches(text).Select(match => match.Groups[1].Value).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return texts.Count > 0 ? texts : throw new InvalidOperationException($"\"{text}\" names no result.");
    }

    /// <summary>"(`a`, already exists), … and (`c`, already exists)" or "(no demo password configured)".</summary>
    public static List<(string? Email, string Text)> Tuples(string text)
    {
        var pattern = new Regex(@"\((?:`(?<email>[^`]+)`, )?(?<text>[^()`]+)\)", RegexOptions.CultureInvariant);
        var tuples = pattern.Matches(text)
            .Select(match => (match.Groups["email"].Success ? match.Groups["email"].Value : null, match.Groups["text"].Value))
            .ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return tuples.Count > 0 ? tuples : throw new InvalidOperationException($"\"{text}\" names no result.");
    }
}

/// <summary>The five copied fields of a suggestion: the review form's starting values (FR-012).</summary>
public sealed record F011Copy(string Name, string? Description, Category Category, Intent Intent, string Icon);
