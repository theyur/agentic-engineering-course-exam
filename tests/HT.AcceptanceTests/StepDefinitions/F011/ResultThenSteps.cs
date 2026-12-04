using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F011;
using HT.Application.Habits;

namespace HT.AcceptanceTests.StepDefinitions.F011;

/// <summary>The Then steps of F011 about the result of the item's When step.</summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class ResultThenSteps(F011Context context)
{
    private static readonly string[] Decisions = ["approve", "save as draft", "reject", "delete custom habit"];

    private F011Outcome Outcome => context.Outcome ?? throw new InvalidOperationException("The item's When step gave no result.");

    [Then("^suggesting succeeds$")]
    public void ThenSuggestingSucceeds() => SuggestingSucceeds();

    [Then("^it succeeds$")]
    public void ThenItSucceeds() => Succeeds();

    /// <summary>
    /// "the result is T": a refusal with the text T (and, for a suggested starting goal refusal, its position: "with
    /// position N" or "with no position"); "the result is suggesting succeeds" and "the result is succeeds" are successes.
    /// </summary>
    [Then("^the result is (.+)$")]
    public void ThenTheResultIs(string result)
    {
        var text = result.Trim();
        if (text == "suggesting succeeds")
        {
            SuggestingSucceeds();
            return;
        }

        if (text == "succeeds")
        {
            Succeeds();
            return;
        }

        var match = Regex.Match(text, "^\"([^\"]*)\"(?: with (?:(?<none>no position)|position (?<position>\\d+)))?$");
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the result \"{result}\".");
        }

        Assert.False(Outcome.Succeeded, $"The {Outcome.UseCase} use case succeeded; expected \"{match.Groups[1].Value}\".");
        Assert.Equal(match.Groups[1].Value, Outcome.Message);
        if (match.Groups["none"].Success)
        {
            Assert.Null(Outcome.Position);
        }
        else if (match.Groups["position"].Success)
        {
            Assert.Equal(F011Text.Int(match.Groups["position"].Value), Outcome.Position);
        }
    }

    [Then("^it is unpublished at once, without asking to confirm \\(no goal uses it\\)$")]
    public void ThenItIsUnpublishedAtOnce()
    {
        var result = context.Unpublish ?? throw new InvalidOperationException("The item's When step did not unpublish.");
        Assert.Equal(CatalogHabitUnpublishOutcome.Unpublished, result.Outcome);
        Assert.True(result.GoalCount is null or 0, $"Unpublishing named {result.GoalCount} goals.");
    }

    private void SuggestingSucceeds()
    {
        Assert.Equal("suggest", Outcome.UseCase);
        Assert.True(Outcome.Succeeded, $"Suggesting gave \"{Outcome.Message}\".");
    }

    private void Succeeds()
    {
        Assert.Contains(Outcome.UseCase, Decisions);
        Assert.True(Outcome.Succeeded, $"The {Outcome.UseCase} use case gave \"{Outcome.Message}\".");
    }
}
