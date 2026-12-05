using System.Globalization;
using System.Text.RegularExpressions;
using HT.Application.Administration;
using HT.Application.Feedback;
using HT.Domain.Feedback;

namespace HT.AcceptanceTests.Support.F012;

/// <summary>Reads the phrases of the F012 Gherkin as acceptance.md's conventions define them.</summary>
public static class F012Text
{
    public const string AdministratorPassword = "admin2026";
    public const string RegisteredUserPassword = "walking42";
    public const string DemoPassword = "example2026";
    public const string DefaultIcon = "book-open";
    public const string AnonymousVisitor = "the anonymous visitor";
    public const string ItemAdministrator = "the item's administrator";
    public const string Insufficient = "Insufficient community data";

    /// <summary>acceptance.md, "Time": setup runs at the setup time.</summary>
    public static readonly DateTimeOffset SetupTime = new(2026, 11, 1, 8, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Time": a Given step that sends, resolves, reopens or notes feedback, deactivates or reactivates.</summary>
    public static readonly DateTimeOffset EarlierTime = new(2026, 11, 30, 11, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Time": a When step runs at the read time.</summary>
    public static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Catalog, goals and records": "and Yes on D1 to D2" is recorded at this time.</summary>
    public static readonly DateTimeOffset RecordsTime = new(2026, 11, 28, 9, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Catalog, goals and records": "`x` suggested `C` with the message M" runs at this time.</summary>
    public static readonly DateTimeOffset SuggestionTime = new(2026, 11, 20, 9, 0, 0, TimeSpan.Zero);

    /// <summary>acceptance.md, "Demo data": T of User Story 5.</summary>
    public static readonly DateTimeOffset DemoT = new(2026, 12, 5, 10, 0, 0, TimeSpan.Zero);

    /// <summary>An instant as the Gherkin writes it (UTC).</summary>
    public const string T = @"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z";

    /// <summary>A date as the Gherkin writes it.</summary>
    public const string D = @"\d{4}-\d{2}-\d{2}";

    /// <summary>The acting user of a step: "`x`", "the anonymous visitor" or "the item's administrator".</summary>
    public const string Actor = "`[^`]+`|the anonymous visitor|the item's administrator";

    /// <summary>A text value: "exact", two spaces, `a`×N, two spaces, `a`×N, or a `name`.</summary>
    public const string Value = "\"[^\"]*\"|two spaces, `a`×\\d+, two spaces|`a`×\\d+|`[^`]+`";

    /// <summary>A list of backticked names: "`a`", "`a` and `b`", "`a`, `b` and `c`".</summary>
    public const string NameList = "`[^`]+`(?:(?:, | and )`[^`]+`)*";

    // ------------------------------------------------------------ simple values

    public static DateOnly Date(string text) =>
        DateOnly.ParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateTimeOffset Instant(string text) =>
        DateTimeOffset.Parse(
            text.Trim().Trim('`'),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static int Int(string text) => int.Parse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture);

    public static bool Given(string? group) => !string.IsNullOrEmpty(group);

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

    /// <summary>A double-quoted text group of a step ("\"S\"" gives S; an unmatched group gives none).</summary>
    public static string? QuotedOrNone(string? group) => Given(group) ? TextOf(group!) : null;

    /// <summary>
    /// The bindings capture each optional part of a step as a group that always takes part (empty when the step leaves
    /// the part out), so these read the value out of such a part.
    /// </summary>
    public static string? TimeIn(string? part)
    {
        var match = Regex.Match(part ?? string.Empty, T);
        return match.Success ? match.Value : null;
    }

    /// <summary>The first double-quoted text in an optional part, or none.</summary>
    public static string? QuotedIn(string? part)
    {
        var match = Regex.Match(part ?? string.Empty, "\"([^\"]*)\"");
        return match.Success ? match.Groups[1].Value : null;
    }

    /// <summary>The first backticked text in an optional part, or none.</summary>
    public static string? BacktickIn(string? part)
    {
        var match = Regex.Match(part ?? string.Empty, "`([^`]+)`");
        return match.Success ? match.Groups[1].Value : null;
    }

    /// <summary>The word after "the filter " in an optional part, or none.</summary>
    public static string? FilterIn(string? part)
    {
        var match = Regex.Match(part ?? string.Empty, "the filter (\\w+)");
        return match.Success ? match.Groups[1].Value : null;
    }

    /// <summary>The quoted texts in a text, in order.</summary>
    public static List<string> Quoted(string text) =>
        Regex.Matches(text, "\"([^\"]*)\"").Select(match => match.Groups[1].Value).ToList();

    /// <summary>A list of backticked names: "`a`", "`a` and `b`", "`a`, `b` and `c`".</summary>
    public static List<string> Names(string text)
    {
        var names = Regex.Matches(text, "`([^`]+)`").Select(match => match.Groups[1].Value).ToList();
        RequireOnlySeparators(Regex.Replace(text, "`[^`]+`", string.Empty), text);
        return names.Count > 0 ? names : throw new InvalidOperationException($"\"{text}\" names nothing.");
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

    /// <summary>The email of a backticked actor ("`x`" gives x).</summary>
    public static string EmailOf(string token)
    {
        var match = Regex.Match(token.Trim(), "^`([^`]+)`$");
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException($"\"{token}\" is not an account.");
    }

    // ------------------------------------------------------------ feedback (FR-001, FR-010)

    /// <summary>
    /// "with no topic" gives none; "with the topic T" gives the topic of spec FR-001's list with that text. A text not in
    /// the list (US1-AS4) gives a value that is none of the four topics, the only way the use case's topic parameter can
    /// carry a topic that is not in the list.
    /// </summary>
    public static FeedbackTopic? TopicOf(string phrase)
    {
        var text = phrase.Trim();
        if (text == "with no topic")
        {
            return null;
        }

        var match = Regex.Match(text, "^with the topic \"([^\"]*)\"$");
        if (!match.Success)
        {
            throw new InvalidOperationException($"\"{phrase}\" gives no topic.");
        }

        return TopicNamed(match.Groups[1].Value);
    }

    /// <summary>A topic by its text in spec FR-001; a text not in the list gives a value outside the four topics.</summary>
    public static FeedbackTopic TopicNamed(string text) => text switch
    {
        "Something does not work" => FeedbackTopic.SomethingDoesNotWork,
        "Idea for the app" => FeedbackTopic.IdeaForTheApp,
        "Catalog content" => FeedbackTopic.CatalogContent,
        "Other" => FeedbackTopic.Other,
        _ => (FeedbackTopic)99,
    };

    public static FeedbackFilter FeedbackFilterOf(string text) => text switch
    {
        "Open" => FeedbackFilter.Open,
        "Resolved" => FeedbackFilter.Resolved,
        "All" => FeedbackFilter.All,
        _ => throw new InvalidOperationException($"\"{text}\" is not a feedback filter."),
    };

    public static AccountStateFilter AccountFilterOf(string text) => text switch
    {
        "All" => AccountStateFilter.All,
        "Active" => AccountStateFilter.Active,
        "Deactivated" => AccountStateFilter.Deactivated,
        _ => throw new InvalidOperationException($"\"{text}\" is not an account filter."),
    };

    /// <summary>One field a step names, with its value (none for "no …").</summary>
    public sealed record Field(string Key, string? Value);

    private static readonly Regex FeedbackFieldPattern = new(
        "the date and time `(?<dt>\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2})`" +
        "|the topic \"(?<topic>[^\"]*)\"" +
        "|the sender email `(?<sender>[^`]+)`" +
        "|the message (?<message>" + Value + ")" +
        "|the state \"(?<state>[^\"]*)\"" +
        "|the note (?<note>" + Value + ")" +
        "|a note that is not \"(?<notnote>[^\"]*)\"" +
        "|(?<nonote>\"no note\")",
        RegexOptions.CultureInvariant);

    /// <summary>The fields of a feedback entry or read a phrase names ("the topic T, the message M and the state S").</summary>
    public static List<Field> FeedbackFields(string text)
    {
        var fields = new List<Field>();
        foreach (Match match in FeedbackFieldPattern.Matches(text))
        {
            string? Group(string name) => match.Groups[name].Success ? match.Groups[name].Value : null;

            if (Group("dt") is { } dt)
            {
                fields.Add(new Field("date and time", dt));
            }
            else if (Group("topic") is { } topic)
            {
                fields.Add(new Field("topic", topic));
            }
            else if (Group("sender") is { } sender)
            {
                fields.Add(new Field("sender email", sender));
            }
            else if (Group("message") is { } message)
            {
                fields.Add(new Field("message", TextOf(message)));
            }
            else if (Group("state") is { } state)
            {
                fields.Add(new Field("state", state));
            }
            else if (Group("note") is { } note)
            {
                fields.Add(new Field("note", TextOf(note)));
            }
            else if (Group("notnote") is { } notNote)
            {
                fields.Add(new Field("a note that is not", notNote));
            }
            else if (Group("nonote") is not null)
            {
                fields.Add(new Field("note", null));
            }
        }

        RequireOnlySeparators(FeedbackFieldPattern.Replace(text, string.Empty), text);
        return fields.Count > 0 ? fields : throw new InvalidOperationException($"\"{text}\" names no field.");
    }

    // ------------------------------------------------------------ account rows (FR-021)

    private static readonly Regex AccountFieldPattern = new(
        "the email `(?<email>[^`]+)`" +
        "|the registration month `(?<month>[A-Z][a-z]+ \\d{4})`" +
        "|the state \"(?<state>[^\"]*)\"" +
        "|the deactivation date `(?<date>" + D + ")`" +
        "|(?<nodate>no deactivation date)" +
        "|the reason (?<reason>" + Value + ")" +
        "|(?<noreason>no reason)" +
        "|the public display name \"(?<name>[^\"]*)\"" +
        "|(?<noname>no public display name)" +
        "|the community state \"(?<community>[^\"]*)\"" +
        "|(?<nocommunity>no community state)",
        RegexOptions.CultureInvariant);

    /// <summary>The fields of an account row a phrase names ("the state S, the deactivation date `D` and the reason R").</summary>
    public static List<Field> AccountFields(string text)
    {
        var fields = new List<Field>();
        foreach (Match match in AccountFieldPattern.Matches(text))
        {
            string? Group(string name) => match.Groups[name].Success ? match.Groups[name].Value : null;

            if (Group("email") is { } email)
            {
                fields.Add(new Field("email", email));
            }
            else if (Group("month") is { } month)
            {
                fields.Add(new Field("registration month", month));
            }
            else if (Group("state") is { } state)
            {
                fields.Add(new Field("state", state));
            }
            else if (Group("date") is { } date)
            {
                fields.Add(new Field("deactivation date", date));
            }
            else if (Group("nodate") is not null)
            {
                fields.Add(new Field("deactivation date", null));
            }
            else if (Group("reason") is { } reason)
            {
                fields.Add(new Field("reason", TextOf(reason)));
            }
            else if (Group("noreason") is not null)
            {
                fields.Add(new Field("reason", null));
            }
            else if (Group("name") is { } name)
            {
                fields.Add(new Field("public display name", name));
            }
            else if (Group("noname") is not null)
            {
                fields.Add(new Field("public display name", null));
            }
            else if (Group("community") is { } community)
            {
                fields.Add(new Field("community state", community));
            }
            else if (Group("nocommunity") is not null)
            {
                fields.Add(new Field("community state", null));
            }
        }

        RequireOnlySeparators(AccountFieldPattern.Replace(text, string.Empty), text);
        return fields.Count > 0 ? fields : throw new InvalidOperationException($"\"{text}\" names no field.");
    }

    /// <summary>"November 2026" as its year and month.</summary>
    public static (int Year, int Month) MonthOf(string text)
    {
        var month = DateTime.ParseExact(text.Trim(), "MMMM yyyy", CultureInfo.InvariantCulture);
        return (month.Year, month.Month);
    }

    // ------------------------------------------------------------ demo results

    /// <summary>"(`a`, "created"), … and (`d`, "created")": the (email, text) pairs.</summary>
    public static List<(string Email, string Text)> Tuples(string text)
    {
        var pattern = new Regex("\\(`(?<email>[^`]+)`, \"(?<text>[^\"]*)\"\\)", RegexOptions.CultureInvariant);
        var tuples = pattern.Matches(text).Select(match => (match.Groups["email"].Value, match.Groups["text"].Value)).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return tuples.Count > 0 ? tuples : throw new InvalidOperationException($"\"{text}\" names no result.");
    }

    /// <summary>"\"A\" (`a`), \"B\" (`b`) … and \"E\" (`e`)": the (public display name, email) pairs.</summary>
    public static List<(string Name, string Email)> Participants(string text)
    {
        var pattern = new Regex("\"(?<name>[^\"]*)\" \\(`(?<email>[^`]+)`\\)", RegexOptions.CultureInvariant);
        var pairs = pattern.Matches(text).Select(match => (match.Groups["name"].Value, match.Groups["email"].Value)).ToList();
        RequireOnlySeparators(pattern.Replace(text, string.Empty), text);
        return pairs.Count > 0 ? pairs : throw new InvalidOperationException($"\"{text}\" names no participant.");
    }
}
