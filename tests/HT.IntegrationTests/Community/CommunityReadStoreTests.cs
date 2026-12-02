using System.Diagnostics;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.IntegrationTests.Accounts;
using HT.IntegrationTests.Habits;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using static HT.IntegrationTests.Goals.GoalSamples;

namespace HT.IntegrationTests.Community;

/// <summary>
/// The consent-scoped read on SQL Server (slice 9 research R-04, R-10, FR-013, FR-017, ADR 0030):
/// <see cref="ICommunityStore.ReadParticipantsAsync"/> loads only accounts that take part and are registered users, only
/// their goals on catalog habits, records dated on or after the first record date, and nothing private: the goals have
/// no own name, the endings no note, the excusals and pauses no reason. <see cref="ICommunityStore.ReadParticipantAsync"/>
/// gives the owner's own facts, and null while the owner does not take part. One read is exactly three statements,
/// counted from EF Core's diagnostic listener in the test's own async flow, with no change to the composition. Shared
/// database: emails start with "it-cr-", names with "Cr-" and a fresh suffix; the tests check by inclusion and exclusion
/// of their own accounts. Goals with past dates are written as rows, as a goal of earlier weeks would have been.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class CommunityReadStoreTests(DatabaseFixture database)
{
    private const string GoalNamePrivate = "Cr secret goal name";
    private const string EndingNotePrivate = "Cr secret ending note";
    private const string NotePrivate = "Cr secret note";
    private const string ExcusalReasonPrivate = "Cr secret excusal reason";
    private const string PauseReasonPrivate = "Cr secret pause reason";

    private static readonly DateOnly RecordsFrom = new(2026, 10, 23);
    private static readonly DateOnly Start = new(2026, 10, 12);
    private static readonly DateOnly EndingDate = new(2026, 11, 8);
    private static readonly DateOnly SecondStart = new(2026, 11, 10);
    private static readonly DateOnly BeforeRecordsFrom = new(2026, 10, 20);
    private static readonly DateOnly[] RecordDates = [new(2026, 10, 25), new(2026, 11, 3), new(2026, 11, 12)];
    private static readonly DateOnly ExcusalDate = new(2026, 11, 4);
    private static readonly DateOnly PauseFirst = new(2026, 11, 14);
    private static readonly DateOnly PauseLast = new(2026, 11, 16);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static PublicDisplayName NameOf(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out _));
        return name;
    }

    private async Task<T> WithStoreAsync<T>(Func<ICommunityStore, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<ICommunityStore>());
    }

    private async Task<AccountId> RegisteredAsync(string name, string suffix) =>
        (await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, $"it-cr-{name}-{suffix}@example.com"))
        .AccountId!.Value;

    private async Task<AccountId> AdministratorAsync(string name, string suffix)
    {
        var email = $"it-cr-{name}-{suffix}@example.com";
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        Assert.True(Email.TryParse(email, out var parsed));
        await using var scope = database.CreateScope();
        var created = await scope.ServiceProvider.GetRequiredService<IAccountStore>()
            .CreateAsync(parsed, Role.Administrator, HabitAccounts.Password, TestProfiles.Utc, None);
        return created.Account!.Id;
    }

    private async Task TakePartAsync(AccountId owner, PublicDisplayName name) =>
        Assert.Equal(ParticipationWriteOutcome.Saved, await WithStoreAsync(s => s.TrySaveParticipationAsync(owner, true, name, None)));

    /// <summary>
    /// A daily yes/no goal in UTC as rows: attempt 1 from <see cref="Start"/>, ended on <see cref="EndingDate"/> with a
    /// note, and attempt 2 from <see cref="SecondStart"/>, each with one version; the goal's own name; "Yes" records on
    /// <see cref="BeforeRecordsFrom"/> and <see cref="RecordDates"/>, with a note on each record date; an excusal and a
    /// pause with reasons.
    /// </summary>
    private async Task<GoalId> GoalAsync(AccountId owner, HabitId habit, HabitKind kind)
    {
        var goal = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [Goals] ([Id], [OwnerId], [CatalogHabitId], [CustomHabitId], [StartDate], [Name])
            VALUES (@id, @owner, @catalog, @custom, @start, @name);
            INSERT INTO [GoalAttempts] ([GoalId], [Number], [StartDate], [EndingDate], [Outcome], [EndingNote])
            VALUES (@id, 1, @start, @ending, 'Abandoned', @endingNote),
                   (@id, 2, @second, NULL, NULL, NULL);
            INSERT INTO [GoalSettingsVersions] ([GoalId], [AttemptNumber], [AppliesFrom], [BuildOrReduce], [Measurement], [Amount],
                [CountUnit], [DurationUnit], [ScheduleKind], [Days], [Times], [Period], [TimeZone])
            VALUES (@id, 1, @start, 'Build', 'YesNo', NULL, NULL, NULL, 'FixedDays', 127, NULL, NULL, N'UTC'),
                   (@id, 2, @second, 'Build', 'YesNo', NULL, NULL, NULL, 'FixedDays', 127, NULL, NULL, N'UTC');
            INSERT INTO [GoalRecords] ([Id], [GoalId], [Date], [Answer], [Amount])
            VALUES (NEWID(), @id, @before, 1, NULL), (NEWID(), @id, @r1, 1, NULL), (NEWID(), @id, @r2, 1, NULL), (NEWID(), @id, @r3, 1, NULL);
            INSERT INTO [GoalNotes] ([GoalId], [EntryDate], [Text]) VALUES (@id, @r1, @note), (@id, @r2, @note), (@id, @r3, @note);
            INSERT INTO [GoalExcusals] ([GoalId], [Date], [Reason]) VALUES (@id, @excusal, @excusalReason);
            INSERT INTO [GoalPauses] ([Id], [GoalId], [FirstDay], [LastDay], [Reason]) VALUES (NEWID(), @id, @pauseFirst, @pauseLast, @pauseReason);
            """,
            ("@id", goal), ("@owner", owner.Value),
            ("@catalog", kind == HabitKind.Catalog ? habit.Value : DBNull.Value),
            ("@custom", kind == HabitKind.Custom ? habit.Value : DBNull.Value),
            ("@start", Start), ("@name", GoalNamePrivate), ("@ending", EndingDate), ("@endingNote", EndingNotePrivate),
            ("@second", SecondStart), ("@before", BeforeRecordsFrom),
            ("@r1", RecordDates[0]), ("@r2", RecordDates[1]), ("@r3", RecordDates[2]), ("@note", NotePrivate),
            ("@excusal", ExcusalDate), ("@excusalReason", ExcusalReasonPrivate),
            ("@pauseFirst", PauseFirst), ("@pauseLast", PauseLast), ("@pauseReason", PauseReasonPrivate));
        return new GoalId(goal);
    }

    [Fact]
    public async Task ReadParticipantsAsync_loads_only_participants_their_catalog_habit_goals_and_nothing_private()
    {
        var suffix = Suffix();
        var catalog = await CatalogHabitAsync(database.Services, $"It-Cr Reading {suffix}");

        var participant = await RegisteredAsync("participant", suffix);
        var participantName = NameOf($"Cr-{suffix} Anna K.");
        await TakePartAsync(participant, participantName);
        var participantGoal = await GoalAsync(participant, catalog, HabitKind.Catalog);

        var nonParticipant = await RegisteredAsync("non-participant", suffix);
        await GoalAsync(nonParticipant, catalog, HabitKind.Catalog);

        var administrator = await AdministratorAsync("administrator", suffix);
        var administratorName = NameOf($"Cr-{suffix} Admin");
        await Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [AspNetUsers] SET [TakesPartInCommunity] = 1, [PublicDisplayName] = @name, [PublicDisplayNameKey] = @key WHERE [Id] = @id",
            ("@name", administratorName.Value), ("@key", administratorName.Key), ("@id", administrator.Value));
        await GoalAsync(administrator, catalog, HabitKind.Catalog);

        var former = await RegisteredAsync("former", suffix);
        var formerName = NameOf($"Cr-{suffix} Former");
        await TakePartAsync(former, formerName);
        Assert.Equal(ParticipationWriteOutcome.Saved, await WithStoreAsync(s => s.TrySaveParticipationAsync(former, false, null, None)));
        await GoalAsync(former, catalog, HabitKind.Catalog);

        var withCustom = await RegisteredAsync("with-custom", suffix);
        var withCustomName = NameOf($"Cr-{suffix} Bohdan");
        await TakePartAsync(withCustom, withCustomName);
        var custom = await CustomHabitAsync(database.Services, withCustom, $"It-Cr Secret custom habit {suffix}");
        await GoalAsync(withCustom, custom, HabitKind.Custom);
        var withCustomCatalogGoal = await GoalAsync(withCustom, catalog, HabitKind.Catalog);

        var facts = await WithStoreAsync(s => s.ReadParticipantsAsync(RecordsFrom, None));

        AccountId[] seeded = [participant, nonParticipant, administrator, former, withCustom];
        var ours = facts.Where(f => f.Goals.Any(g => seeded.Contains(g.Goal.Owner))).ToList();
        Assert.Equal(
            new[] { participantName.Value, withCustomName.Value }.Order(StringComparer.Ordinal),
            ours.Select(f => f.Name.Value).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(facts, f => f.Name == administratorName || f.Name == formerName);
        Assert.DoesNotContain(facts.SelectMany(f => f.Goals), g => g.Goal.Owner == nonParticipant);

        var participantFacts = Assert.Single(ours, f => f.Name == participantName);
        var goal = Assert.Single(participantFacts.Goals);
        AssertFactsOf(goal, participantGoal, participant, catalog);

        var withCustomFacts = Assert.Single(ours, f => f.Name == withCustomName);
        var catalogOnly = Assert.Single(withCustomFacts.Goals);
        AssertFactsOf(catalogOnly, withCustomCatalogGoal, withCustom, catalog);

        // The owner's own read gives the same facts, and null while the owner does not take part.
        var own = await WithStoreAsync(s => s.ReadParticipantAsync(participant, RecordsFrom, None));
        Assert.NotNull(own);
        Assert.Equal(participantName, own.Name);
        AssertFactsOf(Assert.Single(own.Goals), participantGoal, participant, catalog);
        Assert.Null(await WithStoreAsync(s => s.ReadParticipantAsync(nonParticipant, RecordsFrom, None)));
        Assert.Null(await WithStoreAsync(s => s.ReadParticipantAsync(administrator, RecordsFrom, None)));
        Assert.Null(await WithStoreAsync(s => s.ReadParticipantAsync(former, RecordsFrom, None)));
        Assert.Null(await WithStoreAsync(s => s.ReadParticipantAsync(new AccountId(Guid.NewGuid()), RecordsFrom, None)));

        Assert.Equal(ParticipationWriteOutcome.Saved, await WithStoreAsync(s => s.TrySaveParticipationAsync(participant, false, null, None)));
        Assert.Null(await WithStoreAsync(s => s.ReadParticipantAsync(participant, RecordsFrom, None)));
        Assert.DoesNotContain(await WithStoreAsync(s => s.ReadParticipantsAsync(RecordsFrom, None)), f => f.Name == participantName);
    }

    [Fact]
    public async Task One_ReadParticipantsAsync_is_exactly_three_statements_with_1_participant_and_with_12()
    {
        var suffix = Suffix();
        var catalog = await CatalogHabitAsync(database.Services, $"It-Cr Walking {suffix}");
        var names = new List<PublicDisplayName>();
        for (var i = 1; i <= 12; i++)
        {
            var owner = await RegisteredAsync($"count-{i}", suffix);
            var name = NameOf($"Cr-{suffix} Count {i}");
            await TakePartAsync(owner, name);
            await GoalAsync(owner, catalog, HabitKind.Catalog);
            names.Add(name);

            if (i is 1 or 12)
            {
                var (statements, facts) = await CountStatementsAsync(() => WithStoreAsync(s => s.ReadParticipantsAsync(RecordsFrom, None)));

                Assert.Equal(3, statements);
                Assert.All(names, n => Assert.Contains(facts, f => f.Name == n));
            }
        }
    }

    /// <summary>The goal facts of a goal written by <see cref="GoalAsync"/>, as the read must give them.</summary>
    private static void AssertFactsOf(CommunityGoalFacts facts, GoalId id, AccountId owner, HabitId catalog)
    {
        var goal = facts.Goal;
        Assert.Equal((id, owner, new GoalHabit(catalog, HabitKind.Catalog), Start), (goal.Id, goal.Owner, goal.Habit, goal.StartDate));
        Assert.Null(goal.OwnName);
        Assert.Equal(2, goal.Attempts.Count);
        var ended = goal.Attempts[0].Attempt;
        Assert.Equal((1, Start), (ended.Number, ended.StartDate));
        Assert.NotNull(ended.Ending);
        Assert.Equal((EndingDate, Outcome.Abandoned, (EndingNote?)null), (ended.Ending.Date, ended.Ending.Outcome, ended.Ending.Note));
        Assert.Equal(new GoalAttempt(2, SecondStart), goal.Attempts[1].Attempt);
        Assert.Equal([Start], goal.Attempts[0].Versions.Select(v => v.AppliesFrom));
        Assert.Equal([SecondStart], goal.Attempts[1].Versions.Select(v => v.AppliesFrom));

        Assert.Equal(RecordDates, facts.Records.Select(r => r.Date));
        Assert.All(facts.Records, r => Assert.Equal(RecordValue.FromAnswer(YesNoAnswer.Yes), r.Value));

        var excusal = Assert.Single(facts.Exemptions.Excusals);
        Assert.Equal((ExcusalDate, (ExemptionReason?)null), (excusal.Date, excusal.Reason));
        var pause = Assert.Single(facts.Exemptions.Pauses);
        Assert.Equal((PauseFirst, PauseLast, (ExemptionReason?)null), (pause.FirstDay, pause.LastDay, pause.Reason));
    }

    /// <summary>
    /// Runs <paramref name="read"/> and counts the database commands EF Core executed in this async flow, from its
    /// <c>Microsoft.EntityFrameworkCore</c> diagnostic listener; commands of tests running in other flows are not counted.
    /// </summary>
    private static async Task<(int Statements, T Result)> CountStatementsAsync<T>(Func<Task<T>> read)
    {
        using var counter = new CommandCounter();
        CommandCounter.InTest.Value = true;
        try
        {
            var result = await read();
            return (counter.Count, result);
        }
        finally
        {
            CommandCounter.InTest.Value = false;
        }
    }

    /// <summary>Counts <c>CommandExecuted</c> events of EF Core's diagnostic listener raised while <see cref="InTest"/> is set.</summary>
    private sealed class CommandCounter : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
    {
        private readonly IDisposable _allListeners;
        private readonly List<IDisposable> _subscriptions = [];
        private int _count;

        public CommandCounter() => _allListeners = DiagnosticListener.AllListeners.Subscribe(this);

        /// <summary>Set around the counted call; it flows into the call's awaits and nowhere else.</summary>
        public static AsyncLocal<bool> InTest { get; } = new();

        public int Count => Volatile.Read(ref _count);

        public void OnNext(DiagnosticListener value)
        {
            if (value.Name == DbLoggerCategory.Name)
            {
                lock (_subscriptions)
                {
                    _subscriptions.Add(value.Subscribe(this));
                }
            }
        }

        public void OnNext(KeyValuePair<string, object?> value)
        {
            if (InTest.Value && value.Key == RelationalEventId.CommandExecuted.Name)
            {
                Interlocked.Increment(ref _count);
            }
        }

        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
        }

        public void Dispose()
        {
            _allListeners.Dispose();
            lock (_subscriptions)
            {
                _subscriptions.ForEach(s => s.Dispose());
            }
        }
    }
}
