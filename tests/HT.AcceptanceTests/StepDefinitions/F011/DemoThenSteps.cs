using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Operator;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The Then steps of F011 about demo suggestion loading and the demo accounts (FR-030).</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class DemoThenSteps(F011Context context, F011Arrange arrange)
{
    private F011Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ the results of the run

    /// <summary>The results of the account, compared ignoring case (an existing account may have been registered in other case).</summary>
    private List<(string? Email, string Text)> LinesFor(string email) =>
        arrange.DemoLines().Where(line => string.Equals(line.Email, email, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>The texts appear among the account's results in this order (each (email, text) names the account's demo email).</summary>
    private void ContainInOrder(string email, IReadOnlyList<string> texts)
    {
        var lines = LinesFor(email);
        var matched = new List<(string? Email, string Text)>();
        foreach (var line in lines)
        {
            if (matched.Count < texts.Count && line.Text == texts[matched.Count])
            {
                matched.Add(line);
            }
        }

        Assert.True(matched.Count == texts.Count, $"The results for `{email}` are {string.Join(", ", lines.Select(line => $"({line.Email}, {line.Text})"))}; expected {string.Join(", ", texts)} in this order.");
        Assert.All(matched, line => Assert.Equal(email, line.Email));
        foreach (var text in texts)
        {
            context.ExpectedLines.Add((email, text));
        }
    }

    [Then("^for each of (.+), its results contain (.+), in this order$")]
    public void ThenForEachItsResultsContainInOrder(string emails, string tuples)
    {
        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, context.DemoSuggestions?.Outcome);
        var texts = F011Text.EmailTuples(tuples);
        foreach (var email in F011Text.Emails(emails))
        {
            ContainInOrder(email, texts);
        }
    }

    [Then("^its results contain (\\(email, .+\\)) for each of (.+)$")]
    public void ThenItsResultsContainForEachOf(string tuples, string emails)
    {
        var texts = F011Text.EmailTuples(tuples);
        foreach (var email in F011Text.Emails(emails))
        {
            ContainInOrder(email, texts);
        }
    }

    [Then("^its results contain (\\(email, .+\\)) for `([^`]+)` and for `([^`]+)`$")]
    public void ThenItsResultsContainForAndFor(string tuples, string first, string second)
    {
        var texts = F011Text.EmailTuples(tuples);
        ContainInOrder(first, texts);
        ContainInOrder(second, texts);
    }

    [Then("^its results contain no other result$")]
    public void ThenItsResultsContainNoOtherResult()
    {
        var lines = arrange.DemoLines();
        Assert.NotEmpty(context.ExpectedLines);
        Assert.Equal(context.ExpectedLines.Count, lines.Count);
        Assert.All(lines, line => Assert.Contains((line.Email ?? string.Empty, line.Text), context.ExpectedLines));
    }

    [Then("^its results contain \\(`([^`]+)`, ([^()]+)\\) and no other result for `([^`]+)`$")]
    public void ThenItsResultsContainAndNoOtherResultFor(string email, string text, string account)
    {
        Assert.Equal(email, account);
        var lines = LinesFor(account);
        var expected = new List<(string? Email, string Text)> { (email, text) };
        Assert.Equal(expected, lines);
    }

    [Then("^its results are exactly (.+)$")]
    public void ThenItsResultsAreExactly(string tuples)
    {
        Assert.Equal(F011Text.Tuples(tuples), arrange.DemoLines());
    }

    [Then("^no result contains (.+)$")]
    public void ThenNoResultContains(string texts)
    {
        var lines = arrange.DemoLines();
        Assert.NotEmpty(lines);
        foreach (var forbidden in F011Text.Texts(texts))
        {
            Assert.DoesNotContain(lines, line => line.Text.Contains(forbidden, StringComparison.Ordinal)
                || (line.Email ?? string.Empty).Contains(forbidden, StringComparison.Ordinal));
        }
    }

    // ------------------------------------------------------------ sign-in

    [Then("^sign-in with `([^`]+)` succeeds for each of (.+)$")]
    public async Task ThenSignInSucceedsForEachOf(string password, string emails)
    {
        foreach (var email in F011Text.Emails(emails))
        {
            var result = await Driver.SignInAsync(email, password);
            Assert.True(result.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {result.Outcome}: \"{result.Message}\".");
        }
    }

    [Then("^sign-in with `([^`]+)` does not succeed for (.+)$")]
    public async Task ThenSignInDoesNotSucceedFor(string password, string emails)
    {
        foreach (var email in F011Text.Emails(emails))
        {
            Assert.NotEqual(SignInOutcome.SignedIn, (await Driver.SignInAsync(email, password)).Outcome);
        }
    }

    [Then("^sign-in with `([^`]+)` and `([^`]+)` does not succeed$")]
    public async Task ThenSignInWithAndDoesNotSucceed(string email, string password)
    {
        Assert.NotEqual(SignInOutcome.SignedIn, (await Driver.SignInAsync(email, password)).Outcome);
    }

    [Then("^sign-in with `([^`]+)` and `([^`]+)` succeeds, and that account lists exactly the custom habit `([^`]+)`, with no suggestion state$")]
    public async Task ThenSignInSucceedsAndListsExactly(string email, string password, string habit)
    {
        arrange.AtReadTime();
        var user = await arrange.SignInAsync(email, password);
        var result = await Driver.ListCustomHabitsAsync(user);
        Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"Listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
        var only = Assert.Single(result.Habits);
        Assert.Equal(habit, only.Name);
        Assert.Null(only.Suggestion);
    }

    // ------------------------------------------------------------ the demo accounts' custom habits

    private static readonly Regex HabitState = new(
        "`(?<habit>[^`]+)` with \"(?<state>[^\"]*)\"(?: with the reason \"(?<reason>[^\"]*)\")?",
        RegexOptions.CultureInvariant);

    /// <summary>AC-050: "`x` lists exactly `A` with "S" and `B` with "S2" (with the reason R)": in the list the When step read.</summary>
    [Then("^`([^`]+)` lists exactly (.+)$")]
    public void ThenListsExactly(string email, string habits)
    {
        var list = context.HabitLists.TryGetValue(email, out var read)
            ? read
            : throw new InvalidOperationException($"The When step did not list the custom habits of `{email}`.");
        var expected = HabitState.Matches(habits).ToList();
        F011Text.RequireOnlySeparators(HabitState.Replace(habits, string.Empty), habits);
        Assert.Equal(
            expected.Select(match => match.Groups["habit"].Value).Order(StringComparer.Ordinal),
            list.Select(habit => habit.Name).Order(StringComparer.Ordinal));
        foreach (var match in expected)
        {
            var fields = $"the suggestion state \"{match.Groups["state"].Value}\"";
            if (match.Groups["reason"].Success)
            {
                fields += $" with the reason \"{match.Groups["reason"].Value}\"";
            }

            F011Checks.CustomHabit(Assert.Single(list, habit => habit.Name == match.Groups["habit"].Value), fields);
        }
    }

    /// <summary>AC-050: "`A` has the category …; `B` the category …": in the lists the When step read.</summary>
    [Then("^`([^`]+)` has (the category .+); `([^`]+)` (the category .+)$")]
    public void ThenHasTheFields(string first, string firstFields, string second, string secondFields)
    {
        var habits = context.HabitLists.Values.SelectMany(list => list).ToList();
        F011Checks.CustomHabit(Assert.Single(habits, habit => habit.Name == first), firstFields);
        F011Checks.CustomHabit(Assert.Single(habits, habit => habit.Name == second), secondFields);
    }

    [Then("^no custom habit of any of them has a suggestion state$")]
    public void ThenNoCustomHabitHasASuggestionState()
    {
        Assert.NotEmpty(context.HabitLists);
        foreach (var (email, list) in context.HabitLists)
        {
            Assert.All(list, habit => Assert.True(habit.Suggestion is null, $"`{email}`'s `{habit.Name}` has the suggestion state \"{habit.Suggestion?.Text}\"."));
        }
    }
}
