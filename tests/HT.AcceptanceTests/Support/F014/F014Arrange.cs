using System.Text.RegularExpressions;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using GoalOutcome = HT.Domain.Goals.Outcome;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>
/// Arranges what the F014 Given steps name, as acceptance.md's conventions define them. Arranging steps are queued and
/// run, before the item's first When or Then step, in the time order of their instants (steps with the same instant in
/// written order); setup that gives no instant (administrator creation, registration, sign-in, custom habits) runs
/// first. Arranging steps without a stated instant happen at the instants of acceptance.md ("Time"):
/// <list type="bullet">
/// <item>a goal starting on a date is created at 08:00:00Z on the day before that date;</item>
/// <item>a record "on" a date is made at 20:00:00Z on that date;</item>
/// <item>an excusal is made at 07:00:00Z on the commitment's date;</item>
/// <item>a pause is created at 07:00:00Z on its first day;</item>
/// <item>a goal "ended on" a date is ended at 07:00:00Z on that date;</item>
/// <item>a restart is made at 07:05:00Z on the previous attempt's ending date.</item>
/// </list>
/// Every use case that sets an item up must succeed.
/// </summary>
public sealed class F014Arrange(F014Context context, F014Driver driver)
{
    public F014Context Context => context;

    public F014Driver Driver => driver;

    // ------------------------------------------------------------ the queue

    public void Schedule(DateTimeOffset? at, string description, Func<Task> action) =>
        context.Queue.Add(new F014Scheduled(at, context.Sequence++, description, action));

    /// <summary>Runs every queued arranging step: setup first, then the others in time order.</summary>
    public async Task FlushAsync()
    {
        if (context.Queue.Count == 0)
        {
            return;
        }

        var queued = context.Queue.ToList();
        context.Queue.Clear();
        var setups = queued.Where(step => step.At is null).OrderBy(step => step.Sequence).ToList();
        var timed = queued.Where(step => step.At is not null).OrderBy(step => step.At).ThenBy(step => step.Sequence).ToList();
        var setupTime = timed.FirstOrDefault()?.At ?? context.ReadTime ?? DefaultWhen;

        foreach (var step in setups)
        {
            driver.SetNow(setupTime);
            await step.Action();
        }

        foreach (var step in timed)
        {
            driver.SetNow(step.At!.Value);
            await step.Action();
        }
    }

    // ------------------------------------------------------------ accounts

    public string EmailOf(string shortName) => $"{context.Prefix}.{shortName}@example.com";

    /// <summary>"the registered user `x`" (optionally "in `Z`"): registration with walking42, then sign-in.</summary>
    public F014Account RegisteredUser(string shortName, string? timeZone = null)
    {
        if (context.Accounts.TryGetValue(shortName, out var known))
        {
            return known;
        }

        var account = new F014Account(shortName, EmailOf(shortName), administrator: false);
        context.Accounts[shortName] = account;
        Schedule(null, $"register `{shortName}`", async () =>
        {
            var registered = await driver.RegisterAsync(account.Email, account.Password, timeZone);
            Assert.True(
                registered.Outcome == RegistrationOutcome.Registered,
                $"Registering `{shortName}` gave {registered.Outcome}: \"{registered.Message}\".");
            await SignInAsync(account);
            Assert.Equal(Role.RegisteredUser, account.ActingUser.Role);
        });
        return account;
    }

    /// <summary>"the administrator `a`": administrator creation with admin2026, then sign-in.</summary>
    public F014Account Administrator(string shortName)
    {
        if (context.Accounts.TryGetValue(shortName, out var known))
        {
            Assert.True(known.Administrator, $"`{shortName}` is not an administrator of this item.");
            return known;
        }

        var account = new F014Account(shortName, EmailOf(shortName), administrator: true);
        context.Accounts[shortName] = account;
        Schedule(null, $"create the administrator `{shortName}`", async () =>
        {
            var created = await driver.CreateAdministratorAsync(account.Email, account.Password);
            Assert.True(
                created.Outcome == AdministratorCreationOutcome.Created,
                $"Creating the administrator `{shortName}` gave {created.Outcome}.");
            await SignInAsync(account);
            Assert.Equal(Role.Administrator, account.ActingUser.Role);
        });
        return account;
    }

