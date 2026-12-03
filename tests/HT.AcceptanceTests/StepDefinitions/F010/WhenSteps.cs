using HT.AcceptanceTests.Support.F010;
using HT.Application.Community;
using HT.Application.Habits;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The When steps of F010: participation, the community views, corrections and demo community loading.</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class WhenSteps(F010Context context, F010Arrange arrange)
{
    private const string D = F010Text.D;
    private const string T = F010Text.T;
    private const string Actor = "(`[^`]+`|the anonymous visitor)";

    private F010Driver Driver => arrange.Driver;

    private void Result(string? message)
    {
        context.Message = message;
        context.MessageSet = true;
    }

    // ------------------------------------------------------------ participation (FR-001, FR-002)

    // Each step below has two bindings: one with the leading "at T" and one without it. Reqnroll drops a capturing group
    // that takes no part in the match, so an optional "at T" group cannot serve both forms.

    [When("^at (" + T + ") " + Actor + " reads the participation$")]
    public Task WhenAtTimeReadsTheParticipation(string time, string actor) => ReadsTheParticipationAsync(time, actor);

    [When("^" + Actor + " reads the participation$")]
    public Task WhenReadsTheParticipation(string actor) => ReadsTheParticipationAsync(null, actor);

    private async Task ReadsTheParticipationAsync(string? time, string actor)
    {
        arrange.When(time);
        var (_, user) = await arrange.ActorAsync(actor);
        var result = await Driver.GetParticipationAsync(user);
        Result(result.Message);
        context.Participation = result.Participation;
    }

    [When("^at (" + T + ") " + Actor + " takes part as \"([^\"]*)\"$")]
    public Task WhenAtTimeTakesPartAs(string time, string actor, string name) => TakesPartAsAsync(time, actor, name);

    [When("^" + Actor + " takes part as \"([^\"]*)\"$")]
    public Task WhenTakesPartAs(string actor, string name) => TakesPartAsAsync(null, actor, name);

    private async Task TakesPartAsAsync(string? time, string actor, string name)
    {
        arrange.When(time);
        var (_, user) = await arrange.ActorAsync(actor);
        Result((await Driver.SaveParticipationAsync(user, true, name)).Message);
    }

    [When("^at (" + T + ") " + Actor + " turns participation off$")]
    public Task WhenAtTimeTurnsParticipationOff(string time, string actor) => TurnsParticipationOffAsync(time, actor, null);

    [When("^" + Actor + " turns participation off$")]
    public Task WhenTurnsParticipationOff(string actor) => TurnsParticipationOffAsync(null, actor, null);

    [When("^at (" + T + ") " + Actor + " turns participation off with the name \"([^\"]*)\"$")]
    public Task WhenAtTimeTurnsParticipationOffWithTheName(string time, string actor, string name) =>
        TurnsParticipationOffAsync(time, actor, name);

    [When("^" + Actor + " turns participation off with the name \"([^\"]*)\"$")]
    public Task WhenTurnsParticipationOffWithTheName(string actor, string name) => TurnsParticipationOffAsync(null, actor, name);

    private async Task TurnsParticipationOffAsync(string? time, string actor, string? name)
    {
        arrange.When(time);
        var (_, user) = await arrange.ActorAsync(actor);
        Result((await Driver.SaveParticipationAsync(user, false, name)).Message);
    }

    /// <summary>AC-066: "at T each of `a`, `b` … and `g` reads the participation".</summary>
    [When("^at (" + T + ") each of (.+) reads the participation$")]
    public async Task WhenEachReadsTheParticipation(string time, string emails)
    {
        arrange.When(time);
        foreach (var email in F010Text.Emails(emails))
        {
            context.Participations.Add((email, await arrange.ReadParticipationAsync(email)));
        }
    }

    // ------------------------------------------------------------ community views (FR-008 to FR-012)

    [When("^at (" + T + ") the anonymous visitor reads the bands$")]
    public Task WhenAtTimeReadsTheBands(string time) => ReadsTheBandsAsync(time);

    [When("^the anonymous visitor reads the bands$")]
    public Task WhenReadsTheBands() => ReadsTheBandsAsync(null);

    private async Task ReadsTheBandsAsync(string? time)
    {
        arrange.When(time);
        context.Bands = await arrange.BandsAsync();
    }

    [When("^at (" + T + ") the anonymous visitor reads the band summary$")]
    public Task WhenAtTimeReadsTheBandSummary(string time) => ReadsTheBandSummaryAsync(time);

    [When("^the anonymous visitor reads the band summary$")]
    public Task WhenReadsTheBandSummary() => ReadsTheBandSummaryAsync(null);

    private async Task ReadsTheBandSummaryAsync(string? time)
    {
        arrange.When(time);
        context.Summary = await arrange.SummaryAsync();
    }

    [When("^at (" + T + ") the anonymous visitor reads the bands and the band summary$")]
    public Task WhenAtTimeReadsTheBandsAndTheBandSummary(string time) => ReadsTheBandsAndTheBandSummaryAsync(time);

    [When("^the anonymous visitor reads the bands and the band summary$")]
    public Task WhenReadsTheBandsAndTheBandSummary() => ReadsTheBandsAndTheBandSummaryAsync(null);

    private async Task ReadsTheBandsAndTheBandSummaryAsync(string? time)
    {
        arrange.When(time);
        context.Bands = await arrange.BandsAsync();
        context.Summary = await arrange.SummaryAsync();
    }

    [When("^at (" + T + ") the anonymous visitor reads the catalog habit performance list$")]
    public Task WhenAtTimeReadsThePerformanceList(string time) => ReadsThePerformanceListAsync(time);

    [When("^the anonymous visitor reads the catalog habit performance list$")]
    public Task WhenReadsThePerformanceList() => ReadsThePerformanceListAsync(null);

    private async Task ReadsThePerformanceListAsync(string? time)
    {
        arrange.When(time);
        context.List = await arrange.PerformanceListAsync();
    }

    [When("^the anonymous visitor reads the performance of (?:the catalog habit )?`([^`]+)`$")]
    public async Task WhenReadsThePerformanceOf(string habit)
    {
        arrange.When(null);
        var result = await arrange.PerformanceResultAsync(habit);
        context.Performances[habit] = result;
        Result(result.Message);
    }

    /// <summary>"an unknown identifier": an identifier the test creates, which belongs to no catalog habit.</summary>
    [When("^the anonymous visitor reads the performance of an unknown identifier$")]
    public async Task WhenReadsThePerformanceOfAnUnknownIdentifier()
    {
        arrange.When(null);
        var result = await Driver.GetPerformanceAsync(new HabitId(Guid.NewGuid()));
        context.Performances["an unknown identifier"] = result;
        Result(result.Message);
    }

    /// <summary>AC-055: the bands, the list and the performances of two habits.</summary>
    [When("^the anonymous visitor reads the bands, the catalog habit performance list, the performance of `([^`]+)` and the performance of `([^`]+)`$")]
    public async Task WhenReadsTheBandsTheListAndTwoPerformances(string first, string second)
    {
        arrange.When(null);
        context.Bands = await arrange.BandsAsync();
        context.List = await arrange.PerformanceListAsync();
        context.Performances[first] = await arrange.PerformanceResultAsync(first);
        context.Performances[second] = await arrange.PerformanceResultAsync(second);
    }

    /// <summary>
    /// AC-052: each audience reads the four views. The view use cases take no acting user (FR-011), so each audience's
    /// read is the same call, made once per audience after that audience is signed in (the visitor is not).
    /// </summary>
    [When("^the anonymous visitor, `([^`]+)` and the item's administrator each read the bands, the band summary, the catalog habit performance list and the performance of `([^`]+)`$")]
    public async Task WhenEachAudienceReads(string reader, string habit)
    {
        arrange.When(null);
        foreach (var audience in new[] { F010Text.AnonymousVisitor, $"`{reader}`", F010Text.ItemAdministrator })
        {
            await arrange.ActorAsync(audience);
            var performance = await arrange.PerformanceResultAsync(habit);
            context.AudienceReads.Add(new F010AudienceRead(
                audience,
                await arrange.BandsAsync(),
                await arrange.SummaryAsync(),
                await arrange.PerformanceListAsync(),
                performance.Performance));
        }
    }

    // ------------------------------------------------------------ changes

    [When("^at (" + T + ") `([^`]+)` changes the record of (" + D + ") to (Yes|No)$")]
    public async Task WhenChangesTheRecord(string time, string email, string date, string value)
    {
        arrange.When(time);
        var goal = arrange.GoalOf(email, "the goal");
        var recordId = await arrange.RecordIdAsync(goal, F010Text.Date(date));
        var result = await Driver.ChangeRecordAsync(await arrange.AccountAsync(email), goal.Id, recordId, F010Arrange.Input(value));
        Result(result.Message);
    }

    [When("^at (" + T + ") the item's administrator publishes the catalog habit `([^`]+)` again \\(slice 2\\)$")]
    public async Task WhenTheItemsAdministratorPublishesAgain(string time, string habit)
    {
        arrange.When(time);
        var administrator = await arrange.AccountAsync(arrange.ItemAdministratorEmail);
        var result = await Driver.PublishAsync(administrator, await arrange.CatalogHabitAsAdministratorAsync(administrator, habit));
        Assert.Equal(CatalogHabitPublishOutcome.Published, result.Outcome);
    }

    // ------------------------------------------------------------ demo community loading (FR-031)

    [When("^demo community loading runs at (" + T + ") (with .+)$")]
    public async Task WhenDemoCommunityLoadingRuns(string time, string password)
    {
        arrange.When(time);
        context.DemoCommunity = await Driver.LoadDemoCommunityAsync(F010Arrange.PasswordOf(password));
    }
}
