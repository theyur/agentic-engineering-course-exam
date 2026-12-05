using System.Text.RegularExpressions;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;

namespace HT.AcceptanceTests.Support.F012;

/// <summary>
/// Arranges what the F012 steps name, as acceptance.md's conventions define them, and keeps the supplied current time:
/// a step runs at the time it gives; otherwise setup runs at the setup time (2026-11-01T08:00:00Z), a Given step about
/// feedback or deactivation at the earlier time (2026-11-30T11:00:00Z), a When step at the read time
/// (2026-11-30T12:00:00Z) and a Then step at the When step's time. In User Story 5 every step that gives no time runs
/// at T (2026-12-05T10:00:00Z).
/// </summary>
public sealed class F012Arrange
{
    private readonly F012Context _context;
    private readonly F012Driver _driver;

    public F012Arrange(F012Context context, F012Driver driver, ScenarioContext scenario)
    {
        _context = context;
        _driver = driver;
        Suffix = SuffixOf(scenario.ScenarioInfo);
    }

    /// <summary>acceptance.md, "Names of their own": `X`, the item's number and, in an Examples row, `R` and its `n`.</summary>
    public string Suffix { get; }

    public F012Driver Driver => _driver;

    public F012Context Context => _context;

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

    public void AtSetupTime() => _driver.SetNow(_context.DemoTime ?? F012Text.SetupTime);

    public void AtEarlierTime(string? time = null) =>
        _driver.SetNow(F012Text.Given(time) ? F012Text.Instant(time!) : _context.DemoTime ?? F012Text.EarlierTime);

    /// <summary>A When step: the time it gives or the read time; Then steps run at it.</summary>
    public void AtWhenTime(string? time = null)
    {
        var now = F012Text.Given(time) ? F012Text.Instant(time!) : _context.DemoTime ?? F012Text.ReadTime;
        _context.WhenTime = now;
        _driver.SetNow(now);
    }

    /// <summary>A Then step: the time it gives or the When step's time.</summary>
    public void AtThenTime(string? time = null) =>
        _driver.SetNow(F012Text.Given(time)
            ? F012Text.Instant(time!)
            : _context.WhenTime ?? _context.DemoTime ?? F012Text.ReadTime);

    public void At(DateTimeOffset instant) => _driver.SetNow(instant);

    // ------------------------------------------------------------ accounts

    public string ItemAdministratorEmail => $"admin-{Suffix}@example.com";

    /// <summary>"the registered user `x`" (in `Z`, with the name N): registration with walking42 succeeds, then sign-in.</summary>
    public async Task RegisteredUserAsync(string email, string? timeZone = null, string? name = null)
    {
        var registered = await _driver.RegisterAsync(email, F012Text.RegisteredUserPassword, timeZone, name);
        Assert.True(registered.Outcome == RegistrationOutcome.Registered, $"Registering `{email}` gave {registered.Outcome}: \"{registered.Message}\".");
        var user = await SignInAsync(email, F012Text.RegisteredUserPassword);
        Assert.Equal(Role.RegisteredUser, user.Role);
    }

    /// <summary>
    /// "the administrator `a`" (in `Z`): administrator creation with admin2026 creates it, sign-in succeeds and, with a
    /// time zone, `a` changes its own time zone to `Z`, which succeeds.
    /// </summary>
    public async Task AdministratorAsync(string email, string? timeZone = null)
    {
        var created = await _driver.CreateAdministratorAsync(email, F012Text.AdministratorPassword);
        Assert.True(created.Outcome == AdministratorCreationOutcome.Created, $"Creating the administrator `{email}` gave {created.Outcome}: \"{created.Message}\".");
        var user = await SignInAsync(email, F012Text.AdministratorPassword);
        Assert.Equal(Role.Administrator, user.Role);
        if (timeZone is not null)
        {
            var changed = await _driver.ChangeTimeZoneAsync(user, timeZone);
            Assert.True(changed.Outcome == TimeZoneChangeOutcome.Changed, $"`{email}` changing the time zone to `{timeZone}` gave {changed.Outcome}: \"{changed.Message}\".");
        }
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

        if (string.Equals(email, ItemAdministratorEmail, StringComparison.OrdinalIgnoreCase))
        {
            var now = _driver.Now;
            AtSetupTime();
            await AdministratorAsync(ItemAdministratorEmail);
            _driver.SetNow(now);
            return _context.Accounts[email];
        }

        return Regex.IsMatch(email, @"^demo\d+@example\.com$")
            ? await SignInAsync(email, F012Text.DemoPassword)
            : throw new InvalidOperationException($"No account `{email}` signed in in this scenario.");
    }

    public Task<ActingUser> ItemAdministratorAsync() => AccountAsync(ItemAdministratorEmail);

