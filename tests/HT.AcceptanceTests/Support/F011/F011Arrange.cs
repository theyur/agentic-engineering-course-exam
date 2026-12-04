using System.Text.RegularExpressions;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;

namespace HT.AcceptanceTests.Support.F011;

/// <summary>
/// Arranges what the F011 steps name, as acceptance.md's conventions define them, and keeps the supplied current time:
/// a step runs at the time it gives; setup that gives no time runs at the setup time (2026-11-01T08:00:00Z); every
/// other step that gives no time, and every Then step, runs at the read time (2026-12-04T12:00:00Z).
/// </summary>
public sealed class F011Arrange
{
    private readonly F011Context _context;
    private readonly F011Driver _driver;

    public F011Arrange(F011Context context, F011Driver driver, ScenarioContext scenario)
    {
        _context = context;
        _driver = driver;
        Suffix = SuffixOf(scenario.ScenarioInfo);
    }

    /// <summary>acceptance.md, "Names of their own": `X`, the item's number and, in an Examples row, `R` and its `n`.</summary>
    public string Suffix { get; }

    public F011Driver Driver => _driver;

    public F011Context Context => _context;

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

    public void AtSetupTime() => _driver.SetNow(F011Text.SetupTime);

    public void AtReadTime() => _driver.SetNow(F011Text.ReadTime);

    public void At(string time) => _driver.SetNow(F011Text.Instant(time));

    public void At(DateTimeOffset instant) => _driver.SetNow(instant);

    // ------------------------------------------------------------ accounts

    public string ItemAdministratorEmail => $"admin-{Suffix}@example.com";

    /// <summary>"the registered user `x`" (in `Z`, with the name N): registration with walking42 succeeds, then sign-in.</summary>
    public async Task RegisteredUserAsync(string email, string? timeZone = null, string? name = null)
    {
        var registered = await _driver.RegisterAsync(email, F011Text.RegisteredUserPassword, timeZone, name);
        Assert.True(registered.Outcome == RegistrationOutcome.Registered, $"Registering `{email}` gave {registered.Outcome}: \"{registered.Message}\".");
        var user = await SignInAsync(email, F011Text.RegisteredUserPassword);
        Assert.Equal(Role.RegisteredUser, user.Role);
    }

