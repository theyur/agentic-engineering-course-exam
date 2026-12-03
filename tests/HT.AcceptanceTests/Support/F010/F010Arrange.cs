using System.Text.RegularExpressions;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.AcceptanceTests.Support.F010;

/// <summary>
/// Arranges what the F010 steps name, as acceptance.md's conventions define them, and keeps the supplied current time:
/// <list type="bullet">
/// <item>a step runs at the time it gives;</item>
/// <item>setup that gives no time (administrator creation, registration, sign-in, creating and publishing a catalog
/// habit, creating a custom habit, and taking part in a Given step) runs at the earliest time the item gives;</item>
/// <item>a When step that gives no time runs at the read time; Then steps run at the When step's time unless they give
/// their own.</item>
/// </list>
/// </summary>
public sealed class F010Arrange
{
    /// <summary>
    /// The items whose earliest time is given only by a step after the first setup step: their earliest time, read from
    /// the Gherkin (AC-035's weekly goal started 2026-10-19, AC-036's goal created at 2026-10-30T12:00:00Z, the goals of
    /// AC-046 and AC-047 row 02 started 2026-11-08, AC-055's goal created at 2026-11-18T08:00:00Z).
    /// </summary>
    private static readonly Dictionary<string, DateTimeOffset> EarliestTimes = new(StringComparer.Ordinal)
    {
        ["X035"] = new(2026, 10, 19, 8, 0, 0, TimeSpan.Zero),
        ["X036"] = new(2026, 10, 30, 12, 0, 0, TimeSpan.Zero),
        ["X046R01"] = new(2026, 11, 8, 8, 0, 0, TimeSpan.Zero),
        ["X046R02"] = new(2026, 11, 8, 8, 0, 0, TimeSpan.Zero),
        ["X047R02"] = new(2026, 11, 8, 8, 0, 0, TimeSpan.Zero),
        ["X055"] = new(2026, 11, 18, 8, 0, 0, TimeSpan.Zero),
    };

    private readonly F010Context _context;
    private readonly F010Driver _driver;

    public F010Arrange(F010Context context, F010Driver driver, ScenarioContext scenario)
    {
        _context = context;
        _driver = driver;
        Suffix = SuffixOf(scenario.ScenarioInfo);
        if (EarliestTimes.TryGetValue(Suffix, out var earliest))
        {
            See(earliest);
        }
    }

    /// <summary>acceptance.md, "Names of their own": `X`, the item's number and, in an Examples row, `R` and its `n`.</summary>
    public string Suffix { get; }

    public F010Driver Driver => _driver;

    private static string SuffixOf(ScenarioInfo info)
    {
        var tag = info.Tags.Select(t => Regex.Match(t, @"^AC-(\d{3})$")).FirstOrDefault(m => m.Success)
            ?? throw new InvalidOperationException($"The scenario \"{info.Title}\" has no AC tag.");
        var suffix = "X" + tag.Groups[1].Value;
        if (info.Arguments is { } arguments && arguments.Contains("n"))
        {
            suffix += "R" + arguments["n"];
        }

        return suffix;
    }

    // ------------------------------------------------------------ time

    /// <summary>A time the item gives: the earliest such time is the setup time.</summary>
    public void See(DateTimeOffset instant)
    {
        if (_context.SetupTime is null || instant < _context.SetupTime)
        {
            _context.SetupTime = instant;
        }
    }

    /// <summary>A step that runs at the time it gives.</summary>
    public void At(DateTimeOffset instant)
    {
        See(instant);
        _driver.SetNow(instant);
    }

    public void At(string time) => At(F010Text.Instant(time));

    /// <summary>Setup that gives no time: at the earliest time the item gives (the read time when it gives none yet).</summary>
    public void AtSetupTime() => _driver.SetNow(_context.SetupTime ?? F010Driver.ReadTime);

    /// <summary>The item's When step: at its time, or at the read time.</summary>
    public void When(string? time)
    {
        var instant = string.IsNullOrWhiteSpace(time) ? F010Driver.ReadTime : F010Text.Instant(time);
        At(instant);
        _context.WhenTime = instant;
    }

