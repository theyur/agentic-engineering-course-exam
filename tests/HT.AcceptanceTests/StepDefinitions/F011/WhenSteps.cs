using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The When steps of F011: each runs one use case and keeps what it gave for the Then steps.</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class WhenSteps(F011Context context, F011Arrange arrange)
{
    private const string T = F011Text.T;
    private const string Actor = F011Text.Actor;
    private const string Identifier =
        "`[^`]+`|the identifier of the catalog habit `[^`]+`|the identifier of `[^`]+`|an identifier that the test creates and that belongs to no habit";

    private F011Driver Driver => arrange.Driver;

    private static string? EmailOf(string actor)
    {
        var match = Regex.Match(actor.Trim(), "^`([^`]+)`$");
        return match.Success ? match.Groups[1].Value : null;
    }

    // ------------------------------------------------------------ suggesting (FR-001 to FR-007)

    [When("^at (" + T + ") (" + Actor + ") suggests (" + Identifier + ") (with no message|with the message .+)$")]
    public async Task WhenAtTimeSuggests(string time, string actor, string identifier, string message)
    {
        arrange.At(time);
        await SuggestsAsync(actor, identifier, message);
    }

    [When("^(" + Actor + ") suggests (" + Identifier + ") (with no message|with the message .+)$")]
    public async Task WhenSuggests(string actor, string identifier, string message)
    {
        arrange.AtReadTime();
        await SuggestsAsync(actor, identifier, message);
    }

    private async Task SuggestsAsync(string actor, string identifier, string message)
    {
        var user = await arrange.ActorAsync(actor);
        var habit = arrange.HabitIdentifierOf(identifier, EmailOf(actor));
        var result = await Driver.SuggestAsync(user, habit, F011Text.MessageOf(message));
        context.Outcome = new F011Outcome("suggest", result.Outcome == SuggestOutcome.Sent, result.Message);
    }

    // ------------------------------------------------------------ custom habits (slice 2)

    [When("^(" + Actor + ") lists the custom habits$")]
    public async Task WhenListsTheCustomHabits(string actor)
    {
        arrange.AtReadTime();
        var result = await Driver.ListCustomHabitsAsync(await arrange.ActorAsync(actor));
        context.CustomHabitList = result;
        context.Outcome = new F011Outcome("list custom habits", result.Outcome == CustomHabitListOutcome.Found, result.Message);
    }

    [When("^(" + Actor + ") reads the custom habit with the identifier of `([^`]+)`$")]
    public async Task WhenReadsTheCustomHabit(string actor, string habit)
    {
        arrange.AtReadTime();
        var result = await Driver.GetCustomHabitAsync(await arrange.ActorAsync(actor), arrange.CustomHabitNamed(habit).Id);
        context.Outcome = new F011Outcome("read custom habit", result.Outcome == CustomHabitOutcome.Found, result.Message);
    }

    [When("^(" + Actor + ") edits the custom habit with the identifier of `([^`]+)` to (.+)$")]
    public async Task WhenEditsTheCustomHabitWithTheIdentifier(string actor, string habit, string changes)
    {
        arrange.AtReadTime();
        var result = await arrange.EditCustomHabitAsync(await arrange.ActorAsync(actor), arrange.CustomHabitNamed(habit), changes);
        context.Outcome = new F011Outcome("edit custom habit", result.Outcome == CustomHabitEditOutcome.Saved, result.Message);
    }

    [When("^(" + Actor + ") deletes the custom habit with the identifier of `([^`]+)`$")]
    public async Task WhenDeletesTheCustomHabitWithTheIdentifier(string actor, string habit)
    {
        arrange.AtReadTime();
        var result = await Driver.DeleteCustomHabitAsync(await arrange.ActorAsync(actor), arrange.CustomHabitNamed(habit).Id);
        context.Outcome = new F011Outcome("delete custom habit", result.Outcome == CustomHabitDeleteOutcome.Deleted, result.Message);
    }

    [When("^at (" + T + ") `([^`]+)` edits the custom habit `([^`]+)` to (.+)$")]
    public async Task WhenAtTimeEditsTheCustomHabit(string time, string email, string habit, string changes)
    {
        arrange.At(time);
        var result = await arrange.EditCustomHabitAsync(await arrange.AccountAsync(email), arrange.CustomHabit(email, habit), changes);
        context.Outcome = new F011Outcome("edit custom habit", result.Outcome == CustomHabitEditOutcome.Saved, result.Message);
    }

    [When("^at (" + T + ") `([^`]+)` deletes the custom habit `([^`]+)`$")]
    public async Task WhenAtTimeDeletesTheCustomHabit(string time, string email, string habit)
    {
        arrange.At(time);
        var result = await Driver.DeleteCustomHabitAsync(await arrange.AccountAsync(email), arrange.CustomHabit(email, habit).Id);
        context.Outcome = new F011Outcome("delete custom habit", result.Outcome == CustomHabitDeleteOutcome.Deleted, result.Message);
    }

    [When("^each of ((?:`[^`]+`(?:, | and )?)+) lists the custom habits$")]
    public async Task WhenEachListsTheCustomHabits(string emails)
    {
        arrange.AtReadTime();
        foreach (var email in F011Text.Emails(emails))
        {
            context.HabitLists[email] = await arrange.CustomHabitsAsync(email);
        }
    }

    [When("^each of (`demo\\d+@example\\.com` to `demo\\d+@example\\.com`) signs in and lists the custom habits$")]
    public async Task WhenEachSignsInAndListsTheCustomHabits(string emails)
    {
        arrange.AtReadTime();
        foreach (var email in F011Text.Emails(emails))
        {
            var user = await arrange.SignInAsync(email, F011Text.DemoPassword);
            var result = await Driver.ListCustomHabitsAsync(user);
            Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"`{email}` listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
            context.HabitLists[email] = result.Habits;
        }
    }

    // ------------------------------------------------------------ the queue and the history (FR-010, FR-017)

    [When("^(" + Actor + ") lists the queue$")]
    public async Task WhenListsTheQueue(string actor)
    {
        arrange.AtReadTime();
        var result = await Driver.ListQueueAsync(await arrange.ActorAsync(actor));
        context.Outcome = new F011Outcome("list queue", result.Outcome == SuggestionQueueOutcome.Found, result.Message);
        context.WhenList = "queue";
        if (result.Outcome == SuggestionQueueOutcome.Found)
        {
            context.Queue = result;
        }
    }

    [When("^(" + Actor + ") lists the history$")]
    public async Task WhenListsTheHistory(string actor)
    {
        arrange.AtReadTime();
        var result = await Driver.ListHistoryAsync(await arrange.ActorAsync(actor));
        context.Outcome = new F011Outcome("list history", result.Outcome == SuggestionHistoryOutcome.Found, result.Message);
        context.WhenList = "history";
        if (result.Outcome == SuggestionHistoryOutcome.Found)
        {
            context.History = result;
        }
    }

    /// <summary>"reads the waiting suggestion `C`": with the identifier of the queue entry `C`, taken from the queue now.</summary>
    [When("^(" + Actor + ") reads the waiting suggestion `([^`]+)`$")]
    public async Task WhenReadsTheWaitingSuggestion(string actor, string habit)
    {
        arrange.AtReadTime();
        var entry = await arrange.QueueEntryAsync(habit);
        await ReadsAsync(actor, entry.Id);
    }

    [When("^(" + Actor + ") reads the waiting suggestion with (an unknown identifier|that identifier)$")]
    public async Task WhenReadsTheWaitingSuggestionWith(string actor, string identifier)
    {
        arrange.AtReadTime();
        var id = identifier == "that identifier"
            ? (context.TakenEntry ?? throw new InvalidOperationException("No step took the identifier of a queue entry.")).Id
            : new HabitSuggestionId(Guid.NewGuid());
        await ReadsAsync(actor, id);
    }

    private async Task ReadsAsync(string actor, HabitSuggestionId id)
    {
        var result = await Driver.GetWaitingAsync(await arrange.ActorAsync(actor), id);
        context.Outcome = new F011Outcome("read waiting suggestion", result.Outcome == WaitingSuggestionOutcome.Found, result.Message);
        context.Subject = result.Suggestion;
    }

    // ------------------------------------------------------------ deciding (FR-012 to FR-016)

    [When("^at (" + T + ") (" + Actor + ") (approves|saves|rejects)\\b(.*)$")]
    public async Task WhenAtTimeDecides(string time, string actor, string verb, string phrase)
    {
        arrange.At(time);
        var spec = F011Text.Decision(verb, phrase);
        context.Outcome = await arrange.DecideAsync(await arrange.ActorAsync(actor), spec);
    }

    // ------------------------------------------------------------ catalog administration (slice 2)

    [When("^at (" + T + ") the item's administrator edits the catalog habit `([^`]+)` to the name `([^`]+)` and unpublishes `([^`]+)`$")]
    public async Task WhenAtTimeEditsTheCatalogHabitAndUnpublishes(string time, string habit, string name, string unpublished)
    {
        arrange.At(time);
        var administrator = await arrange.ItemAdministratorAsync();
        var id = await arrange.CatalogHabitIdAsync(habit);
        var current = await arrange.CatalogDetailsAsync(id);
        var edited = await Driver.EditCatalogHabitAsync(administrator, id, new CatalogHabitInput
        {
            Name = name,
            Description = current.Description,
            Category = current.Category,
            Intent = current.Intent,
            Icon = current.Icon,
            SuggestedStartingGoals = current.SuggestedStartingGoals.Select(InputOf).ToList(),
        });
        Assert.True(edited.Outcome == CatalogHabitEditOutcome.Saved, $"Editing `{habit}` gave {edited.Outcome}: \"{edited.Message}\".");
        context.CatalogHabits[name] = id;
        var result = await Driver.UnpublishAsync(administrator, await arrange.CatalogHabitIdAsync(unpublished));
        context.Unpublish = result;
        context.Outcome = new F011Outcome("unpublish", result.Outcome == CatalogHabitUnpublishOutcome.Unpublished, result.Message);
    }

    private static SuggestedStartingGoalInput InputOf(SuggestedStartingGoalView view) => new()
    {
        BuildOrReduce = view.BuildOrReduce,
        Measurement = view.Measurement,
        Amount = view.Amount,
        CountUnit = view.CountUnit,
        DurationUnit = view.DurationUnit,
        ScheduleKind = view.ScheduleKind,
        Days = view.Days,
        Times = view.Times,
        Period = view.Period,
        IsMarked = view.IsMarked,
    };

    [When("^at (" + T + ") the item's administrator publishes `([^`]+)`$")]
    public async Task WhenAtTimePublishes(string time, string habit)
    {
        arrange.At(time);
        var result = await Driver.PublishAsync(await arrange.ItemAdministratorAsync(), await arrange.CatalogHabitIdAsync(habit));
        context.Outcome = new F011Outcome("publish", result.Outcome == CatalogHabitPublishOutcome.Published, result.Message);
    }

    [When("^at (" + T + ") the item's administrator unpublishes `([^`]+)` without confirming$")]
    public async Task WhenAtTimeUnpublishesWithoutConfirming(string time, string habit)
    {
        arrange.At(time);
        var result = await Driver.UnpublishAsync(await arrange.ItemAdministratorAsync(), await arrange.CatalogHabitIdAsync(habit), false);
        context.Unpublish = result;
        context.Outcome = new F011Outcome("unpublish", result.Outcome == CatalogHabitUnpublishOutcome.Unpublished, result.Message);
    }

    // ------------------------------------------------------------ the public catalog (slice 2)

    [When("^the anonymous visitor browses the catalog$")]
    public async Task WhenTheAnonymousVisitorBrowses()
    {
        arrange.AtReadTime();
        context.Browsed = await arrange.BrowseAsync(ActingUser.Anonymous);
    }

    [When("^the anonymous visitor browses the catalog and searches the catalog for \"([^\"]*)\"$")]
    public async Task WhenTheAnonymousVisitorBrowsesAndSearches(string search)
    {
        arrange.AtReadTime();
        context.Browsed = await arrange.BrowseAsync(ActingUser.Anonymous);
        context.Searched = await arrange.BrowseAsync(ActingUser.Anonymous, search);
    }

    // ------------------------------------------------------------ demo suggestion loading (FR-030)

    [When("^demo suggestion loading runs at (" + T + ") (with no demo password|with the demo password `[^`]*`)$")]
    public async Task WhenDemoSuggestionLoadingRuns(string time, string password)
    {
        arrange.At(time);
        context.DemoSuggestions = await Driver.LoadDemoSuggestionsAsync(F011Text.PasswordOf(password));
    }
}