    /// <summary>"the administrator `a`": administrator creation with admin2026 creates it, then sign-in succeeds.</summary>
    public async Task AdministratorAsync(string email)
    {
        var created = await _driver.CreateAdministratorAsync(email, F011Text.AdministratorPassword);
        Assert.True(created.Outcome == AdministratorCreationOutcome.Created, $"Creating the administrator `{email}` gave {created.Outcome}: \"{created.Message}\".");
        var user = await SignInAsync(email, F011Text.AdministratorPassword);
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
    /// The acting user of an email: signed in by a step; the item's administrator (created at the setup time when the
    /// item has not created it yet); or a demo account, signed in with the demo password.
    /// </summary>
    public async Task<ActingUser> AccountAsync(string email)
    {
        if (_context.Accounts.TryGetValue(email, out var known))
        {
            return known;
        }

        if (email == ItemAdministratorEmail)
        {
            var now = _driver.Now;
            AtSetupTime();
            await AdministratorAsync(email);
            _driver.SetNow(now);
            return _context.Accounts[email];
        }

        return Regex.IsMatch(email, @"^demo\d+@example\.com$")
            ? await SignInAsync(email, F011Text.DemoPassword)
            : throw new InvalidOperationException($"No account `{email}` signed in in this scenario.");
    }

    public Task<ActingUser> ItemAdministratorAsync() => AccountAsync(ItemAdministratorEmail);

    /// <summary>"the anonymous visitor", "the item's administrator" or "`x`": its acting user.</summary>
    public async Task<ActingUser> ActorAsync(string token)
    {
        var text = token.Trim();
        if (text == F011Text.AnonymousVisitor)
        {
            return ActingUser.Anonymous;
        }

        if (text == F011Text.ItemAdministrator)
        {
            return await ItemAdministratorAsync();
        }

        var match = Regex.Match(text, "^`([^`]+)`$");
        return match.Success
            ? await AccountAsync(match.Groups[1].Value)
            : throw new InvalidOperationException($"\"{token}\" names no actor.");
    }

    // ------------------------------------------------------------ custom habits

    /// <summary>
    /// "the custom habit `C` of `x`": `x` creates `C` at the setup time with the category Other, the intent Build, the
    /// icon book-open and no description, unless the item gives them; creating succeeds.
    /// </summary>
    public async Task<F011CustomHabit> CreateCustomHabitAsync(
        string owner,
        string name,
        Category category = Category.Other,
        Intent intent = Intent.Build,
        string icon = F011Text.DefaultIcon,
        string? description = null)
    {
        AtSetupTime();
        var created = await _driver.CreateCustomHabitAsync(await AccountAsync(owner), new HabitInput
        {
            Name = name,
            Description = description,
            Category = category,
            Intent = intent,
            Icon = icon,
        });
        Assert.True(created.Outcome == CustomHabitCreateOutcome.Created, $"Creating the custom habit `{name}` gave {created.Outcome}: \"{created.Message}\".");
        var habit = new F011CustomHabit(
            owner,
            created.HabitId ?? throw new InvalidOperationException($"Creating `{name}` gave no identifier."),
            name,
            category,
            intent,
            icon,
            description);
        _context.CustomHabits.Add(habit);
        return habit;
    }

    /// <summary>The custom habit `C` of `x`, by its current name (or the name it was created with).</summary>
    public F011CustomHabit CustomHabit(string owner, string name) =>
        Assert.Single(_context.CustomHabits, habit => habit.Owner == owner && habit.Name == name);

    /// <summary>The custom habit `C` of the item, when only one account of the item has a custom habit of that name.</summary>
    public F011CustomHabit CustomHabitNamed(string name) =>
        Assert.Single(_context.CustomHabits, habit => habit.Name == name);

    /// <summary>"`x` edits the custom habit `C` to …": slice 2's edit with the habit's fields, changed as the step says.</summary>
    public async Task<CustomHabitEditResult> EditCustomHabitAsync(ActingUser actor, F011CustomHabit habit, string changes)
    {
        var name = habit.Name;
        var category = habit.Category;
        var intent = habit.Intent;
        var icon = habit.Icon;
        var description = habit.Description;
        foreach (var field in F011Text.Fields(changes))
        {
            switch (field.Key)
            {
                case "name":
                    name = field.Value!;
                    break;
                case "category":
                    category = Enum.Parse<Category>(field.Value!);
                    break;
                case "intent":
                    intent = Enum.Parse<Intent>(field.Value!);
                    break;
                case "icon":
                    icon = field.Value!;
                    break;
                case "description":
                    description = field.Value;
                    break;
                default:
                    throw new InvalidOperationException($"A custom habit edit cannot change \"{field.Key}\".");
            }
        }

        var result = await _driver.EditCustomHabitAsync(actor, habit.Id, new HabitInput
        {
            Name = name,
            Description = description,
            Category = category,
            Intent = intent,
            Icon = icon,
        });
        if (result.Outcome == CustomHabitEditOutcome.Saved)
        {
            habit.Name = name;
            habit.Category = category;
            habit.Intent = intent;
            habit.Icon = icon;
            habit.Description = description;
        }

        return result;
    }

    /// <summary>"`x` lists the custom habits": slice 2's list; it must give the account's list.</summary>
    public async Task<IReadOnlyList<CustomHabitView>> CustomHabitsAsync(string email)
    {
        var result = await _driver.ListCustomHabitsAsync(await AccountAsync(email));
        Assert.True(result.Outcome == CustomHabitListOutcome.Found, $"`{email}` listing the custom habits gave {result.Outcome}: \"{result.Message}\".");
        return result.Habits;
    }

    // ------------------------------------------------------------ catalog habits

    /// <summary>
    /// "the catalog habit `H`" (Published), "the Draft catalog habit `H`" or "the Unpublished catalog habit `H`": created by
    /// the item's administrator (or the administrator named) at the setup time with no description, the category Other,
    /// the intent Build, the icon book-open and no suggested starting goal.
    /// </summary>
    public async Task CreateCatalogHabitAsync(string name, CatalogHabitState state, string? administratorEmail = null)
    {
        AtSetupTime();
        var administrator = await AccountAsync(administratorEmail ?? ItemAdministratorEmail);
        var created = await _driver.CreateCatalogHabitAsync(administrator, new CatalogHabitInput
        {
            Name = name,
            Description = null,
            Category = Category.Other,
            Intent = Intent.Build,
            Icon = F011Text.DefaultIcon,
            SuggestedStartingGoals = [],
        });
        Assert.True(created.Outcome == CatalogHabitCreateOutcome.Created, $"Creating `{name}` gave {created.Outcome}: \"{created.Message}\".");
        var id = created.HabitId ?? throw new InvalidOperationException($"Creating `{name}` gave no identifier.");
        if (state != CatalogHabitState.Draft)
        {
            var published = await _driver.PublishAsync(administrator, id);
            Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        }

        if (state == CatalogHabitState.Unpublished)
        {
            var unpublished = await _driver.UnpublishAsync(administrator, id, true);
            Assert.Equal(CatalogHabitUnpublishOutcome.Unpublished, unpublished.Outcome);
        }

        _context.CatalogHabits[name] = id;
        _context.CatalogHabitsCreatedBefore.Add(id);
    }

    /// <summary>"the administrator's catalog list": slice 2's list of all catalog habits, read by the item's administrator.</summary>
    public async Task<IReadOnlyList<CatalogHabitListItem>> CatalogListAsync()
    {
        var result = await _driver.ListCatalogHabitsAsync(await ItemAdministratorAsync());
        Assert.True(result.Outcome == CatalogHabitListOutcome.Found, $"Listing the catalog habits gave {result.Outcome}: \"{result.Message}\".");
        return result.Habits;
    }

    /// <summary>The administrator's details of a catalog habit of the list.</summary>
    public async Task<CatalogHabitAdminDetails> CatalogDetailsAsync(HabitId id)
    {
        var result = await _driver.GetCatalogHabitAsync(await ItemAdministratorAsync(), id);
        Assert.True(result.Outcome == CatalogHabitAdminOutcome.Found, $"Reading the catalog habit gave {result.Outcome}: \"{result.Message}\".");
        return result.Habit ?? throw new InvalidOperationException("Reading the catalog habit gave no habit.");
    }

    /// <summary>A catalog habit's identifier: the one a step created, or the one the administrator's list gives for the name.</summary>
    public async Task<HabitId> CatalogHabitIdAsync(string name)
    {
        if (_context.CatalogHabits.TryGetValue(name, out var known))
        {
            return known;
        }

        var id = Assert.Single(await CatalogListAsync(), habit => habit.Name == name).Id;
        _context.CatalogHabits[name] = id;
        return id;
    }

    /// <summary>"browses the catalog": the public catalog, for the anonymous visitor or a signed-in account.</summary>
    public async Task<IReadOnlyList<CatalogHabitSummary>> BrowseAsync(ActingUser actor, string? search = null)
    {
        var filter = new CatalogFilter { Search = search };
        var result = actor.IsAnonymous ? await _driver.BrowseAsync(filter) : await _driver.BrowseAsync(actor, filter);
        Assert.True(result.Outcome == CatalogBrowseOutcome.Found, $"Browsing the catalog gave {result.Outcome}: \"{result.Message}\".");
        return result.Habits;
    }

    /// <summary>"reads the details of `H`": the catalog details use case with the identifier of `H` from browsing.</summary>
    public async Task<CatalogHabitDetails> DetailsAsync(string name)
    {
        var id = Assert.Single(await BrowseAsync(ActingUser.Anonymous), habit => habit.Name == name).Id;
        var result = await _driver.GetDetailsAsync(id);
        Assert.True(result.Outcome == CatalogHabitDetailsOutcome.Found, $"Reading the details of `{name}` gave {result.Outcome}: \"{result.Message}\".");
        return result.Details ?? throw new InvalidOperationException("Reading the details gave no details.");
    }

    // ------------------------------------------------------------ goals and records

    /// <summary>"a daily goal on the custom habit `C`": its owner creates it (Build, yes/no, 1 time per day, no name, the start date of the day it was created).</summary>
    public async Task<F011Goal> DailyGoalAsync(F011CustomHabit habit, DateTimeOffset createdAt)
    {
        At(createdAt);
        var created = await _driver.CreateGoalAsync(await AccountAsync(habit.Owner), new GoalInput
        {
            Habit = new GoalHabit(habit.Id, HabitKind.Custom),
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build,
                Measurement = Measurement.YesNo,
                ScheduleKind = ScheduleKind.Times,
                Times = 1,
                Period = SchedulePeriod.Day,
            },
            StartDate = DateOnly.FromDateTime(createdAt.UtcDateTime),
            Name = null,
        });
        Assert.True(created.Outcome == GoalCreateOutcome.Created, $"Creating the goal gave {created.Outcome}: \"{created.Message}\".");
        var goal = new F011Goal(habit.Owner, created.GoalId ?? throw new InvalidOperationException("Creating the goal gave no identifier."), habit.Id);
        _context.Goals.Add(goal);
        return goal;
    }

