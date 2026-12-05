using HT.AcceptanceTests.Support.F012;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Feedback;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.AcceptanceTests.StepDefinitions.F012;

/// <summary>The When steps of F012: each runs one use case and keeps what it gave for the Then steps.</summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class WhenSteps(F012Context context, F012Arrange arrange)
{
    private const string T = F012Text.T;
    private const string D = F012Text.D;
    private const string V = F012Text.Value;
    private const string A = F012Text.Actor;

    private F012Driver Driver => arrange.Driver;

    private void Keep(string useCase, string? message) => context.Result = new F012Result(useCase, message);

    // ------------------------------------------------------------ feedback

    [When("^((?:at " + T + " )?)(" + A + ") sends feedback (with no topic|with the topic \"[^\"]*\") and the message (" + V + ")$")]
    public async Task WhenSendsFeedback(string at, string actor, string topic, string message)
    {
        arrange.AtWhenTime(F012Text.TimeIn(at));
        var result = await Driver.SendFeedbackAsync(await arrange.ActorAsync(actor), F012Text.TopicOf(topic), F012Text.TextOf(message));
        Keep("send feedback", result.Message);
    }

    [When("^(" + A + ") lists feedback((?: with the filter (?:Open|Resolved|All))?)((?: with the search \"[^\"]*\")?)$")]
    public async Task WhenListsFeedback(string actor, string withFilter, string withSearch)
    {
        arrange.AtWhenTime();
        var filter = F012Text.FilterIn(withFilter);
        await ListFeedbackAsync(
            actor,
            filter is null ? FeedbackFilter.Open : F012Text.FeedbackFilterOf(filter),
            F012Text.QuotedIn(withSearch));
    }

    /// <summary>"with no filter and no search": the use case's filter parameter left at its default and no search text.</summary>
    [When("^(" + A + ") lists feedback with no filter and no search$")]
    public async Task WhenListsFeedbackWithNoFilterAndNoSearch(string actor)
    {
        arrange.AtWhenTime();
        await ListFeedbackAsync(actor, default, null);
    }

    private async Task ListFeedbackAsync(string actor, FeedbackFilter filter, string? search)
    {
        var result = await Driver.ListFeedbackAsync(await arrange.ActorAsync(actor), filter, search);
        Keep("list feedback", result.Message);
        context.FeedbackList = result.Outcome == FeedbackListOutcome.Found ? result.Items : null;
    }

    [When("^(" + A + ") reads the item from `([^`]+)`$")]
    public async Task WhenReadsTheItem(string actor, string email)
    {
        arrange.AtWhenTime();
        var id = await arrange.FeedbackIdAsync(email);
        var result = await Driver.GetFeedbackAsync(await arrange.ActorAsync(actor), id);
        Keep("read feedback", result.Message);
    }

    [When("^(" + A + ") (resolves|reopens) the item from `([^`]+)`$")]
    public async Task WhenResolvesOrReopensTheItem(string actor, string verb, string email)
    {
        arrange.AtWhenTime();
        var id = await arrange.FeedbackIdAsync(email);
        await ResolveOrReopenAsync(actor, verb, id);
    }

    [When("^(" + A + ") saves the note (" + V + ") on the item from `([^`]+)`$")]
    public async Task WhenSavesTheNote(string actor, string note, string email)
    {
        arrange.AtWhenTime();
        var id = await arrange.FeedbackIdAsync(email);
        var result = await Driver.SaveFeedbackNoteAsync(await arrange.ActorAsync(actor), id, F012Text.TextOf(note));
        Keep("save note", result.Message);
    }

    [When("^(" + A + ") (reads|resolves|reopens|saves the note (?:" + V + ") on) an unknown feedback identifier$")]
    public async Task WhenActsOnAnUnknownFeedbackIdentifier(string actor, string action)
    {
        var noteMatch = System.Text.RegularExpressions.Regex.Match(action, "^saves the note (.+) on$");
        var note = noteMatch.Success ? noteMatch.Groups[1].Value : string.Empty;
        arrange.AtWhenTime();
        var user = await arrange.ActorAsync(actor);
        var id = new FeedbackId(Guid.NewGuid());
        switch (action)
        {
            case "reads":
                Keep("read feedback", (await Driver.GetFeedbackAsync(user, id)).Message);
                break;
            case "resolves":
            case "reopens":
                await ResolveOrReopenAsync(actor, action, id);
                break;
            default:
                Keep("save note", (await Driver.SaveFeedbackNoteAsync(user, id, F012Text.TextOf(note))).Message);
                break;
        }
    }

    private async Task ResolveOrReopenAsync(string actor, string verb, FeedbackId id)
    {
        var user = await arrange.ActorAsync(actor);
        var result = verb == "resolves"
            ? await Driver.ResolveFeedbackAsync(user, id)
            : await Driver.ReopenFeedbackAsync(user, id);
        Keep(verb, result.Message);
    }

    [When("^(" + A + ") reads the Open count$")]
    public async Task WhenReadsTheOpenCount(string actor)
    {
        arrange.AtWhenTime();
        var result = await Driver.CountOpenFeedbackAsync(await arrange.ActorAsync(actor));
        Keep("count open feedback", result.Message);
        context.OpenCount = result.Outcome == FeedbackCountOutcome.Found ? result.Count : null;
    }

    // ------------------------------------------------------------ account administration

    [When("^((?:at " + T + " )?)(" + A + ") lists accounts((?: with the filter (?:All|Active|Deactivated))?)((?:(?: and| with) the search \"[^\"]*\")?)$")]
    public async Task WhenListsAccounts(string at, string actor, string withFilter, string withSearch)
    {
        arrange.AtWhenTime(F012Text.TimeIn(at));
        var filter = F012Text.FilterIn(withFilter);
        var result = await Driver.ListAccountsAsync(
            await arrange.ActorAsync(actor),
            filter is null ? AccountStateFilter.All : F012Text.AccountFilterOf(filter),
            F012Text.QuotedIn(withSearch));
        Keep("list accounts", result.Message);
        context.AccountList = result.Outcome == AccountListOutcome.Found ? result.Accounts : null;
    }

    [When("^((?:at " + T + " )?)(" + A + ") deactivates (`[^`]+`|an unknown account identifier) with the reason (" + V + ")$")]
    public async Task WhenDeactivates(string at, string actor, string target, string reason)
    {
        arrange.AtWhenTime(F012Text.TimeIn(at));
        var id = await arrange.AccountIdAsync(target);
        var result = await Driver.DeactivateAsync(await arrange.ActorAsync(actor), id, F012Text.TextOf(reason));
        Keep("deactivate", result.Message);
    }

    [When("^((?:at " + T + " )?)(" + A + ") reactivates (`[^`]+`|an unknown account identifier)$")]
    public async Task WhenReactivates(string at, string actor, string target)
    {
        arrange.AtWhenTime(F012Text.TimeIn(at));
        var id = await arrange.AccountIdAsync(target);
        var result = await Driver.ReactivateAsync(await arrange.ActorAsync(actor), id);
        Keep("reactivate", result.Message);
    }

    [When("^administrator creation runs with the email `([^`]+)`$")]
    public async Task WhenAdministratorCreationRuns(string email)
    {
        arrange.AtWhenTime();
        var result = await Driver.CreateAdministratorAsync(email, F012Text.AdministratorPassword);
        Keep("administrator creation", result.Message);
    }

    // ------------------------------------------------------------ sign-in

    [When("^((?:at " + T + " )?)(\"[^\"]*\"|`[^`]+`) signs in with `([^`]*)`$")]
    public async Task WhenSignsIn(string at, string email, string password)
    {
        arrange.AtWhenTime(F012Text.TimeIn(at));
        var address = F012Text.TextOf(email);
        var result = await Driver.SignInAsync(address, password);
        context.SignIn = result;
        Keep("sign in", result.Message);
        if (result.ActingUser is { } user && !user.IsAnonymous)
        {
            context.Accounts[address.Trim()] = user;
        }
    }

    // ------------------------------------------------------------ earlier use cases with an acting user (FR-031)

    [When("^(" + A + ") lists the goals$")]
    public async Task WhenListsTheGoals(string actor)
    {
        arrange.AtWhenTime();
        Keep("list goals", (await Driver.ListGoalsAsync(await arrange.ActorAsync(actor))).Message);
    }

    [When("^(" + A + ") reads the history of the goal from (" + D + ") to (" + D + ")$")]
    public async Task WhenReadsTheHistory(string actor, string first, string last)
    {
        arrange.AtWhenTime();
        var goal = arrange.OnlyGoal(arrange.ActorEmail(actor));
        var result = await Driver.GetHistoryAsync(await arrange.ActorAsync(actor), goal.Id, F012Text.Date(first), F012Text.Date(last));
        Keep("read history", result.Message);
    }

    [When("^(" + A + ") lists the custom habits$")]
    public async Task WhenListsTheCustomHabits(string actor)
    {
        arrange.AtWhenTime();
        Keep("list custom habits", (await Driver.ListCustomHabitsAsync(await arrange.ActorAsync(actor))).Message);
    }

    /// <summary>"reads the participation of `x`": slice 9's read use case, read by `x` (the use case reads the acting user's own participation).</summary>
    [When("^(" + A + ") reads the participation of `([^`]+)`$")]
    public async Task WhenReadsTheParticipation(string actor, string email)
    {
        arrange.AtWhenTime();
        Assert.Equal(email, arrange.ActorEmail(actor), ignoreCase: true);
        Keep("read participation", (await Driver.GetParticipationAsync(await arrange.ActorAsync(actor))).Message);
    }

    [When("^(" + A + ") browses the catalog with the goal information$")]
    public async Task WhenBrowsesTheCatalog(string actor)
    {
        arrange.AtWhenTime();
        Keep("browse", (await Driver.BrowseAsync(await arrange.ActorAsync(actor), onlyTracked: false)).Message);
    }

    [When("^(" + A + ") browses only the tracked catalog habits$")]
    public async Task WhenBrowsesOnlyTheTrackedCatalogHabits(string actor)
    {
        arrange.AtWhenTime();
        Keep("browse tracked", (await Driver.BrowseAsync(await arrange.ActorAsync(actor), onlyTracked: true)).Message);
    }

    [When("^(" + A + ") reads the details of `([^`]+)` with the goal information$")]
    public async Task WhenReadsTheDetails(string actor, string habit)
    {
        var id = await arrange.CatalogHabitAsync(habit);
        arrange.AtWhenTime();
        Keep("details", (await Driver.GetDetailsAsync(await arrange.ActorAsync(actor), id)).Message);
    }

    [When("^(" + A + ") records `(Yes|No)` for (" + D + ")$")]
    public async Task WhenRecords(string actor, string answer, string date)
    {
        arrange.AtWhenTime();
        var goal = arrange.OnlyGoal(arrange.ActorEmail(actor));
        var result = await Driver.RecordAsync(await arrange.ActorAsync(actor), goal.Id, F012Text.Date(date), new RecordInput
        {
            Answer = Enum.Parse<YesNoAnswer>(answer),
            Amount = null,
            Note = null,
        });
        Keep("record", result.Message);
    }

    [When("^(" + A + ") creates the custom habit `([^`]+)` with the category (\\w+), the intent (\\w+), the icon `([^`]+)` and no description$")]
    public async Task WhenCreatesTheCustomHabit(string actor, string name, string category, string intent, string icon)
    {
        arrange.AtWhenTime();
        var result = await Driver.CreateCustomHabitAsync(await arrange.ActorAsync(actor), new HabitInput
        {
            Name = name,
            Description = null,
            Category = Enum.Parse<Category>(category),
            Intent = Enum.Parse<Intent>(intent),
            Icon = icon,
        });
        Keep("create custom habit", result.Message);
    }

    [When("^(" + A + ") takes part as \"([^\"]*)\"$")]
    public async Task WhenTakesPartAs(string actor, string name)
    {
        arrange.AtWhenTime();
        var result = await Driver.SaveParticipationAsync(await arrange.ActorAsync(actor), true, name);
        context.ParticipationSave = result;
        Keep("take part", result.Message);
    }

    // ------------------------------------------------------------ suggestions

    [When("^the item's administrator rejects the suggestion `([^`]+)` with the reason \"([^\"]*)\"$")]
    public async Task WhenRejectsTheSuggestion(string habit, string reason)
    {
        arrange.AtWhenTime();
        var entry = Assert.Single((await arrange.QueueAsync()).Entries, entry => entry.Name == habit);
        var result = await Driver.RejectAsync(await arrange.ItemAdministratorAsync(), entry.Id, reason);
        context.Rejected = result.Outcome == SuggestionRejectOutcome.Rejected;
        Keep("reject", result.Message);
    }

    // ------------------------------------------------------------ demo administration loading

    [When("^demo administration loading runs at T$")]
    public async Task WhenDemoAdministrationLoadingRunsAtT()
    {
        arrange.AtWhenTime(F012Text.DemoT.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture));
        await LoadDemoAdministrationAsync();
    }

    [When("^at (" + T + ") demo administration loading runs$")]
    public async Task WhenAtTimeDemoAdministrationLoadingRuns(string time)
    {
        arrange.AtWhenTime(time);
        await LoadDemoAdministrationAsync();
    }

    private async Task LoadDemoAdministrationAsync()
    {
        var result = await Driver.LoadDemoAdministrationAsync(F012Text.DemoPassword);
        context.DemoAdministration = result;
        Keep("demo administration loading", result.Message);
    }
}
