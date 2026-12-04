using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The Then steps of F011 about custom habits, goals, the catalog and the community figures (FR-006, FR-014, FR-020, FR-021).</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class HabitThenSteps(F011Context context, F011Arrange arrange)
{
    private const string Actor = F011Text.Actor;

    private F011Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ custom habits

    [Then("^(" + Actor + ") lists the custom habits: (.+)$")]
    public async Task ThenListsTheCustomHabits(string actor, string check)
    {
        arrange.AtReadTime();
        var result = await Driver.ListCustomHabitsAsync(await arrange.ActorAsync(actor));
        Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"Listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
        F011Checks.CustomHabits(result.Habits, check);
    }

    /// <summary>
    /// "`x` reads the custom habit `C`: the same fields and …" (the fields the item gave `C`, as the previous step
    /// lists them) or ": it has no suggestion state".
    /// </summary>
    [Then("^`([^`]+)` reads the custom habit `([^`]+)`: (.+)$")]
    public async Task ThenReadsTheCustomHabit(string email, string habit, string check)
    {
        arrange.AtReadTime();
        var known = arrange.CustomHabit(email, habit);
        var result = await Driver.GetCustomHabitAsync(await arrange.AccountAsync(email), known.Id);
        Assert.True(result.Outcome == CustomHabitOutcome.Found, $"Reading `{habit}` gave {result.Outcome}: \"{result.Message}\".");
        var view = result.Habit ?? throw new InvalidOperationException("Reading the custom habit gave no habit.");
        Assert.Equal(known.Id, view.Id);
        Assert.Equal(habit, view.Name);
        var text = check.Trim();
        if (text == "it has no suggestion state")
        {
            F011Checks.CustomHabit(view, "no suggestion state");
            return;
        }

        var same = Regex.Match(text, "^the same fields and (.+)$");
        if (!same.Success)
        {
            throw new InvalidOperationException($"Cannot read \"{check}\".");
        }

        Assert.Equal(known.Category, view.Category);
        Assert.Equal(known.Intent, view.Intent);
        Assert.Equal(known.Icon, view.Icon);
        Assert.Equal(known.Description, view.Description);
        F011Checks.CustomHabit(view, same.Groups[1].Value);
    }

    [Then("^(" + Actor + ") reads the custom habit with the identifier of `([^`]+)`, which gives \"([^\"]*)\"$")]
    public async Task ThenReadsTheCustomHabitWithTheIdentifier(string actor, string habit, string expected)
    {
        arrange.AtReadTime();
        var result = await Driver.GetCustomHabitAsync(await arrange.ActorAsync(actor), arrange.CustomHabitNamed(habit).Id);
        Assert.NotEqual(CustomHabitOutcome.Found, result.Outcome);
        Assert.Null(result.Habit);
        Assert.Equal(expected, result.Message);
    }

    /// <summary>AC-007: "`C` has no suggestion state" in the list the When step read.</summary>
    [Then("^`([^`]+)` has no suggestion state$")]
    public void ThenHasNoSuggestionState(string habit)
    {
        var list = WhenList();
        F011Checks.CustomHabits(list, $"`{habit}` has no suggestion state");
    }

    /// <summary>AC-043: the list the When step read has exactly the names given, none with a suggestion state.</summary>
    [Then("^it lists exactly (.+), with no suggestion state$")]
    public void ThenItListsExactlyWithNoSuggestionState(string names)
    {
        var list = WhenList();
        Assert.Equal(F011Text.Names(names).Order(StringComparer.Ordinal), list.Select(habit => habit.Name).Order(StringComparer.Ordinal));
        Assert.All(list, habit => Assert.Null(habit.Suggestion));
    }

    private IReadOnlyList<CustomHabitView> WhenList()
    {
        var result = context.CustomHabitList ?? throw new InvalidOperationException("The When step listed no custom habits.");
        Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"Listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
        return result.Habits;
    }

    // ------------------------------------------------------------ goals

    [Then("^`([^`]+)` reads the goal: it is based on the custom habit `([^`]+)`$")]
    public async Task ThenReadsTheGoal(string email, string habit)
    {
        arrange.AtReadTime();
        await BasedOnCustomHabitAsync(email, habit);
    }

    [Then("^`([^`]+)` reads the goal: it is based on the custom habit `([^`]+)`, not on the catalog habit `([^`]+)`$")]
    public async Task ThenReadsTheGoalNotOnTheCatalogHabit(string email, string habit, string catalogHabit)
    {
        arrange.AtReadTime();
        var view = await BasedOnCustomHabitAsync(email, habit);
        Assert.NotEqual(await arrange.CatalogHabitIdAsync(catalogHabit), view.Habit.Id);
        Assert.NotEqual(catalogHabit, view.Habit.Name);
    }

    private async Task<GoalDetails> BasedOnCustomHabitAsync(string email, string habit)
    {
        var goal = arrange.OnlyGoal();
        Assert.Equal(email, goal.Owner);
        var view = await arrange.GoalAsync(email, goal);
        Assert.Equal(HabitKind.Custom, view.Habit.Kind);
        Assert.Equal(arrange.CustomHabit(email, habit).Id, view.Habit.Id);
        Assert.Equal(habit, view.Habit.Name);
        return view;
    }

    // ------------------------------------------------------------ the public catalog

    [Then("^(" + Actor + ") browses the catalog: it contains `([^`]+)`$")]
    public async Task ThenBrowsingContains(string actor, string habit)
    {
        Assert.Contains(habit, await BrowsedNamesAsync(actor));
    }

    [Then("^(" + Actor + ") browses the catalog: it does not contain `([^`]+)`$")]
    public async Task ThenBrowsingDoesNotContain(string actor, string habit)
    {
        Assert.DoesNotContain(habit, await BrowsedNamesAsync(actor));
    }

    private async Task<List<string>> BrowsedNamesAsync(string actor)
    {
        arrange.AtReadTime();
        return (await arrange.BrowseAsync(await arrange.ActorAsync(actor))).Select(summary => summary.Name).ToList();
    }

    [Then("^it contains `([^`]+)` and does not contain `([^`]+)`$")]
    public void ThenItContainsAndDoesNotContain(string contained, string absent)
    {
        var names = (context.Browsed ?? throw new InvalidOperationException("The When step did not browse the catalog.")).Select(summary => summary.Name).ToList();
        Assert.Contains(contained, names);
        Assert.DoesNotContain(absent, names);
    }

    [Then("^neither contains a catalog habit `([^`]+)`$")]
    public void ThenNeitherContains(string habit)
    {
        var browsed = context.Browsed ?? throw new InvalidOperationException("The When step did not browse the catalog.");
        var searched = context.Searched ?? throw new InvalidOperationException("The When step did not search the catalog.");
        Assert.DoesNotContain(habit, browsed.Select(summary => summary.Name));
        Assert.DoesNotContain(habit, searched.Select(summary => summary.Name));
    }

    [Then("^the anonymous visitor searches the catalog for \"([^\"]*)\": no catalog habit has the name `([^`]+)`$")]
    public async Task ThenTheSearchHasNoCatalogHabit(string search, string habit)
    {
        arrange.AtReadTime();
        Assert.DoesNotContain(habit, (await arrange.BrowseAsync(ActingUser.Anonymous, search)).Select(summary => summary.Name));
    }

    private static readonly Regex DetailsFields = new(
        "^the category (?<category>\\w+), the intent (?<intent>\\w+), the icon `(?<icon>[^`]+)`, the description \"(?<description>[^\"]*)\" and " +
        "(?:(?<one>one suggested starting goal, marked for the card, with the text \"(?<text>[^\"]*)\")|(?<none>no suggested starting goal))$",
        RegexOptions.CultureInvariant);

    private static readonly Regex DetailsGoals = new(
        "^(?<count>\\w+) suggested starting goals in this order, with the texts (?<texts>.+), the (?<marked>\\w+) marked for the card$",
        RegexOptions.CultureInvariant);

    /// <summary>"the anonymous visitor reads the details of `H`: …": the catalog details use case with the identifier from browsing.</summary>
    [Then("^the anonymous visitor reads the details of `([^`]+)`: (.+)$")]
    public async Task ThenReadsTheDetails(string habit, string check)
    {
        arrange.AtReadTime();
        var details = await arrange.DetailsAsync(habit);
        Assert.Equal(habit, details.Name);
        var text = check.Trim();
        Match match;
        if ((match = DetailsFields.Match(text)).Success)
        {
            Assert.Equal(Enum.Parse<Category>(match.Groups["category"].Value), details.Category);
            Assert.Equal(Enum.Parse<Intent>(match.Groups["intent"].Value), details.Intent);
            Assert.Equal(match.Groups["icon"].Value, details.Icon);
            Assert.Equal(match.Groups["description"].Value, details.Description);
            if (match.Groups["one"].Success)
            {
                var only = Assert.Single(details.SuggestedStartingGoals);
                Assert.True(only.IsMarked, "The suggested starting goal is not marked for the card.");
                Assert.Equal(match.Groups["text"].Value, only.Text);
                Assert.Equal(match.Groups["text"].Value, details.MarkedSuggestedStartingGoal?.Text);
            }
            else
            {
                Assert.Empty(details.SuggestedStartingGoals);
                Assert.Null(details.MarkedSuggestedStartingGoal);
            }
        }
        else if ((match = DetailsGoals.Match(text)).Success)
        {
            var texts = F011Text.Texts(match.Groups["texts"].Value);
            Assert.Equal(F011Text.Count(match.Groups["count"].Value), texts.Count);
            Assert.Equal(texts, details.SuggestedStartingGoals.Select(goal => goal.Text).ToList());
            var marked = F011Text.Ordinal(match.Groups["marked"].Value) - 1;
            for (var i = 0; i < details.SuggestedStartingGoals.Count; i++)
            {
                Assert.Equal(i == marked, details.SuggestedStartingGoals[i].IsMarked);
            }

            Assert.Equal(texts[marked], details.MarkedSuggestedStartingGoal?.Text);
        }
        else if ((match = Regex.Match(text, "^no text it gives contains (.+)$")).Success)
        {
            var given = F011Checks.TextsOf(details)
                .Concat(details.SuggestedStartingGoals.Select(goal => goal.ToString() ?? string.Empty))
                .Concat(details.Goals?.Select(goal => goal.ToString() ?? string.Empty) ?? Enumerable.Empty<string>())
                .ToList();
            F011Checks.NoTextContains(given, F011Text.ComparedTexts(match.Groups[1].Value));
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the details check \"{check}\".");
        }
    }

    // ------------------------------------------------------------ the administrator's catalog list

    private static readonly Regex TwoStates = new(
        "^`(?<a>[^`]+)` the state (?<sa>\\w+) and `(?<b>[^`]+)` the state (?<sb>\\w+), with (?<fields>.+)$",
        RegexOptions.CultureInvariant);

    private static readonly Regex OneState = new(
        "^`(?<a>[^`]+)` the state (?<sa>\\w+)(?<fields>(?:(?:,| and) .+)?)$",
        RegexOptions.CultureInvariant);

    /// <summary>"the administrator's catalog list gives `H` the state S (, the category …)": slice 2's list and the habit's details.</summary>
    [Then("^the administrator's catalog list gives (.+)$")]
    public async Task ThenTheCatalogListGives(string check)
    {
        arrange.AtReadTime();
        var list = await arrange.CatalogListAsync();
        var text = check.Trim();
        Match match;
        if ((match = TwoStates.Match(text)).Success)
        {
            await StateAsync(list, match.Groups["a"].Value, match.Groups["sa"].Value, null);
            await StateAsync(list, match.Groups["b"].Value, match.Groups["sb"].Value, match.Groups["fields"].Value);
        }
        else if ((match = OneState.Match(text)).Success)
        {
            var fields = Regex.Replace(match.Groups["fields"].Value, "^(?:,| and) ", string.Empty);
            await StateAsync(list, match.Groups["a"].Value, match.Groups["sa"].Value, fields.Length == 0 ? null : fields);
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the catalog list check \"{check}\".");
        }
    }

    private async Task StateAsync(IReadOnlyList<CatalogHabitListItem> list, string habit, string state, string? fields)
    {
        var item = Assert.Single(list, candidate => candidate.Name == habit);
        Assert.Equal(Enum.Parse<CatalogHabitState>(state), item.State);
        if (fields is null)
        {
            return;
        }

        var details = await arrange.CatalogDetailsAsync(item.Id);
        foreach (var field in F011Text.Fields(fields))
        {
            switch (field.Key)
            {
                case "category": Assert.Equal(Enum.Parse<Category>(field.Value!), details.Category); break;
                case "intent": Assert.Equal(Enum.Parse<Intent>(field.Value!), details.Intent); break;
                case "icon": Assert.Equal(field.Value, details.Icon); break;
                case "description": Assert.Equal(field.Value, details.Description); break;
                default: throw new InvalidOperationException($"The catalog list check names \"{field.Key}\".");
            }
        }
    }

    /// <summary>"the administrator's catalog list has …": which catalog habits the list holds (names compared ignoring case).</summary>
    [Then("^the administrator's catalog list has (.+)$")]
    public async Task ThenTheCatalogListHas(string check)
    {
        arrange.AtReadTime();
        var list = await arrange.CatalogListAsync();
        int CountOf(string name) => list.Count(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
        var text = check.Trim();
        Match match;
        if ((match = Regex.Match(text, "^no catalog habit `([^`]+)` and exactly one catalog habit `([^`]+)`$")).Success)
        {
            Assert.Equal(0, CountOf(match.Groups[1].Value));
            Assert.Equal(1, CountOf(match.Groups[2].Value));
        }
        else if ((match = Regex.Match(text, "^no catalog habit (.+)$")).Success)
        {
            foreach (var name in F011Text.Names(match.Groups[1].Value))
            {
                Assert.Equal(0, CountOf(name));
            }
        }
        else if ((match = Regex.Match(text, "^exactly one catalog habit whose name is `([^`]+)` ignoring case, the one created before the (?:suggestion|run)$")).Success)
        {
            var only = Assert.Single(list, item => string.Equals(item.Name, match.Groups[1].Value, StringComparison.OrdinalIgnoreCase));
            Assert.Contains(only.Id, context.CatalogHabitsCreatedBefore);
        }
        else if ((match = Regex.Match(text, "^exactly one catalog habit `([^`]+)` and exactly one `([^`]+)`$")).Success)
        {
            Assert.Equal(1, CountOf(match.Groups[1].Value));
            Assert.Equal(1, CountOf(match.Groups[2].Value));
        }
        else if ((match = Regex.Match(text, "^`([^`]+)` and `([^`]+)`, both (\\w+)$")).Success)
        {
            var state = Enum.Parse<CatalogHabitState>(match.Groups[3].Value);
            Assert.Equal(state, Assert.Single(list, item => item.Name == match.Groups[1].Value).State);
            Assert.Equal(state, Assert.Single(list, item => item.Name == match.Groups[2].Value).State);
        }
        else
        {
            throw new InvalidOperationException($"Cannot read the catalog list check \"{check}\".");
        }
    }

    // ------------------------------------------------------------ community figures (ADR 0028)

    [Then("^the anonymous visitor reads the bands: \"([^\"]*)\" is in no band$")]
    public async Task ThenIsInNoBand(string name)
    {
        arrange.AtReadTime();
        var bands = await arrange.BandsAsync();
        Assert.NotEmpty(bands.Bands);
        Assert.All(bands.Bands, band => Assert.DoesNotContain(name, band.Names));
    }

    [Then("^the anonymous visitor reads the performance of `([^`]+)`: \"Insufficient community data\", with no band and no contributor count$")]
    public async Task ThenThePerformanceIsInsufficient(string habit)
    {
        arrange.AtReadTime();
        var view = await arrange.PerformanceAsync(habit);
        Assert.False(view.IsSufficient, $"`{habit}` has sufficient community data.");
        Assert.Null(view.Band);
        Assert.Null(view.Contributors);
        Assert.Contains(F011Text.Insufficient, new[] { view.BandText, view.ContributorsText });
    }
}
