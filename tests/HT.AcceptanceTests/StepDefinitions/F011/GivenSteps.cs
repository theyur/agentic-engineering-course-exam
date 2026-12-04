using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Community;
using HT.Application.Habits;
using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The Given steps of F011: accounts, custom and catalog habits, goals, suggestions, decisions and demo tasks.</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class GivenSteps(F011Context context, F011Arrange arrange)
{
    private const string T = F011Text.T;
    private const string D = F011Text.D;

    private F011Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ accounts

    [Given("^the registered user `([^`]+)`$")]
    [Given("^the registered user `([^`]+)` with no name$")]
    public async Task GivenTheRegisteredUser(string email)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email);
    }

    [Given("^the registered user `([^`]+)` with the name \"([^\"]*)\"$")]
    public async Task GivenTheRegisteredUserWithTheName(string email, string name)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, name: name);
    }

    [Given("^the registered user `([^`]+)` in `([^`]+)`$")]
    public async Task GivenTheRegisteredUserInZone(string email, string timeZone)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, timeZone);
    }

    [Given("^the item's administrator$")]
    public async Task GivenTheItemsAdministrator()
    {
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(arrange.ItemAdministratorEmail);
    }

    [Given("^the administrator `([^`]+)`$")]
    public async Task GivenTheAdministrator(string email)
    {
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(email);
    }

    [Given("^at (" + T + ") `([^`]+)` changes the account name to \"([^\"]*)\"$")]
    public async Task GivenAtTimeChangesTheAccountName(string time, string email, string name)
    {
        arrange.At(time);
        var result = await Driver.ChangeNameAsync(await arrange.AccountAsync(email), name);
        Assert.True(result.Outcome == NameChangeOutcome.Changed, $"Changing the account name gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^`([^`]+)` takes part as \"([^\"]*)\"$")]
    public async Task GivenTakesPartAs(string email, string name)
    {
        arrange.AtSetupTime();
        var result = await Driver.SaveParticipationAsync(await arrange.AccountAsync(email), true, name);
        Assert.True(result.Outcome == ParticipationSaveOutcome.Saved, $"Taking part as \"{name}\" gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ custom habits

    [Given("^the custom habit `([^`]+)` of `([^`]+)`$")]
    public async Task GivenTheCustomHabit(string habit, string owner)
    {
        await arrange.CreateCustomHabitAsync(owner, habit);
    }

    // The description is a group that always takes part (empty when the step leaves it out): Reqnroll drops a
    // capturing group that takes no part in the match.
    [Given("^the custom habit `([^`]+)` \\((\\w+), (\\w+), `([^`]+)`((?:, \"[^\"]*\")?)\\) of `([^`]+)`$")]
    public async Task GivenTheCustomHabitWithFields(string habit, string category, string intent, string icon, string description, string owner)
    {
        await arrange.CreateCustomHabitAsync(
            owner,
            habit,
            Enum.Parse<Category>(category),
            Enum.Parse<Intent>(intent),
            icon,
            description.Length == 0 ? null : F011Text.Quoted(description).Single());
    }

    private static readonly Regex HabitItem = new(
        "`(?<name>[^`]+)`(?: \\((?<category>\\w+), (?<intent>\\w+), `(?<icon>[^`]+)`(?:, \"(?<description>[^\"]*)\")?\\))?",
        RegexOptions.CultureInvariant);

    /// <summary>"the custom habits `A` and `B` of `x`", or with fields: "`A` (Body, Build, `icon`, "description"), `B` (…) and `C` (…)".</summary>
    [Given("^the custom habits (.+) of `([^`]+)`$")]
    public async Task GivenTheCustomHabits(string habits, string owner)
    {
        var items = HabitItem.Matches(habits).ToList();
        F011Text.RequireOnlySeparators(HabitItem.Replace(habits, string.Empty), habits);
        Assert.True(items.Count > 1, $"\"{habits}\" names fewer than two custom habits.");
        foreach (var item in items)
        {
            if (item.Groups["category"].Success)
            {
                await arrange.CreateCustomHabitAsync(
                    owner,
                    item.Groups["name"].Value,
                    Enum.Parse<Category>(item.Groups["category"].Value),
                    Enum.Parse<Intent>(item.Groups["intent"].Value),
                    item.Groups["icon"].Value,
                    item.Groups["description"].Success ? item.Groups["description"].Value : null);
            }
            else
            {
                await arrange.CreateCustomHabitAsync(owner, item.Groups["name"].Value);
            }
        }
    }

    /// <summary>"`x` edits the custom habit `C` to …" in a Given step with no time: at the read time; it succeeds.</summary>
    [Given("^`([^`]+)` edits the custom habit `([^`]+)` to (.+)$")]
    public async Task GivenEditsTheCustomHabit(string email, string habit, string changes)
    {
        arrange.AtReadTime();
        await EditsAsync(email, habit, changes);
    }

    [Given("^at (" + T + ") `([^`]+)` edits the custom habit `([^`]+)` to (.+)$")]
    public async Task GivenAtTimeEditsTheCustomHabit(string time, string email, string habit, string changes)
    {
        arrange.At(time);
        await EditsAsync(email, habit, changes);
    }

    private async Task EditsAsync(string email, string habit, string changes)
    {
        var result = await arrange.EditCustomHabitAsync(await arrange.AccountAsync(email), arrange.CustomHabit(email, habit), changes);
        Assert.True(result.Outcome == CustomHabitEditOutcome.Saved, $"Editing `{habit}` gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") `([^`]+)` deleted the custom habit `([^`]+)`$")]
    public async Task GivenAtTimeDeletedTheCustomHabit(string time, string email, string habit)
    {
        arrange.At(time);
        var result = await Driver.DeleteCustomHabitAsync(await arrange.AccountAsync(email), arrange.CustomHabit(email, habit).Id);
        Assert.True(result.Outcome == CustomHabitDeleteOutcome.Deleted, $"Deleting `{habit}` gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ catalog habits

    [Given("^the ((?:Draft |Unpublished )?)catalog habit `([^`]+)`$")]
    public async Task GivenTheCatalogHabit(string state, string habit)
    {
        await arrange.CreateCatalogHabitAsync(habit, StateOf(state));
    }

    [Given("^the ((?:Draft |Unpublished )?)catalog habit `([^`]+)`, created by `([^`]+)`$")]
    public async Task GivenTheCatalogHabitCreatedBy(string state, string habit, string administrator)
    {
        await arrange.CreateCatalogHabitAsync(habit, StateOf(state), administrator);
    }

    private static CatalogHabitState StateOf(string prefix) => prefix.Trim() switch
    {
        "" => CatalogHabitState.Published,
        "Draft" => CatalogHabitState.Draft,
        _ => CatalogHabitState.Unpublished,
    };

    // ------------------------------------------------------------ goals and records

    [Given("^a daily goal on the custom habit `([^`]+)`, created at (the setup time|" + T + ")$")]
    public async Task GivenADailyGoal(string habit, string time)
    {
        var createdAt = time == "the setup time" ? F011Text.SetupTime : F011Text.Instant(time);
        await arrange.DailyGoalAsync(arrange.CustomHabitNamed(habit), createdAt);
    }

    [Given("^the goal's owner records Yes for (each date from (?:" + D + ") to (?:" + D + ")|" + D + ") with (no note|the note \"[^\"]*\")$")]
    public async Task GivenTheGoalsOwnerRecordsYes(string dates, string note)
    {
        var goal = arrange.OnlyGoal();
        var text = note == "no note" ? null : F011Text.Quoted(note).Single();
        var range = Regex.Match(dates, "^each date from (" + D + ") to (" + D + ")$");
        if (range.Success)
        {
            for (var date = F011Text.Date(range.Groups[1].Value); date <= F011Text.Date(range.Groups[2].Value); date = date.AddDays(1))
            {
                await arrange.RecordYesAsync(goal, date, text);
            }
        }
        else
        {
            await arrange.RecordYesAsync(goal, F011Text.Date(dates), text);
        }
    }

    // ------------------------------------------------------------ suggestions and decisions

    [Given("^`([^`]+)` suggested `([^`]+)` at (" + T + ")$")]
    public async Task GivenSuggested(string email, string habit, string time)
    {
        await arrange.SuggestedAsync(email, habit, time, null);
    }

    [Given("^`([^`]+)` suggested `([^`]+)` at (" + T + ") (with no message|with the message .+)$")]
    public async Task GivenSuggestedWithMessage(string email, string habit, string time, string message)
    {
        await arrange.SuggestedAsync(email, habit, time, F011Text.MessageOf(message));
    }

    /// <summary>
    /// "at T the item's administrator approved `C`", "saved `C` as a draft", "rejected `C` with the reason R", … (and
    /// AC-008's present tense in a Given step): the decision at T, with the starting values and the step's changes; it
    /// succeeds.
    /// </summary>
    [Given("^at (" + T + ") the item's administrator (approved|saved|rejected|approves|saves|rejects) (.+)$")]
    public async Task GivenAtTimeTheItemsAdministratorDecided(string time, string verb, string phrase)
    {
        arrange.At(time);
        var spec = F011Text.Decision(verb, phrase);
        var outcome = await arrange.DecideAsync(await arrange.ItemAdministratorAsync(), spec);
        Assert.True(outcome.Succeeded, $"\"{verb} {phrase}\" gave \"{outcome.Message}\".");
    }

    [Given("^the item's administrator lists the queue and takes the identifier of the queue entry `([^`]+)`$")]
    public async Task GivenTakesTheIdentifier(string habit)
    {
        arrange.AtReadTime();
        context.TakenEntry = await arrange.QueueEntryAsync(habit);
    }

    [Given("^the item's administrator lists the queue: it has two entries with the name `([^`]+)`; reading the first gives the sender (\"[^\"]*\"|`[^`]+`) and reading the second gives the sender (\"[^\"]*\"|`[^`]+`)$")]
    public async Task GivenTheQueueHasTwoEntries(string habit, string first, string second)
    {
        arrange.AtReadTime();
        var entries = (await arrange.QueueAsync()).Entries.Where(entry => entry.Name == habit).ToList();
        Assert.Equal(2, entries.Count);
        Assert.Equal(F011Text.TextOf(first), (await arrange.WaitingAsync(entries[0].Id)).Sender);
        Assert.Equal(F011Text.TextOf(second), (await arrange.WaitingAsync(entries[1].Id)).Sender);
    }

    /// <summary>
    /// "nothing else happened": the row arranges nothing more, so the item's suggestions are still waiting (each custom
    /// habit of the item is still listed in the queue).
    /// </summary>
    [Given("^nothing else happened$")]
    public async Task GivenNothingElseHappened()
    {
        arrange.AtReadTime();
        var names = (await arrange.QueueAsync()).Entries.Select(entry => entry.Name).ToList();
        Assert.NotEmpty(context.CustomHabits);
        Assert.All(context.CustomHabits, habit => Assert.Contains(habit.Name, names));
    }

    // ------------------------------------------------------------ demo tasks

    [Given("^the earlier demo tasks run at (" + T + ")$")]
    public async Task GivenTheEarlierDemoTasksRun(string time)
    {
        await arrange.EarlierDemoTasksAsync(time);
    }

    [Given("^demo suggestion loading ran at (" + T + ") with the demo password `([^`]*)`$")]
    public async Task GivenDemoSuggestionLoadingRan(string time, string password)
    {
        arrange.At(time);
        var result = await Driver.LoadDemoSuggestionsAsync(password);
        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, result.Outcome);
    }
}