    /// <summary>A Then step: at its own time, or at the When step's time.</summary>
    public void Then(string? time = null)
    {
        if (!string.IsNullOrWhiteSpace(time))
        {
            _driver.SetNow(F010Text.Instant(time));
            return;
        }

        _driver.SetNow(_context.WhenTime ?? throw new InvalidOperationException("The item's When step has not run."));
    }

    // ------------------------------------------------------------ accounts

    public string ItemAdministratorEmail => $"admin-{Suffix}@example.com";

    /// <summary>"the registered user `x`" (in `Z`, with the name N): registration with walking42 succeeds, then sign-in.</summary>
    public async Task RegisteredUserAsync(string email, string? timeZone = null, string? name = null)
    {
        var registered = await _driver.RegisterAsync(email, F010Text.RegisteredUserPassword, timeZone, name);
        Assert.True(registered.Outcome == RegistrationOutcome.Registered, $"Registering `{email}` gave {registered.Outcome}: \"{registered.Message}\".");
        var user = await SignInAsync(email, F010Text.RegisteredUserPassword);
        Assert.Equal(Role.RegisteredUser, user.Role);
    }

    /// <summary>"the administrator `a`": administrator creation with admin2026 creates it, then sign-in succeeds.</summary>
    public async Task AdministratorAsync(string email)
    {
        var created = await _driver.CreateAdministratorAsync(email, F010Text.AdministratorPassword);
        Assert.True(created.Outcome == AdministratorCreationOutcome.Created, $"Creating the administrator `{email}` gave {created.Outcome}: \"{created.Message}\".");
        var user = await SignInAsync(email, F010Text.AdministratorPassword);
        Assert.Equal(Role.Administrator, user.Role);
    }

    public async Task<ActingUser> SignInAsync(string email, string password)
    {
        var signIn = await _driver.SignInAsync(email, password);
        Assert.True(signIn.Outcome == SignInOutcome.SignedIn, $"Signing in `{email}` gave {signIn.Outcome}: \"{signIn.Message}\".");
        var user = signIn.ActingUser ?? throw new InvalidOperationException($"Signing in `{email}` gave no acting user.");
        _context.Accounts[email] = user;
        return user;
    }

    /// <summary>
    /// The acting user of an email: signed in by a step; the item's administrator (created now when the item has not
    /// created it yet); or a demo account, signed in with the demo password.
    /// </summary>
    public async Task<ActingUser> AccountAsync(string email)
    {
        if (_context.Accounts.TryGetValue(email, out var known))
        {
            return known;
        }

        if (email == ItemAdministratorEmail)
        {
            await AdministratorAsync(email);
            return _context.Accounts[email];
        }

        return Regex.IsMatch(email, @"^demo([1-9]|1[0-5])@example\.com$")
            ? await SignInAsync(email, F010Text.DemoPassword)
            : throw new InvalidOperationException($"No account `{email}` signed in in this scenario.");
    }

    /// <summary>"the anonymous visitor", "the item's administrator" or "`x`": its email (none for the visitor) and acting user.</summary>
    public async Task<(string? Email, ActingUser User)> ActorAsync(string token)
    {
        var text = token.Trim();
        if (text == F010Text.AnonymousVisitor)
        {
            return (null, ActingUser.Anonymous);
        }

        if (text == F010Text.ItemAdministrator)
        {
            return (ItemAdministratorEmail, await AccountAsync(ItemAdministratorEmail));
        }

        var match = Regex.Match(text, "^`([^`]+)`$");
        return match.Success
            ? (match.Groups[1].Value, await AccountAsync(match.Groups[1].Value))
            : throw new InvalidOperationException($"\"{token}\" names no actor.");
    }

    /// <summary>"took part as N, which gave T": FR-002 with taking part on and N; its result must be T.</summary>
    public async Task TakePartAsync(string email, string name, string expected)
    {
        var result = await _driver.SaveParticipationAsync(await AccountAsync(email), true, name);
        Assert.Equal(expected, result.Message);
    }

