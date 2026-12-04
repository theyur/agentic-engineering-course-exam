using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using HT.IntegrationTests.Goals;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Habits.HabitSamples;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// The habit suggestion store on SQL Server (slice 10 FR-001, FR-005, FR-010, FR-011, FR-017, research R-04): the copy at
/// the insert, owner scoping of sending, the waiting index, the queue's and the history's orders with equal times, the
/// sender's one value, the three decisions with their catalog habits, the name refusal's rollback, the owner's
/// suggestion states through the custom habit store, and the custom habit's delete. The database is shared, so every
/// test uses its own prefixed accounts and names and checks only its own suggestions, by inclusion and relative order.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class HabitSuggestionStoreTests(DatabaseFixture database)
{
    private static readonly DateTimeOffset Sent = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private async Task<T> WithAsync<T>(Func<IServiceProvider, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider);
    }

    private Task<T> SuggestionsAsync<T>(Func<IHabitSuggestionStore, Task<T>> call) =>
        WithAsync(services => call(services.GetRequiredService<IHabitSuggestionStore>()));

    private Task<T> CustomHabitsAsync<T>(Func<ICustomHabitStore, Task<T>> call) =>
        WithAsync(services => call(services.GetRequiredService<ICustomHabitStore>()));

    /// <summary>A registered user with this email; its stored account name is set directly when given.</summary>
    private async Task<AccountId> OwnerAsync(string email, string? name = null)
    {
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email);
        if (name is not null)
        {
            await SetNameAsync(email, name);
        }

        return user.AccountId!.Value;
    }

    private Task<int> SetNameAsync(string email, string name) =>
        Sql.ExecuteAsync(database.ConnectionString, "UPDATE [AspNetUsers] SET [Name] = @name WHERE [UserName] = @email",
            ("@name", name), ("@email", email));

    private async Task<HabitId> HabitAsync(
        AccountId owner, string name, Category category = Category.Body, Intent intent = Intent.Build, string icon = "droplet",
        string? description = null)
    {
        var outcome = await CustomHabitsAsync(s => s.CreateAsync(owner, Definition(name, category, intent, icon, description), CancellationToken.None));
        Assert.False(outcome.IsNameTaken);
        return outcome.Id!.Value;
    }

    private Task<SuggestWriteOutcome> SuggestAsync(AccountId owner, HabitId habit, DateTimeOffset at, string? message = null) =>
        SuggestionsAsync(s => s.TrySuggestAsync(owner, habit, Message(message), at, CancellationToken.None));

    private async Task<HabitSuggestionId> SentAsync(AccountId owner, HabitId habit, DateTimeOffset at, string? message = null)
    {
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, habit, at, message));
        var name = (await CustomHabitsAsync(s => s.FindAsync(owner, habit, CancellationToken.None)))!.Definition.Name.Value;
        return (await WaitingNamedAsync(name)).Id;
    }

    private Task<DecideResult> DecideAsync(HabitSuggestionId id, SuggestionDecisionCommand command, DateTimeOffset at) =>
        SuggestionsAsync(s => s.TryDecideAsync(id, command, at, CancellationToken.None));

    private async Task<HabitSuggestionRecord> WaitingNamedAsync(string name) =>
        Assert.Single(await SuggestionsAsync(s => s.ListWaitingAsync(CancellationToken.None)), r => r.Name == name);

    private async Task<IReadOnlyList<HabitSuggestionRecord>> WaitingWithPrefixAsync(string prefix) =>
        (await SuggestionsAsync(s => s.ListWaitingAsync(CancellationToken.None)))
            .Where(r => r.Name.StartsWith(prefix, StringComparison.Ordinal)).ToList();

    private async Task<IReadOnlyList<HabitSuggestionRecord>> DecidedWithPrefixAsync(string prefix) =>
        (await SuggestionsAsync(s => s.ListDecidedAsync(CancellationToken.None)))
            .Where(r => r.Name.StartsWith(prefix, StringComparison.Ordinal)).ToList();

    private Task<object?> CountAsync(string sql, params (string Name, object Value)[] parameters) =>
        Sql.ScalarAsync(database.ConnectionString, sql, parameters);

    private static SuggestionMessage? Message(string? text)
    {
        Assert.True(SuggestionMessage.TryCreate(text, out var message, out _));
        return message;
    }

    private static RejectReason? Reason(string? text)
    {
        Assert.True(RejectReason.TryCreate(text, out var reason, out _));
        return reason;
    }

    private static SuggestionDecisionCommand Publish(string name) => SuggestionDecisionCommand.Publish(Definition(name), SuggestedStartingGoals.None);

    [Fact]
    public async Task A_suggestion_copies_the_five_fields_as_they_are_at_the_insert_with_the_message_and_the_time_sent()
    {
        var owner = await OwnerAsync("it-sg-copy@example.com");
        var habit = await HabitAsync(owner, "It-Sg Copy", Category.Body, Intent.Reduce, "droplet", "Cold water at the end.");
        var quiet = await HabitAsync(owner, "It-Sg Copy quiet");

        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, habit, Sent, "  Many of my friends try this.  "));
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, quiet, Sent.AddMinutes(1)));

        // An edit after sending changes the custom habit only.
        Assert.Equal(UpdateCustomHabitOutcome.Saved, await CustomHabitsAsync(s =>
            s.UpdateAsync(owner, habit, Definition("It-Sg Copy edited", Category.Mind, Intent.Build, "book-open"), CancellationToken.None)));

        var sent = await WaitingNamedAsync("It-Sg Copy");
        Assert.Equal(
            ("It-Sg Copy", "Cold water at the end.", Category.Body, Intent.Reduce, "droplet", "Many of my friends try this.", Sent),
            (sent.Name, sent.Description, sent.Category, sent.Intent, sent.Icon, sent.Message, sent.SentAt));
        Assert.Equal((HabitSuggestionState.Waiting, (DateTimeOffset?)null, (string?)null, (string?)null), (sent.State, sent.DecidedAt, sent.Reason, sent.Sender));
        Assert.Null((await WaitingNamedAsync("It-Sg Copy quiet")).Message);
        Assert.Empty(await WaitingWithPrefixAsync("It-Sg Copy edited"));

        var found = await SuggestionsAsync(s => s.FindWaitingAsync(sent.Id, CancellationToken.None));
        Assert.NotNull(found);
        Assert.Equal(("It-Sg Copy", "Cold water at the end.", "Many of my friends try this.", "it-sg-copy@example.com"),
            (found.Name, found.Description, found.Message, found.Sender));
    }

    [Fact]
    public async Task Another_owners_habit_a_catalog_habit_and_no_habit_give_not_found_and_a_second_while_one_waits_gives_already_waiting()
    {
        var owner = await OwnerAsync("it-sg-scope-a@example.com");
        var other = await OwnerAsync("it-sg-scope-b@example.com");
        var habit = await HabitAsync(owner, "It-Sg Scope");
        var catalog = (await WithAsync(services => services.GetRequiredService<ICatalogHabitStore>()
            .CreateAsync(Definition("It-Sg Scope catalog"), SuggestedStartingGoals.None, CancellationToken.None))).Id!.Value;

        Assert.Equal(SuggestWriteOutcome.NotFound, await SuggestAsync(other, habit, Sent));
        Assert.Equal(SuggestWriteOutcome.NotFound, await SuggestAsync(owner, catalog, Sent));
        Assert.Equal(SuggestWriteOutcome.NotFound, await SuggestAsync(owner, new HabitId(Guid.NewGuid()), Sent));
        Assert.Empty(await WaitingWithPrefixAsync("It-Sg Scope"));

        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, habit, Sent));
        Assert.Equal(SuggestWriteOutcome.AlreadyWaiting, await SuggestAsync(owner, habit, Sent.AddHours(1), "Again."));
        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [CustomHabitId] = @id", ("@id", habit.Value)));
        Assert.Null((await WaitingNamedAsync("It-Sg Scope")).Message);
    }

    [Fact]
    public async Task The_queue_is_oldest_first_and_then_in_the_order_stored()
    {
        var owner = await OwnerAsync("it-sg-queue@example.com");
        var p = await HabitAsync(owner, "It-Sg Queue P");
        var q = await HabitAsync(owner, "It-Sg Queue Q");
        var r = await HabitAsync(owner, "It-Sg Queue R");
        var s = await HabitAsync(owner, "It-Sg Queue S");
        var early = await HabitAsync(owner, "It-Sg Queue early");

        // P and Q share a time, written P first; R and S share a later time, written S first; the earliest is written last.
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, p, Sent.AddHours(1)));
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, q, Sent.AddHours(1)));
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, s, Sent.AddHours(2)));
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, r, Sent.AddHours(2)));
        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, early, Sent));

        Assert.Equal(
            new[] { "It-Sg Queue early", "It-Sg Queue P", "It-Sg Queue Q", "It-Sg Queue S", "It-Sg Queue R" },
            (await WaitingWithPrefixAsync("It-Sg Queue ")).Select(x => x.Name));
        Assert.All(await WaitingWithPrefixAsync("It-Sg Queue "), x => Assert.Null(x.Sender));
    }

    [Fact]
    public async Task The_waiting_suggestion_gives_the_senders_current_name_or_else_the_email()
    {
        var named = await OwnerAsync("it-sg-sender-named@example.com", "It-Sg Hana");
        var unnamed = await OwnerAsync("it-sg-sender-unnamed@example.com");
        var empty = await OwnerAsync("it-sg-sender-empty@example.com", "");

        var fromNamed = await SentAsync(named, await HabitAsync(named, "It-Sg Sender named"), Sent);
        var fromUnnamed = await SentAsync(unnamed, await HabitAsync(unnamed, "It-Sg Sender unnamed"), Sent);
        var fromEmpty = await SentAsync(empty, await HabitAsync(empty, "It-Sg Sender empty"), Sent);

        Assert.Equal("It-Sg Hana", (await SuggestionsAsync(x => x.FindWaitingAsync(fromNamed, CancellationToken.None)))?.Sender);
        Assert.Equal("it-sg-sender-unnamed@example.com", (await SuggestionsAsync(x => x.FindWaitingAsync(fromUnnamed, CancellationToken.None)))?.Sender);
        Assert.Equal("it-sg-sender-empty@example.com", (await SuggestionsAsync(x => x.FindWaitingAsync(fromEmpty, CancellationToken.None)))?.Sender);

        // A rename after sending shows the current name (AC-016), also in the history.
        await SetNameAsync("it-sg-sender-named@example.com", "It-Sg Hana Renamed");
        Assert.Equal("It-Sg Hana Renamed", (await SuggestionsAsync(x => x.FindWaitingAsync(fromNamed, CancellationToken.None)))?.Sender);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(fromNamed, SuggestionDecisionCommand.Reject(null), Sent.AddDays(1))).Outcome);
        Assert.Equal("It-Sg Hana Renamed", Assert.Single(await DecidedWithPrefixAsync("It-Sg Sender named")).Sender);

        Assert.Null(await SuggestionsAsync(x => x.FindWaitingAsync(fromNamed, CancellationToken.None)));
        Assert.Null(await SuggestionsAsync(x => x.FindWaitingAsync(new HabitSuggestionId(Guid.NewGuid()), CancellationToken.None)));
    }

    [Fact]
    public async Task The_three_decisions_store_their_state_dates_and_reason_and_insert_the_catalog_habit_in_its_state()
    {
        var owner = await OwnerAsync("it-sg-decide@example.com");
        var published = await SentAsync(owner, await HabitAsync(owner, "It-Sg Decide published", Category.Body, Intent.Build, "droplet", "Copied."), Sent, "Please.");
        var drafted = await SentAsync(owner, await HabitAsync(owner, "It-Sg Decide drafted"), Sent.AddMinutes(1));
        var rejected = await SentAsync(owner, await HabitAsync(owner, "It-Sg Decide rejected"), Sent.AddMinutes(2));

        // Five suggested starting goals of different kinds, the third marked for the card (AC-035).
        var goals = HabitSamples.Goals(2,
            YesNo(3, SchedulePeriod.Week),
            Count(10, "pages", 1, SchedulePeriod.Day),
            Duration(20, DurationUnit.Minutes, DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday),
            new SuggestedStartingGoalFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                Days = Weekdays.ToHashSet(),
            },
            new SuggestedStartingGoalFields
            {
                BuildOrReduce = BuildOrReduce.Reduce, Measurement = Measurement.Count, Amount = 2, CountUnit = "coffees",
                ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
            });

        var publishedAt = new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
        var draftedAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var rejectedAt = new DateTimeOffset(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);
        var first = await DecideAsync(published,
            SuggestionDecisionCommand.Publish(Definition("It-Sg Decide catalog published", Category.Health, Intent.Build, "brain"), goals), publishedAt);
        var second = await DecideAsync(drafted,
            SuggestionDecisionCommand.SaveAsDraft(Definition("It-Sg Decide catalog drafted"), SuggestedStartingGoals.None), draftedAt);
        var third = await DecideAsync(rejected, SuggestionDecisionCommand.Reject(Reason("  Too close to Swimming.  ")), rejectedAt);

        Assert.Equal(DecideOutcome.Decided, first.Outcome);
        Assert.Equal(DecideOutcome.Decided, second.Outcome);
        Assert.Equal(new DecideResult(DecideOutcome.Decided, null), third);

        await using (var scope = database.CreateScope())
        {
            var catalog = scope.ServiceProvider.GetRequiredService<ICatalogHabitStore>();
            var publishedHabit = await catalog.FindAsync(first.CatalogHabit!.Value, CancellationToken.None);
            Assert.NotNull(publishedHabit);
            Assert.Equal((CatalogHabitState.Published, "It-Sg Decide catalog published", Category.Health, "brain"),
                (publishedHabit.State, publishedHabit.Definition.Name.Value, publishedHabit.Definition.Category, publishedHabit.Definition.Icon.Name));
            var items = publishedHabit.SuggestedStartingGoals.Items;
            Assert.Equal(2, publishedHabit.SuggestedStartingGoals.MarkedIndex);
            Assert.Equal(
                new[]
                {
                    (Measurement.YesNo, ScheduleKind.Times, (int?)null),
                    (Measurement.Count, ScheduleKind.Times, (int?)10),
                    (Measurement.Duration, ScheduleKind.FixedDays, (int?)20),
                    (Measurement.YesNo, ScheduleKind.FixedDays, (int?)null),
                    (Measurement.Count, ScheduleKind.Times, (int?)2),
                },
                items.Select(g => (g.Measurement, g.Schedule.Kind, g.Amount)));
            Assert.Equal(BuildOrReduce.Reduce, items[4].BuildOrReduce);

            var draftHabit = await catalog.FindAsync(second.CatalogHabit!.Value, CancellationToken.None);
            Assert.NotNull(draftHabit);
            Assert.Equal((CatalogHabitState.Draft, "It-Sg Decide catalog drafted", 0),
                (draftHabit.State, draftHabit.Definition.Name.Value, draftHabit.SuggestedStartingGoals.Items.Count));
        }

        // Rejected creates no catalog habit; none is named after a suggestion.
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] LIKE N'IT-SG DECIDE REJECTED%'"));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] = N'IT-SG DECIDE PUBLISHED'"));

        // The history keeps the copied fields, with the state, the dates and the reason; none waits any more.
        var history = await DecidedWithPrefixAsync("It-Sg Decide ");
        Assert.Equal(
            new[]
            {
                ("It-Sg Decide rejected", HabitSuggestionState.Rejected, (DateTimeOffset?)rejectedAt, (string?)"Too close to Swimming."),
                ("It-Sg Decide drafted", HabitSuggestionState.SavedAsDraft, (DateTimeOffset?)draftedAt, (string?)null),
                ("It-Sg Decide published", HabitSuggestionState.Published, (DateTimeOffset?)publishedAt, (string?)null),
            },
            history.Select(h => (h.Name, h.State, h.DecidedAt, h.Reason)));
        var publishedRecord = history[2];
        Assert.Equal(("Copied.", "Please.", Sent, "it-sg-decide@example.com"),
            (publishedRecord.Description, publishedRecord.Message, publishedRecord.SentAt, publishedRecord.Sender));
        Assert.Empty(await WaitingWithPrefixAsync("It-Sg Decide "));
    }

    [Fact]
    public async Task The_history_is_latest_decision_first_and_then_the_later_decision_first()
    {
        var owner = await OwnerAsync("it-sg-history@example.com");
        var a = await SentAsync(owner, await HabitAsync(owner, "It-Sg History A"), Sent);
        var b = await SentAsync(owner, await HabitAsync(owner, "It-Sg History B"), Sent);
        var c = await SentAsync(owner, await HabitAsync(owner, "It-Sg History C"), Sent);
        var d = await SentAsync(owner, await HabitAsync(owner, "It-Sg History D"), Sent);

        var day2 = new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
        var day3 = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(a, SuggestionDecisionCommand.Reject(null), day2)).Outcome);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(b, SuggestionDecisionCommand.Reject(null), day3)).Outcome);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(c, SuggestionDecisionCommand.Reject(null), day3)).Outcome);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(d, SuggestionDecisionCommand.Reject(null), day2.AddDays(-1))).Outcome);

        Assert.Equal(
            new[] { "It-Sg History C", "It-Sg History B", "It-Sg History A", "It-Sg History D" },
            (await DecidedWithPrefixAsync("It-Sg History ")).Select(h => h.Name));
    }

    [Fact]
    public async Task A_taken_catalog_name_key_gives_name_taken_rolls_back_and_the_suggestion_stays_waiting()
    {
        var owner = await OwnerAsync("it-sg-taken@example.com");
        await WithAsync(services => services.GetRequiredService<ICatalogHabitStore>()
            .CreateAsync(Definition("It-Sg Taken"), SuggestedStartingGoals.None, CancellationToken.None));
        var id = await SentAsync(owner, await HabitAsync(owner, "It-Sg Taken suggestion"), Sent);

        var goals = HabitSamples.Goals(0, YesNo(3, SchedulePeriod.Week));
        Assert.Equal(new DecideResult(DecideOutcome.NameTaken, null),
            await DecideAsync(id, SuggestionDecisionCommand.Publish(Definition("it-sg TAKEN"), goals), Sent.AddDays(1)));
        Assert.Equal(new DecideResult(DecideOutcome.NameTaken, null),
            await DecideAsync(id, SuggestionDecisionCommand.SaveAsDraft(Definition("IT-SG Taken"), goals), Sent.AddDays(1)));

        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] = N'IT-SG TAKEN'"));
        var stillWaiting = await SuggestionsAsync(s => s.FindWaitingAsync(id, CancellationToken.None));
        Assert.NotNull(stillWaiting);
        Assert.Equal((HabitSuggestionState.Waiting, (DateTimeOffset?)null), (stillWaiting.State, stillWaiting.DecidedAt));
        Assert.Equal(1, await CountAsync(
            "SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Id] = @id AND [State] = 'Waiting' AND [DecidedAt] IS NULL AND [DecidedOrder] IS NULL",
            ("@id", id.Value)));

        var decided = await DecideAsync(id, Publish("It-Sg Taken free"), Sent.AddDays(2));
        Assert.Equal(DecideOutcome.Decided, decided.Outcome);
        Assert.NotNull(decided.CatalogHabit);
    }

    [Fact]
    public async Task Deciding_a_decided_or_unknown_suggestion_gives_not_waiting_and_writes_nothing()
    {
        var owner = await OwnerAsync("it-sg-notwaiting@example.com");
        var id = await SentAsync(owner, await HabitAsync(owner, "It-Sg NotWaiting"), Sent);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(id, SuggestionDecisionCommand.Reject(Reason("No.")), Sent.AddDays(1))).Outcome);

        Assert.Equal(new DecideResult(DecideOutcome.NotWaiting, null), await DecideAsync(id, Publish("It-Sg NotWaiting late"), Sent.AddDays(2)));
        Assert.Equal(new DecideResult(DecideOutcome.NotWaiting, null),
            await DecideAsync(new HabitSuggestionId(Guid.NewGuid()), Publish("It-Sg NotWaiting unknown"), Sent.AddDays(2)));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [CatalogHabits] WHERE [NameKey] LIKE N'IT-SG NOTWAITING%'"));

        var record = Assert.Single(await DecidedWithPrefixAsync("It-Sg NotWaiting"));
        Assert.Equal((HabitSuggestionState.Rejected, (DateTimeOffset?)Sent.AddDays(1), (string?)"No."), (record.State, record.DecidedAt, record.Reason));
    }

    [Fact]
    public async Task The_owners_custom_habit_reads_give_the_four_states_and_none()
    {
        var owner = await OwnerAsync("it-sg-states@example.com");
        var other = await OwnerAsync("it-sg-states-other@example.com");
        var none = await HabitAsync(owner, "It-Sg States none");
        var waiting = await HabitAsync(owner, "It-Sg States waiting");
        var published = await HabitAsync(owner, "It-Sg States published");
        var drafted = await HabitAsync(owner, "It-Sg States drafted");
        var rejected = await HabitAsync(owner, "It-Sg States rejected");
        var again = await HabitAsync(owner, "It-Sg States again");

        await SentAsync(owner, waiting, Sent);
        await DecideAsync(await SentAsync(owner, published, Sent), Publish("It-Sg States catalog published"), Sent.AddDays(1));
        await DecideAsync(await SentAsync(owner, drafted, Sent),
            SuggestionDecisionCommand.SaveAsDraft(Definition("It-Sg States catalog drafted"), SuggestedStartingGoals.None), Sent.AddDays(1));
        await DecideAsync(await SentAsync(owner, rejected, Sent), SuggestionDecisionCommand.Reject(Reason("Too close to Swimming.")), Sent.AddDays(1));

        // A later decision wins over an earlier one of the same habit.
        await DecideAsync(await SentAsync(owner, again, Sent), SuggestionDecisionCommand.Reject(Reason("Not yet.")), Sent.AddDays(1));
        await DecideAsync(await SentAsync(owner, again, Sent.AddDays(2)), Publish("It-Sg States catalog again"), Sent.AddDays(3));

        var expected = new Dictionary<HabitId, HabitSuggestionStatus?>
        {
            [none] = null,
            [waiting] = new(HabitSuggestionStatusKind.Suggested, null),
            [published] = new(HabitSuggestionStatusKind.PublishedInCatalog, null),
            [drafted] = new(HabitSuggestionStatusKind.Accepted, null),
            [rejected] = new(HabitSuggestionStatusKind.NotAccepted, "Too close to Swimming."),
            [again] = new(HabitSuggestionStatusKind.PublishedInCatalog, null),
        };

        var listed = await CustomHabitsAsync(s => s.ListAsync(owner, CancellationToken.None));
        Assert.Equal(expected.Count, listed.Count);
        Assert.All(listed, h => Assert.Equal(expected[h.Id], h.Suggestion));
        foreach (var (id, status) in expected)
        {
            var found = await CustomHabitsAsync(s => s.FindAsync(owner, id, CancellationToken.None));
            Assert.NotNull(found);
            Assert.Equal(status, found.Suggestion);
            Assert.Null(await CustomHabitsAsync(s => s.FindAsync(other, id, CancellationToken.None)));
        }

        Assert.Empty(await CustomHabitsAsync(s => s.ListAsync(other, CancellationToken.None)));
    }

    [Fact]
    public async Task Deleting_a_habit_removes_its_waiting_suggestion_and_keeps_its_decided_ones_in_the_history()
    {
        var owner = await OwnerAsync("it-sg-delete@example.com");
        var waitingHabit = await HabitAsync(owner, "It-Sg Delete waiting");
        var decidedHabit = await HabitAsync(owner, "It-Sg Delete decided", Category.Mind, Intent.Reduce, "book-open", "Kept copy.");

        var waiting = await SentAsync(owner, waitingHabit, Sent);
        var decided = await SentAsync(owner, decidedHabit, Sent, "First.");
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(decided, SuggestionDecisionCommand.Reject(Reason("Not a fit.")), Sent.AddDays(1))).Outcome);
        var again = await SentAsync(owner, decidedHabit, Sent.AddDays(2), "Second.");

        Assert.Equal(DeleteCustomHabitOutcome.Deleted, await CustomHabitsAsync(s => s.DeleteAsync(owner, waitingHabit, CancellationToken.None)));
        Assert.Equal(DeleteCustomHabitOutcome.Deleted, await CustomHabitsAsync(s => s.DeleteAsync(owner, decidedHabit, CancellationToken.None)));

        // The waiting rows are gone, from both lists; the decided one stays with its copied fields and no habit.
        Assert.Null(await SuggestionsAsync(s => s.FindWaitingAsync(waiting, CancellationToken.None)));
        Assert.Null(await SuggestionsAsync(s => s.FindWaitingAsync(again, CancellationToken.None)));
        Assert.Empty(await WaitingWithPrefixAsync("It-Sg Delete "));
        Assert.Equal(0, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Id] IN (@a, @b)", ("@a", waiting.Value), ("@b", again.Value)));

        var kept = Assert.Single(await DecidedWithPrefixAsync("It-Sg Delete "));
        Assert.Equal(
            (decided, "It-Sg Delete decided", "Kept copy.", Category.Mind, Intent.Reduce, "book-open", "First.", "Not a fit."),
            (kept.Id, kept.Name, kept.Description, kept.Category, kept.Intent, kept.Icon, kept.Message, kept.Reason));
        Assert.Equal(1, await CountAsync("SELECT COUNT(*) FROM [HabitSuggestions] WHERE [Id] = @id AND [CustomHabitId] IS NULL", ("@id", decided.Value)));
        Assert.Null(await Sql.ScalarAsync(database.ConnectionString, "SELECT [Name] FROM [CustomHabits] WHERE [Id] = @id", ("@id", decidedHabit.Value)));
    }

    [Fact]
    public async Task A_delete_refused_by_goals_leaves_its_suggestions_unchanged()
    {
        var owner = await OwnerAsync("it-sg-used@example.com");
        var habit = await HabitAsync(owner, "It-Sg Used");
        var decided = await SentAsync(owner, habit, Sent);
        Assert.Equal(DecideOutcome.Decided, (await DecideAsync(decided, SuggestionDecisionCommand.Reject(null), Sent.AddDays(1))).Outcome);
        var waiting = await SentAsync(owner, habit, Sent.AddDays(2));
        await using (var scope = database.CreateScope())
        {
            var goal = new NewGoal(new GoalHabit(habit, HabitKind.Custom), new DateOnly(2026, 12, 1), null, GoalSamples.YesNoOn(DayOfWeek.Monday));
            var created = await scope.ServiceProvider.GetRequiredService<IGoalStore>()
                .CreateAsync(owner, goal, NamedTimeZone.Utc, NamedTimeZone.Utc, CancellationToken.None);
            Assert.Equal(GoalWriteOutcomeKind.Created, created.Kind);
        }

        var before = await Sql.QueryAsync(database.ConnectionString,
            "SELECT [Id], [CustomHabitId], [State] FROM [HabitSuggestions] WHERE [OwnerId] = @owner ORDER BY [SentOrder]", ("@owner", owner.Value));
        Assert.Equal(DeleteCustomHabitOutcome.UsedByGoals, await CustomHabitsAsync(s => s.DeleteAsync(owner, habit, CancellationToken.None)));
        var after = await Sql.QueryAsync(database.ConnectionString,
            "SELECT [Id], [CustomHabitId], [State] FROM [HabitSuggestions] WHERE [OwnerId] = @owner ORDER BY [SentOrder]", ("@owner", owner.Value));

        Assert.Equal(2, after.Count);
        Assert.Equal(before.Select(Line), after.Select(Line));
        Assert.All(after, row => Assert.Equal(habit.Value, row["CustomHabitId"]));
        Assert.NotNull(await SuggestionsAsync(s => s.FindWaitingAsync(waiting, CancellationToken.None)));
        Assert.Equal(HabitSuggestionStatusKind.Suggested, (await CustomHabitsAsync(s => s.FindAsync(owner, habit, CancellationToken.None)))?.Suggestion?.Kind);

        static string Line(IReadOnlyDictionary<string, object?> row) => $"{row["Id"]} {row["CustomHabitId"]} {row["State"]}";
    }

    [Fact]
    public async Task A_habit_whose_suggestion_was_decided_can_be_suggested_again()
    {
        var owner = await OwnerAsync("it-sg-again@example.com");
        var habit = await HabitAsync(owner, "It-Sg Again");
        var first = await SentAsync(owner, habit, Sent);
        Assert.Equal(DecideOutcome.Decided,
            (await DecideAsync(first, SuggestionDecisionCommand.SaveAsDraft(Definition("It-Sg Again catalog"), SuggestedStartingGoals.None), Sent.AddDays(1))).Outcome);
        Assert.Equal(HabitSuggestionStatusKind.Accepted, (await CustomHabitsAsync(s => s.FindAsync(owner, habit, CancellationToken.None)))?.Suggestion?.Kind);

        Assert.Equal(SuggestWriteOutcome.Sent, await SuggestAsync(owner, habit, Sent.AddDays(2), "Edited since."));
        Assert.Equal("Edited since.", (await WaitingNamedAsync("It-Sg Again")).Message);
        Assert.Equal(HabitSuggestionStatusKind.Suggested, (await CustomHabitsAsync(s => s.FindAsync(owner, habit, CancellationToken.None)))?.Suggestion?.Kind);
    }
}