    /// <summary>An account a step names: known in the item, or (by the conventions) a registered user.</summary>
    public F014Account Account(string shortName) =>
        context.Accounts.TryGetValue(shortName, out var known) ? known : RegisteredUser(shortName);

    /// <summary>"an anonymous visitor" or "`x`": the short name (none for the anonymous visitor) and the acting user.</summary>
    public (string? Short, ActingUser User) Actor(string token)
    {
        var text = token.Trim();
        if (text == AnonymousVisitor)
        {
            return (null, ActingUser.Anonymous);
        }

        var shortName = Short(text);
        return (shortName, Account(shortName).ActingUser);
    }

    private async Task SignInAsync(F014Account account)
    {
        var signIn = await driver.SignInAsync(account.Email, account.Password);
        Assert.True(
            signIn.Outcome == SignInOutcome.SignedIn,
            $"Signing in `{account.Short}` gave {signIn.Outcome}: \"{signIn.Message}\".");
        account.User = signIn.ActingUser ?? throw new InvalidOperationException($"Signing in `{account.Short}` gave no acting user.");
    }

    /// <summary>The administrator of the item (the one that deactivates and reactivates accounts).</summary>
    public F014Account ItemAdministrator() =>
        context.Accounts.Values.FirstOrDefault(account => account.Administrator)
        ?? throw new InvalidOperationException("The item has no administrator.");