    /// <summary>"turned participation off, which gave T": FR-002 with taking part off and no name; its result must be T.</summary>
    public async Task TurnOffAsync(string email, string expected)
    {
        var result = await _driver.SaveParticipationAsync(await AccountAsync(email), false, null);
        Assert.Equal(expected, result.Message);
    }

    /// <summary>"the participant N (`x`)": the registered user `x`, who took part as N, which gave the success text.</summary>
    public async Task ParticipantAsync(string name, string email)
    {
        await RegisteredUserAsync(email);
        await TakePartAsync(email, name, "You take part in community comparison.");
    }

    // ------------------------------------------------------------ habits

    /// <summary>Whether a catalog habit name is one of the item's own (it carries the item's suffix).</summary>
    public bool IsItemHabit(string name) => name.EndsWith(Suffix, StringComparison.Ordinal);

    /// <summary>
    /// A catalog habit of the item: created by the item's administrator (no description, category Other, intent Build,
    /// icon book-open, no suggested starting goal) and, unless it is a Draft, published, at the setup time. A seed catalog
    /// habit (User Story 6) is looked up by name as an administrator lists it.
    /// </summary>
    public async Task<HabitId> CatalogHabitAsync(string name, bool publish = true)
    {
        if (_context.CatalogHabits.TryGetValue(name, out var known))
        {
            return known;
        }

        if (!IsItemHabit(name))
        {
            throw new InvalidOperationException($"`{name}` is not a catalog habit of this item; look seed habits up by name.");
        }

        var now = _driver.Now;
        AtSetupTime();
        var administrator = await AccountAsync(ItemAdministratorEmail);
        var created = await _driver.CreateCatalogHabitAsync(administrator, new CatalogHabitInput
        {
            Name = name,
            Description = null,
            Category = Category.Other,
            Intent = Intent.Build,
            Icon = F010Text.DefaultIcon,
            SuggestedStartingGoals = [],
        });
        Assert.True(created.Outcome == CatalogHabitCreateOutcome.Created, $"Creating `{name}` gave {created.Outcome}: \"{created.Message}\".");
        var id = created.HabitId ?? throw new InvalidOperationException($"Creating `{name}` gave no identifier.");
        if (publish)
        {
            var published = await _driver.PublishAsync(administrator, id);
            Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        }

        _context.CatalogHabits[name] = id;
        _driver.SetNow(now);
        return id;
    }

    /// <summary>A catalog habit by its name, as an administrator lists it (any state).</summary>
    public async Task<HabitId> CatalogHabitAsAdministratorAsync(ActingUser administrator, string name)
    {
        if (_context.CatalogHabits.TryGetValue(name, out var known))
        {
            return known;
        }

        var list = await _driver.ListCatalogHabitsAsync(administrator, name);
        Assert.Equal(CatalogHabitListOutcome.Found, list.Outcome);
        var id = Assert.Single(list.Habits, candidate => candidate.Name == name).Id;
        _context.CatalogHabits[name] = id;
        return id;
    }

    /// <summary>"`x`'s custom habit `C`": intent Build, category Other, icon book-open, created at the setup time.</summary>
    public async Task<HabitId> CustomHabitAsync(string ownerEmail, string name)
    {
        if (_context.CustomHabits.TryGetValue((ownerEmail, name), out var known))
        {
            return known;
        }

        var now = _driver.Now;
        AtSetupTime();
        var created = await _driver.CreateCustomHabitAsync(await AccountAsync(ownerEmail), new HabitInput
        {
            Name = name,
            Description = null,
            Category = Category.Other,
            Intent = Intent.Build,
            Icon = F010Text.DefaultIcon,
        });
        Assert.True(created.Outcome == CustomHabitCreateOutcome.Created, $"Creating the custom habit `{name}` gave {created.Outcome}: \"{created.Message}\".");
        var id = created.HabitId ?? throw new InvalidOperationException($"Creating `{name}` gave no identifier.");
        _context.CustomHabits[(ownerEmail, name)] = id;
        _driver.SetNow(now);
        return id;
    }

