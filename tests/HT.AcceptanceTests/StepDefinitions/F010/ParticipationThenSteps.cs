using HT.AcceptanceTests.Support.F010;
using HT.Application.Community;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Then steps of F010 about result texts and participation (FR-001, FR-002).</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class ParticipationThenSteps(F010Context context, F010Arrange arrange)
{
    [Then("^the result is \"([^\"]*)\"$")]
    public void ThenTheResultIs(string expected)
    {
        Assert.True(context.MessageSet, "The item's When step gave no result.");
        Assert.Equal(expected, context.Message);
    }

    /// <summary>"it gives P": the participation the When step read.</summary>
    [Then("^it gives (\"(?:not )?taking part\".*)$")]
    public void ThenItGivesTheParticipation(string participation)
    {
        Assert.True(context.MessageSet, "The item's When step read no participation.");
        var view = context.Participation;
        Assert.True(view is not null, $"Reading the participation gave no participation: \"{context.Message}\".");
        F010Checks.Participation(view, F010Text.Participation(participation));
    }

    [Then("^reading the participation of `([^`]+)` gives (\".*)$")]
    public async Task ThenReadingTheParticipationGives(string email, string participation)
    {
        arrange.Then();
        F010Checks.Participation(await arrange.ParticipationAsync(email), F010Text.Participation(participation));
    }

    /// <summary>AC-066: each participation the When step read.</summary>
    [Then("^each gives (\".*)$")]
    public void ThenEachGives(string participation)
    {
        var spec = F010Text.Participation(participation);
        Assert.NotEmpty(context.Participations);
        foreach (var (email, result) in context.Participations)
        {
            Assert.True(result.Outcome == ParticipationReadOutcome.Found, $"Reading the participation of `{email}` gave {result.Outcome}: \"{result.Message}\".");
            F010Checks.Participation(result.Participation!, spec);
        }
    }
}