    /// <summary>"the anonymous visitor", "the item's administrator" or "`x`": its acting user.</summary>
    public async Task<ActingUser> ActorAsync(string token)
    {
        var text = token.Trim();
        if (text == F012Text.AnonymousVisitor)
        {
            return ActingUser.Anonymous;
        }

        if (text == F012Text.ItemAdministrator)
        {
            return await ItemAdministratorAsync();
        }

        return await AccountAsync(F012Text.EmailOf(text));
    }

    /// <summary>The email of an actor token ("the item's administrator" gives the item's administrator's email).</summary>
    public string ActorEmail(string token) =>
        token.Trim() == F012Text.ItemAdministrator ? ItemAdministratorEmail : F012Text.EmailOf(token);

    // ------------------------------------------------------------ catalog habits, custom habits, goals and records

    /// <summary>
    /// The catalog habit `H` the item names: created and published by the item's administrator at the setup time, with
    /// no description, the category Other, the intent Build, the icon book-open and no suggested starting goal.
    /// </summary>
    public async Task<HabitId> CatalogHabitAsync(string name)
    {
        if (_context.CatalogHabits.TryGetValue(name, out var known))
        {
            return known;
        }

        var now = _driver.Now;
        AtSetupTime();
        var administrator = await ItemAdministratorAsync();
        var created = await _driver.CreateCatalogHabitAsync(administrator, new CatalogHabitInput
        {
            Name = name,
            Description = null,
            Category = Category.Other,
            Intent = Intent.Build,
            Icon = F012Text.DefaultIcon,
            SuggestedStartingGoals = [],
        });
        Assert.True(created.Outcome == CatalogHabitCreateOutcome.Created, $"Creating `{name}` gave {created.Outcome}: \"{created.Message}\".");
        var id = created.HabitId ?? throw new InvalidOperationException($"Creating `{name}` gave no identifier.");
        var published = await _driver.PublishCatalogHabitAsync(administrator, id);
        Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
        _context.CatalogHabits[name] = id;
        _driver.SetNow(now);
        return id;
    }

    /// <summary>"the custom habit `C` of `x`": `x` creates it with the category Other, the intent Build, the icon book-open and no description.</summary>
    public async Task CustomHabitAsync(string owner, string name)
    {
        AtSetupTime();
        var created = await _driver.CreateCustomHabitAsync(await AccountAsync(owner), new HabitInput
        {
            Name = name,
            Description = null,
            Category = Category.Other,
            Intent = Intent.Build,
            Icon = F012Text.DefaultIcon,
        });
        Assert.True(created.Outcome == CustomHabitCreateOutcome.Created, $"Creating the custom habit `{name}` gave {created.Outcome}: \"{created.Message}\".");
        _context.CustomHabits.Add(new F012CustomHabit(owner, name, created.HabitId ?? throw new InvalidOperationException("Creating the custom habit gave no identifier.")));
    }

    /// <summary>
    /// "`x` has a daily goal on `H` started D and Yes on D1 to D2": at D 08:00 UTC `x` creates a goal on the catalog habit
    /// `H` (Build, yes/no, 1 time per day, start date D, no name); at 2026-11-28T09:00:00Z it records Yes for each date
    /// from D1 to D2; each step succeeds.
    /// </summary>
    public async Task DailyGoalAsync(string email, string habit, DateOnly start, DateOnly firstYes, DateOnly lastYes)
    {
        var habitId = await CatalogHabitAsync(habit);
        var user = await AccountAsync(email);
        At(new DateTimeOffset(start.ToDateTime(new TimeOnly(8, 0)), TimeSpan.Zero));
        var created = await _driver.CreateGoalAsync(user, new GoalInput
        {
            Habit = new GoalHabit(habitId, HabitKind.Catalog),
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build,
                Measurement = Measurement.YesNo,
                ScheduleKind = ScheduleKind.Times,
                Times = 1,
                Period = SchedulePeriod.Day,
            },
            StartDate = start,
            Name = null,
        });
        Assert.True(created.Outcome == GoalCreateOutcome.Created, $"Creating the goal on `{habit}` gave {created.Outcome}: \"{created.Message}\".");
        var goal = new F012Goal(email, created.GoalId ?? throw new InvalidOperationException("Creating the goal gave no identifier."), habit);
        _context.Goals.Add(goal);

