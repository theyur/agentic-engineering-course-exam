using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F010;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Domain.Goals;
using HT.Domain.Habits;
using GoalOutcome = HT.Domain.Goals.Outcome;

namespace HT.AcceptanceTests.StepDefinitions.F010;

/// <summary>The Given steps of F010: accounts, participation, catalog habits, goals, records and demo tasks.</summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class GivenSteps(F010Context context, F010Arrange arrange)
{
    private const string D = F010Text.D;
    private const string T = F010Text.T;

    private F010Driver Driver => arrange.Driver;

    // ------------------------------------------------------------ accounts and participation

    [Given("^the registered user `([^`]+)`$")]
    public async Task GivenTheRegisteredUser(string email)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email);
    }

    [Given("^the registered user `([^`]+)` with the name \"([^\"]*)\"$")]
    public async Task GivenTheRegisteredUserWithTheName(string email, string name)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, name: name);
    }

    /// <summary>AC-055: "the registered user `x` with the name N, who took part as P, which gave T".</summary>
    [Given("^the registered user `([^`]+)` with the name \"([^\"]*)\", who took part as \"([^\"]*)\", which gave \"([^\"]*)\"$")]
    public async Task GivenTheRegisteredUserWithTheNameWhoTookPart(string email, string name, string publicName, string expected)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, name: name);
        await arrange.TakePartAsync(email, publicName, expected);
    }

    /// <summary>AC-036: "the registered user `x` in `Z`, who took part as N, which gave T".</summary>
    [Given("^the registered user `([^`]+)` in `([^`]+)`, who took part as \"([^\"]*)\", which gave \"([^\"]*)\"$")]
    public async Task GivenTheRegisteredUserInZoneWhoTookPart(string email, string timeZone, string publicName, string expected)
    {
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email, timeZone);
        await arrange.TakePartAsync(email, publicName, expected);
    }

    /// <summary>AC-067: "the registered user `x`, who at T took part as N, which gave T".</summary>
    [Given("^the registered user `([^`]+)`, who at (" + T + ") took part as \"([^\"]*)\", which gave \"([^\"]*)\"$")]
    public async Task GivenTheRegisteredUserWhoAtTookPart(string email, string time, string publicName, string expected)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email);
        arrange.At(time);
        await arrange.TakePartAsync(email, publicName, expected);
    }

    /// <summary>AC-072: "the registered user `x`, registered and signed in at T after the earlier demo tasks".</summary>
    [Given("^the registered user `([^`]+)`, registered and signed in at (" + T + ") after the earlier demo tasks$")]
    public async Task GivenTheRegisteredUserRegisteredAt(string email, string time)
    {
        arrange.At(time);
        await arrange.RegisteredUserAsync(email);
    }

    /// <summary>"the registered user `x` with a daily goal …": the registered user, then the goal.</summary>
    [Given("^the registered user `([^`]+)` with (a (?:second )?(?:daily|weekly|fixed-days) goal.*)$")]
    public async Task GivenTheRegisteredUserWithAGoal(string email, string goal)
    {
        var spec = F010Text.Goal(goal);
        arrange.See(spec.Creation);
        arrange.AtSetupTime();
        await arrange.RegisteredUserAsync(email);
        await arrange.GoalAsync(email, spec);
    }

    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\)$")]
    public async Task GivenTheParticipant(string name, string email)
    {
        arrange.AtSetupTime();
        await arrange.ParticipantAsync(name, email);
    }

    /// <summary>"the participant N (`x`) with a daily goal …": the participant, then the goal.</summary>
    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\) with (a (?:second )?(?:daily|weekly|fixed-days) goal.*)$")]
    public async Task GivenTheParticipantWithAGoal(string name, string email, string goal)
    {
        var spec = F010Text.Goal(goal);
        arrange.See(spec.Creation);
        arrange.AtSetupTime();
        await arrange.ParticipantAsync(name, email);
        await arrange.GoalAsync(email, spec);
    }

    /// <summary>"the participant N (`x`), who at T took part as M, which gave R".</summary>
    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\), who at (" + T + ") took part as \"([^\"]*)\", which gave \"([^\"]*)\"$")]
    public async Task GivenTheParticipantWhoTookPartAs(string name, string email, string time, string publicName, string expected)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.ParticipantAsync(name, email);
        arrange.At(time);
        await arrange.TakePartAsync(email, publicName, expected);
    }

    /// <summary>"the participant N (`x`), who at T turned participation off, which gave R".</summary>
    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\), who at (" + T + ") turned participation off, which gave \"([^\"]*)\"$")]
    public async Task GivenTheParticipantWhoTurnedOff(string name, string email, string time, string expected)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.ParticipantAsync(name, email);
        arrange.At(time);
        await arrange.TurnOffAsync(email, expected);
    }

    /// <summary>
    /// AC-071: "the participant N (`x`), who at T created a goal on the catalog habit `H` with S, the start date D and no
    /// name".
    /// </summary>
    [Given("^the participant \"([^\"]*)\" \\(`([^`]+)`\\), who at (" + T + ") created a goal on the catalog habit `([^`]+)` with (.+), the start date (" + D + ") and (no name|the name \"[^\"]*\")$")]
    public async Task GivenTheParticipantWhoCreatedAGoal(string name, string email, string time, string habit, string settings, string start, string naming)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.ParticipantAsync(name, email);
        await CreateCatalogGoalAsync(email, time, habit, settings, start, naming);
    }

    /// <summary>AC-055: "at T `x` created a goal on the catalog habit `H` with S, the start date D and the name N".</summary>
    [Given("^at (" + T + ") `([^`]+)` created a goal on the catalog habit `([^`]+)` with (.+), the start date (" + D + ") and (no name|the name \"[^\"]*\")$")]
    public async Task GivenAtTimeCreatedAGoal(string time, string email, string habit, string settings, string start, string naming)
    {
        arrange.See(F010Text.Instant(time));
        await CreateCatalogGoalAsync(email, time, habit, settings, start, naming);
    }

    private async Task CreateCatalogGoalAsync(string email, string time, string habit, string settings, string start, string naming)
    {
        var habitId = await arrange.CatalogHabitAsync(habit);
        arrange.At(time);
        var name = naming == "no name" ? null : F010Text.Quoted(naming).Single();
        await arrange.CreateGoalAsync(email, new GoalHabit(habitId, HabitKind.Catalog), habit, F010Text.Settings(settings), F010Text.Date(start), name);
    }

    /// <summary>"`x` has a daily goal …": another goal of an account of the item.</summary>
    [Given("^`([^`]+)` has (a (?:second )?(?:daily|weekly|fixed-days) goal.*)$")]
    public async Task GivenAccountHasAGoal(string email, string goal)
    {
        var spec = F010Text.Goal(goal);
        arrange.See(spec.Creation);
        await arrange.GoalAsync(email, spec);
    }

    [Given("^at (" + T + ") `([^`]+)` turned participation off$")]
    public async Task GivenAtTimeTurnedOff(string time, string email)
    {
        arrange.At(time);
        var result = await Driver.SaveParticipationAsync(await arrange.AccountAsync(email), false, null);
        Assert.Equal(ParticipationSaveOutcome.Saved, result.Outcome);
    }

    // ------------------------------------------------------------ administrators and catalog habits

    [Given("^the administrator `([^`]+)`$")]
    public async Task GivenTheAdministrator(string email)
    {
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(email);
    }

    /// <summary>AC-015: "the administrator `a`, whose attempt at T to take part as N gave R".</summary>
    [Given("^the administrator `([^`]+)`, whose attempt at (" + T + ") to take part as \"([^\"]*)\" gave \"([^\"]*)\"$")]
    public async Task GivenTheAdministratorWhoseAttempt(string email, string time, string publicName, string expected)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(email);
        arrange.At(time);
        await arrange.TakePartAsync(email, publicName, expected);
    }

    /// <summary>AC-068: "the administrator `a`, who at T unpublished the catalog habit `H` with confirmation".</summary>
    [Given("^the administrator `([^`]+)`, who at (" + T + ") unpublished the catalog habit `([^`]+)` with confirmation$")]
    public async Task GivenTheAdministratorWhoUnpublished(string email, string time, string habit)
    {
        arrange.See(F010Text.Instant(time));
        arrange.AtSetupTime();
        await arrange.AdministratorAsync(email);
        arrange.At(time);
        await UnpublishConfirmedAsync(email, habit);
    }

    [Given("^the item's administrator, who at (" + T + ") unpublished the catalog habit `([^`]+)` with confirmation$")]
    public async Task GivenTheItemsAdministratorWhoUnpublished(string time, string habit)
    {
        arrange.At(time);
        await UnpublishConfirmedAsync(arrange.ItemAdministratorEmail, habit);
    }

    private async Task UnpublishConfirmedAsync(string email, string habit)
    {
        var administrator = await arrange.AccountAsync(email);
        var id = await arrange.CatalogHabitAsAdministratorAsync(administrator, habit);
        var result = await Driver.UnpublishAsync(administrator, id, true);
        Assert.True(result.Outcome == CatalogHabitUnpublishOutcome.Unpublished, $"Unpublishing `{habit}` gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^the catalog habit `([^`]+)`, on which no goal exists$")]
    public async Task GivenTheCatalogHabitWithNoGoal(string habit)
    {
        await arrange.CatalogHabitAsync(habit);
    }

    [Given("^the Draft catalog habit `([^`]+)`$")]
    public async Task GivenTheDraftCatalogHabit(string habit)
    {
        await arrange.CatalogHabitAsync(habit, publish: false);
    }

    // ------------------------------------------------------------ records, notes, excusals, pauses, endings

    private F010Goal GoalOfPhrase(string email, string? phrase)
    {
        var text = phrase?.Trim() ?? string.Empty;
        if (text.Length == 0)
        {
            return arrange.GoalOf(email, "the goal");
        }

        var named = Regex.Match(text, "^the goal \"([^\"]*)\"$");
        return named.Success ? arrange.GoalNamed(email, named.Groups[1].Value) : arrange.GoalOf(email, text);
    }

    private static readonly Regex RecordsPhrase = new(
        "^(?<v>Yes|No|\\d+) for (?:each of (?<list>.+?)|each date from (?<a>" + D + ") to (?<b>" + D + ")|(?<d>" + D + "))" +
        "(?: of (?<goal>that goal|the goal \"[^\"]*\"))?" +
        "(?: and saves the note \"(?<note>[^\"]*)\" for (?<nd>" + D + ") of it)?$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// "at T `x` records V for D", "… for each of D, D and D", "… for each date from D1 to D2", optionally "of that goal"
    /// or "of the goal "N"", and AC-055's "and saves the note N for D of it".
    /// </summary>
    [Given("^at (" + T + ") `([^`]+)` records (.+)$")]
    public async Task GivenAtTimeRecords(string time, string email, string phrase)
    {
        var match = RecordsPhrase.Match(phrase);
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read \"records {phrase}\".");
        }

        arrange.At(time);
        var goal = GoalOfPhrase(email, match.Groups["goal"].Success ? match.Groups["goal"].Value : null);
        var dates = match.Groups["list"].Success
            ? F010Text.DatesOf(match.Groups["list"].Value)
            : match.Groups["a"].Success
                ? F010Text.Range(F010Text.Date(match.Groups["a"].Value), F010Text.Date(match.Groups["b"].Value))
                : [F010Text.Date(match.Groups["d"].Value)];
        foreach (var date in dates)
        {
            await arrange.RecordSucceedsAsync(goal, date, match.Groups["v"].Value);
        }

        if (match.Groups["note"].Success)
        {
            await arrange.SaveNoteSucceedsAsync(goal, F010Text.Date(match.Groups["nd"].Value), match.Groups["note"].Value);
        }
    }

    [Given("^at (" + T + ") `([^`]+)` saved the note \"([^\"]*)\" for (" + D + ")$")]
    public async Task GivenAtTimeSavedTheNote(string time, string email, string note, string date)
    {
        arrange.At(time);
        await arrange.SaveNoteSucceedsAsync(arrange.GoalOf(email, "the goal"), F010Text.Date(date), note);
    }

    // "of that goal" is a group that always takes part (empty when the step leaves it out): Reqnroll drops a capturing
    // group that takes no part in the match.
    [Given("^at (" + T + ") `([^`]+)` excuses (" + D + ")((?: of that goal)?) (without a reason|with the reason \"[^\"]*\")$")]
    public async Task GivenAtTimeExcuses(string time, string email, string date, string ofThatGoal, string reason)
    {
        arrange.At(time);
        var goal = GoalOfPhrase(email, ofThatGoal.Length == 0 ? null : "that goal");
        var result = await Driver.ExcuseAsync(await arrange.AccountAsync(email), goal.Id, F010Text.Date(date), ReasonOf(reason));
        Assert.True(result.Outcome == ExcuseOutcome.Excused, $"Excusing {date} gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") `([^`]+)` pauses (the goal|that goal) from (" + D + ") until (" + D + ") (without a reason|with the reason \"[^\"]*\")$")]
    public async Task GivenAtTimePauses(string time, string email, string which, string first, string last, string reason)
    {
        arrange.At(time);
        var goal = GoalOfPhrase(email, which);
        var result = await Driver.PauseAsync(await arrange.AccountAsync(email), goal.Id, F010Text.Date(first), F010Text.Date(last), ReasonOf(reason));
        Assert.True(result.Outcome == PauseOutcome.Paused, $"Pausing from {first} until {last} gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") `([^`]+)` ends (the goal|that goal) with the outcome (Abandoned|Achieved) and (no note|the note \"[^\"]*\")$")]
    public async Task GivenAtTimeEnds(string time, string email, string which, string outcome, string note)
    {
        arrange.At(time);
        var goal = GoalOfPhrase(email, which);
        var result = await Driver.EndGoalAsync(
            await arrange.AccountAsync(email),
            goal.Id,
            Enum.Parse<GoalOutcome>(outcome),
            note == "no note" ? null : F010Text.Quoted(note).Single());
        Assert.True(result.Outcome == GoalEndOutcome.Ended, $"Ending the goal gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") `([^`]+)` starts a new attempt with (.+) and the start date (" + D + ")$")]
    public async Task GivenAtTimeStartsANewAttempt(string time, string email, string settings, string start)
    {
        arrange.At(time);
        var goal = arrange.GoalOf(email, "the goal");
        var result = await Driver.StartAttemptAsync(
            await arrange.AccountAsync(email),
            goal.Id,
            new NewAttemptInput { Target = F010Text.Settings(settings), StartDate = F010Text.Date(start) });
        Assert.True(result.Outcome == AttemptStartOutcome.Started, $"Starting a new attempt gave {result.Outcome}: \"{result.Message}\".");
    }

    [Given("^at (" + T + ") `([^`]+)` changes the settings of the goal to (.+)$")]
    public async Task GivenAtTimeChangesTheSettings(string time, string email, string settings)
    {
        arrange.At(time);
        var goal = arrange.GoalOf(email, "the goal");
        var result = await Driver.ChangeSettingsAsync(
            await arrange.AccountAsync(email),
            goal.Id,
            new GoalSettingsInput { Target = F010Text.Settings(settings), Name = null });
        Assert.True(result.Outcome == SettingsChangeOutcome.Changed, $"Changing the settings gave {result.Outcome}: \"{result.Message}\".");
    }

    private static string? ReasonOf(string phrase) =>
        phrase == "without a reason" ? null : F010Text.Quoted(phrase).Single();

    // ------------------------------------------------------------ earlier reads

    [Given("^the bands read at (" + T + ") gave \"([^\"]+)\" in \"([^\"]+)\"$")]
    public async Task GivenTheBandsReadAtGave(string time, string name, string band)
    {
        arrange.At(time);
        F010Checks.InBand(await arrange.BandsAsync(), name, band);
    }

    [Given("^the performance of `([^`]+)` read at (" + T + ") gave the band \"([^\"]+)\" and the contributor count (\\d+)$")]
    public async Task GivenThePerformanceReadAtGave(string habit, string time, string band, string count)
    {
        arrange.At(time);
        F010Checks.HasBand(await arrange.PerformanceAsync(habit), band, F010Text.Int(count));
    }

    [Given("^the band summary read at (" + T + ") gave a count C for \"([^\"]+)\"$")]
    public async Task GivenTheBandSummaryReadAtGaveC(string time, string band)
    {
        arrange.At(time);
        context.RememberedCount = F010Checks.SummaryCount(await arrange.SummaryAsync(), band);
    }

    [Given("^the report of the goal read at (" + T + ") gave the consistency \"([^\"]*)\"$")]
    public async Task GivenTheReportReadAtGave(string time, string consistency)
    {
        arrange.At(time);
        Assert.Equal(consistency, (await arrange.ReportAsync(arrange.OnlyGoal())).Stats.ConsistencyText);
    }

    // ------------------------------------------------------------ database and demo tasks

    [Given("^the AC database is reset$")]
    public async Task GivenTheAcDatabaseIsReset()
    {
        await arrange.ResetAsync();
    }

    [Given("^the earlier demo tasks run at (" + T + ")$")]
    public async Task GivenTheEarlierDemoTasksRun(string time)
    {
        await arrange.EarlierDemoTasksAsync(time);
    }

    [Given("^demo community loading ran at (" + T + ") (with .+)$")]
    public async Task GivenDemoCommunityLoadingRan(string time, string password)
    {
        arrange.At(time);
        var result = await Driver.LoadDemoCommunityAsync(F010Arrange.PasswordOf(password));
        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, result.Outcome);
    }
}