    /// <summary>"a daily goal started D": a daily goal on the item's catalog habit `Reading` with its suffix.</summary>
    public string DefaultHabit => "Reading" + Suffix;

    /// <summary>The habit of a goal phrase, created (or looked up) at the setup time.</summary>
    public async Task<GoalHabit> HabitOfAsync(string ownerEmail, F010Text.GoalSpec spec) =>
        spec.Custom
            ? new GoalHabit(await CustomHabitAsync(ownerEmail, spec.Habit!), HabitKind.Custom)
            : new GoalHabit(await CatalogHabitAsync(spec.Habit ?? DefaultHabit), HabitKind.Catalog);

    // ------------------------------------------------------------ goals and records

    /// <summary>
    /// A goal phrase of a Given step: the owner creates the goal at D at 08:00 UTC (or the time given) with the start
    /// date D and no name; creating succeeds; then, at 2026-11-28T09:00:00Z, the owner records Yes for each date named.
    /// </summary>
    public async Task<F010Goal> GoalAsync(string ownerEmail, F010Text.GoalSpec spec)
    {
        var habit = await HabitOfAsync(ownerEmail, spec);
        At(spec.Creation);
        var goal = await CreateGoalAsync(ownerEmail, habit, spec.Habit ?? DefaultHabit, F010Text.Target(spec.Kind), spec.Start, null);
        if (spec.YesDates.Count > 0)
        {
            At(F010Text.DefaultRecordTime);
            foreach (var date in spec.YesDates)
            {
                await RecordSucceedsAsync(goal, date, "Yes");
            }
        }

        return goal;
    }

    public async Task<F010Goal> CreateGoalAsync(string ownerEmail, GoalHabit habit, string habitName, GoalTargetFields target, DateOnly start, string? name)
    {
        var created = await _driver.CreateGoalAsync(await AccountAsync(ownerEmail), new GoalInput
        {
            Habit = habit,
            Target = target,
            StartDate = start,
            Name = name,
        });
        Assert.True(created.Outcome == GoalCreateOutcome.Created, $"Creating the goal gave {created.Outcome}: \"{created.Message}\".");
        var goal = new F010Goal(ownerEmail, name, created.GoalId ?? throw new InvalidOperationException("Creating the goal gave no identifier."), habit.Id, habitName);
        _context.Goals.Add(goal);
        return goal;
    }

    /// <summary>"the goal": the only goal of the account; "that goal": the goal the account created last.</summary>
    public F010Goal GoalOf(string ownerEmail, string phrase)
    {
        var goals = _context.Goals.Where(goal => goal.OwnerEmail == ownerEmail).ToList();
        return phrase switch
        {
            "the goal" when goals.Count == 1 => goals[0],
            "that goal" when goals.Count > 0 => goals[^1],
            _ => throw new InvalidOperationException($"\"{phrase}\" of `{ownerEmail}` names no single goal ({goals.Count} goals)."),
        };
    }

    /// <summary>A goal of the account by the name a step gave it.</summary>
    public F010Goal GoalNamed(string ownerEmail, string name) =>
        Assert.Single(_context.Goals, goal => goal.OwnerEmail == ownerEmail && goal.Name == name);

    /// <summary>"the goal" of a Then step: the only goal of the item.</summary>
    public F010Goal OnlyGoal() =>
        _context.Goals.Count == 1
            ? _context.Goals[0]
            : throw new InvalidOperationException($"\"the goal\" is ambiguous: the item has {_context.Goals.Count} goals.");

    public static RecordInput Input(string value)
    {
        var (answer, amount) = F010Text.ValueOf(value);
        return new RecordInput { Answer = answer, Amount = amount, Note = null };
    }

    /// <summary>Slice 5's record use case for the goal, the date and the value, with no note; it must succeed.</summary>
    public async Task RecordSucceedsAsync(F010Goal goal, DateOnly date, string value)
    {
        var result = await _driver.RecordAsync(await AccountAsync(goal.OwnerEmail), goal.Id, date, Input(value));
        Assert.True(result.Outcome == RecordWriteOutcome.Recorded, $"Recording {value} for {date:yyyy-MM-dd} gave {result.Outcome}: \"{result.Message}\".");
    }

