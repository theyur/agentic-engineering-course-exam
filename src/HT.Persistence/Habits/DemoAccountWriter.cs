using System.Data.Common;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Persistence.Feedback;
using HT.Persistence.Goals;
using HT.Persistence.Identity;
using HT.Persistence.Records;
using HT.Persistence.Suggestions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Habits;

/// <summary>
/// The writer of a demo account with history, shared by <see cref="DemoHistoryStore"/> (slice 5 FR-030, research R-08)
/// and <see cref="DemoReportStore"/> (slice 6 FR-032, research R-09), and by <see cref="DemoPauseStore"/> (slice 7
/// FR-031, research R-08), which also writes each goal's excusals and pauses after its records and notes, and by
/// <see cref="DemoGoalChangeStore"/> (slice 8 FR-031, research R-09), which writes each goal's attempts with their endings
/// and per-attempt versions in place of version 1 and attempt 1, and by <see cref="DemoCommunityStore"/> (slice 9 FR-031,
/// research R-07), which also checks and writes the account's public display name and participation, and by
/// <see cref="DemoSuggestionStore"/> (slice 10 FR-030, research R-09), which writes custom habits, catalog habits and habit
/// suggestions in place of goals (<see cref="CreateSuggesterAsync"/>), and by <see cref="DemoAdministrationStore"/> (slice 11
/// FR-050, research R-12), which writes the account's deactivation and feedback items in place of goals
/// (<see cref="CreateAdministrationAccountAsync"/>), so the ports write in exactly the same way
/// (ADR 0013, ADR 0021, ADR 0023, ADR 0026, ADR 0029, ADR 0032, ADR 0035), and by <see cref="DemoShowcaseStore"/> (slice 12
/// FR-002, research R-01), which writes the participant of <see cref="DemoCommunityStore"/> with the goals of <see cref="DemoPauseStore"/>
/// (<see cref="CreateParticipantWithExemptionsAsync"/>, ADR 0036). Each of its members is one transaction on the scoped context,
/// which Identity's user manager uses too: the demo account is inserted with its profile, then each goal whose catalog
/// habit, looked up by name key under the key-range locks of goal creation, is in one of the goal's accepted states,
/// with settings version 1 in the profile's zone and attempt 1 from its start date, its records in list order (one
/// save each, so the stored order is the list's) and its notes, mapped by <see cref="RecordMapping"/>. A goal whose
/// habit does not qualify is left out with its records and notes. A goal, record or note that cannot be written is a
/// fault that rolls the account back too; its exception names the SQL error number only, with no inner exception, so
/// no goal, habit, note or value reaches a log (HP-006). The change tracker is cleared before and after the call, as
/// in the other stores. Each fault text starts with the caller's <c>failure</c> prefix, so each store keeps its own.
/// </summary>
internal sealed class DemoAccountWriter
{
    private const string DuplicateUserNameCode = nameof(IdentityErrorDescriber.DuplicateUserName);

    private readonly HtDbContext _db;
    private readonly UserManager<HtUser> _users;
    private readonly string _failure;

    /// <param name="db">The calling store's context; the account, goals, records and notes are saved through it.</param>
    /// <param name="users">The calling store's user manager, which creates the account.</param>
    /// <param name="failure">The start of every fault text, such as "Demo history account creation failed"; it names no value.</param>
    public DemoAccountWriter(HtDbContext db, UserManager<HtUser> users, string failure)
    {
        _db = db;
        _users = users;
        _failure = failure;
    }