    /// <summary>"`x` was deactivated at T": the item's administrator deactivated `x` at T with the reason "Misuse".</summary>
    public void Deactivated(string shortName, DateTimeOffset at, string? administratorShort = null)
    {
        var account = Account(shortName);
        Schedule(at, $"deactivate `{shortName}`", async () =>
        {
            var administrator = administratorShort is null ? ItemAdministrator() : context.Accounts[administratorShort];
            var result = await driver.DeactivateAsync(administrator.ActingUser, account.Id, F014Text.DeactivationReason);
            Assert.True(
                result.Message == "Account deactivated.",
                $"Deactivating `{shortName}` gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    // ------------------------------------------------------------ MCP access tokens

    /// <summary>"`x` generated a token with secret S at T" (or regenerated it): generation succeeds and gives S.</summary>
    public void TokenGenerated(string shortName, string secretName, DateTimeOffset at)
    {
        var account = Account(shortName);
        Schedule(at, $"`{shortName}` generates {secretName}", async () =>
        {
            var issued = await driver.IssueTokenAsync(account.ActingUser, at);
            Assert.True(issued.Outcome == HT.Application.Mcp.McpCredentialOutcome.Issued, $"Generating {secretName} gave {issued.Outcome}: \"{issued.Message}\".");
            Assert.False(string.IsNullOrEmpty(issued.Secret), $"Generating {secretName} gave no secret.");
            context.Secrets[secretName] = issued.Secret!;
        });
    }

    // ------------------------------------------------------------ habits and goals

    /// <summary>
    /// "`x` has the goal "G", …": `x` created the custom habit "G" (intent Build, category Other, icon book-open) and a
    /// goal on it with the own name "G" (acceptance.md, "Goals").
    /// </summary>
    public F014Goal CustomGoal(string owner, string habit, SettingsSpec settings, bool namedAfterHabit = true)
    {
        var goal = new F014Goal(owner, habit, habit, namedAfterHabit ? habit : null, settings);
        context.Goals[(owner, goal.Name)] = goal;
        context.CurrentGoal = goal;
        CustomHabit(owner, habit);
        return goal;
    }

    /// <summary>"`x` created the custom habit "C" with the intent Build, the category Other and the icon `book-open`".</summary>
    public void CustomHabit(string owner, string habit)
    {
        var account = Account(owner);
        Schedule(null, $"`{owner}` creates the custom habit \"{habit}\"", async () =>
        {
            if (context.CustomHabits.ContainsKey((owner, habit)))
            {
                return;
            }

            var created = await driver.CreateCustomHabitAsync(account.ActingUser, new HabitInput
            {
                Name = habit,
                Description = null,
                Category = Category.Other,
                Intent = Intent.Build,
                Icon = DefaultIcon,
            });
            Assert.True(
                created.Outcome == CustomHabitCreateOutcome.Created,
                $"Creating the custom habit \"{habit}\" gave {created.Outcome}: \"{created.Message}\".");
            context.CustomHabits[(owner, habit)] = created.HabitId ?? throw new InvalidOperationException($"Creating \"{habit}\" gave no identifier.");
        });
    }

    /// <summary>"at T the administrator `a` created the catalog habit "H" with the intent Build, … and published it".</summary>
    public void CatalogHabitPublished(string administratorShort, string habit, DateTimeOffset at)
    {
        var administrator = Administrator(administratorShort);
        Schedule(at, $"create and publish the catalog habit \"{habit}\"", async () =>
        {
            var created = await driver.CreateCatalogHabitAsync(administrator.ActingUser, new CatalogHabitInput
            {
                Name = habit,
                Description = null,
                Category = Category.Other,
                Intent = Intent.Build,
                Icon = DefaultIcon,
                SuggestedStartingGoals = [],
            });
            Assert.True(created.Outcome == CatalogHabitCreateOutcome.Created, $"Creating the catalog habit \"{habit}\" gave {created.Outcome}.");
            var id = created.HabitId ?? throw new InvalidOperationException($"Creating \"{habit}\" gave no identifier.");
            var published = await driver.PublishAsync(administrator.ActingUser, id);
            Assert.Equal(CatalogHabitPublishOutcome.Published, published.Outcome);
            context.CatalogHabits[habit] = id;
        });
    }

    /// <summary>A goal on a Published catalog habit with an own name.</summary>
    public F014Goal CatalogGoal(string owner, string habit, string ownName, SettingsSpec settings)
    {
        Account(owner);
        var goal = new F014Goal(owner, ownName, habit, ownName, settings) { OnCatalogHabit = true };
        context.Goals[(owner, goal.Name)] = goal;
        context.CurrentGoal = goal;
        return goal;
    }

    /// <summary>The goal is created with its start date, at 08:00:00Z on the day before it (or at the instant given).</summary>
    public void Create(F014Goal goal, DateOnly start, DateTimeOffset? at = null)
    {
        var account = Account(goal.Owner);
        Schedule(at ?? On(start.AddDays(-1), 8), $"create \"{goal.Name}\"", async () =>
        {
            var habit = goal.OnCatalogHabit
                ? new GoalHabit(context.CatalogHabits[goal.HabitName], HabitKind.Catalog)
                : new GoalHabit(context.CustomHabits[(goal.Owner, goal.HabitName)], HabitKind.Custom);
            var created = await driver.CreateGoalAsync(account.ActingUser, new GoalInput
            {
                Habit = habit,
                Target = goal.Settings.ToFields(),
                StartDate = start,
                Name = goal.OwnName,
            });
            Assert.True(created.Outcome == GoalCreateOutcome.Created, $"Creating \"{goal.Name}\" gave {created.Outcome}: \"{created.Message}\".");
            goal.CreatedId = created.GoalId ?? throw new InvalidOperationException($"Creating \"{goal.Name}\" gave no identifier.");
        });
    }

    /// <summary>A record "on" a date, at 20:00:00Z on that date: done (Yes) or an amount, with an optional note.</summary>
    public void Record(F014Goal goal, DateOnly date, int? amount, string? note = null)
    {
        var account = Account(goal.Owner);
        Schedule(On(date, 20), $"record \"{goal.Name}\" on {date:yyyy-MM-dd}", async () =>
        {
            var input = new RecordInput
            {
                Answer = amount is null ? YesNoAnswer.Yes : null,
                Amount = amount,
                Note = note,
            };
            var result = await driver.RecordAsync(account.ActingUser, goal.Id, date, input);
            Assert.True(
                result.Outcome == RecordWriteOutcome.Recorded,
                $"Recording \"{goal.Name}\" on {date:yyyy-MM-dd} gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    /// <summary>The goal "ended on" a date, at 07:00:00Z on it.</summary>
    public void End(F014Goal goal, DateOnly date, GoalOutcome outcome, string? note)
    {
        var account = Account(goal.Owner);
        goal.EndedOn = date;
        Schedule(On(date, 7), $"end \"{goal.Name}\"", async () =>
        {
            var result = await driver.EndGoalAsync(account.ActingUser, goal.Id, outcome, note);
            Assert.True(result.Outcome == GoalEndOutcome.Ended, $"Ending \"{goal.Name}\" gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    /// <summary>A new attempt starting on a date, made at 07:05:00Z on the previous attempt's ending date, with the same settings.</summary>
    public void Restart(F014Goal goal, DateOnly start)
    {
        var account = Account(goal.Owner);
        var ending = goal.EndedOn ?? throw new InvalidOperationException($"\"{goal.Name}\" restarts, but no ending was arranged.");
        var settings = goal.Settings;
        Schedule(On(ending, 7, 5), $"restart \"{goal.Name}\"", async () =>
        {
            var result = await driver.StartAttemptAsync(account.ActingUser, goal.Id, new NewAttemptInput
            {
                Target = settings.ToFields(),
                StartDate = start,
            });
            Assert.True(result.Outcome == AttemptStartOutcome.Started, $"Restarting \"{goal.Name}\" gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    /// <summary>An excusal of a commitment, at 07:00:00Z on its date, with an optional reason.</summary>
    public void Excuse(F014Goal goal, DateOnly date, string? reason)
    {
        var account = Account(goal.Owner);
        Schedule(On(date, 7), $"excuse \"{goal.Name}\" on {date:yyyy-MM-dd}", async () =>
        {
            var result = await driver.ExcuseAsync(account.ActingUser, goal.Id, date, reason);
            Assert.True(result.Outcome == ExcuseOutcome.Excused, $"Excusing {date:yyyy-MM-dd} gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    /// <summary>A pause from the first to the last day, created at 07:00:00Z on its first day (or at the instant given).</summary>
    public void Pause(F014Goal goal, DateOnly first, DateOnly last, string? reason, DateTimeOffset? at = null)
    {
        var account = Account(goal.Owner);
        Schedule(at ?? On(first, 7), $"pause \"{goal.Name}\"", async () =>
        {
            var result = await driver.PauseAsync(account.ActingUser, goal.Id, first, last, reason);
            Assert.True(result.Outcome == PauseOutcome.Paused, $"Pausing \"{goal.Name}\" gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    /// <summary>A settings change at the instant given, keeping the goal's own name.</summary>
    public void ChangeSettings(F014Goal goal, SettingsSpec settings, DateTimeOffset at)
    {
        var account = Account(goal.Owner);
        Schedule(at, $"change the settings of \"{goal.Name}\"", async () =>
        {
            var result = await driver.ChangeSettingsAsync(account.ActingUser, goal.Id, new GoalSettingsInput
            {
                Target = settings.ToFields(),
                Name = goal.OwnName,
            });
            Assert.True(result.Outcome == SettingsChangeOutcome.Changed, $"Changing the settings gave {result.Outcome}: \"{result.Message}\".");
        });
    }

    // ------------------------------------------------------------ goal phrases

    private static readonly Regex StartClause = new("(?:attempt (?<n>\\d+) start(?:ed|s) on|starting) (?<d>" + D + ")", RegexOptions.CultureInvariant);

    private static readonly Regex DoneRangeClause = new(
        "(?:attempt \\d+ )?(?:was )?recorded done on each date from (?<a>" + D + ") to (?<b>" + D + ")", RegexOptions.CultureInvariant);

    private static readonly Regex DoneClause = new(
        "(?:attempt \\d+ )?(?:was )?recorded done on (?<list>" + DateList + ")", RegexOptions.CultureInvariant);

    private static readonly Regex CountClause = new(
        "with a count of (?<n>\\d+) (?<unit>\\S+) recorded on (?:each of )?(?<list>" + DateList + ")", RegexOptions.CultureInvariant);

    private static readonly Regex EndClause = new(
        "(?:was )?ended on (?<d>" + D + ") with the outcome (?<o>" + Outcomes + ")(?: and the ending note \"(?<note>[^\"]*)\")?",
        RegexOptions.CultureInvariant);

    private static readonly Regex PauseClause = new("paused from (?<a>" + D + ") to (?<b>" + D + ")", RegexOptions.CultureInvariant);

    private static readonly Regex NoOpClause = new(
        "(?:with no record|had no record) on " + DateList + "|not ended|not restarted|with one attempt",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// A goal row: "\"G\", settings, clauses" (the custom-habit goal "G"). Without "Build, yes/no" or a start date, the
    /// defaults given apply; without any start, the goal is created by a later "attempt 1 started on" step.
    /// </summary>
    public F014Goal GoalRow(string owner, string row, DateOnly? defaultStart = null, bool defaultBuildYesNo = false)
    {
        Account(owner);
        var match = Regex.Match(row.Trim(), "^\"(?<name>[^\"]+)\", (?<rest>.+)$");
        if (!match.Success)
        {
            throw new InvalidOperationException($"Cannot read the goal \"{row}\".");
        }

        var (settings, rest) = Settings(match.Groups["rest"].Value, defaultBuildYesNo);
        var goal = CustomGoal(owner, match.Groups["name"].Value, settings);
        Clauses(goal, rest, defaultStart);
        return goal;
    }

    /// <summary>
    /// The clauses of a goal phrase: its start ("starting D", "attempt 1 started on D"), restarts ("attempt 2 starts on
    /// D"), records ("recorded done on …", "with a count of N u recorded on …"), its ending and a pause. Clauses that
    /// state an absence ("with no record on …", "not ended") arrange nothing.
    /// </summary>
    public void Clauses(F014Goal goal, string text, DateOnly? defaultStart = null)
    {
        var rest = text;
        var starts = StartClause.Matches(rest).ToList();
        rest = StartClause.Replace(rest, string.Empty);
        var doneRanges = DoneRangeClause.Matches(rest).ToList();
        rest = DoneRangeClause.Replace(rest, string.Empty);
        var dones = DoneClause.Matches(rest).ToList();
        rest = DoneClause.Replace(rest, string.Empty);
        var counts = CountClause.Matches(rest).ToList();
        rest = CountClause.Replace(rest, string.Empty);
        var ends = EndClause.Matches(rest).ToList();
        rest = EndClause.Replace(rest, string.Empty);
        var pauses = PauseClause.Matches(rest).ToList();
        rest = PauseClause.Replace(rest, string.Empty);
        rest = NoOpClause.Replace(rest, string.Empty);
        RequireOnlySeparators(rest, text);

        var first = starts.Where(start => !start.Groups["n"].Success || Int(start.Groups["n"].Value) == 1).ToList();
        if (first.Count > 1)
        {
            throw new InvalidOperationException($"\"{text}\" gives more than one start.");
        }

        if (first.Count == 1)
        {
            Create(goal, Date(first[0].Groups["d"].Value));
        }
        else if (defaultStart is { } start)
        {
            Create(goal, start);
        }

        foreach (var range in doneRanges)
        {
            foreach (var date in Range(Date(range.Groups["a"].Value), Date(range.Groups["b"].Value)))
            {
                Record(goal, date, null);
            }
        }

        foreach (var date in dones.SelectMany(done => Dates(done.Groups["list"].Value)))
        {
            Record(goal, date, null);
        }

        foreach (var count in counts)
        {
            if (count.Groups["unit"].Value != goal.Settings.CountUnit)
            {
                throw new InvalidOperationException($"\"{count.Value}\" names another unit than the goal's.");
            }

            foreach (var date in Dates(count.Groups["list"].Value))
            {
                Record(goal, date, Int(count.Groups["n"].Value));
            }
        }

        foreach (var end in ends)
        {
            End(goal, Date(end.Groups["d"].Value), OutcomeOf(end.Groups["o"].Value), end.Groups["note"].Success ? end.Groups["note"].Value : null);
        }

        foreach (var restart in starts.Where(start => start.Groups["n"].Success && Int(start.Groups["n"].Value) > 1))
        {
            Restart(goal, Date(restart.Groups["d"].Value));
        }

        foreach (var pause in pauses)
        {
            Pause(goal, Date(pause.Groups["a"].Value), Date(pause.Groups["b"].Value), null);
        }
    }

    // ------------------------------------------------------------ the arrangements of the items ("as in AC-NNN")

    public static readonly string Ac014MorningYoga =
        "\"Morning yoga\", Build, yes/no, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02, recorded done on 2026-03-02 and 2026-03-06, with no record on 2026-03-04, 2026-03-09 or 2026-03-11";

    public static readonly string Ac014WeeklyYoga =
        "\"Weekly yoga\", Build, count 1 session, period-based 3 times per week (Monday-to-Sunday weeks), starting 2026-03-02, with a count of 1 session recorded on each of 2026-03-03, 2026-03-05, 2026-03-07 and 2026-03-10";

    public static readonly string Ac014Flossing =
        "\"Flossing\", Build, yes/no, commitment-based every day, starting 2026-03-02, ended on 2026-03-09 with the outcome No longer relevant";

    public static readonly DateOnly Ac032Start = new(2026, 3, 2);

    public static readonly string[] Ac032Rows =
    [
        "\"Sit-ups\", commitment-based on Monday, Wednesday and Friday, not ended, recorded done on 2026-03-02, 2026-03-04 and 2026-03-06, with no record on 2026-03-09 or 2026-03-11",
        "\"Walking\", commitment-based every day; attempt 1 recorded done on each date from 2026-03-02 to 2026-03-08, with no record on 2026-03-09, ended on 2026-03-10 with the outcome Achieved; attempt 2 starts on 2026-03-11",
        "\"Journaling\", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, with no record on 2026-03-08 or 2026-03-09, ended on 2026-03-10 with the outcome Achieved and the ending note \"Habit formed\", not restarted",
        "\"Reading\", commitment-based every day, recorded done on each date from 2026-03-02 to 2026-03-07, ended on 2026-03-08 with the outcome No longer relevant and the ending note \"Finished the book\", not restarted",
    ];

    /// <summary>AC-014's goals of `x`: all three, or the one named.</summary>
    public void Ac014Goals(string owner, string? only = null)
    {
        foreach (var row in new[] { Ac014MorningYoga, Ac014WeeklyYoga, Ac014Flossing })
        {
            if (only is null || row.StartsWith($"\"{only}\"", StringComparison.Ordinal))
            {
                GoalRow(owner, row);
            }
        }
    }

    /// <summary>AC-032's goals of `x`, all Build, yes/no and starting 2026-03-02.</summary>
    public void Ac032Goals(string owner)
    {
        foreach (var row in Ac032Rows)
        {
            GoalRow(owner, row, Ac032Start, defaultBuildYesNo: true);
        }
    }

    /// <summary>AC-024's goal "Push-ups" of `x` with its record notes, its excusal reason and its pause reason.</summary>
    public F014Goal Ac024PushUps(string owner)
    {
        var goal = GoalRow(owner, "\"Push-ups\", Build, count 20 push-ups, commitment-based on Monday, Wednesday and Friday, starting 2026-03-02");
        Record(goal, new DateOnly(2026, 3, 2), 25, "Felt stiff");
        Excuse(goal, new DateOnly(2026, 3, 4), "Doctor visit");
        Record(goal, new DateOnly(2026, 3, 6), 20);
        Pause(goal, new DateOnly(2026, 3, 9), new DateOnly(2026, 3, 13), "Travel", Instant("2026-03-08T10:00:00Z"));
        return goal;
    }

    public const string Ac025Goal = "\"Running\", Build, yes/no, commitment-based on Monday, Wednesday and Friday";

    public const string Ac025Attempt1 =
        "attempt 1 started on 2026-02-02, was recorded done on 2026-02-02, 2026-02-04, 2026-02-09, 2026-02-11 and 2026-02-13, had no record on 2026-02-06, and was ended on 2026-02-16 with the outcome Abandoned and the ending note \"Knee pain\"";

    public const string Ac025Attempt2 = "attempt 2 started on 2026-03-02 and was recorded done on 2026-03-02, 2026-03-04 and 2026-03-06";

    /// <summary>AC-025's goal "Running" of `x`: an ended attempt 1 and a current attempt 2.</summary>
    public void Ac025Running(string owner)
    {
        var goal = GoalRow(owner, Ac025Goal);
        Clauses(goal, Ac025Attempt1);
        Clauses(goal, Ac025Attempt2);
    }

    public const string Ac027Settings = "Build, duration, commitment-based every day with a target of 5 minutes";

    /// <summary>AC-027's goal "Cold shower" of `x` (custom habit, `x` not a community participant).</summary>
    public F014Goal Ac027ColdShower(string owner, string startText = "2026-03-02")
    {
        Account(owner);
        var (settings, rest) = Settings(Ac027Settings);
        RequireOnlySeparators(rest, Ac027Settings);
        var goal = CustomGoal(owner, "Cold shower", settings);
        Create(goal, Date(startText));
        return goal;
    }

    /// <summary>"5 minutes on 2026-03-02, 3 minutes on 2026-03-03, …, and no record on D or D".</summary>
    public void MinuteRecords(F014Goal goal, string text)
    {
        var rest = Regex.Replace(text, "(?:, and |, | and )?no record on " + DateList, string.Empty);
        var records = Regex.Matches(rest, "(\\d+) minutes on (" + D + ")").ToList();
        RequireOnlySeparators(Regex.Replace(rest, "(\\d+) minutes on (" + D + ")", string.Empty), text);
        foreach (var record in records)
        {
            Record(goal, Date(record.Groups[2].Value), Int(record.Groups[1].Value));
        }
    }

    public void Ac027Full(string owner)
    {
        var goal = Ac027ColdShower(owner);
        MinuteRecords(goal, "5 minutes on 2026-03-02, 3 minutes on 2026-03-03, 6 minutes on 2026-03-08 and 5 minutes on 2026-03-09, and no record on 2026-03-04 or 2026-03-10");
        Excuse(goal, new DateOnly(2026, 3, 5), null);
        Pause(goal, new DateOnly(2026, 3, 6), new DateOnly(2026, 3, 7), null);
    }

    public const string Ac033Goal = "\"Stretching\", Build, yes/no, commitment-based every day";

    public const string Ac033Attempt1 =
        "attempt 1 started on 2026-03-02, was recorded done on 2026-03-02, 2026-03-03 and 2026-03-04, and was ended on 2026-03-05 with the outcome Abandoned";

    public const string Ac033Attempt2 = "attempt 2 started on 2026-03-09 and was recorded done on 2026-03-09 and 2026-03-11";

    public void Ac033Stretching(string owner)
    {
        var goal = GoalRow(owner, Ac033Goal);
        Clauses(goal, Ac033Attempt1);
        Clauses(goal, Ac033Attempt2);
    }

    // ------------------------------------------------------------ goals named by steps

    /// <summary>A goal of an owner by its name.</summary>
    public F014Goal GoalOf(string owner, string name) =>
        context.Goals.TryGetValue((owner, name), out var goal)
            ? goal
            : throw new InvalidOperationException($"`{owner}` has no goal \"{name}\" in this item.");

    /// <summary>
    /// A goal named without its owner: the acting user's goal of that name, or else the only goal of that name in the
    /// item (an administrator or anonymous visitor naming another user's goal).
    /// </summary>
    public F014Goal GoalNamed(string? actor, string name)
    {
        if (actor is not null && context.Goals.TryGetValue((actor, name), out var own))
        {
            return own;
        }

        var named = context.Goals.Values.Where(goal => goal.Name == name).ToList();
        return named.Count == 1
            ? named[0]
            : throw new InvalidOperationException($"\"{name}\" names {named.Count} goals in this item.");
    }

    /// <summary>"the goal": the acting user's only goal.</summary>
    public F014Goal OnlyGoalOf(string owner)
    {
        var goals = context.Goals.Values.Where(goal => goal.Owner == owner).ToList();
        return goals.Count == 1
            ? goals[0]
            : throw new InvalidOperationException($"`{owner}` has {goals.Count} goals in this item, not one.");
    }
}