        At(F012Text.RecordsTime);
        for (var date = firstYes; date <= lastYes; date = date.AddDays(1))
        {
            var recorded = await _driver.RecordAsync(user, goal.Id, date, new RecordInput { Answer = YesNoAnswer.Yes, Amount = null, Note = null });
            Assert.True(recorded.Outcome == RecordWriteOutcome.Recorded, $"Recording Yes for {date:yyyy-MM-dd} gave {recorded.Outcome}: \"{recorded.Message}\".");
        }
    }

    /// <summary>"the goal" of `x`: the only goal the item created for `x`.</summary>
    public F012Goal OnlyGoal(string email) =>
        Assert.Single(_context.Goals, goal => string.Equals(goal.Owner, email, StringComparison.OrdinalIgnoreCase));

    // ------------------------------------------------------------ feedback

    /// <summary>"`x` sent feedback T / M" (or with "Other" and "Hello" with the suffix): sending succeeds.</summary>
    public async Task SentFeedbackAsync(string email, string? topic, string? message)
    {
        var result = await _driver.SendFeedbackAsync(
            await AccountAsync(email),
            F012Text.TopicNamed(topic ?? "Other"),
            message ?? $"Hello {Suffix}");
        Assert.True(result.Outcome == FeedbackSendOutcome.Sent, $"`{email}` sending feedback gave {result.Outcome}: \"{result.Message}\".");
    }

    /// <summary>FR-010's list, read by the acting user given (the item's administrator by default); it must give the list.</summary>
    public async Task<IReadOnlyList<FeedbackItem>> FeedbackListAsync(FeedbackFilter filter, string? search, ActingUser? actor = null)
    {
        var result = await _driver.ListFeedbackAsync(actor ?? await ItemAdministratorAsync(), filter, search);
        Assert.True(result.Outcome == FeedbackListOutcome.Found, $"Listing feedback gave {result.Outcome}: \"{result.Message}\".");
        return result.Items;
    }

    /// <summary>"the item from `x`" (with the message M) in a list: the one entry whose sender email is `x` ignoring case.</summary>
    public static FeedbackItem ItemFrom(IReadOnlyList<FeedbackItem> items, string email, string? message = null)
    {
        var matching = items
            .Where(item => string.Equals(item.SenderEmail, email, StringComparison.OrdinalIgnoreCase))
            .Where(item => message is null || item.Message == message)
            .ToList();
        Assert.True(matching.Count == 1, $"Expected one item from `{email}`{(message is null ? string.Empty : $" with the message \"{message}\"")}; the list has {matching.Count}.");
        return matching[0];
    }

    public static bool ListsItemFrom(IReadOnlyList<FeedbackItem> items, string email) =>
        items.Any(item => string.Equals(item.SenderEmail, email, StringComparison.OrdinalIgnoreCase));

    /// <summary>"the item from `x`": the identifier of that entry, taken from a list of the filter All read by the item's administrator.</summary>
    public async Task<FeedbackId> FeedbackIdAsync(string email, string? message = null) =>
        ItemFrom(await FeedbackListAsync(FeedbackFilter.All, null), email, message).Id;

    /// <summary>FR-011's read by the acting user given (the item's administrator by default); it must give the item.</summary>
    public async Task<FeedbackDetails> FeedbackDetailsAsync(FeedbackId id, ActingUser? actor = null)
    {
        var result = await _driver.GetFeedbackAsync(actor ?? await ItemAdministratorAsync(), id);
        Assert.True(result.Outcome == FeedbackReadOutcome.Found, $"Reading the feedback item gave {result.Outcome}: \"{result.Message}\".");
        return result.Feedback ?? throw new InvalidOperationException("Reading the feedback item gave no item.");
    }

    // ------------------------------------------------------------ account administration

    /// <summary>FR-020's list, read by the acting user given (the item's administrator by default); it must give the list.</summary>
    public async Task<IReadOnlyList<AccountListEntry>> AccountListAsync(AccountStateFilter filter, string? search, ActingUser? actor = null)
    {
        var result = await _driver.ListAccountsAsync(actor ?? await ItemAdministratorAsync(), filter, search);
        Assert.True(result.Outcome == AccountListOutcome.Found, $"Listing accounts gave {result.Outcome}: \"{result.Message}\".");
        return result.Accounts;
    }

    /// <summary>"the account row of `x`": the one entry whose email is `x` ignoring case.</summary>
    public static AccountListEntry RowOf(IReadOnlyList<AccountListEntry> rows, string email)
    {
        var matching = rows.Where(row => string.Equals(row.Email, email, StringComparison.OrdinalIgnoreCase)).ToList();
        Assert.True(matching.Count == 1, $"Expected one account row of `{email}`; the list has {matching.Count}.");
        return matching[0];
    }

    public static bool ListsAccount(IReadOnlyList<AccountListEntry> rows, string email) =>
        rows.Any(row => string.Equals(row.Email, email, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// "the account identifier of `x`": the identifier the account list gives for `x`, read by the item's administrator;
    /// for an administrator, the identifier of the acting user its sign-in gave; "an unknown account identifier" is one
    /// the test creates.
    /// </summary>
    public async Task<AccountId> AccountIdAsync(string target)
    {
        var text = target.Trim();
        if (text == "an unknown account identifier")
        {
            return new AccountId(Guid.NewGuid());
        }

        var email = F012Text.EmailOf(text);
        if (_context.Accounts.TryGetValue(email, out var user) && user.Role == Role.Administrator)
        {
            return user.AccountId ?? throw new InvalidOperationException($"The sign-in of `{email}` gave no account identifier.");
        }

        return RowOf(await AccountListAsync(AccountStateFilter.All, null), email).Id;
    }

    /// <summary>"`x` was deactivated with the reason R": the item's administrator deactivated `x`, which gave "Account deactivated.".</summary>
    public async Task WasDeactivatedAsync(string email, string reason)
    {
        var id = await AccountIdAsync($"`{email}`");
        var result = await _driver.DeactivateAsync(await ItemAdministratorAsync(), id, reason);
        Assert.True(result.Message == "Account deactivated.", $"Deactivating `{email}` gave {result.Outcome}: \"{result.Message}\".");
    }

    // ------------------------------------------------------------ community

    /// <summary>"the participant N (`x`)": the registered user `x`, who took part as N, which succeeded.</summary>
    public async Task ParticipantAsync(string name, string email)
    {
        AtSetupTime();
        await RegisteredUserAsync(email);
        await TakesPartAsync(email, name);
    }

    public async Task TakesPartAsync(string email, string name)
    {
        AtSetupTime();
        var result = await _driver.SaveParticipationAsync(await AccountAsync(email), true, name);
        Assert.True(result.Outcome == ParticipationSaveOutcome.Saved, $"`{email}` taking part as \"{name}\" gave {result.Outcome}: \"{result.Message}\".");
    }

    public async Task<CommunityBandsView> BandsAsync()
    {
        var result = await _driver.GetBandsAsync();
        Assert.Equal(CommunityViewOutcome.Found, result.Outcome);
        return result.Bands;
    }

    public async Task<BandSummaryView> BandSummaryAsync()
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

    public async Task<CatalogHabitPerformanceView> PerformanceAsync(string habit)
    {
        var result = await _driver.GetPerformanceAsync(await CatalogHabitAsync(habit));
        Assert.True(result.Outcome == CatalogHabitPerformanceOutcome.Found, $"Reading the performance of `{habit}` gave {result.Outcome}: \"{result.Message}\".");
        return result.Performance ?? throw new InvalidOperationException("Reading the performance gave no performance.");
    }

    public async Task<ParticipationView> ParticipationAsync(string email)
    {
        var result = await _driver.GetParticipationAsync(await AccountAsync(email));
        Assert.True(result.Outcome == ParticipationReadOutcome.Found, $"`{email}` reading the participation gave {result.Outcome}: \"{result.Message}\".");
        return result.Participation ?? throw new InvalidOperationException("Reading the participation gave no participation.");
    }

    // ------------------------------------------------------------ suggestions

    public async Task<SuggestionQueueResult> QueueAsync()
    {
        var result = await _driver.ListQueueAsync(await ItemAdministratorAsync());
        Assert.True(result.Outcome == SuggestionQueueOutcome.Found, $"Listing the suggestion queue gave {result.Outcome}: \"{result.Message}\".");
        return result;
    }

    public async Task<SuggestionHistoryResult> SuggestionHistoryAsync()
    {
        var result = await _driver.ListHistoryAsync(await ItemAdministratorAsync());
        Assert.True(result.Outcome == SuggestionHistoryOutcome.Found, $"Listing the suggestion history gave {result.Outcome}: \"{result.Message}\".");
        return result;
    }

    // ------------------------------------------------------------ demo tasks

    /// <summary>
    /// "the earlier demo tasks run at T": the AC database is reset, then demo loading, demo history loading, demo report
    /// loading, demo pause loading, demo goal-change loading, demo community loading and demo suggestion loading run in
    /// that order at T with example2026. From now on every step that gives no time runs at T.
    /// </summary>
    public async Task EarlierDemoTasksAsync()
    {
        await F012Driver.ResetDatabaseAsync();
        _context.Accounts.Clear();
        _context.CatalogHabits.Clear();
        _context.CustomHabits.Clear();
        _context.Goals.Clear();
        _context.DemoTime = F012Text.DemoT;
        At(F012Text.DemoT);
        Assert.Equal(DemoLoadingOutcome.Loaded, (await _driver.LoadDemoDataAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoHistoryLoadingOutcome.Loaded, (await _driver.LoadDemoHistoryAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoReportLoadingOutcome.Loaded, (await _driver.LoadDemoReportAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoPauseLoadingOutcome.Loaded, (await _driver.LoadDemoPausesAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoGoalChangeLoadingOutcome.Loaded, (await _driver.LoadDemoGoalChangesAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, (await _driver.LoadDemoCommunityAsync(F012Text.DemoPassword)).Outcome);
        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, (await _driver.LoadDemoSuggestionsAsync(F012Text.DemoPassword)).Outcome);
    }
}