    /// <summary>"the goal": the only goal of the item.</summary>
    public F011Goal OnlyGoal() => Assert.Single(_context.Goals);

    /// <summary>"records Yes for D with the note N": slice 5's record use case for that goal at D at 20:00 UTC.</summary>
    public async Task RecordYesAsync(F011Goal goal, DateOnly date, string? note)
    {
        At(new DateTimeOffset(date.ToDateTime(new TimeOnly(20, 0)), TimeSpan.Zero));
        var result = await _driver.RecordAsync(await AccountAsync(goal.Owner), goal.Id, date, new RecordInput
        {
            Answer = YesNoAnswer.Yes,
            Amount = null,
            Note = note,
        });
        Assert.True(result.Outcome == RecordWriteOutcome.Recorded, $"Recording Yes for {date:yyyy-MM-dd} gave {result.Outcome}: \"{result.Message}\".");
    }

    /// <summary>"reads the goal": slice 5's goal read by its owner.</summary>
    public async Task<GoalDetails> GoalAsync(string email, F011Goal goal)
    {
        var result = await _driver.GetGoalAsync(await AccountAsync(email), goal.Id);
        Assert.True(result.Outcome == GoalReadOutcome.Found, $"Reading the goal gave {result.Outcome}: \"{result.Message}\".");
        return result.Goal ?? throw new InvalidOperationException("Reading the goal gave no goal.");
    }

