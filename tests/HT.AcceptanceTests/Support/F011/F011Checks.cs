using System.Reflection;
using System.Text.RegularExpressions;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F011;

/// <summary>Assertions on what the F011 use cases give, read from the phrases of the Gherkin.</summary>
public static class F011Checks
{
    // ------------------------------------------------------------ fields of one entry

    /// <summary>"the queue entry `C` gives …": the copied fields, the message and the date.</summary>
    public static void QueueEntry(SuggestionQueueEntry entry, string fields)
    {
        foreach (var field in F011Text.Fields(fields))
        {
            switch (field.Key)
            {
                case "name": Assert.Equal(field.Value, entry.Name); break;
                case "category": Assert.Equal(Enum.Parse<Category>(field.Value!), entry.Category); break;
                case "intent": Assert.Equal(Enum.Parse<Intent>(field.Value!), entry.Intent); break;
                case "icon": Assert.Equal(field.Value, entry.Icon); break;
                case "description": Assert.Equal(field.Value, entry.Description); break;
                case "message": Assert.Equal(field.Value, entry.Message); break;
                case "sent": Assert.Equal(F011Text.Instant(field.Value!), entry.SentAt); break;
                default: throw new InvalidOperationException($"A queue entry gives no \"{field.Key}\".");
            }
        }
    }

    /// <summary>"it gives …" of a waiting suggestion read: the entry's content plus the sender.</summary>
    public static void Waiting(WaitingSuggestion suggestion, string fields)
    {
        foreach (var field in F011Text.Fields(fields))
        {
            switch (field.Key)
            {
                case "name": Assert.Equal(field.Value, suggestion.Name); break;
                case "category": Assert.Equal(Enum.Parse<Category>(field.Value!), suggestion.Category); break;
                case "intent": Assert.Equal(Enum.Parse<Intent>(field.Value!), suggestion.Intent); break;
                case "icon": Assert.Equal(field.Value, suggestion.Icon); break;
                case "description": Assert.Equal(field.Value, suggestion.Description); break;
                case "message": Assert.Equal(field.Value, suggestion.Message); break;
                case "sent": Assert.Equal(F011Text.Instant(field.Value!), suggestion.SentAt); break;
                case "sender": Assert.Equal(field.Value, suggestion.Sender); break;
                case "sender email": SenderEmail(field.Value!, suggestion.Sender); break;
                default: throw new InvalidOperationException($"A waiting suggestion gives no \"{field.Key}\".");
            }
        }
    }

    /// <summary>"the history entry `C` gives …": the copied fields, the sender, the message, the dates, the decision and the reason.</summary>
    public static void Decided(DecidedSuggestion entry, string fields)
    {
        foreach (var field in F011Text.Fields(fields))
        {
            switch (field.Key)
            {
                case "name": Assert.Equal(field.Value, entry.Name); break;
                case "category": Assert.Equal(Enum.Parse<Category>(field.Value!), entry.Category); break;
                case "intent": Assert.Equal(Enum.Parse<Intent>(field.Value!), entry.Intent); break;
                case "icon": Assert.Equal(field.Value, entry.Icon); break;
                case "description": Assert.Equal(field.Value, entry.Description); break;
                case "message": Assert.Equal(field.Value, entry.Message); break;
                case "sent": Assert.Equal(F011Text.Instant(field.Value!), entry.SentAt); break;
                case "sender": Assert.Equal(field.Value, entry.Sender); break;
                case "sender email": SenderEmail(field.Value!, entry.Sender); break;
                case "decision":
                    Assert.Equal(field.Value, entry.DecisionText);
                    Assert.Equal(F011Text.DecisionOf(field.Value!), entry.Decision);
                    break;
                case "decided": Assert.Equal(F011Text.Instant(field.Value!), entry.DecidedAt); break;
                case "reason": Assert.Equal(field.Value, entry.Reason); break;
                default: throw new InvalidOperationException($"A history entry gives no \"{field.Key}\".");
            }
        }
    }

    /// <summary>A custom habit as its owner lists or reads it: its fields and its suggestion state (FR-006).</summary>
    public static void CustomHabit(CustomHabitView habit, string fields)
    {
        foreach (var field in F011Text.Fields(fields))
        {
            switch (field.Key)
            {
                case "name": Assert.Equal(field.Value, habit.Name); break;
                case "category": Assert.Equal(Enum.Parse<Category>(field.Value!), habit.Category); break;
                case "intent": Assert.Equal(Enum.Parse<Intent>(field.Value!), habit.Intent); break;
                case "icon": Assert.Equal(field.Value, habit.Icon); break;
                case "description": Assert.Equal(field.Value, habit.Description); break;
                case "no state":
                    Assert.True(habit.Suggestion is null, $"`{habit.Name}` has the suggestion state \"{habit.Suggestion?.Text}\".");
                    break;
                case "state":
                {
                    var state = habit.Suggestion;
                    Assert.True(state is not null, $"`{habit.Name}` has no suggestion state; expected \"{field.Value}\".");
                    Assert.Equal(field.Value, state!.Text);
                    Assert.Equal(F011Text.StatusKindOf(field.Value!), state.Kind);
                    break;
                }

                case "state reason":
                    Assert.Equal(field.Value, habit.Suggestion?.Reason);
                    break;
                default: throw new InvalidOperationException($"A custom habit gives no \"{field.Key}\".");
            }
        }
    }

