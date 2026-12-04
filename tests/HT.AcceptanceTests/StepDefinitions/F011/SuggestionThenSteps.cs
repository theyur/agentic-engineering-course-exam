using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Suggestions;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The Then steps of F011 about the queue, a waiting suggestion read and the history (FR-010, FR-011, FR-017, FR-022).</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class SuggestionThenSteps(F011Context context, F011Arrange arrange)
{
    private const string Actor = F011Text.Actor;

    private F011Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ the queue

    [Then("^(" + Actor + ") lists the queue: (.+)$")]
    public async Task ThenListsTheQueue(string actor, string check)
    {
        arrange.AtReadTime();
        var queue = await arrange.QueueAsync(await arrange.ActorAsync(actor));
        context.Queue = queue;
        F011Checks.Queue(queue, check);
    }

    [Then("^(" + Actor + ") lists the queue, which gives \"([^\"]*)\"$")]
    public async Task ThenListsTheQueueWhichGives(string actor, string expected)
    {
        arrange.AtReadTime();
        var result = await Driver.ListQueueAsync(await arrange.ActorAsync(actor));
        Assert.NotEqual(SuggestionQueueOutcome.Found, result.Outcome);
        Assert.Equal(expected, result.Message);
    }

    /// <summary>"the queue entry `C` gives …", "the queue does not list `C`", "the number of waiting suggestions is …": of the queue read last.</summary>
    [Then("^(the queue entry `[^`]+` gives .+|the queue does not list `[^`]+`|the number of waiting suggestions is .+)$")]
    public void ThenTheQueue(string check)
    {
        F011Checks.Queue(context.Queue ?? throw new InvalidOperationException("No step read the queue."), check);
    }

    // ------------------------------------------------------------ the history

    [Then("^(" + Actor + ") lists the history: (.+)$")]
    public async Task ThenListsTheHistory(string actor, string check)
    {
        arrange.AtReadTime();
        var history = await arrange.HistoryAsync(await arrange.ActorAsync(actor));
        context.History = history;
        F011Checks.History(history, check, entry => context.Subject = entry);
    }

    /// <summary>"the history entry `C` gives …", "the history does not list `C`": of the history read last.</summary>
    [Then("^(the history entry `[^`]+` gives .+|the history does not list `[^`]+`)$")]
    public void ThenTheHistory(string check)
    {
        F011Checks.History(context.History ?? throw new InvalidOperationException("No step read the history."), check, entry => context.Subject = entry);
    }

    [Then("^it lists exactly (.+), in this order$")]
    public void ThenItListsExactlyInThisOrder(string names)
    {
        Assert.Equal("history", context.WhenList);
        F011Checks.History(context.History ?? throw new InvalidOperationException("The When step read no history."), $"it lists exactly {names}, in this order");
    }

    /// <summary>"`A` comes before `B`" (and ", and `B` comes before `C`"): in the list the When step read.</summary>
    [Then("^(`[^`]+` comes before `[^`]+`.*)$")]
    public void ThenComesBefore(string order)
    {
        var names = context.WhenList switch
        {
            "queue" => (context.Queue ?? throw new InvalidOperationException("The When step read no queue.")).Entries.Select(entry => entry.Name).ToList(),
            "history" => (context.History ?? throw new InvalidOperationException("The When step read no history.")).Entries.Select(entry => entry.Name).ToList(),
            _ => throw new InvalidOperationException("The When step read neither the queue nor the history."),
        };
        var pairs = Regex.Matches(order, "`([^`]+)` comes before `([^`]+)`").ToList();
        F011Text.RequireOnlySeparators(Regex.Replace(order, "`[^`]+` comes before `[^`]+`", string.Empty), order);
        Assert.NotEmpty(pairs);
        foreach (var pair in pairs)
        {
            var first = pair.Groups[1].Value;
            var second = pair.Groups[2].Value;
            Assert.Single(names, name => name == first);
            Assert.Single(names, name => name == second);
            Assert.True(names.IndexOf(first) < names.IndexOf(second), $"`{first}` does not come before `{second}`: {string.Join(", ", names)}.");
        }
    }

    // ------------------------------------------------------------ a waiting suggestion read

    [Then("^(" + Actor + ") reads the waiting suggestion with that identifier, which gives \"([^\"]*)\"$")]
    public async Task ThenReadsTheWaitingSuggestionWithThatIdentifier(string actor, string expected)
    {
        arrange.AtReadTime();
        var entry = context.TakenEntry ?? throw new InvalidOperationException("No step took the identifier of a queue entry.");
        var result = await Driver.GetWaitingAsync(await arrange.ActorAsync(actor), entry.Id);
        Assert.NotEqual(WaitingSuggestionOutcome.Found, result.Outcome);
        Assert.Null(result.Suggestion);
        Assert.Equal(expected, result.Message);
    }

    /// <summary>"it gives the name …, … and the sender …": the waiting suggestion the When step read.</summary>
    [Then("^it gives (the .+)$")]
    public void ThenItGives(string fields)
    {
        Assert.True(context.Outcome is { UseCase: "read waiting suggestion", Succeeded: true }, $"Reading the waiting suggestion gave \"{context.Outcome?.Message}\".");
        var suggestion = Assert.IsType<WaitingSuggestion>(context.Subject);
        F011Checks.Waiting(suggestion, fields);
    }

    /// <summary>
    /// "it gives no identifier of the custom habit `C`, no goal, no record, no note, …": the waiting suggestion read, or
    /// the history entry named last, gives only FR-010's (or FR-017's) content and nothing that identifies the custom
    /// habit or its goals.
    /// </summary>
    [Then("^it gives no identifier of the custom habit `([^`]+)`, (.+)$")]
    public void ThenItGivesNoPrivateData(string habit, string rest)
    {
        Assert.Matches("^no goal, no record, no note(?:, no consistency and nothing about whether goals use the custom habit| and no community figure)$", rest);
        var subject = context.Subject ?? throw new InvalidOperationException("No step named a suggestion.");
        var customHabit = arrange.CustomHabitNamed(habit);
        var goals = context.Goals.Where(goal => goal.HabitId == customHabit.Id).Select(goal => goal.Id.Value).ToList();
        Assert.NotEmpty(goals);
        F011Checks.NoPrivateData(subject, customHabit.Id, goals);
    }

    [Then("^no text it gives contains (.+)$")]
    public void ThenNoTextItGivesContains(string texts)
    {
        F011Checks.NoTextContains(context.Subject ?? throw new InvalidOperationException("No step named a suggestion."), F011Text.ComparedTexts(texts));
    }

    /// <summary>AC-047: "reading the waiting suggestion `A` gives the sender S, `B` the sender S2, and `C` the sender S3".</summary>
    [Then("^reading the waiting suggestion (.+)$")]
    public async Task ThenReadingTheWaitingSuggestion(string pairs)
    {
        arrange.AtReadTime();
        var pattern = new Regex("`(?<habit>[^`]+)`(?: gives)? the sender (?<sender>\"[^\"]*\"|`[^`]+`)", RegexOptions.CultureInvariant);
        var matches = pattern.Matches(pairs).ToList();
        F011Text.RequireOnlySeparators(pattern.Replace(pairs, string.Empty), pairs);
        Assert.NotEmpty(matches);
        foreach (var match in matches)
        {
            var entry = await arrange.QueueEntryAsync(match.Groups["habit"].Value);
            var sender = (await arrange.WaitingAsync(entry.Id)).Sender;
            var expected = match.Groups["sender"].Value;
            if (F011Text.IsEmailLiteral(expected))
            {
                F011Checks.SenderEmail(F011Text.TextOf(expected), sender);
            }
            else
            {
                Assert.Equal(F011Text.TextOf(expected), sender);
            }
        }
    }

    /// <summary>AC-055: every waiting suggestion of the queue read, and every history entry, names only the senders given.</summary>
    [Then("^(" + Actor + ") reads each waiting suggestion of the queue and lists the history: no sender is other than (.+)$")]
    public async Task ThenNoSenderIsOtherThan(string actor, string senders)
    {
        arrange.AtReadTime();
        var administrator = await arrange.ActorAsync(actor);
        var allowed = F011Text.ComparedTexts(senders);
        foreach (var entry in (await arrange.QueueAsync(administrator)).Entries)
        {
            var sender = (await arrange.WaitingAsync(entry.Id, administrator)).Sender;
            Assert.True(allowed.Any(text => text.Matches(sender)), $"The waiting suggestion `{entry.Name}` names the sender \"{sender}\".");
        }

        foreach (var entry in (await arrange.HistoryAsync(administrator)).Entries)
        {
            Assert.True(allowed.Any(text => text.Matches(entry.Sender)), $"The history entry `{entry.Name}` names the sender \"{entry.Sender}\".");
        }
    }
}
