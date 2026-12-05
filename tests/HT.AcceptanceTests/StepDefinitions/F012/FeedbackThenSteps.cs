using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F012;
using HT.Application.Feedback;

namespace HT.AcceptanceTests.StepDefinitions.F012;

/// <summary>The Then steps of F012 about results, the feedback list, feedback items and the Open count.</summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class FeedbackThenSteps(F012Context context, F012Arrange arrange)
{
    private const string T = F012Text.T;
    private const string V = F012Text.Value;
    private const string A = F012Text.Actor;

    /// <summary>The use case properties that give the fields "its identifier, the date and time, the topic, the sender email, the message and the state".</summary>
    private static readonly HashSet<string> EntryFields =
    [
        nameof(FeedbackItem.Id),
        nameof(FeedbackItem.SentOn),
        nameof(FeedbackItem.SentAtTime),
        nameof(FeedbackItem.SentAt),
        nameof(FeedbackItem.Topic),
        nameof(FeedbackItem.TopicText),
        nameof(FeedbackItem.SenderEmail),
        nameof(FeedbackItem.Message),
        nameof(FeedbackItem.State),
        nameof(FeedbackItem.StateText),
    ];

    /// <summary>The entry's fields plus the internal note ("no note" when none).</summary>
    private static readonly HashSet<string> ReadFields = [.. EntryFields, nameof(FeedbackDetails.InternalNote)];

    private IReadOnlyList<FeedbackItem> WhenList =>
        context.FeedbackList ?? throw new InvalidOperationException($"The item's When step gave no feedback list: \"{context.Result?.Message}\".");

    // ------------------------------------------------------------ the result

    [Then("^the result is \"(.*)\"$")]
    public void ThenTheResultIs(string expected)
    {
        var result = context.Result ?? throw new InvalidOperationException("The item's When step ran no use case.");
        Assert.Equal(expected, result.Message);
    }

    // ------------------------------------------------------------ the list the When step read

    [Then("^it lists the items? from (" + F012Text.NameList + ")$")]
    public void ThenItListsTheItemsFrom(string emails)
    {
        arrange.AtThenTime();
        foreach (var email in F012Text.Names(emails))
        {
            Assert.True(F012Arrange.ListsItemFrom(WhenList, email), $"The list has no item from `{email}`.");
        }
    }

    [Then("^it lists the item from `([^`]+)` with the message \"([^\"]*)\"$")]
    public void ThenItListsTheItemFromWithTheMessage(string email, string message)
    {
        arrange.AtThenTime();
        F012Arrange.ItemFrom(WhenList, email, message);
    }

    [Then("^it does not list the item from `([^`]+)`$")]
    public void ThenItDoesNotListTheItemFrom(string email)
    {
        arrange.AtThenTime();
        Assert.False(F012Arrange.ListsItemFrom(WhenList, email), $"The list has an item from `{email}`.");
    }

    [Then("^the item from `([^`]+)` comes before the item from `([^`]+)`$")]
    public void ThenTheItemComesBefore(string first, string second)
    {
        arrange.AtThenTime();
        var items = WhenList.ToList();
        var firstIndex = items.IndexOf(F012Arrange.ItemFrom(items, first));
        var secondIndex = items.IndexOf(F012Arrange.ItemFrom(items, second));
        Assert.True(firstIndex < secondIndex, $"The item from `{first}` is at {firstIndex}, the item from `{second}` at {secondIndex}.");
    }

    // ------------------------------------------------------------ a list read by a Then step

    [Then("^((?:at " + T + " )?)(" + A + ") lists feedback((?: with the filter (?:Open|Resolved|All))?): (.+)$")]
    public async Task ThenListsFeedback(string at, string actor, string withFilter, string rest)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var filter = F012Text.FilterIn(withFilter);
        var items = await arrange.FeedbackListAsync(
            filter is null ? FeedbackFilter.Open : F012Text.FeedbackFilterOf(filter),
            null,
            await arrange.ActorAsync(actor));
        Match match;
        if ((match = Regex.Match(rest, "^it does not list the item from `([^`]+)`$")).Success)
        {
            Assert.False(F012Arrange.ListsItemFrom(items, match.Groups[1].Value), $"The list has an item from `{match.Groups[1].Value}`.");
        }
        else if ((match = Regex.Match(rest, "^it lists the item from `([^`]+)` with the message \"([^\"]*)\"$")).Success)
        {
            F012Arrange.ItemFrom(items, match.Groups[1].Value, match.Groups[2].Value);
        }
        else if ((match = Regex.Match(rest, "^the entry of the item from `([^`]+)` gives exactly its identifier, (.+), and nothing else$")).Success)
        {
            var entry = F012Arrange.ItemFrom(items, match.Groups[1].Value);
            Assert.NotEqual(Guid.Empty, entry.Id.Value);
            F012Checks.Feedback(entry, F012Text.FeedbackFields(match.Groups[2].Value));
            F012Checks.NothingElse(entry, EntryFields);
            context.CheckedEntry = entry;
        }
        else if ((match = Regex.Match(rest, "^the list gives exactly (\\w+) entries, and the item from `([^`]+)` with the message \"([^\"]*)\" gives (.+)$")).Success)
        {
            Assert.Equal(F012Text.Count(match.Groups[1].Value), items.Count);
            F012Checks.Feedback(F012Arrange.ItemFrom(items, match.Groups[2].Value, match.Groups[3].Value), F012Text.FeedbackFields(match.Groups[4].Value));
        }
        else if ((match = Regex.Match(rest, "^the item from `([^`]+)`(?: with the message \"([^\"]*)\")? gives (.+)$")).Success)
        {
            var entry = F012Arrange.ItemFrom(items, match.Groups[1].Value, match.Groups[2].Success ? match.Groups[2].Value : null);
            F012Checks.Feedback(entry, F012Text.FeedbackFields(match.Groups[3].Value));
            context.CheckedEntry = entry;
        }
        else
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }
    }

    [Then("^listing feedback((?: with the filter (?:Open|Resolved|All))?)((?:(?: and| with) the search \"[^\"]*\")?) (.+)$")]
    public async Task ThenListingFeedback(string withFilter, string withSearch, string rest)
    {
        arrange.AtThenTime();
        var filter = F012Text.FilterIn(withFilter);
        var items = await arrange.FeedbackListAsync(
            filter is null ? FeedbackFilter.Open : F012Text.FeedbackFilterOf(filter),
            F012Text.QuotedIn(withSearch));
        Match match;
        if ((match = Regex.Match(rest, "^lists the item from `([^`]+)` with the state \"([^\"]*)\"$")).Success)
        {
            Assert.Equal(match.Groups[2].Value, F012Arrange.ItemFrom(items, match.Groups[1].Value).StateText);
        }
        else if ((match = Regex.Match(rest, "^lists the item from `([^`]+)` and does not list the item from `([^`]+)`$")).Success)
        {
            Assert.True(F012Arrange.ListsItemFrom(items, match.Groups[1].Value), $"The list has no item from `{match.Groups[1].Value}`.");
            Assert.False(F012Arrange.ListsItemFrom(items, match.Groups[2].Value), $"The list has an item from `{match.Groups[2].Value}`.");
        }
        else if ((match = Regex.Match(rest, "^lists neither the item from `([^`]+)` nor the item from `([^`]+)`$")).Success)
        {
            Assert.False(F012Arrange.ListsItemFrom(items, match.Groups[1].Value), $"The list has an item from `{match.Groups[1].Value}`.");
            Assert.False(F012Arrange.ListsItemFrom(items, match.Groups[2].Value), $"The list has an item from `{match.Groups[2].Value}`.");
        }
        else if ((match = Regex.Match(rest, "^lists the item from `([^`]+)`$")).Success)
        {
            Assert.True(F012Arrange.ListsItemFrom(items, match.Groups[1].Value), $"The list has no item from `{match.Groups[1].Value}`.");
        }
        else if ((match = Regex.Match(rest, "^does not list the item from `([^`]+)`$")).Success)
        {
            Assert.False(F012Arrange.ListsItemFrom(items, match.Groups[1].Value), $"The list has an item from `{match.Groups[1].Value}`.");
        }
        else
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }
    }

    // ------------------------------------------------------------ reading an item in a Then step

    [Then("^(" + A + ") reads the item from `([^`]+)`: it gives (.+)$")]
    public async Task ThenReadsTheItem(string actor, string email, string rest)
    {
        arrange.AtThenTime();
        var details = await arrange.FeedbackDetailsAsync(await arrange.FeedbackIdAsync(email), await arrange.ActorAsync(actor));
        context.CheckedDetails = details;
        if (rest == "the same fields and \"no note\", and nothing else")
        {
            var entry = context.CheckedEntry ?? throw new InvalidOperationException("No earlier step checked the item's entry.");
            F012Checks.SameFields(entry, details);
            Assert.Null(details.InternalNote);
            F012Checks.NothingElse(details, ReadFields);
            return;
        }

        F012Checks.Feedback(details, F012Text.FeedbackFields(rest));
    }

    [Then("^reading the item from `([^`]+)`((?: with the message \"[^\"]*\")?) gives (.+)$")]
    public async Task ThenReadingTheItemGives(string email, string withMessage, string rest)
    {
        arrange.AtThenTime();
        var details = await arrange.FeedbackDetailsAsync(await arrange.FeedbackIdAsync(email, F012Text.QuotedIn(withMessage)));
        F012Checks.Feedback(details, F012Text.FeedbackFields(rest));
    }

    [Then("^neither result contains (.+)$")]
    public void ThenNeitherResultContains(string texts)
    {
        var entry = context.CheckedEntry ?? throw new InvalidOperationException("No earlier step checked a feedback entry.");
        var details = context.CheckedDetails ?? throw new InvalidOperationException("No earlier step read a feedback item.");
        var list = F012Text.Quoted(texts);
        Assert.NotEmpty(list);
        F012Checks.ContainsNone(entry, list);
        F012Checks.ContainsNone(details, list);
    }

    // ------------------------------------------------------------ the demo feedback and the Open count

    [Then("^the list gives exactly these entries, in this order:$")]
    public void ThenTheListGivesExactlyTheseEntries(DataTable table)
    {
        arrange.AtThenTime();
        var items = WhenList;
        Assert.Equal(table.Rows.Count, items.Count);
        for (var index = 0; index < table.Rows.Count; index++)
        {
            var row = table.Rows[index];
            var fields = new List<F012Text.Field>
            {
                new("date and time", row["date and time"].Trim().Trim('`')),
                new("topic", F012Text.TextOf(row["topic"])),
                new("sender email", F012Text.TextOf(row["sender email"])),
                new("message", F012Text.TextOf(row["message"])),
                new("state", F012Text.TextOf(row["state"])),
            };
            F012Checks.Feedback(items[index], fields);
        }
    }

    [Then("^it is (\\d+)$")]
    public void ThenItIs(string count)
    {
        Assert.True(context.OpenCount is not null, $"The item's When step gave no Open count: \"{context.Result?.Message}\".");
        Assert.Equal(F012Text.Int(count), context.OpenCount);
    }
}