    // ------------------------------------------------------------ suggestions

    /// <summary>"the identifier of `C`", "the identifier of the catalog habit `H`" or a habit identifier the test creates.</summary>
    public HabitId HabitIdentifierOf(string phrase, string? actorEmail)
    {
        var text = phrase.Trim();
        if (text == "an identifier that the test creates and that belongs to no habit")
        {
            return new HabitId(Guid.NewGuid());
        }

        var catalog = Regex.Match(text, "^the identifier of the catalog habit `([^`]+)`$");
        if (catalog.Success)
        {
            return _context.CatalogHabits[catalog.Groups[1].Value];
        }

        var custom = Regex.Match(text, "^the identifier of `([^`]+)`$");
        if (custom.Success)
        {
            return CustomHabitNamed(custom.Groups[1].Value).Id;
        }

        var own = Regex.Match(text, "^`([^`]+)`$");
        return own.Success && actorEmail is not null
            ? CustomHabit(actorEmail, own.Groups[1].Value).Id
            : throw new InvalidOperationException($"\"{phrase}\" names no habit identifier.");
    }

    /// <summary>"`x` suggested `C` at T": FR-001's use case at T; suggesting succeeds.</summary>
    public async Task SuggestedAsync(string email, string habit, string time, string? message)
    {
        At(time);
        var result = await _driver.SuggestAsync(await AccountAsync(email), CustomHabit(email, habit).Id, message);
        Assert.True(result.Outcome == SuggestOutcome.Sent, $"`{email}` suggesting `{habit}` gave {result.Outcome}: \"{result.Message}\".");
    }

