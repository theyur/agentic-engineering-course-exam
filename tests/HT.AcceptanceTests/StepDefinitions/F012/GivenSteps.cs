using HT.AcceptanceTests.Support.F012;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;

namespace HT.AcceptanceTests.StepDefinitions.F012;

/// <summary>The Given steps of F012: accounts, habits, goals, feedback, deactivations, sign-ins, community reads and demo tasks.</summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class GivenSteps(F012Context context, F012Arrange arrange)
{
    private const string T = F012Text.T;
    private const string D = F012Text.D;
    private const string V = F012Text.Value;

    private F012Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ accounts

    [Given("^the registered user `([^`]+)`((?: in `[^`]+`)?)((?: with the name \"[^\"]*\")?)$")]
    public async Task GivenTheRegisteredUser(string email, string inZone, string withName)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, F012Text.BacktickIn(inZone), F012Text.QuotedIn(withName));
    }

    [Given("^the registered user `([^`]+)`, who was deactivated with the reason (\"[^\"]*\")$")]
    public async Task GivenTheRegisteredUserWhoWasDeactivated(string email, string reason)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email);
        arrange.AtEarlierTime();
        await arrange.WasDeactivatedAsync(email, F012Text.TextOf(reason));
    }

    [Given("^the registered users (`[^`]+`(?:(?:, | and )`[^`]+`)+)$")]
    public async Task GivenTheRegisteredUsers(string emails)
    {
        foreach (var email in F012Text.Names(emails))
        {
            arrange.AtSetupTime();
            await arrange.RegisteredUserAsync(email);
        }
    }

    [Given("^the administrator `([^`]+)`((?: in `[^`]+`)?)$")]
    public async Task GivenTheAdministrator(string email, string inZone)
    {
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(email, F012Text.BacktickIn(inZone));
    }

    [Given("^the item's administrator$")]
    public async Task GivenTheItemsAdministrator()
    {
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(arrange.ItemAdministratorEmail);
    }

    [Given("^at (" + T + ") the anonymous visitor registered the email `([^`]+)` with the password `([^`]*)` and the time zone `([^`]+)`, and registration succeeded$")]
    public async Task GivenAtTimeTheAnonymousVisitorRegistered(string time, string email, string password, string timeZone)
    {
        arrange.At(F012Text.Instant(time));
        var result = await Driver.RegisterAsync(email, password, timeZone, null);
        Assert.True(result.Outcome == RegistrationOutcome.Registered, $"Registering `{email}` gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ habits, goals, notes and suggestions

    [Given("^the custom habit `([^`]+)` of `([^`]+)`$")]
    public async Task GivenTheCustomHabit(string habit, string owner)
    {
        await arrange.CustomHabitAsync(owner, habit);
    }

    [Given("^`([^`]+)` has a daily goal on `([^`]+)` started (" + D + ") and Yes on (" + D + ") to (" + D + ")$")]
    public async Task GivenHasADailyGoal(string email, string habit, string start, string first, string last)
    {
        await arrange.DailyGoalAsync(email, habit, F012Text.Date(start), F012Text.Date(first), F012Text.Date(last));
    }

    [Given("^at (" + T + ") `([^`]+)` saves the note \"([^\"]*)\" for (" + D + ")$")]
    public async Task GivenAtTimeSavesTheNote(string time, string email, string note, string date)
    {
        arrange.At(F012Text.Instant(time));
        var result = await Driver.SaveNoteAsync(await arrange.AccountAsync(email), arrange.OnlyGoal(email).Id, F012Text.Date(date), note);
        Assert.True(result.Outcome == NoteSaveOutcome.Saved, $"Saving the note gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^`([^`]+)` suggested `([^`]+)` with the message \"([^\"]*)\"$")]
    public async Task GivenSuggested(string email, string habit, string message)
    {
        arrange.At(F012Text.SuggestionTime);
        var custom = Assert.Single(context.CustomHabits, h => string.Equals(h.Owner, email, StringComparison.OrdinalIgnoreCase) && h.Name == habit);
        var result = await Driver.SuggestAsync(await arrange.AccountAsync(email), custom.Id, message);
        Assert.True(result.Outcome == SuggestOutcome.Sent, $"`{email}` suggesting `{habit}` gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ feedback

    [Given("^((?:at " + T + " )?)`([^`]+)` sent feedback((?: \"[^\"]*\" / \"[^\"]*\")?)$")]
    public async Task GivenSentFeedback(string at, string email, string topicAndMessage)
    {
        arrange.AtEarlierTime(F012Text.TimeIn(at));
        var texts = F012Text.Quoted(topicAndMessage);
        await arrange.SentFeedbackAsync(email, texts.Count == 2 ? texts[0] : null, texts.Count == 2 ? texts[1] : null);
    }

    [Given("^the item's administrator (resolved|reopened) the item from `([^`]+)`((?: with the message \"[^\"]*\")?), which gave \"([^\"]*)\"$")]
    public async Task GivenTheItemsAdministratorResolvedOrReopened(string verb, string email, string withMessage, string expected)
    {
        arrange.AtEarlierTime();
        await ResolveOrReopenAsync(verb, email, F012Text.QuotedIn(withMessage), expected);
    }

    [Given("^the item's administrator resolved the item from `([^`]+)`, which gave \"([^\"]*)\", and then `([^`]+)` sent feedback \"([^\"]*)\" / \"([^\"]*)\"$")]
    public async Task GivenResolvedAndThenSentFeedback(string resolvedFrom, string expected, string sender, string topic, string message)
    {
        arrange.AtEarlierTime();
        await ResolveOrReopenAsync("resolved", resolvedFrom, null, expected);
        arrange.AtEarlierTime();
        await arrange.SentFeedbackAsync(sender, topic, message);
    }

    private async Task ResolveOrReopenAsync(string verb, string email, string? message, string expected)
    {
        var id = await arrange.FeedbackIdAsync(email, message);
        var administrator = await arrange.ItemAdministratorAsync();
        var result = verb == "resolved"
            ? await Driver.ResolveFeedbackAsync(administrator, id)
            : await Driver.ReopenFeedbackAsync(administrator, id);
        Assert.Equal(expected, result.Message);
    }

    [Given("^the item's administrator saved the note \"([^\"]*)\" on the item from `([^`]+)`, which gave \"([^\"]*)\"$")]
    public async Task GivenTheItemsAdministratorSavedTheNote(string note, string email, string expected)
    {
        arrange.AtEarlierTime();
        var id = await arrange.FeedbackIdAsync(email);
        var result = await Driver.SaveFeedbackNoteAsync(await arrange.ItemAdministratorAsync(), id, note);
        Assert.Equal(expected, result.Message);
    }

    [Given("^nothing else happened$")]
    public void GivenNothingElseHappened()
    {
        // The Examples row arranges nothing more: the item's other Given steps are its whole setup.
    }

    // ------------------------------------------------------------ deactivating and reactivating

    [Given("^((?:at " + T + " )?)`([^`]+)` was deactivated with the reason \"([^\"]*)\"$")]
    public async Task GivenWasDeactivated(string at, string email, string reason)
    {
        arrange.AtEarlierTime(F012Text.TimeIn(at));
        await arrange.WasDeactivatedAsync(email, reason);
    }

    [Given("^((?:at " + T + " )?)the item's administrator reactivated `([^`]+)`, which gave \"([^\"]*)\"$")]
    public async Task GivenTheItemsAdministratorReactivated(string at, string email, string expected)
    {
        arrange.AtEarlierTime(F012Text.TimeIn(at));
        var id = await arrange.AccountIdAsync($"`{email}`");
        var result = await Driver.ReactivateAsync(await arrange.ItemAdministratorAsync(), id);
        Assert.Equal(expected, result.Message);
    }

    // ------------------------------------------------------------ sign-ins

    [Given("^at (" + T + "), ((?:\\d{2}:\\d{2}:\\d{2}Z, )*\\d{2}:\\d{2}:\\d{2}Z) and (\\d{2}:\\d{2}:\\d{2}Z) `([^`]+)` signed in with `([^`]*)`, each giving \"([^\"]*)\"$")]
    public async Task GivenSignedInAtTimes(string first, string middle, string last, string email, string password, string expected)
    {
        var start = F012Text.Instant(first);
        var day = start.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var times = new List<DateTimeOffset> { start };
        times.AddRange(middle.Split(", ").Select(time => F012Text.Instant($"{day}T{time}")));
        times.Add(F012Text.Instant($"{day}T{last}"));
        foreach (var time in times)
        {
            arrange.At(time);
            var result = await Driver.SignInAsync(email, password);
            Assert.True(result.Message == expected, $"Signing in `{email}` at {time:O} gave {result.Outcome}: \"{result.Message}\".");
        }
    }

    [Given("^at (" + T + ") `([^`]+)` signed in with `([^`]*)`, which gave \"([^\"]*)\"$")]
    public async Task GivenAtTimeSignedIn(string time, string email, string password, string expected)
    {
        arrange.At(F012Text.Instant(time));
        var result = await Driver.SignInAsync(email, password);
        Assert.True(result.Message == expected, $"Signing in `{email}` gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ community

    [Given("^`([^`]+)` takes part as \"([^\"]*)\"$")]
    public async Task GivenTakesPartAs(string email, string name)
    {
        await arrange.TakesPartAsync(email, name);
    }

    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\)((?: with a daily goal on `[^`]+` started " + D + " and Yes on " + D + " to " + D + ")?)$")]
    public async Task GivenTheParticipant(string name, string email, string withGoal)
    {
        await arrange.ParticipantAsync(name, email);
        var goal = System.Text.RegularExpressions.Regex.Match(
            withGoal,
            "^ with a daily goal on `([^`]+)` started (" + D + ") and Yes on (" + D + ") to (" + D + ")$");
        if (goal.Success)
        {
            await arrange.DailyGoalAsync(
                email,
                goal.Groups[1].Value,
                F012Text.Date(goal.Groups[2].Value),
                F012Text.Date(goal.Groups[3].Value),
                F012Text.Date(goal.Groups[4].Value));
        }
    }

    [Given("^the participants (.+), each with a daily goal on `([^`]+)` started (" + D + ") and Yes on (" + D + ") to (" + D + ")$")]
    public async Task GivenTheParticipants(string participants, string habit, string start, string first, string last)
    {
        foreach (var (name, email) in F012Text.Participants(participants))
        {
            await arrange.ParticipantAsync(name, email);
            await arrange.DailyGoalAsync(email, habit, F012Text.Date(start), F012Text.Date(first), F012Text.Date(last));
        }
    }

    [Given("^`([^`]+)` turns participation off$")]
    public async Task GivenTurnsParticipationOff(string email)
    {
        arrange.AtSetupTime();
        var result = await Driver.SaveParticipationAsync(await arrange.AccountAsync(email), false, null);
        Assert.True(result.Outcome == ParticipationSaveOutcome.Saved, $"`{email}` turning participation off gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") the anonymous visitor read the bands, which gave \"([^\"]*)\" in \"([^\"]*)\", and the band summary, whose count for \"([^\"]*)\" is C$")]
    public async Task GivenReadTheBandsAndTheBandSummary(string time, string name, string band, string countBand)
    {
        arrange.At(F012Text.Instant(time));
        F012Checks.InBand(await arrange.BandsAsync(), name, band);
        context.BandCountC = F012Checks.CountFor(await arrange.BandSummaryAsync(), countBand);
    }

    [Given("^at (" + T + ") the anonymous visitor read the band summary, whose count for \"([^\"]*)\" is C$")]
    public async Task GivenReadTheBandSummary(string time, string countBand)
    {
        arrange.At(F012Text.Instant(time));
        context.BandCountC = F012Checks.CountFor(await arrange.BandSummaryAsync(), countBand);
    }

    [Given("^at (" + T + ") the anonymous visitor read the performance of `([^`]+)`, which gave the band \"([^\"]*)\" and the contributor count (\\d+)$")]
    public async Task GivenReadThePerformance(string time, string habit, string band, string contributors)
    {
        arrange.At(F012Text.Instant(time));
        var view = await arrange.PerformanceAsync(habit);
        Assert.True(view.IsSufficient, $"`{habit}` gave \"{view.BandText}\" / \"{view.ContributorsText}\".");
        Assert.Equal(band, view.BandText);
        Assert.Equal(F012Text.Int(contributors), view.Contributors);
    }

    // ------------------------------------------------------------ demo tasks

    [Given("^the earlier demo tasks run at T$")]
    public async Task GivenTheEarlierDemoTasksRunAtT()
    {
        await arrange.EarlierDemoTasksAsync();
    }

    [Given("^demo administration loading ran at T$")]
    public async Task GivenDemoAdministrationLoadingRanAtT()
    {
        arrange.At(F012Text.DemoT);
        var result = await Driver.LoadDemoAdministrationAsync(F012Text.DemoPassword);
        Assert.True(result.Outcome == DemoAdministrationLoadingOutcome.Loaded, $"Demo administration loading gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^the anonymous visitor read the bands, the band summary and the catalog habit performance list at T, which gave the values B, S and P$")]
    public async Task GivenReadTheCommunityViewsAtT()
    {
        arrange.At(F012Text.DemoT);
        context.ValueB = await arrange.BandsAsync();
        context.ValueS = await arrange.BandSummaryAsync();
        context.ValueP = await arrange.PerformanceListAsync();
    }
}