    /// <summary>Slice 5's save-note use case; it must succeed.</summary>
    public async Task SaveNoteSucceedsAsync(F010Goal goal, DateOnly date, string note)
    {
        var result = await _driver.SaveNoteAsync(await AccountAsync(goal.OwnerEmail), goal.Id, date, note);
        Assert.True(result.Outcome == NoteSaveOutcome.Saved, $"Saving the note for {date:yyyy-MM-dd} gave {result.Outcome}: \"{result.Message}\".");
    }

    /// <summary>"the record of D": the only record dated D that the goal's history, read by its owner, gives now.</summary>
    public async Task<RecordId> RecordIdAsync(F010Goal goal, DateOnly date)
    {
        var history = await HistoryAsync(goal, date, date);
        return Assert.Single(history.Entries.SelectMany(entry => entry.Records), record => record.Date == date).Id;
    }

    // ------------------------------------------------------------ demo tasks

    /// <summary>"the AC database is reset": the reset entry point; the accounts and habits of the item are gone.</summary>
    public async Task ResetAsync()
    {
        await F010Driver.ResetDatabaseAsync();
        _context.Accounts.Clear();
        _context.CustomHabits.Clear();
        _context.CatalogHabits.Clear();
        _context.Goals.Clear();
    }

    /// <summary>
    /// "the earlier demo tasks run at T": the database is reset, then demo loading, demo history loading, demo report
    /// loading, demo pause loading and demo goal-change loading run in that order at T with example2026.
    /// </summary>
    public async Task EarlierDemoTasksAsync(string time)
    {
        await ResetAsync();
        At(time);
        Assert.Equal(DemoLoadingOutcome.Loaded, (await _driver.LoadDemoDataAsync(F010Text.DemoPassword)).Outcome);
        Assert.Equal(DemoHistoryLoadingOutcome.Loaded, (await _driver.LoadDemoHistoryAsync(F010Text.DemoPassword)).Outcome);
        Assert.Equal(DemoReportLoadingOutcome.Loaded, (await _driver.LoadDemoReportAsync(F010Text.DemoPassword)).Outcome);
        Assert.Equal(DemoPauseLoadingOutcome.Loaded, (await _driver.LoadDemoPausesAsync(F010Text.DemoPassword)).Outcome);
        Assert.Equal(DemoGoalChangeLoadingOutcome.Loaded, (await _driver.LoadDemoGoalChangesAsync(F010Text.DemoPassword)).Outcome);
    }

    /// <summary>"with the demo password `P`" gives P; "with no demo password" gives none.</summary>
    public static string? PasswordOf(string phrase)
    {
        var text = phrase.Trim();
        if (text == "with no demo password")
        {
            return null;
        }

        var match = Regex.Match(text, "^with the demo password `([^`]*)`$");
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException($"\"{phrase}\" gives no demo password.");
    }

    /// <summary>The results of demo community loading as (email or none, text), in order.</summary>
    public static List<(string? Email, string Text)> Lines(DemoCommunityLoadingResult result)
    {
        var lines = new List<(string? Email, string Text)>();
        if (result.Message is not null)
        {
            lines.Add((null, result.Message));
        }

        foreach (var account in result.Accounts)
        {
            lines.Add((account.Email, account.Message));
            if (account.Goals is not null)
            {
                lines.Add((account.Email, account.Goals.Message));
            }

            if (account.Records is not null)
            {
                lines.Add((account.Email, account.Records.Message));
            }
        }

        return lines;
    }

    // ------------------------------------------------------------ reads (a read changes nothing)

    public async Task<ParticipationReadResult> ReadParticipationAsync(string email) =>
        await _driver.GetParticipationAsync(await AccountAsync(email));

