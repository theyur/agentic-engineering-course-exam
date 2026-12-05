using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F012;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Domain.Records;

namespace HT.AcceptanceTests.StepDefinitions.F012;

/// <summary>
/// The Then steps of F012 about sign-in, the earlier use cases a deactivation must leave unchanged (goals, history,
/// custom habits, participation, account name, time zone, suggestions), community views and demo administration loading.
/// </summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class OtherThenSteps(F012Context context, F012Arrange arrange)
{
    private const string T = F012Text.T;
    private const string D = F012Text.D;

    private F012Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ sign-in

    [Then("^it gives no signed-in acting user$")]
    public void ThenItGivesNoSignedInActingUser()
    {
        var signIn = context.SignIn ?? throw new InvalidOperationException("The item's When step did not sign in.");
        Assert.NotEqual(SignInOutcome.SignedIn, signIn.Outcome);
        Assert.Null(signIn.ActingUser);
    }

    [Then("^sign-in succeeds$")]
    public void ThenSignInSucceeds()
    {
        var signIn = context.SignIn ?? throw new InvalidOperationException("The item's When step did not sign in.");
        Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Sign-in gave {signIn.Outcome}: \"{signIn.Message}\".");
        Assert.NotNull(signIn.ActingUser);
    }

    [Then("^`([^`]+)` signs in with `([^`]*)`: sign-in succeeds$")]
    public async Task ThenSignsInSucceeds(string email, string password)
    {
        arrange.AtThenTime();
        var signIn = await Driver.SignInAsync(email, password);
        Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {signIn.Outcome}: \"{signIn.Message}\".");
        context.Accounts[email] = signIn.ActingUser ?? throw new InvalidOperationException($"Signing in `{email}` gave no acting user.");
    }

    [Then("^((?:at " + T + " )?)`([^`]+)` signing in with `([^`]*)` (gives \"[^\"]*\"|succeeds)$")]
    public async Task ThenSigningInGives(string at, string email, string password, string outcome)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var signIn = await Driver.SignInAsync(email, password);
        if (outcome == "succeeds")
        {
            Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {signIn.Outcome}: \"{signIn.Message}\".");
        }
        else
        {
            Assert.Equal(F012Text.QuotedIn(outcome), signIn.Message);
        }
    }

    // ------------------------------------------------------------ reactivating in a Then step (AC-035)

    [Then("^at (" + T + ") the item's administrator reactivates `([^`]+)`, which gives \"([^\"]*)\"$")]
    public async Task ThenAtTimeReactivates(string time, string email, string expected)
    {
        arrange.AtThenTime(time);
        var id = await arrange.AccountIdAsync($"`{email}`");
        var result = await Driver.ReactivateAsync(await arrange.ItemAdministratorAsync(), id);
        Assert.Equal(expected, result.Message);
    }

    // ------------------------------------------------------------ the account's own data

    [Then("^((?:at " + T + " )?)`([^`]+)` reads the history of the goal from (" + D + ") to (" + D + "): (.+)$")]
    public async Task ThenReadsTheHistory(string at, string email, string first, string last, string rest)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var result = await Driver.GetHistoryAsync(await arrange.AccountAsync(email), arrange.OnlyGoal(email).Id, F012Text.Date(first), F012Text.Date(last));
        Assert.True(result.Outcome == HistoryOutcome.Found, $"Reading the history gave {result.Outcome}: \"{result.Message}\".");
        var entries = result.History!.Entries;
        var records = entries.SelectMany(entry => entry.Records).ToList();

        Match match;
        if ((match = Regex.Match(rest, "^(" + D + ") has no record$")).Success)
        {
            var date = F012Text.Date(match.Groups[1].Value);
            Assert.DoesNotContain(records, record => record.Date == date);
        }
        else if ((match = Regex.Match(rest, "^each date has the record `(Yes|No)`, and (" + D + ") has the note \"([^\"]*)\"$")).Success)
        {
            var answer = Enum.Parse<YesNoAnswer>(match.Groups[1].Value);
            for (var date = F012Text.Date(first); date <= F012Text.Date(last); date = date.AddDays(1))
            {
                var day = date;
                Assert.Contains(records, record => record.Date == day && record.Answer == answer);
            }

            var noted = F012Text.Date(match.Groups[2].Value);
            var entry = Assert.Single(entries, entry => entry.FirstDate <= noted && noted <= entry.LastDate);
            Assert.Equal(match.Groups[3].Value, entry.Note);
        }
        else
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }
    }

    [Then("^((?:at " + T + " )?)`([^`]+)` lists the custom habits: the list (contains `[^`]+`|does not contain `[^`]+`|is empty)$")]
    public async Task ThenListsTheCustomHabits(string at, string email, string check)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var result = await Driver.ListCustomHabitsAsync(await arrange.AccountAsync(email));
        Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"Listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
        var habit = F012Text.BacktickIn(check);
        if (check == "is empty")
        {
            Assert.Empty(result.Habits);
        }
        else if (check.StartsWith("contains", StringComparison.Ordinal))
        {
            Assert.Contains(result.Habits, view => view.Name == habit);
        }
        else
        {
            Assert.DoesNotContain(result.Habits, view => view.Name == habit);
        }
    }

    [Then("^`([^`]+)` lists the goals: the list (contains the goal on `[^`]+`|is empty)$")]
    public async Task ThenListsTheGoals(string email, string check)
    {
        arrange.AtThenTime();
        var result = await Driver.ListGoalsAsync(await arrange.AccountAsync(email));
        Assert.True(result.Outcome == GoalListOutcome.Found, $"Listing the goals gave {result.Outcome}: \"{result.Message}\".");
        if (check == "is empty")
        {
            Assert.Empty(result.Goals);
        }
        else
        {
            var habit = F012Text.BacktickIn(check);
            Assert.Contains(result.Goals, goal => goal.HabitName == habit);
        }
    }

    [Then("^((?:at " + T + " )?)`([^`]+)` reads the participation: (\"taking part\" with the public display name \"[^\"]*\"|\"not taking part\" and no public display name)$")]
    public async Task ThenReadsTheParticipation(string at, string email, string state)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var view = await arrange.ParticipationAsync(email);
        var takingPart = System.Text.RegularExpressions.Regex.Match(state, "^\"taking part\" with the public display name \"([^\"]*)\"$");
        if (takingPart.Success)
        {
            Assert.True(view.TakesPart, $"`{email}` does not take part.");
            Assert.Equal(takingPart.Groups[1].Value, view.PublicDisplayName);
        }
        else
        {
            Assert.False(view.TakesPart, $"`{email}` takes part.");
            Assert.Null(view.PublicDisplayName);
        }
    }

    [Then("^`([^`]+)` reads the account name: (\"[^\"]*\"|no account name)$")]
    public async Task ThenReadsTheAccountName(string email, string name)
    {
        arrange.AtThenTime();
        var result = await Driver.GetProfileAsync(await arrange.AccountAsync(email));
        Assert.True(result.Outcome == ProfileReadOutcome.Found, $"Reading the account name gave {result.Outcome}: \"{result.Message}\".");
        Assert.Equal(name == "no account name" ? null : F012Text.TextOf(name), result.Profile!.Name);
    }

    [Then("^`([^`]+)` reads the time zone: `([^`]+)`$")]
    public async Task ThenReadsTheTimeZone(string email, string timeZone)
    {
        arrange.AtThenTime();
        var result = await Driver.GetTimeZoneAsync(await arrange.AccountAsync(email));
        Assert.True(result.Outcome == TimeZoneReadOutcome.Found, $"Reading the time zone gave {result.Outcome}: \"{result.Message}\".");
        Assert.Equal(timeZone, result.TimeZone);
    }

    // ------------------------------------------------------------ suggestions

    [Then("^the item's administrator lists the suggestion queue: it lists `([^`]+)` with the message \"([^\"]*)\"$")]
    public async Task ThenTheSuggestionQueueLists(string habit, string message)
    {
        arrange.AtThenTime();
        var entry = Assert.Single((await arrange.QueueAsync()).Entries, entry => entry.Name == habit);
        Assert.Equal(message, entry.Message);
    }

    [Then("^the item's administrator lists the suggestion queue: it does not list `([^`]+)`$")]
    public async Task ThenTheSuggestionQueueDoesNotList(string habit)
    {
        arrange.AtThenTime();
        var queue = await arrange.QueueAsync();
        Assert.DoesNotContain(queue.Entries, entry => entry.Name == habit);
    }

    [Then("^the item's administrator lists the suggestion history: it lists `([^`]+)` with the reason \"([^\"]*)\"$")]
    public async Task ThenListsTheSuggestionHistory(string habit, string reason)
    {
        arrange.AtThenTime();
        var history = await arrange.SuggestionHistoryAsync();
        Assert.Contains(history.Entries, entry => entry.Name == habit && entry.Reason == reason);
    }

    [Then("^rejecting succeeds$")]
    public void ThenRejectingSucceeds()
    {
        Assert.True(context.Rejected == true, $"Rejecting gave \"{context.Result?.Message}\".");
    }

    // ------------------------------------------------------------ community

    [Then("^taking part does not succeed$")]
    public void ThenTakingPartDoesNotSucceed()
    {
        var result = context.ParticipationSave ?? throw new InvalidOperationException("The item's When step did not take part.");
        Assert.NotEqual(ParticipationSaveOutcome.Saved, result.Outcome);
    }

    [Then("^the bands give \"([^\"]*)\" in (no band|\"[^\"]*\")$")]
    public async Task ThenTheBandsGive(string name, string band)
    {
        arrange.AtThenTime();
        var view = await arrange.BandsAsync();
        if (band == "no band")
        {
            F012Checks.InNoBand(view, name);
        }
        else
        {
            F012Checks.InBand(view, name, F012Text.TextOf(band));
        }
    }

    [Then("^the band summary's count for \"([^\"]*)\" is C((?: [−-] 1)?)$")]
    public async Task ThenTheBandSummaryCountIs(string band, string minusOne)
    {
        arrange.AtThenTime();
        var c = context.BandCountC ?? throw new InvalidOperationException("No earlier step read C.");
        var expected = F012Text.Given(minusOne) ? c - 1 : c;
        Assert.Equal(expected, F012Checks.CountFor(await arrange.BandSummaryAsync(), band));
    }

    [Then("^the performance of `([^`]+)` gives \"([^\"]*)\", no band and no contributor count$")]
    public async Task ThenThePerformanceGivesInsufficient(string habit, string insufficient)
    {
        arrange.AtThenTime();
        var view = await arrange.PerformanceAsync(habit);
        Assert.False(view.IsSufficient, $"`{habit}` gives \"{view.BandText}\" with {view.Contributors} contributors.");
        Assert.Null(view.Band);
        Assert.Null(view.Contributors);
        Assert.Contains(insufficient, new[] { view.BandText, view.ContributorsText });
    }

    [Then("^the performance of `([^`]+)` gives the band \"([^\"]*)\" and the contributor count (\\d+)$")]
    public async Task ThenThePerformanceGivesTheBand(string habit, string band, string contributors)
    {
        arrange.AtThenTime();
        var view = await arrange.PerformanceAsync(habit);
        Assert.True(view.IsSufficient, $"`{habit}` gives \"{view.BandText}\" / \"{view.ContributorsText}\".");
        Assert.Equal(band, view.BandText);
        Assert.Equal(F012Text.Int(contributors), view.Contributors);
    }

    [Then("^reading the (bands|band summary|catalog habit performance list) at T gives (B|S|P)$")]
    public async Task ThenReadingAtTGives(string view, string value)
    {
        arrange.At(F012Text.DemoT);
        switch (view)
        {
            case "bands":
                Assert.Equal("B", value);
                Assert.Equal(context.ValueB ?? throw new InvalidOperationException("No earlier step read B."), await arrange.BandsAsync());
                break;
            case "band summary":
                Assert.Equal("S", value);
                Assert.Equal(context.ValueS ?? throw new InvalidOperationException("No earlier step read S."), await arrange.BandSummaryAsync());
                break;
            default:
                Assert.Equal("P", value);
                Assert.Equal(context.ValueP ?? throw new InvalidOperationException("No earlier step read P."), await arrange.PerformanceListAsync());
                break;
        }
    }

    // ------------------------------------------------------------ demo administration loading

    [Then("^the results are (.+)$")]
    public void ThenTheResultsAre(string tuples)
    {
        var result = context.DemoAdministration ?? throw new InvalidOperationException("The item's When step ran no demo administration loading.");
        Assert.True(result.Outcome == DemoAdministrationLoadingOutcome.Loaded, $"Demo administration loading gave {result.Outcome}: \"{result.Message}\".");
        var expected = F012Text.Tuples(tuples);
        Assert.Equal(expected.Count, result.Accounts.Count);
        for (var index = 0; index < expected.Count; index++)
        {
            Assert.Equal(expected[index].Email, result.Accounts[index].Email, ignoreCase: true);
            Assert.Equal(expected[index].Text, result.Accounts[index].Message);
        }
    }
}