    /// <summary>"lists the queue", read by the item's administrator; it must give the queue.</summary>
    public async Task<SuggestionQueueResult> QueueAsync(ActingUser? administrator = null)
    {
        var result = await _driver.ListQueueAsync(administrator ?? await ItemAdministratorAsync());
        Assert.True(result.Outcome == SuggestionQueueOutcome.Found, $"Listing the queue gave {result.Outcome}: \"{result.Message}\".");
        return result;
    }

    /// <summary>"lists the history", read by the item's administrator; it must give the history.</summary>
    public async Task<SuggestionHistoryResult> HistoryAsync(ActingUser? administrator = null)
    {
        var result = await _driver.ListHistoryAsync(administrator ?? await ItemAdministratorAsync());
        Assert.True(result.Outcome == SuggestionHistoryOutcome.Found, $"Listing the history gave {result.Outcome}: \"{result.Message}\".");
        return result;
    }

    /// <summary>"reads the waiting suggestion": FR-010's read; it must give the suggestion.</summary>
    public async Task<WaitingSuggestion> WaitingAsync(HabitSuggestionId id, ActingUser? administrator = null)
    {
        var result = await _driver.GetWaitingAsync(administrator ?? await ItemAdministratorAsync(), id);
        Assert.True(result.Outcome == WaitingSuggestionOutcome.Found, $"Reading the waiting suggestion gave {result.Outcome}: \"{result.Message}\".");
        return result.Suggestion ?? throw new InvalidOperationException("Reading the waiting suggestion gave no suggestion.");
    }

    /// <summary>"the queue entry `C`": the one entry of that name in the queue the item's administrator reads now.</summary>
    public async Task<SuggestionQueueEntry> QueueEntryAsync(string name) =>
        Assert.Single((await QueueAsync()).Entries, entry => entry.Name == name);

    public static F011Copy CopyOf(SuggestionQueueEntry entry) =>
        new(entry.Name, entry.Description, entry.Category, entry.Intent, entry.Icon);

    /// <summary>
    /// A decision of FR-012 by an acting user: the suggestion the step names (its identifier from the queue the item's
    /// administrator reads now, or taken earlier), with the review form's starting values and the step's changes.
    /// </summary>
    public async Task<F011Outcome> DecideAsync(ActingUser actor, F011Text.DecisionSpec spec)
    {
        HabitSuggestionId id;
        F011Copy? start = null;
        switch (spec.Target)
        {
            case F011Text.TargetKind.Entry:
            case F011Text.TargetKind.StillWaitingEntry:
            {
                var entry = await QueueEntryAsync(spec.Name!);
                id = entry.Id;
                start = CopyOf(entry);
                break;
            }

            case F011Text.TargetKind.FirstEntry:
            {
                var entries = (await QueueAsync()).Entries.Where(entry => entry.Name == spec.Name).ToList();
                Assert.NotEmpty(entries);
                var entry = entries[0];
                if (spec.ExpectedSender is not null)
                {
                    Assert.Equal(spec.ExpectedSender, (await WaitingAsync(entry.Id)).Sender);
                }

                id = entry.Id;
                start = CopyOf(entry);
                break;
            }

            case F011Text.TargetKind.ThatIdentifier:
            {
                var entry = _context.TakenEntry ?? throw new InvalidOperationException("No step took the identifier of a queue entry.");
                id = entry.Id;
                start = CopyOf(entry);
                break;
            }

            default:
                id = new HabitSuggestionId(Guid.NewGuid());
                break;
        }

        if (spec.Kind == F011Text.DecisionKind.Reject)
        {
            var rejected = await _driver.RejectAsync(actor, id, spec.Reason);
            return new F011Outcome("reject", rejected.Outcome == SuggestionRejectOutcome.Rejected, rejected.Message);
        }

        var input = spec.InputFrom(start ?? throw new InvalidOperationException("Approve and Save as draft need the suggestion's starting values."));
        var decided = spec.Kind == F011Text.DecisionKind.Approve
            ? await _driver.ApproveAsync(actor, id, input)
            : await _driver.SaveAsDraftAsync(actor, id, input);
        var succeeded = spec.Kind == F011Text.DecisionKind.Approve
            ? decided.Outcome == SuggestionDecisionOutcome.Published
            : decided.Outcome == SuggestionDecisionOutcome.SavedAsDraft;
        if (succeeded && decided.CatalogHabitId is { } created && input.Name is { } name)
        {
            _context.CatalogHabits[name.Trim()] = created;
        }

        return new F011Outcome(spec.Kind == F011Text.DecisionKind.Approve ? "approve" : "save as draft", succeeded, decided.Message, decided.Position);
    }