    public async Task<ParticipationView> ParticipationAsync(string email)
    {
        var result = await ReadParticipationAsync(email);
        Assert.True(result.Outcome == ParticipationReadOutcome.Found, $"Reading the participation of `{email}` gave {result.Outcome}: \"{result.Message}\".");
        return result.Participation ?? throw new InvalidOperationException("Reading the participation gave no participation.");
    }

    public async Task<CommunityBandsView> BandsAsync()
    {
        var result = await _driver.GetBandsAsync();
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Bands;
    }

    public async Task<BandSummaryView> SummaryAsync()
    {
        var result = await _driver.GetBandSummaryAsync();
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Summary;
    }

    public async Task<IReadOnlyList<CatalogHabitPerformanceView>> PerformanceListAsync()
    {
        var result = await _driver.GetPerformanceListAsync();
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Performance;
    }

    /// <summary>
    /// The identifier of `H`: the item's catalog habit (or one a step looked up), or, for a seed catalog habit, the
    /// identifier the catalog habit performance list gives for its name.
    /// </summary>
    public async Task<HabitId> HabitIdAsync(string name)
    {
        if (_context.CatalogHabits.TryGetValue(name, out var known))
        {
            return known;
        }

        var list = await PerformanceListAsync();
        return Assert.Single(list, entry => entry.HabitName == name).Habit;
    }

    public async Task<CatalogHabitPerformanceResult> PerformanceResultAsync(string name) =>
        await _driver.GetPerformanceAsync(await HabitIdAsync(name));

    public async Task<CatalogHabitPerformanceView> PerformanceAsync(string name)
    {
        var result = await PerformanceResultAsync(name);
        Assert.True(result.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance of `{name}` gave {result.Outcome}: \"{result.Message}\".");
        return result.Performance ?? throw new InvalidOperationException("Reading the performance gave no performance.");
    }

    public async Task<GoalHistory> HistoryAsync(F010Goal goal, DateOnly first, DateOnly last)
    {
        var read = await _driver.GetHistoryAsync(await AccountAsync(goal.OwnerEmail), goal.Id, first, last);
        Assert.True(read.Outcome == HistoryOutcome.Found, $"Reading the history gave {read.Outcome}: \"{read.Message}\".");
        return read.History ?? throw new InvalidOperationException("Reading the history gave no history.");
    }

    public async Task<IReadOnlyList<RecentNote>> RecentNotesAsync(F010Goal goal)
    {
        var read = await _driver.GetRecentNotesAsync(await AccountAsync(goal.OwnerEmail), goal.Id);
        Assert.True(read.Outcome == RecentNotesOutcome.Found, $"Reading the recent notes gave {read.Outcome}: \"{read.Message}\".");
        return read.Notes;
    }

    public async Task<GoalReport> ReportAsync(F010Goal goal)
    {
        var result = await _driver.GetGoalReportAsync(await AccountAsync(goal.OwnerEmail), goal.Id);
        Assert.True(result.Outcome == GoalReportOutcome.Found, $"Reading the report gave {result.Outcome}: \"{result.Message}\".");
        return result.Report ?? throw new InvalidOperationException("The goal report gave no report.");
    }

    public async Task<GoalsOverview> OverviewAsync(string email)
    {
        var result = await _driver.GetGoalsOverviewAsync(await AccountAsync(email));
        Assert.True(result.Outcome == GoalsOverviewOutcome.Found, $"Reading the goals overview gave {result.Outcome}: \"{result.Message}\".");
        return result.Overview ?? throw new InvalidOperationException("The goals overview gave no overview.");
    }

    // ------------------------------------------------------------ what the When step read (or a fresh read at its time)

    public async Task<CommunityBandsView> WhenBandsAsync() => _context.Bands ?? await BandsAsync();

    public async Task<BandSummaryView> WhenSummaryAsync() => _context.Summary ?? await SummaryAsync();

    public async Task<IReadOnlyList<CatalogHabitPerformanceView>> WhenListAsync() => _context.List ?? await PerformanceListAsync();

    public async Task<CatalogHabitPerformanceResult> WhenPerformanceAsync(string name) =>
        _context.Performances.TryGetValue(name, out var read) ? read : await PerformanceResultAsync(name);
}
