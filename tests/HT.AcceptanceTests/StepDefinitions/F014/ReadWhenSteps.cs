using HT.AcceptanceTests.Support.F014;
using HT.Application.Records;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.StepDefinitions.F014;

/// <summary>The When steps of the personal reads and of token management phrased as a read or request.</summary>
[Binding]
[Scope(Tag = "F014")]
public sealed class ReadWhenSteps(F014Arrange arrange, F014Context context, F014Driver driver, F014Reads reads)
{
    /// <summary>
    /// "`x` reads …", "`x` requests …", "an anonymous visitor requests …": token management ("their token status at
    /// T", "token generation at T", …) or one of the personal reads (see <see cref="F014Reads"/>).
    /// </summary>
    [When(@"^(an anonymous visitor|`[^`]+`) (?:reads|requests) (.+)$")]
    public Task WhenActorReads(string actor, string phrase) => reads.ActAsync(actor, phrase);

    /// <summary>AC-029: the existing recording use case changes the record of the date (a correction).</summary>
    [When(@"^`([^`]+)` corrects the record of (" + D + ") to (\\d+) minutes at (" + T + ")$")]
    public async Task WhenCorrects(string user, string date, string minutes, string at)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        var day = Date(date);
        context.WhenTime = instant;
        context.WhenActor = user;
        driver.SetNow(instant);
        var account = arrange.Account(user);
        var goal = arrange.OnlyGoalOf(user);
        Assert.Equal(HT.Domain.Habits.Measurement.Duration, Measurement(goal));

        var history = await driver.GetHistoryAsync(account.ActingUser, goal.Id, day, day);
        Assert.True(history.Outcome == HistoryOutcome.Found, $"Reading the history gave {history.Outcome}: \"{history.Message}\".");
        var record = Assert.Single(history.History!.Entries.SelectMany(entry => entry.Records), candidate => candidate.Date == day);

        var changed = await driver.ChangeRecordAsync(account.ActingUser, goal.Id, record.Id, new RecordInput
        {
            Answer = null,
            Amount = Int(minutes),
            Note = null,
        });
        Assert.True(changed.Outcome == RecordWriteOutcome.Changed, $"Correcting the record gave {changed.Outcome}: \"{changed.Message}\".");
    }

    private static HT.Domain.Habits.Measurement Measurement(F014Goal goal) => goal.Settings.Measurement;
}
