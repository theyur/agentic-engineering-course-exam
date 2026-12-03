using HT.AcceptanceTests.Support.F010;
using HT.Domain.Evaluation;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Then steps of F010 about a goal's private history (FR-003, FR-018).</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class GoalThenSteps(F010Arrange arrange)
{
    private const string D = F010Text.D;
    private const string T = F010Text.T;

    [Then("^reading the history of the goal from (" + D + ") to (" + D + ") gives (.+)$")]
    public async Task ThenReadingTheHistoryGives(string first, string last, string entries)
    {
        arrange.Then();
        var expected = F010Text.History(entries).OrderBy(entry => entry.Date).ToList();
        var history = await arrange.HistoryAsync(arrange.OnlyGoal(), F010Text.Date(first), F010Text.Date(last));
        var actual = history.Entries
            .OrderBy(entry => entry.FirstDate)
            .Select(entry => new F010Text.HistorySpec(
                entry.FirstDate,
                entry.State,
                entry.Records.Count == 0 ? null : Assert.Single(entry.Records).Answer))
            .ToList();
        Assert.Equal(expected, actual);
        Assert.All(history.Entries, entry => Assert.Equal(entry.FirstDate, entry.LastDate));
    }

    [Then("^reading the recent notes of the goal gives \\((" + D + "), \"([^\"]*)\", (\\w+)\\)$")]
    public async Task ThenReadingTheRecentNotesGives(string date, string note, string state)
    {
        arrange.Then();
        var notes = await arrange.RecentNotesAsync(arrange.OnlyGoal());
        var only = Assert.Single(notes);
        Assert.Equal(F010Text.Date(date), only.FirstDate);
        Assert.Equal(F010Text.Date(date), only.LastDate);
        Assert.Equal(note, only.Note);
        Assert.Equal(Enum.Parse<EvaluationState>(state), only.State);
    }

    [Then("^reading the report of the goal gives the consistency \"([^\"]*)\"$")]
    public async Task ThenReadingTheReportGives(string consistency)
    {
        arrange.Then();
        Assert.Equal(consistency, (await arrange.ReportAsync(arrange.OnlyGoal())).Stats.ConsistencyText);
    }

    [Then("^the report of the goal read at (" + T + ") gives the consistency \"([^\"]*)\"$")]
    public async Task ThenTheReportReadAtGives(string time, string consistency)
    {
        arrange.Then(time);
        Assert.Equal(consistency, (await arrange.ReportAsync(arrange.OnlyGoal())).Stats.ConsistencyText);
    }
}
