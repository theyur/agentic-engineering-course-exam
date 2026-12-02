using HT.AcceptanceTests.Support.F010;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Then steps of F010 about the Consistency Bands and the band summary (FR-008 to FR-011).</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class BandThenSteps(F010Context context, F010Arrange arrange)
{
    private const string T = F010Text.T;

    // ------------------------------------------------------------ the bands

    [Then("^\"([^\"]+)\" is in \"([^\"]+)\"$")]
    public async Task ThenNameIsInBand(string name, string band)
    {
        arrange.Then();
        F010Checks.InBand(await arrange.WhenBandsAsync(), name, band);
    }

    [Then("^\"([^\"]+)\" is in no band$")]
    public async Task ThenNameIsInNoBand(string name)
    {
        arrange.Then();
        F010Checks.InNoBand(await arrange.WhenBandsAsync(), name);
    }

    [Then("^(\"[^\"]+\"(?:(?:, | and )\"[^\"]+\")*) are in \"([^\"]+)\"$")]
    public async Task ThenNamesAreInBand(string names, string band)
    {
        arrange.Then();
        var view = await arrange.WhenBandsAsync();
        foreach (var name in F010Text.Quoted(names))
        {
            F010Checks.InBand(view, name, band);
        }
    }

    /// <summary>"in B, N1 comes before N2, which comes before N3": their order within band B.</summary>
    [Then("^in \"([^\"]+)\", \"([^\"]+)\" comes before \"([^\"]+)\", which comes before \"([^\"]+)\"$")]
    public async Task ThenNamesComeInOrder(string band, string first, string second, string third)
    {
        arrange.Then();
        var names = F010Checks.Band(await arrange.WhenBandsAsync(), band).Names.ToList();
        var a = names.IndexOf(first);
        var b = names.IndexOf(second);
        var c = names.IndexOf(third);
        Assert.True(a >= 0 && b >= 0 && c >= 0, $"\"{band}\" lists {string.Join(", ", names.Select(n => $"\"{n}\""))}.");
        Assert.True(a < b, $"In \"{band}\", \"{first}\" (at {a}) does not come before \"{second}\" (at {b}).");
        Assert.True(b < c, $"In \"{band}\", \"{second}\" (at {b}) does not come before \"{third}\" (at {c}).");
    }

    [Then("^the bands give \"([^\"]+)\" in \"([^\"]+)\"$")]
    public async Task ThenTheBandsGiveNameInBand(string name, string band)
    {
        arrange.Then();
        F010Checks.InBand(await arrange.WhenBandsAsync(), name, band);
    }

    [Then("^the bands give \"([^\"]+)\" in no band$")]
    public async Task ThenTheBandsGiveNameInNoBand(string name)
    {
        arrange.Then();
        F010Checks.InNoBand(await arrange.WhenBandsAsync(), name);
    }

    [Then("^the bands read at (" + T + ") give \"([^\"]+)\" in \"([^\"]+)\"$")]
    public async Task ThenTheBandsReadAtGiveNameInBand(string time, string name, string band)
    {
        arrange.Then(time);
        F010Checks.InBand(await arrange.BandsAsync(), name, band);
    }

    [Then("^the bands read at (" + T + ") give \"([^\"]+)\" in no band$")]
    public async Task ThenTheBandsReadAtGiveNameInNoBand(string time, string name)
    {
        arrange.Then(time);
        F010Checks.InNoBand(await arrange.BandsAsync(), name);
    }

    [Then("^the bands give (\"[^\"]+\" listing exactly .+)$")]
    public async Task ThenTheBandsGiveExactly(string bands)
    {
        arrange.Then();
        F010Checks.Exactly(await arrange.WhenBandsAsync(), F010Text.ExactBandsOf(bands));
    }

    [Then("^the bands read at (" + T + ") give (\"[^\"]+\" listing exactly .+)$")]
    public async Task ThenTheBandsReadAtGiveExactly(string time, string bands)
    {
        arrange.Then(time);
        F010Checks.Exactly(await arrange.BandsAsync(), F010Text.ExactBandsOf(bands));
    }

    [Then("^the bands give four empty bands$")]
    public async Task ThenTheBandsGiveFourEmptyBands()
    {
        arrange.Then();
        var view = await arrange.WhenBandsAsync();
        Assert.Equal(4, view.Bands.Count);
        foreach (var band in view.Bands)
        {
            Assert.Empty(band.Names);
        }
    }

    /// <summary>AC-052: every audience's read of the bands places the names as given.</summary>
    [Then("^each read of the bands gives (.+)$")]
    public void ThenEachReadOfTheBandsGives(string placements)
    {
        var expected = F010Text.PlacementsOf(placements);
        Assert.Equal(3, context.AudienceReads.Count);
        foreach (var read in context.AudienceReads)
        {
            foreach (var (name, band) in expected)
            {
                F010Checks.InBand(read.Bands, name, band);
            }
        }
    }

    [Then("^no band lists `([^`]+)` or an entry without a public display name$")]
    public async Task ThenNoBandListsTheEmail(string email)
    {
        arrange.Then();
        foreach (var band in (await arrange.WhenBandsAsync()).Bands)
        {
            foreach (var name in band.Names)
            {
                Assert.False(string.IsNullOrWhiteSpace(name), $"\"{band.Label}\" lists an entry without a public display name.");
                Assert.DoesNotContain(email, name, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    /// <summary>AC-056: the entry of N is its public display name and nothing else.</summary>
    [Then("^the entry of \"([^\"]+)\" gives its public display name and nothing else: no percentage \\((.+)\\), no count of results \\((.+)\\), no streak and no rank or position$")]
    public async Task ThenTheEntryGivesOnlyTheName(string name, string percentages, string counts)
    {
        arrange.Then();
        var view = await arrange.WhenBandsAsync();
        var entries = view.Bands.SelectMany(band => band.Names).Where(entry => entry.Contains(name, StringComparison.Ordinal)).ToList();
        var entry = Assert.Single(entries);
        Assert.Equal(name, entry);
        foreach (var value in F010Text.Quoted(percentages).Concat(F010Text.Quoted(counts)))
        {
            Assert.DoesNotContain(value, entry, StringComparison.Ordinal);
        }
    }

    // ------------------------------------------------------------ the band summary

    [Then("^it gives (90%\\+: .+)$")]
    public async Task ThenItGivesTheSummary(string counts)
    {
        arrange.Then();
        F010Checks.Summary(await arrange.WhenSummaryAsync(), F010Text.SummaryOf(counts));
    }

    [Then("^the band summary gives (90%\\+: .+)$")]
    public async Task ThenTheBandSummaryGives(string counts)
    {
        arrange.Then();
        F010Checks.Summary(await arrange.WhenSummaryAsync(), F010Text.SummaryOf(counts));
    }

    [Then("^the band summary read at (" + T + ") gives (90%\\+: .+)$")]
    public async Task ThenTheBandSummaryReadAtGives(string time, string counts)
    {
        arrange.Then(time);
        F010Checks.Summary(await arrange.SummaryAsync(), F010Text.SummaryOf(counts));
    }

    /// <summary>AC-058: the count C read in a Given step, less one.</summary>
    [Then("^the band summary read at (" + T + ") gives C − 1 for \"([^\"]+)\"$")]
    public async Task ThenTheBandSummaryReadAtGivesOneLess(string time, string band)
    {
        arrange.Then(time);
        var remembered = context.RememberedCount ?? throw new InvalidOperationException("No step read the count C.");
        Assert.Equal(remembered - 1, F010Checks.SummaryCount(await arrange.SummaryAsync(), band));
    }

    // ------------------------------------------------------------ AC-052: the same content for every audience

    [Then("^the three reads of each of these views are equal$")]
    public void ThenTheThreeReadsAreEqual()
    {
        Assert.Equal(3, context.AudienceReads.Count);
        var first = context.AudienceReads[0];
        foreach (var other in context.AudienceReads.Skip(1))
        {
            Assert.Equal(first.Bands, other.Bands);
            Assert.Equal(first.Summary, other.Summary);
            Assert.Equal(first.List, other.List);
            Assert.Equal(first.Performance, other.Performance);
        }
    }
}
