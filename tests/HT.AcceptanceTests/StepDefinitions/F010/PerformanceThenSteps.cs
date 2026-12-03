using HT.AcceptanceTests.Support.F010;
using HT.Application.Community;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Then steps of F010 about catalog habit performance (FR-012 to FR-017).</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class PerformanceThenSteps(F010Context context, F010Arrange arrange)
{
    private const string T = F010Text.T;

    /// <summary>The list entries earlier Then steps of the item named (for "every other entry").</summary>
    private readonly HashSet<string> _named = new(StringComparer.Ordinal);

    // ------------------------------------------------------------ the performance of one catalog habit

    /// <summary>The single performance the When step read.</summary>
    private CatalogHabitPerformanceView WhenPerformance()
    {
        var read = Assert.Single(context.Performances).Value;
        Assert.True(read.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance gave {read.Outcome}: \"{read.Message}\".");
        return read.Performance ?? throw new InvalidOperationException("Reading the performance gave no performance.");
    }

    private async Task<CatalogHabitPerformanceView> WhenPerformanceAsync(string habit)
    {
        var read = await arrange.WhenPerformanceAsync(habit);
        Assert.True(read.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance of `{habit}` gave {read.Outcome}: \"{read.Message}\".");
        return read.Performance ?? throw new InvalidOperationException("Reading the performance gave no performance.");
    }

    [Then("^it gives the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public void ThenItGivesTheBand(string band, string count)
    {
        F010Checks.HasBand(WhenPerformance(), band, F010Text.Int(count));
    }

    [Then("^it gives \"Insufficient community data\" with no band and no contributor count$")]
    public void ThenItGivesInsufficient()
    {
        F010Checks.IsInsufficient(WhenPerformance());
    }

    [Then("^the performance of `([^`]+)` gives the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenThePerformanceGivesTheBand(string habit, string band, string count)
    {
        arrange.Then();
        F010Checks.HasBand(await WhenPerformanceAsync(habit), band, F010Text.Int(count));
    }

    [Then("^the performance of `([^`]+)` gives \"Insufficient community data\" with no band and no contributor count$")]
    public async Task ThenThePerformanceGivesInsufficient(string habit)
    {
        arrange.Then();
        F010Checks.IsInsufficient(await WhenPerformanceAsync(habit));
    }

    [Then("^the performance of `([^`]+)` read at (" + T + ") gives the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenThePerformanceReadAtGivesTheBand(string habit, string time, string band, string count)
    {
        arrange.Then(time);
        F010Checks.HasBand(await arrange.PerformanceAsync(habit), band, F010Text.Int(count));
    }

    [Then("^the performance of `([^`]+)` read at (" + T + ") gives \"Insufficient community data\" with no band and no contributor count$")]
    public async Task ThenThePerformanceReadAtGivesInsufficient(string habit, string time)
    {
        arrange.Then(time);
        F010Checks.IsInsufficient(await arrange.PerformanceAsync(habit));
    }

    /// <summary>AC-052: every audience's read of the performance.</summary>
    [Then("^each read of the performance of `([^`]+)` gives the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public void ThenEachReadOfThePerformanceGives(string habit, string band, string count)
    {
        Assert.Equal(3, context.AudienceReads.Count);
        foreach (var read in context.AudienceReads)
        {
            Assert.True(read.Performance is not null, $"{read.Audience} read no performance of `{habit}`.");
            Assert.Equal(habit, read.Performance.HabitName);
            F010Checks.HasBand(read.Performance, band, F010Text.Int(count));
        }
    }

    // ------------------------------------------------------------ the catalog habit performance list

    private async Task<CatalogHabitPerformanceView> EntryAsync(IReadOnlyList<CatalogHabitPerformanceView> list, string habit)
    {
        var entry = F010Checks.Entry(list, habit);
        if (context.CatalogHabits.TryGetValue(habit, out var id))
        {
            Assert.Equal(id, entry.Habit);
        }

        _named.Add(habit);
        return await Task.FromResult(entry);
    }

    [Then("^(?:the catalog habit performance list|it) contains `([^`]+)` with the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenTheListContainsWithBand(string habit, string band, string count)
    {
        arrange.Then();
        F010Checks.HasBand(await EntryAsync(await arrange.WhenListAsync(), habit), band, F010Text.Int(count));
    }

    [Then("^(?:the catalog habit performance list|it) contains `([^`]+)` with \"Insufficient community data\", no band and no contributor count$")]
    public async Task ThenTheListContainsInsufficient(string habit)
    {
        arrange.Then();
        F010Checks.IsInsufficient(await EntryAsync(await arrange.WhenListAsync(), habit));
    }

    [Then("^the catalog habit performance list does not contain `([^`]+)`$")]
    public async Task ThenTheListDoesNotContain(string habit)
    {
        arrange.Then();
        var list = await arrange.WhenListAsync();
        Assert.DoesNotContain(list, entry => entry.HabitName == habit);
        if (context.CatalogHabits.TryGetValue(habit, out var id))
        {
            Assert.DoesNotContain(list, entry => entry.Habit == id);
        }
    }

    [Then("^the catalog habit performance list read at (" + T + ") contains `([^`]+)` with the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenTheListReadAtContainsWithBand(string time, string habit, string band, string count)
    {
        arrange.Then(time);
        F010Checks.HasBand(await EntryAsync(await arrange.PerformanceListAsync(), habit), band, F010Text.Int(count));
    }

    [Then("^the catalog habit performance list read at (" + T + ") does not contain `([^`]+)` and contains `([^`]+)` with the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenTheListReadAtLacksAndContains(string time, string absent, string habit, string band, string count)
    {
        arrange.Then(time);
        var list = await arrange.PerformanceListAsync();
        Assert.DoesNotContain(list, entry => entry.HabitName == absent);
        F010Checks.HasBand(await EntryAsync(list, habit), band, F010Text.Int(count));
    }

    [Then("^the catalog habit performance list read at (" + T + ") contains `([^`]+)` with \"Insufficient community data\", no band and no contributor count, and `([^`]+)` with the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task ThenTheListReadAtContainsInsufficientAndBand(string time, string insufficient, string habit, string band, string count)
    {
        arrange.Then(time);
        var list = await arrange.PerformanceListAsync();
        F010Checks.IsInsufficient(await EntryAsync(list, insufficient));
        F010Checks.HasBand(await EntryAsync(list, habit), band, F010Text.Int(count));
    }

    [Then("^the catalog habit performance list contains exactly one entry, `([^`]+)` with \"Insufficient community data\", no band and no contributor count$")]
    public async Task ThenTheListContainsExactlyOneEntry(string habit)
    {
        arrange.Then();
        var list = await arrange.WhenListAsync();
        var entry = Assert.Single(list);
        Assert.Equal(habit, entry.HabitName);
        F010Checks.IsInsufficient(entry);
    }

    [Then("^`([^`]+)` comes before `([^`]+)`, which comes before `([^`]+)`$")]
    public async Task ThenTheEntriesComeInOrder(string first, string second, string third)
    {
        arrange.Then();
        var names = (await arrange.WhenListAsync()).Select(entry => entry.HabitName).ToList();
        var a = names.IndexOf(first);
        var b = names.IndexOf(second);
        var c = names.IndexOf(third);
        Assert.True(a >= 0 && b >= 0 && c >= 0, $"The list holds {string.Join(", ", names.Select(n => $"`{n}`"))}.");
        Assert.True(a < b, $"`{first}` (at {a}) does not come before `{second}` (at {b}).");
        Assert.True(b < c, $"`{second}` (at {b}) does not come before `{third}` (at {c}).");
    }

    [Then("^it holds exactly one entry for each of (.+)$")]
    public async Task ThenItHoldsExactlyOneEntryEach(string habits)
    {
        arrange.Then();
        var list = await arrange.WhenListAsync();
        var names = F010Text.Backticked(habits);
        Assert.NotEmpty(names);
        foreach (var habit in names)
        {
            Assert.Single(list, entry => entry.HabitName == habit);
        }
    }

    [Then("^the entries of `([^`]+)` and `([^`]+)` differ only in the catalog habit they name$")]
    public async Task ThenTheEntriesDifferOnlyInTheHabit(string first, string second)
    {
        arrange.Then();
        var list = await arrange.WhenListAsync();
        var a = F010Checks.Entry(list, first);
        var b = F010Checks.Entry(list, second);
        Assert.NotEqual(a.Habit, b.Habit);
        Assert.Equal(F010Checks.Content(a), F010Checks.Content(b));
    }

    [Then("^every other entry gives \"Insufficient community data\", no band and no contributor count$")]
    public async Task ThenEveryOtherEntryIsInsufficient()
    {
        arrange.Then();
        Assert.NotEmpty(_named);
        foreach (var entry in (await arrange.WhenListAsync()).Where(entry => !_named.Contains(entry.HabitName)))
        {
            F010Checks.IsInsufficient(entry);
        }
    }

    [Then("^reading the performance of `([^`]+)`, of `([^`]+)` and of `([^`]+)` gives the same as their entries$")]
    public async Task ThenReadingThePerformancesGivesTheEntries(string first, string second, string third)
    {
        arrange.Then();
        var list = await arrange.WhenListAsync();
        foreach (var habit in new[] { first, second, third })
        {
            var entry = F010Checks.Entry(list, habit);
            var read = await arrange.Driver.GetPerformanceAsync(entry.Habit);
            Assert.True(read.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance of `{habit}` gave {read.Outcome}: \"{read.Message}\".");
            Assert.Equal(entry, read.Performance);
        }
    }

    // ------------------------------------------------------------ AC-055: no private value in any view

    [Then("^none of the entry of \"([^\"]+)\" in the bands, the list entries of `([^`]+)` and `([^`]+)`, and the performances of `([^`]+)` and `([^`]+)` contains, apart from the identifier of the catalog habit an entry names, (.+)$")]
    public async Task ThenNoPrivateValueAppears(string name, string listFirst, string listSecond, string performanceFirst, string performanceSecond, string values)
    {
        arrange.Then();
        var forbidden = F010Text.Backticked(values).Concat(F010Text.Quoted(values)).ToList();
        Assert.NotEmpty(forbidden);

        var bands = await arrange.WhenBandsAsync();
        var entry = Assert.Single(bands.Bands.SelectMany(band => band.Names), listed => listed == name);
        var list = await arrange.WhenListAsync();
        var texts = new List<(string What, string Text)>
        {
            ($"the entry of \"{name}\" in the bands", entry),
            ($"the list entry of `{listFirst}`", F010Checks.TextsOf(F010Checks.Entry(list, listFirst))),
            ($"the list entry of `{listSecond}`", F010Checks.TextsOf(F010Checks.Entry(list, listSecond))),
            ($"the performance of `{performanceFirst}`", F010Checks.TextsOf(await WhenPerformanceAsync(performanceFirst))),
            ($"the performance of `{performanceSecond}`", F010Checks.TextsOf(await WhenPerformanceAsync(performanceSecond))),
        };

        foreach (var (what, text) in texts)
        {
            foreach (var value in forbidden)
            {
                Assert.False(
                    text.Contains(value, StringComparison.OrdinalIgnoreCase),
                    $"{what} contains \"{value}\": {text}");
            }
        }
    }
}