    // ------------------------------------------------------------ demo tasks

    /// <summary>"the AC database is reset": the reset entry point; the accounts and habits of the item are gone.</summary>
    public async Task ResetAsync()
    {
        await F011Driver.ResetDatabaseAsync();
        _context.Accounts.Clear();
        _context.CustomHabits.Clear();
        _context.CatalogHabits.Clear();
        _context.CatalogHabitsCreatedBefore.Clear();
        _context.Goals.Clear();
    }

    /// <summary>
    /// "the earlier demo tasks run at T": the AC database is reset, then demo loading, demo history loading, demo report
    /// loading, demo pause loading, demo goal-change loading and demo community loading run in that order at T with
    /// example2026.
    /// </summary>
    public async Task EarlierDemoTasksAsync(string time)
    {
        await ResetAsync();
        At(time);
        Assert.Equal(DemoLoadingOutcome.Loaded, (await _driver.LoadDemoDataAsync(F011Text.DemoPassword)).Outcome);
        Assert.Equal(DemoHistoryLoadingOutcome.Loaded, (await _driver.LoadDemoHistoryAsync(F011Text.DemoPassword)).Outcome);
        Assert.Equal(DemoReportLoadingOutcome.Loaded, (await _driver.LoadDemoReportAsync(F011Text.DemoPassword)).Outcome);
        Assert.Equal(DemoPauseLoadingOutcome.Loaded, (await _driver.LoadDemoPausesAsync(F011Text.DemoPassword)).Outcome);
        Assert.Equal(DemoGoalChangeLoadingOutcome.Loaded, (await _driver.LoadDemoGoalChangesAsync(F011Text.DemoPassword)).Outcome);
        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, (await _driver.LoadDemoCommunityAsync(F011Text.DemoPassword)).Outcome);
    }

    /// <summary>The results of demo suggestion loading as (email or none, text), in order.</summary>
    public static List<(string? Email, string Text)> Lines(DemoSuggestionLoadingResult result)
    {
        var lines = new List<(string? Email, string Text)>();
        if (result.Message is not null)
        {
            lines.Add((null, result.Message));
        }

        foreach (var account in result.Accounts)
        {
            lines.Add((account.Email, account.Message));
            if (account.CustomHabitsMessage is not null)
            {
                lines.Add((account.Email, account.CustomHabitsMessage));
            }

            if (account.SuggestionsMessage is not null)
            {
                lines.Add((account.Email, account.SuggestionsMessage));
            }
        }

        return lines;
    }

    public List<(string? Email, string Text)> DemoLines() =>
        Lines(_context.DemoSuggestions ?? throw new InvalidOperationException("The item's When step ran no demo suggestion loading."));

    // ------------------------------------------------------------ community

    public async Task<CommunityBandsView> BandsAsync()
    {
        var result = await _driver.GetBandsAsync();
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Bands;
    }

    public async Task<CatalogHabitPerformanceView> PerformanceAsync(string name)
    {
        var result = await _driver.GetPerformanceAsync(await CatalogHabitIdAsync(name));
        Assert.True(result.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance of `{name}` gave {result.Outcome}: \"{result.Message}\".");
        return result.Performance ?? throw new InvalidOperationException("Reading the performance gave no performance.");
    }
}
