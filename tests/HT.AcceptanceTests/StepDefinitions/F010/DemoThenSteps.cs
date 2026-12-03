using HT.AcceptanceTests.Support.F010;
using HT.Application.Accounts;
using HT.Application.Operator;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Then steps of F010 about demo community loading (FR-030, FR-031).</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class DemoThenSteps(F010Context context, F010Arrange arrange)
{
    private const string T = F010Text.T;

    /// <summary>The results earlier Then steps of the item named (for "no other result").</summary>
    private readonly List<(string? Email, string Text)> _named = [];

    private List<(string? Email, string Text)> Lines()
    {
        var result = context.DemoCommunity ?? throw new InvalidOperationException("Demo community loading did not run in the When step.");
        return F010Arrange.Lines(result);
    }

    /// <summary>"for each of E, its results contain (email, A), (email, B) and (email, C), in this order".</summary>
    [Then("^for each of (.+?), its results contain (\\(email, .+\\)), in this order$")]
    public void ThenForEachItsResultsContainInOrder(string emails, string tuples)
    {
        var lines = Lines();
        var texts = F010Text.EmailTuples(tuples);
        foreach (var email in F010Text.Emails(emails))
        {
            var previous = -1;
            foreach (var text in texts)
            {
                var index = lines.FindIndex(previous + 1, line => line.Email == email && line.Text == text);
                Assert.True(
                    index > previous,
                    $"The results do not contain ({email}, {text}) after the earlier ones: {Format(lines)}");
                previous = index;
                _named.Add((email, text));
            }
        }
    }

    [Then("^its results contain no other result$")]
    public void ThenItsResultsContainNoOtherResult()
    {
        var lines = Lines();
        Assert.NotEmpty(_named);
        Assert.Equal(_named.Count, lines.Count);
        foreach (var line in lines)
        {
            Assert.Contains(line, _named);
        }
    }

    [Then("^no result contains (.+)$")]
    public void ThenNoResultContains(string values)
    {
        var forbidden = F010Text.Quoted(values);
        Assert.NotEmpty(forbidden);
        foreach (var (email, text) in Lines())
        {
            foreach (var value in forbidden)
            {
                Assert.DoesNotContain(value, text, StringComparison.Ordinal);
                Assert.DoesNotContain(value, email ?? string.Empty, StringComparison.Ordinal);
            }
        }
    }

    [Then("^sign-in with `([^`]+)` succeeds for each of (.+)$")]
    public async Task ThenSignInSucceedsForEach(string password, string emails)
    {
        arrange.Then();
        foreach (var email in F010Text.Emails(emails))
        {
            var signIn = await arrange.Driver.SignInAsync(email, password);
            Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {signIn.Outcome}: \"{signIn.Message}\".");
        }
    }

    [Then("^its results are \\(email, ([^)]+)\\) for each of (.+), and no other result$")]
    public void ThenItsResultsAreForEach(string text, string emails)
    {
        var expected = F010Text.Emails(emails).Select(email => ((string?)email, text)).ToList();
        Assert.Equal(expected, Lines());
    }

    [Then("^its results are exactly \\(([^)]+)\\)$")]
    public void ThenItsResultsAreExactly(string text)
    {
        Assert.Equal([((string?)null, text)], Lines());
    }

    [Then("^its results contain \\(([^,()]+), ([^)]+)\\) and no other result for `([^`]+)`$")]
    public void ThenItsResultsContainOnlyFor(string email, string text, string account)
    {
        Assert.Equal(account, email);
        var forAccount = Lines().Where(line => line.Email == account).ToList();
        Assert.Equal([((string?)account, text)], forAccount);
    }

    [Then("^the anonymous visitor's registration of `([^`]+)` with the password `([^`]+)` at (" + T + ") succeeds$")]
    public async Task ThenTheRegistrationSucceeds(string email, string password, string time)
    {
        arrange.Then(time);
        var registered = await arrange.Driver.RegisterAsync(email, password, null, null);
        Assert.True(registered.Outcome == RegistrationOutcome.Registered, $"Registering `{email}` gave {registered.Outcome}: \"{registered.Message}\".");
    }

    [Then("^sign-in with `([^`]+)` and `([^`]+)` at (" + T + ") still succeeds$")]
    public async Task ThenSignInStillSucceeds(string email, string password, string time)
    {
        arrange.Then(time);
        var signIn = await arrange.Driver.SignInAsync(email, password);
        Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {signIn.Outcome}: \"{signIn.Message}\".");
    }

    [Then("^the goals overview of `([^`]+)` \\(slice 6's overview use case\\) read at (" + T + ") holds no goal$")]
    public async Task ThenTheGoalsOverviewHoldsNoGoal(string email, string time)
    {
        arrange.Then(time);
        Assert.Empty((await arrange.OverviewAsync(email)).Goals);
    }

    private static string Format(IEnumerable<(string? Email, string Text)> lines) =>
        string.Join("; ", lines.Select(line => line.Email is null ? $"({line.Text})" : $"({line.Email}, {line.Text})"));
}