    // ------------------------------------------------------------ the queue (FR-010)

    /// <summary>A check of the queue as a step writes it after "lists the queue: ".</summary>
    public static void Queue(SuggestionQueueResult queue, string check)
    {
        var text = check.Trim();
        var names = queue.Entries.Select(entry => entry.Name).ToList();
        Match match;
        if ((match = Regex.Match(text, "^the queue entry `([^`]+)` gives (.+)$")).Success)
        {
            QueueEntry(Assert.Single(queue.Entries, entry => entry.Name == match.Groups[1].Value), match.Groups[2].Value);
        }
        else if ((match = Regex.Match(text, "^(?:the queue|it) does not list (.+)$")).Success)
        {
            foreach (var name in F011Text.Names(match.Groups[1].Value))
            {
                Assert.DoesNotContain(name, names);
            }
        }
        else if ((match = Regex.Match(text, "^it lists `([^`]+)`$")).Success)
        {
            Assert.Contains(match.Groups[1].Value, names);
        }
        else if ((match = Regex.Match(text, "^it has exactly one entry with the name `([^`]+)`, with (.+)$")).Success)
        {
            QueueEntry(Assert.Single(queue.Entries, entry => entry.Name == match.Groups[1].Value), match.Groups[2].Value);
        }
        else if ((match = Regex.Match(text, "^the number of waiting suggestions is (\\d+), and the queue lists exactly (.+), in this order$")).Success)
        {
            Assert.Equal(F011Text.Int(match.Groups[1].Value), queue.Count);
            Assert.Equal(F011Text.Names(match.Groups[2].Value), names);
        }
        else if ((match = Regex.Match(text, "^the number of waiting suggestions is (\\d+), and the queue lists exactly (.+), with the dates (.+)$")).Success)
        {
            Assert.Equal(F011Text.Int(match.Groups[1].Value), queue.Count);
            var expected = F011Text.Names(match.Groups[2].Value);
            var dates = F011Text.Names(match.Groups[3].Value).Select(F011Text.Instant).ToList();
            Assert.Equal(expected.Count, dates.Count);
            Assert.Equal(expected.Order(StringComparer.Ordinal), names.Order(StringComparer.Ordinal));
            for (var i = 0; i < expected.Count; i++)
            {
                Assert.Equal(dates[i], Assert.Single(queue.Entries, entry => entry.Name == expected[i]).SentAt);
            }
        }
        else if ((match = Regex.Match(text, "^the number of waiting suggestions is (\\d+)$")).Success)
        {
            Assert.Equal(F011Text.Int(match.Groups[1].Value), queue.Count);
        }
        else if ((match = Regex.Match(text, "^exactly (.+); it does not list (.+)$")).Success)
        {
            Assert.Equal(F011Text.Names(match.Groups[1].Value).Order(StringComparer.Ordinal), names.Order(StringComparer.Ordinal));
            foreach (var name in F011Text.Names(match.Groups[2].Value))
            {
                Assert.DoesNotContain(name, names);
            }
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the queue check \"{check}\".");
        }
    }

    // ------------------------------------------------------------ the history (FR-017)

    /// <summary>A check of the history as a step writes it after "lists the history: ".</summary>
    public static void History(SuggestionHistoryResult history, string check, Action<object>? subject = null)
    {
        var text = check.Trim();
        var names = history.Entries.Select(entry => entry.Name).ToList();
        Match match;
        if ((match = Regex.Match(text, "^the history entry `([^`]+)` gives (.+)$")).Success)
        {
            var entry = Assert.Single(history.Entries, candidate => candidate.Name == match.Groups[1].Value);
            Decided(entry, match.Groups[2].Value);
            subject?.Invoke(entry);
        }
        else if ((match = Regex.Match(text, "^(?:the history|it) does not list (.+)$")).Success)
        {
            foreach (var name in F011Text.Names(match.Groups[1].Value))
            {
                Assert.DoesNotContain(name, names);
            }
        }
        else if ((match = Regex.Match(text, "^it lists `([^`]+)` with (.+)$")).Success)
        {
            Decided(Assert.Single(history.Entries, entry => entry.Name == match.Groups[1].Value), match.Groups[2].Value);
        }
        else if ((match = Regex.Match(text, "^it has exactly one entry with the name `([^`]+)`, with (.+)$")).Success)
        {
            Decided(Assert.Single(history.Entries, entry => entry.Name == match.Groups[1].Value), match.Groups[2].Value);
        }
        else if ((match = Regex.Match(text, "^it lists exactly (.+), in this order$")).Success)
        {
            Assert.Equal(F011Text.Names(match.Groups[1].Value), names);
        }
        else if ((match = Regex.Match(text, "^(?:it lists )?exactly (.+)$")).Success)
        {
            Assert.Equal(F011Text.Names(match.Groups[1].Value).Order(StringComparer.Ordinal), names.Order(StringComparer.Ordinal));
        }
        else if (text == "it lists nothing")
        {
            Assert.Empty(history.Entries);
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the history check \"{check}\".");
        }
    }

    // ------------------------------------------------------------ custom habits (FR-006)

    /// <summary>A check of an account's custom habits as a step writes it after "lists the custom habits: ".</summary>
    public static void CustomHabits(IReadOnlyList<CustomHabitView> habits, string check)
    {
        var text = check.Trim();
        Match match;
        if ((match = Regex.Match(text, "^it does not list `([^`]+)`$")).Success)
        {
            Assert.DoesNotContain(match.Groups[1].Value, habits.Select(habit => habit.Name));
        }
        else if ((match = Regex.Match(text, "^`([^`]+)` (?:has|is listed with) (.+)$")).Success)
        {
            CustomHabit(Assert.Single(habits, habit => habit.Name == match.Groups[1].Value), match.Groups[2].Value);
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the custom habit check \"{check}\".");
        }
    }

    // ------------------------------------------------------------ privacy (FR-001, FR-022)

    /// <summary>The public properties of a result and their values.</summary>
    public static Dictionary<string, object?> Properties(object value) =>
        value.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetIndexParameters().Length == 0)
            .ToDictionary(property => property.Name, property => property.GetValue(value));

    /// <summary>Every text a result gives: its own text form and each of its property values.</summary>
    public static List<string> TextsOf(object value)
    {
        var texts = new List<string> { value.ToString() ?? string.Empty };
        texts.AddRange(Properties(value).Values.Select(property => property?.ToString() ?? string.Empty));
        return texts;
    }

    /// <summary>
    /// "the sender `e`": the sender is that email. F001 FR-003 keeps an account's email trimmed and in lower case and
    /// treats emails that differ only in case as the same email, so the comparison ignores case.
    /// </summary>
    public static void SenderEmail(string expected, string? actual) =>
        Assert.Equal(expected, actual, StringComparer.OrdinalIgnoreCase);

    /// <summary>"no text it gives contains X": no text of the result contains X (ordinal, e.g. for identifiers).</summary>
    public static void NoTextContains(object value, IEnumerable<string> forbidden) =>
        NoTextContains(value, forbidden.Select(text => new F011Text.ComparedText(text, StringComparison.Ordinal)));

    /// <summary>
    /// "no text it gives contains X, Y or `e`": no text of the result contains any of them; an email literal is searched
    /// ignoring case (F001 FR-003), every other text exactly.
    /// </summary>
    public static void NoTextContains(object value, IEnumerable<F011Text.ComparedText> forbidden) =>
        NoTextContains(TextsOf(value), forbidden);

    /// <summary>No text given contains any of the forbidden texts, each searched with its comparison.</summary>
    public static void NoTextContains(IReadOnlyCollection<string> texts, IEnumerable<F011Text.ComparedText> forbidden)
    {
        foreach (var text in forbidden)
        {
            Assert.DoesNotContain(texts, given => given.Contains(text.Text, text.Comparison));
        }
    }

    /// <summary>What a waiting suggestion read may give (FR-010): the copied fields, the message, the date and the sender.</summary>
    public static readonly string[] WaitingContent =
        ["Id", "Name", "Description", "Category", "Intent", "Icon", "Message", "SentAt", "SentOn", "Sender"];

    /// <summary>What a history entry may give (FR-017): the waiting content plus the decision, its date and the reason.</summary>
    public static readonly string[] DecidedContent =
        ["Id", "Name", "Description", "Category", "Intent", "Icon", "Sender", "Message", "SentAt", "SentOn", "Decision", "DecisionText", "DecidedAt", "DecidedOn", "Reason"];

    /// <summary>
    /// "it gives no identifier of the custom habit `C`, no goal, no record, no note, …": the result gives only the content
    /// FR-010 or FR-017 lists (so no goal, record, note, consistency, figure or goal count), its identifier is not the
    /// custom habit's, and no text it gives contains the custom habit's or a goal's identifier.
    /// </summary>
    public static void NoPrivateData(object value, HabitId customHabit, IEnumerable<Guid> goals)
    {
        var expected = value switch
        {
            WaitingSuggestion => WaitingContent,
            DecidedSuggestion => DecidedContent,
            _ => throw new InvalidOperationException($"\"it\" is a {value.GetType().Name}, not a suggestion."),
        };
        var properties = Properties(value);
        Assert.Equal(expected.Order(StringComparer.Ordinal), properties.Keys.Order(StringComparer.Ordinal));
        Assert.DoesNotContain(properties.Values, property => property is HabitId id && id == customHabit);
        var id = value switch
        {
            WaitingSuggestion waiting => waiting.Id.Value,
            DecidedSuggestion decided => decided.Id.Value,
            _ => Guid.Empty,
        };
        Assert.NotEqual(customHabit.Value, id);
        NoTextContains(value, goals.Append(customHabit.Value).Select(guid => guid.ToString()));
        NoTextContains(value, goals.Append(customHabit.Value).Select(guid => guid.ToString("N")));
    }
}