    /// <summary>The demo account with these goals, their records and their notes (demo history and demo report loading).</summary>
    public Task<CreateDemoAccountOutcome> CreateAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken) =>
        WithoutNameAsync(
            email,
            password,
            profile,
            goals,
            static goal => (goal.Goal.CatalogHabitName, goal.Goal.AcceptedStates),
            (owner, habit, goal, ct) => WriteGoalAsync(owner, habit, goal, profile, ct),
            cancellationToken);

    /// <summary>
    /// The demo account with these goals, their records and their notes, then each written goal's excusals and pauses
    /// (slice 7 FR-031, research R-08), in the same transaction: a goal left out is left out with its excusals and
    /// pauses, and an excusal or pause that cannot be written is a fault that rolls everything back.
    /// </summary>
    public Task<CreateDemoAccountOutcome> CreateWithExemptionsAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoPauseGoal> goals,
        CancellationToken cancellationToken) =>
        WithoutNameAsync(
            email,
            password,
            profile,
            goals,
            static goal => (goal.History.Goal.CatalogHabitName, goal.History.Goal.AcceptedStates),
            async (owner, habit, goal, ct) =>
            {
                var goalId = await WriteGoalAsync(owner, habit, goal.History, profile, ct).ConfigureAwait(false);
                await WriteExemptionsAsync(goalId, goal, ct).ConfigureAwait(false);
            },
            cancellationToken);

    /// <summary>
    /// Slice 8 (FR-031, research R-09): the demo account with these goals, each with its attempts (rows with their
    /// endings) and each attempt's settings versions in the profile's zone, then its records and notes, in the same
    /// transaction: a goal left out is left out with all of them, and one that cannot be written is a fault that rolls
    /// everything back.
    /// </summary>
    public Task<CreateDemoAccountOutcome> CreateWithAttemptsAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoGoalChangeGoal> goals,
        CancellationToken cancellationToken) =>
        WithoutNameAsync(
            email,
            password,
            profile,
            goals,
            static goal => (goal.CatalogHabitName, goal.AcceptedStates),
            (owner, habit, goal, ct) => WriteGoalWithAttemptsAsync(owner, habit, goal, profile, ct),
            cancellationToken);

    /// <summary>
    /// Slice 9 (FR-031, research R-07): the demo community account with these goals and their records, in one
    /// transaction. With a <paramref name="publicDisplayName"/>, the name's key is checked first under UPDLOCK, HOLDLOCK
    /// until the end of the transaction, so no other session can take it in between; a held key gives
    /// <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> with nothing written. The account takes part under
    /// the name, or does not take part and has no name when none is given. A violation of the name's unique index at
    /// insert also gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/>, and one of the email's
    /// <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>; either rolls the whole account back.
    /// </summary>
    public Task<CreateDemoCommunityAccountOutcome> CreateParticipantAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken) =>
        CreateAsync(
            email,
            password,
            profile,
            publicDisplayName,
            goals,
            static goal => (goal.Goal.CatalogHabitName, goal.Goal.AcceptedStates),
            (owner, habit, goal, ct) => WriteGoalAsync(owner, habit, goal, profile, ct),
            cancellationToken);

    /// <summary>
    /// Slice 12 (FR-002, research R-01): the demo showcase account in one transaction, as
    /// <see cref="CreateParticipantAsync"/> creates a participant under <paramref name="publicDisplayName"/>, with each
    /// written goal's records and notes, then its excusals and pauses, as <see cref="CreateWithExemptionsAsync"/> writes a
    /// goal: a held name gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> with nothing written, a
    /// goal left out is left out with its excusals and pauses, and an excusal or pause that cannot be written is a fault
    /// that rolls everything back.
    /// </summary>
    public Task<CreateDemoCommunityAccountOutcome> CreateParticipantWithExemptionsAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName publicDisplayName,
        IReadOnlyList<DemoPauseGoal> goals,
        CancellationToken cancellationToken) =>
        CreateAsync(
            email,
            password,
            profile,
            publicDisplayName,
            goals,
            static goal => (goal.History.Goal.CatalogHabitName, goal.History.Goal.AcceptedStates),
            async (owner, habit, goal, ct) =>
            {
                var goalId = await WriteGoalAsync(owner, habit, goal.History, profile, ct).ConfigureAwait(false);
                await WriteExemptionsAsync(goalId, goal, ct).ConfigureAwait(false);
            },
            cancellationToken);

    /// <summary>
    /// Slice 10 (FR-030, research R-09): the demo suggester account in one transaction: the user with the profile's name
    /// and zone; its custom habits through <see cref="CustomHabitStore.InsertAsync"/>, in list order; for each Published or
    /// SavedAsDraft suggestion, its catalog habit's name key checked under UPDLOCK, HOLDLOCK until the end of the
    /// transaction (held by a catalog habit in any state gives <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/>,
    /// with everything rolled back), then the catalog habit through <see cref="CatalogHabitStore.InsertAsync"/>, Published
    /// or Draft, with the custom habit's fields and no suggested starting goal (a violation of the name key's index also
    /// gives <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/>); then the suggestion rows, written directly
    /// with their given states, instants, messages and reason, their <c>SentOrder</c> and <c>DecidedOrder</c> taken from
    /// the <c>HabitSuggestionOrder</c> sequence in the order of their instants. An email that already has an account gives
    /// <see cref="CreateDemoSuggesterOutcome.EmailTaken"/> with nothing written. Any other fault rolls everything back, and
    /// its exception names the SQL error number only, with no inner exception, so no habit, message, reason or name
    /// reaches a log (HP-013). The other members are not changed by it.
    /// </summary>
    public async Task<CreateDemoSuggesterOutcome> CreateSuggesterAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoSuggestedHabit> habits,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(habits);
        _db.ChangeTracker.Clear();
        try
        {
            // Disposed without a commit, the transaction rolls back: the account, its habits and suggestions, or nothing.
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            var (created, refusal) = await CreateUserAsync(email, password, profile, null).ConfigureAwait(false);
            if (created is not { } owner)
            {
                return refusal == CreateDemoCommunityAccountOutcome.EmailTaken
                    ? CreateDemoSuggesterOutcome.EmailTaken
                    : throw new InvalidOperationException(_failure + ": a demo account with no public display name was refused for one.");
            }

            // Identity's user manager tracks the new user; the rows below must not write it again.
            _db.ChangeTracker.Clear();

            var customHabitIds = new List<Guid>(habits.Count);
            foreach (var habit in habits)
            {
                ArgumentNullException.ThrowIfNull(habit);
                var id = Guid.NewGuid();
                if (await CustomHabitStore.InsertAsync(_db, id, owner, habit.Habit, cancellationToken).ConfigureAwait(false) != 1)
                {
                    throw new InvalidOperationException(_failure + ": a demo custom habit could not be written.");
                }

                customHabitIds.Add(id);
            }

            foreach (var habit in habits)
            {
                if (CatalogStateOf(habit.Suggestion.Decision) is { } state
                    && !await TryInsertCatalogHabitAsync(habit.Habit, state, cancellationToken).ConfigureAwait(false))
                {
                    return CreateDemoSuggesterOutcome.CatalogHabitNameTaken;
                }
            }

            await WriteSuggestionsAsync(owner, habits, customHabitIds, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return CreateDemoSuggesterOutcome.Created;
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    /// <summary>
    /// Slice 11 (FR-050, research R-12, ADR 0035): the demo administration account in one transaction: the registered user
    /// with the profile's zone and creation time, no name, not taking part and with no public display name, as
    /// <see cref="CreateSuggesterAsync"/> creates its account, with <see cref="HtUser.DeactivatedAt"/> and
    /// <see cref="HtUser.DeactivationReason"/> written at the insert when a deactivation is given; then each feedback row
    /// in list order, one save each, with its topic, message, time of sending, state and internal note. An email that
    /// already has an account gives <see cref="CreateDemoAdministrationAccountOutcome.AlreadyExists"/> with nothing
    /// written. Any other fault rolls everything back, and its exception names the SQL error number only, with no inner
    /// exception, so no message, note or reason reaches a log (HP-010). The other members are not changed by it.
    /// </summary>
    public async Task<CreateDemoAdministrationAccountOutcome> CreateAdministrationAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        DemoDeactivation? deactivation,
        IReadOnlyList<DemoFeedback> feedback,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(feedback);
        _db.ChangeTracker.Clear();
        try
        {
            // Disposed without a commit, the transaction rolls back: the account with its feedback, or nothing.
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            var (created, refusal) = await CreateUserAsync(email, password, profile, null, deactivation).ConfigureAwait(false);
            if (created is not { } owner)
            {
                return refusal == CreateDemoCommunityAccountOutcome.EmailTaken
                    ? CreateDemoAdministrationAccountOutcome.AlreadyExists
                    : throw new InvalidOperationException(_failure + ": a demo account with no public display name was refused for one.");
            }

            // Identity's user manager tracks the new user; the rows below must not write it again.
            _db.ChangeTracker.Clear();

            foreach (var item in feedback)
            {
                ArgumentNullException.ThrowIfNull(item);
                await SaveAsync(
                        new FeedbackRow
                        {
                            Id = Guid.NewGuid(),
                            SenderId = owner.Value,
                            Topic = item.Topic,
                            Message = item.Message.Value,
                            SentAt = item.SentAt,
                            IsResolved = item.Resolved,
                            InternalNote = item.Note?.Value,
                        },
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return CreateDemoAdministrationAccountOutcome.Created;
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    /// <summary>The catalog habit state a decision creates: Published or Draft; none for a waiting or rejected suggestion.</summary>
    private static CatalogHabitState? CatalogStateOf(HabitSuggestionDecision? decision) => decision switch
    {
        HabitSuggestionDecision.Published => CatalogHabitState.Published,
        HabitSuggestionDecision.SavedAsDraft => CatalogHabitState.Draft,
        _ => null,
    };

    /// <summary>
    /// Slice 10: the name key of <paramref name="definition"/> checked under UPDLOCK, HOLDLOCK on the catalog's unique name
    /// key index until the end of the transaction, then the catalog habit in <paramref name="state"/> with no suggested
    /// starting goal. False, with nothing of it written, when any catalog habit holds the key, or when the index is
    /// violated at the insert; only the count is read.
    /// </summary>
    private async Task<bool> TryInsertCatalogHabitAsync(HabitDefinition definition, CatalogHabitState state, CancellationToken cancellationToken)
    {
        var key = definition.Name.Key;
        var counts = await WriteAsync(() => _db.Database.SqlQuery<int>(
                    $"SELECT COUNT(*) AS [Value] FROM [CatalogHabits] WITH (UPDLOCK, HOLDLOCK) WHERE [NameKey] = {key}")
                .ToListAsync(cancellationToken))
            .ConfigureAwait(false);
        if (counts is not [0])
        {
            return false;
        }

        await CatalogHabitStore.InsertAsync(_db, new HabitId(Guid.NewGuid()), definition, SuggestedStartingGoals.None, state, cancellationToken)
            .ConfigureAwait(false);
        try
        {
            return await WriteAsync(async () =>
                {
                    try
                    {
                        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                        return true;
                    }
                    catch (DbUpdateException exception)
                        when (exception.InnerException is SqlException sql && HabitMapping.IsUniqueIndexViolation(sql, HtDbContext.CatalogHabitNameKeyIndex))
                    {
                        return false;
                    }
                })
                .ConfigureAwait(false);
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    /// <summary>
    /// Slice 10: the suggestion rows of <paramref name="habits"/>, each for its custom habit of
    /// <paramref name="customHabitIds"/>. Every sending and every decision takes the next value of the
    /// <c>HabitSuggestionOrder</c> sequence in the order of its instant, a sending before a decision at the same instant,
    /// and list order among equal ones, so the stored orders follow the dates as the store's own writes do.
    /// </summary>
    private async Task WriteSuggestionsAsync(
        AccountId owner, IReadOnlyList<DemoSuggestedHabit> habits, List<Guid> customHabitIds, CancellationToken cancellationToken)
    {
        var events = habits
            .SelectMany((habit, index) => habit.Suggestion.DecidedAt is { } decidedAt
                ? new[] { (At: habit.Suggestion.SentAt, Index: index, IsDecision: false), (At: decidedAt, Index: index, IsDecision: true) }
                : [(At: habit.Suggestion.SentAt, Index: index, IsDecision: false)])
            .OrderBy(e => e.At)
            .ThenBy(e => e.IsDecision)
            .ThenBy(e => e.Index)
            .ToList();
        var sentOrders = new long[habits.Count];
        var decidedOrders = new long?[habits.Count];
        foreach (var (_, index, isDecision) in events)
        {
            var next = await WriteAsync(() => _db.Database.SqlQuery<long>(
                        $"SELECT NEXT VALUE FOR [HabitSuggestionOrder] AS [Value]")
                    .ToListAsync(cancellationToken))
                .ConfigureAwait(false);
            if (isDecision)
            {
                decidedOrders[index] = next[0];
            }
            else
            {
                sentOrders[index] = next[0];
            }
        }

        for (var index = 0; index < habits.Count; index++)
        {
            var definition = habits[index].Habit;
            var suggestion = habits[index].Suggestion;
            var id = Guid.NewGuid();
            var customHabitId = customHabitIds[index];
            var category = definition.Category.ToString();
            var intent = definition.Intent.ToString();
            var state = suggestion.Decision is { } decision ? HabitSuggestionMapping.StateText(decision) : nameof(HabitSuggestionState.Waiting);
            var message = suggestion.Message?.Value;
            var reason = suggestion.Reason?.Value;
            var sentOrder = sentOrders[index];
            var decidedOrder = decidedOrders[index];
            await WriteAsync(() => _db.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    INSERT INTO [HabitSuggestions] ([Id], [OwnerId], [CustomHabitId], [Name], [Description], [Category], [Intent], [Icon],
                        [Message], [SentAt], [SentOrder], [State], [DecidedAt], [DecidedOrder], [Reason])
                    VALUES ({id}, {owner.Value}, {customHabitId}, {definition.Name.Value}, {definition.Description}, {category}, {intent},
                        {definition.Icon.Name}, {message}, {suggestion.SentAt}, {sentOrder}, {state}, {suggestion.DecidedAt},
                        {decidedOrder}, {reason})
                    """,
                    cancellationToken))
                .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// The entries of slices 5 to 8, which never set a public display name: the one transaction with no name, so no
    /// name key is checked or written and their outcomes stay <c>Created</c> and <c>EmailTaken</c>.
    /// </summary>
    private async Task<CreateDemoAccountOutcome> WithoutNameAsync<TGoal>(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<TGoal> goals,
        Func<TGoal, (string? HabitName, IReadOnlySet<CatalogHabitState> AcceptedStates)> habitOf,
        Func<AccountId, Guid, TGoal, CancellationToken, Task> writeGoal,
        CancellationToken cancellationToken)
        where TGoal : class =>
        await CreateAsync(email, password, profile, null, goals, habitOf, writeGoal, cancellationToken).ConfigureAwait(false) switch
        {
            CreateDemoCommunityAccountOutcome.Created => CreateDemoAccountOutcome.Created,
            CreateDemoCommunityAccountOutcome.EmailTaken => CreateDemoAccountOutcome.EmailTaken,
            _ => throw new InvalidOperationException(_failure + ": a demo account with no public display name was refused for one."),
        };

    /// <summary>
    /// The one transaction: the account, then each goal of <paramref name="goals"/> whose catalog habit, as
    /// <paramref name="habitOf"/> names it with the goal's accepted states, qualifies, written by
    /// <paramref name="writeGoal"/> for the new owner and that habit.
    /// </summary>
    private async Task<CreateDemoCommunityAccountOutcome> CreateAsync<TGoal>(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<TGoal> goals,
        Func<TGoal, (string? HabitName, IReadOnlySet<CatalogHabitState> AcceptedStates)> habitOf,
        Func<AccountId, Guid, TGoal, CancellationToken, Task> writeGoal,
        CancellationToken cancellationToken)
        where TGoal : class
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(goals);
        _db.ChangeTracker.Clear();
        try
        {
            // Disposed without a commit, the transaction rolls back: the account, every goal, record and note, or nothing.
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            if (publicDisplayName is { } name && await IsNameHeldAsync(name, cancellationToken).ConfigureAwait(false))
            {
                return CreateDemoCommunityAccountOutcome.DisplayNameTaken;
            }

            var (created, refusal) = await CreateUserAsync(email, password, profile, publicDisplayName).ConfigureAwait(false);
            if (created is not { } owner)
            {
                return refusal;
            }

            // Identity's user manager tracks the new user; the goals below must not write it again.
            _db.ChangeTracker.Clear();

            foreach (var goal in goals)
            {
                ArgumentNullException.ThrowIfNull(goal);
                var (habitName, acceptedStates) = habitOf(goal);
                if (await PublishedHabitOfAsync(habitName, acceptedStates, cancellationToken).ConfigureAwait(false) is { } habit)
                {
                    await writeGoal(owner, habit, goal, cancellationToken).ConfigureAwait(false);
                }
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return CreateDemoCommunityAccountOutcome.Created;
        }
        finally
        {
            _db.ChangeTracker.Clear();
        }
    }

    /// <summary>
    /// Slice 9 (research R-07): whether any account holds the key of <paramref name="name"/>, read under UPDLOCK, HOLDLOCK
    /// on the name's filtered unique index until the end of the transaction, so another session's check or insert of the
    /// same key waits for this transaction. Only the count is read.
    /// </summary>
    private async Task<bool> IsNameHeldAsync(PublicDisplayName name, CancellationToken cancellationToken)
    {
        var key = name.Key;
        var counts = await WriteAsync(() => _db.Database.SqlQuery<int>(
                    $"SELECT COUNT(*) AS [Value] FROM [AspNetUsers] WITH (UPDLOCK, HOLDLOCK) WHERE [PublicDisplayNameKey] IS NOT NULL AND [PublicDisplayNameKey] = {key}")
                .ToListAsync(cancellationToken))
            .ConfigureAwait(false);
        return counts is not [0];
    }

    /// <summary>
    /// The new registered user with the profile, written at insert only as account creation does, taking part under
    /// <paramref name="publicDisplayName"/> when one is given and not taking part with no name otherwise; or no owner with
    /// the refusal. A violation of the name's unique index (<see cref="HtDbContext.PublicDisplayNameKeyIndex"/>), told
    /// apart by the violated index's name, gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/>; any
    /// other unique-index violation, or Identity's duplicate user name, is the email's and gives
    /// <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>, as before slice 9. Without a name the name's filtered
    /// index holds no key of the new row, so the earlier entries' results stay the same. Any other database fault of the
    /// insert names the SQL error number only, with no inner exception, so no name or value reaches a log (HP-011).
    /// Slice 11 (FR-050): a given <paramref name="deactivation"/> is written at the insert too, so the account is never
    /// active in between; the earlier callers pass none.
    /// </summary>
    private async Task<(AccountId? Owner, CreateDemoCommunityAccountOutcome Refusal)> CreateUserAsync(
        Email email, string password, DemoAccountProfile profile, PublicDisplayName? publicDisplayName, DemoDeactivation? deactivation = null)
    {
        var user = new HtUser
        {
            Id = Guid.NewGuid(),
            UserName = email.Value,
            Email = email.Value,
            Role = Role.RegisteredUser,
            Name = profile.Name,
            TimeZone = profile.TimeZone.Id,
            CreatedAt = profile.CreatedAt,
            TakesPartInCommunity = publicDisplayName is not null,
            PublicDisplayName = publicDisplayName?.Value,
            PublicDisplayNameKey = publicDisplayName?.Key,
            DeactivatedAt = deactivation?.At,
            DeactivationReason = deactivation?.Reason.Value,
        };

        IdentityResult result;
        try
        {
            result = await _users.CreateAsync(user, password).ConfigureAwait(false);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sql && HabitMapping.IsUniqueIndexViolation(sql, HtDbContext.PublicDisplayNameKeyIndex))
        {
            return (null, CreateDemoCommunityAccountOutcome.DisplayNameTaken);
        }
        catch (DbUpdateException exception) when (HabitMapping.IsUniqueIndexViolation(exception))
        {
            return (null, CreateDemoCommunityAccountOutcome.EmailTaken);
        }
        catch (DbUpdateException exception)
        {
            var number = exception.InnerException is SqlException sql ? sql.Number : 0;
            throw new InvalidOperationException($"{_failure}: the demo account could not be written (SQL error {number}).");
        }

        if (result.Succeeded)
        {
            return (new AccountId(user.Id), CreateDemoCommunityAccountOutcome.Created);
        }

        return result.Errors.Any(e => e.Code == DuplicateUserNameCode)
            ? (null, CreateDemoCommunityAccountOutcome.EmailTaken)
            : throw new InvalidOperationException(
                _failure + ": " + string.Join(", ", result.Errors.Select(e => e.Code)));
    }

    /// <summary>
    /// The goal's catalog habit, or null when it is absent or not in one of the goal's accepted states. Read by name
    /// key with its state under UPDLOCK, HOLDLOCK until the commit, so it cannot change state in between; that state is
    /// the only data this store reads.
    /// </summary>
    private async Task<Guid?> PublishedHabitOfAsync(
        string? catalogHabitName, IReadOnlySet<CatalogHabitState> acceptedStates, CancellationToken cancellationToken)
    {
        var key = HabitName.KeyOf(catalogHabitName
            ?? throw new InvalidOperationException(_failure + ": a demo goal names no catalog habit."));
        var found = await WriteAsync(() => _db.Database.SqlQuery<CatalogHabitStateRow>(
                    $"SELECT [Id], [State] FROM [CatalogHabits] WITH (UPDLOCK, HOLDLOCK) WHERE [NameKey] = {key}")
                .ToListAsync(cancellationToken))
            .ConfigureAwait(false);
        return found is [var row]
               && Enum.TryParse<CatalogHabitState>(row.State, ignoreCase: false, out var state)
               && acceptedStates.Contains(state)
            ? row.Id
            : null;
    }

    /// <summary>
    /// The goal row with settings version 1 in the profile's zone and attempt 1, both from the start date; then its
    /// records, one save each in list order, so the identity column keeps that order; then its notes, one save each,
    /// so a second note under the same entry key is a primary-key fault of the database. Gives the new goal's identifier.
    /// </summary>
    private async Task<Guid> WriteGoalAsync(
        AccountId owner, Guid habitId, DemoHistoryGoal goal, DemoAccountProfile profile, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var demoGoal = goal.Goal;
        var version = new GoalSettingsVersion(new GoalSettings(demoGoal.Target, profile.TimeZone), demoGoal.StartDate);
        await SaveAsync(new GoalRow
        {
            Id = id,
            OwnerId = owner.Value,
            CatalogHabitId = habitId,
            StartDate = demoGoal.StartDate,
            Name = demoGoal.OwnName?.Value,
            Versions = [GoalMapping.ToRow(id, version)],
            Attempts = [new GoalAttemptRow { GoalId = id, Number = GoalAttempt.First, StartDate = demoGoal.StartDate }],
        }, cancellationToken).ConfigureAwait(false);

        await WriteRecordsAndNotesAsync(id, goal.Records, goal.Notes, cancellationToken).ConfigureAwait(false);
        return id;
    }

    /// <summary>
    /// Slice 8 (research R-09): the goal row from attempt 1's start date, with no own name, with its attempt rows, each
    /// with its ending (<see cref="AttemptRowOf"/>), and every attempt's settings versions in the profile's zone
    /// (<see cref="VersionRowsOf"/>), in one save; then its records and notes as <see cref="WriteGoalAsync"/> writes
    /// them. The rows pass <see cref="GoalMapping"/>'s checks on read, because <see cref="DemoGoalChangeGoal"/> has
    /// checked the attempts against the goal invariants.
    /// </summary>
    private async Task WriteGoalWithAttemptsAsync(
        AccountId owner, Guid habitId, DemoGoalChangeGoal goal, DemoAccountProfile profile, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        await SaveAsync(new GoalRow
        {
            Id = id,
            OwnerId = owner.Value,
            CatalogHabitId = habitId,
            StartDate = goal.StartDate,
            Versions = VersionRowsOf(id, goal, profile),
            Attempts = [.. goal.Attempts.Select(a => AttemptRowOf(id, a))],
        }, cancellationToken).ConfigureAwait(false);

        await WriteRecordsAndNotesAsync(id, goal.Records, goal.Notes, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The attempt row of <paramref name="attempt"/>, with its ending's date, outcome and trimmed note; all three null while it is not ended.</summary>
    private static GoalAttemptRow AttemptRowOf(Guid goalId, DemoAttempt attempt) => new()
    {
        GoalId = goalId,
        Number = attempt.Number,
        StartDate = attempt.StartDate,
        EndingDate = attempt.Ending?.Date,
        Outcome = attempt.Ending?.Outcome,
        EndingNote = attempt.Ending?.Note?.Value,
    };

    /// <summary>The version rows of every attempt of <paramref name="goal"/>, each under its attempt's number, in the profile's zone.</summary>
    private static List<GoalSettingsVersionRow> VersionRowsOf(Guid goalId, DemoGoalChangeGoal goal, DemoAccountProfile profile) =>
    [
        .. goal.AttemptsIn(profile.TimeZone)
            .SelectMany(a => a.Versions.Select(v => GoalMapping.ToRow(goalId, a.Attempt.Number, v))),
    ];

    /// <summary>
    /// The goal's records, one save each in list order, so the identity column keeps that order; then its notes, one
    /// save each, so a second note under the same entry key is a primary-key fault of the database.
    /// </summary>
    private async Task WriteRecordsAndNotesAsync(
        Guid goalId, IReadOnlyList<DemoRecord> records, IReadOnlyList<DemoNote> notes, CancellationToken cancellationToken)
    {
        foreach (var record in records)
        {
            await SaveAsync(RecordMapping.ToRow(goalId, record.Date, record.Value), cancellationToken).ConfigureAwait(false);
        }

        foreach (var note in notes)
        {
            await SaveAsync(RecordMapping.ToRow(goalId, note.EntryDate, note.Text), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// The goal's excusals, one save each, so a second excusal on the same date is a primary-key fault of the database;
    /// then its pauses, one save each, mapped by <see cref="ExemptionMapping"/> and stored directly as facts (FR-025).
    /// </summary>
    private async Task WriteExemptionsAsync(Guid goalId, DemoPauseGoal goal, CancellationToken cancellationToken)
    {
        foreach (var excusal in goal.Excusals)
        {
            await SaveAsync(ExemptionMapping.ToRow(goalId, excusal.Date, excusal.Reason), cancellationToken).ConfigureAwait(false);
        }

        foreach (var pause in goal.Pauses)
        {
            await SaveAsync(ExemptionMapping.ToRow(goalId, pause.FirstDay, pause.LastDay, pause.Reason), cancellationToken)
                .ConfigureAwait(false);
        }
    }

    /// <summary>Adds one row and saves it alone, then clears the change tracker.</summary>
    private async Task SaveAsync<TRow>(TRow row, CancellationToken cancellationToken)
        where TRow : class
    {
        _db.Add(row);
        await WriteAsync(() => _db.SaveChangesAsync(cancellationToken)).ConfigureAwait(false);
        _db.ChangeTracker.Clear();
    }

    /// <summary>A database fault becomes an exception that names the SQL error number only, with no inner exception (HP-006).</summary>
    private async Task<T> WriteAsync<T>(Func<Task<T>> write)
    {
        int number;
        try
        {
            return await write().ConfigureAwait(false);
        }
        catch (SqlException exception)
        {
            number = exception.Number;
        }
        catch (DbUpdateException exception)
        {
            number = exception.InnerException is SqlException sql ? sql.Number : 0;
        }
        catch (DbException)
        {
            number = 0;
        }

        throw new InvalidOperationException($"{_failure}: a demo goal could not be written (SQL error {number}).");
    }
}
