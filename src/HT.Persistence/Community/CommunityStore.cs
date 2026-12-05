using System.Data.Common;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Persistence.Goals;
using HT.Persistence.Habits;
using HT.Persistence.Identity;
using HT.Persistence.Records;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HT.Persistence.Community;

/// <summary>
/// The community store (slice 9 research R-01, R-04, ADR 0030). The participation members act on the owner's row only.
/// <see cref="ReadParticipantsAsync"/> is the one consent-scoped read across accounts: three no-tracking statements,
/// whatever the number of participants, each limited to the accounts with <c>TakesPartInCommunity = 1</c> and the
/// registered-user role and to their goals on catalog habits: (1) the accounts' public display names with their goals,
/// attempts, endings and settings versions in one statement; (2) the goals' records dated on or after the first record
/// date; (3) their excusals and pauses. No email, account name, role, goal own name, note, ending note, reason or habit
/// name is selected, so the Domain goals have no own name, the endings no note, and the excusals and pauses no reason.
/// Logs nothing. Every database fault becomes an exception that names the SQL error number only, with no inner exception
/// (HP-011); a stored row that fails a check is a fault that names no value.
/// </summary>
internal sealed class CommunityStore : ICommunityStore
{
    private const string ReadFailed = "Reading community participation failed";
    private const string SaveFailed = "Saving community participation failed";

    private readonly HtDbContext _db;

    public CommunityStore(HtDbContext db) => _db = db;

    public Task<CommunityParticipation?> ReadParticipationAsync(AccountId owner, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var row = await _db.Users.AsNoTracking()
                .Where(u => u.Id == owner.Value)
                .Select(u => new { u.TakesPartInCommunity, u.PublicDisplayName, u.PublicDisplayNameKey })
                .SingleOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);
            return row is null ? null : ToParticipation(row.TakesPartInCommunity, row.PublicDisplayName, row.PublicDisplayNameKey);
        }, ReadFailed);

    /// <summary>
    /// Research R-01: one <c>ExecuteUpdate</c> on the owner's row. On, all three columns, and a violation of the key's
    /// unique index gives <see cref="ParticipationWriteOutcome.NameTaken"/> with nothing written; off, only consent. No
    /// row gives <see cref="ParticipationWriteOutcome.NoAccount"/>.
    /// </summary>
    public async Task<ParticipationWriteOutcome> TrySaveParticipationAsync(
        AccountId owner, bool takesPart, PublicDisplayName? name, CancellationToken cancellationToken)
    {
        if (takesPart && name is null)
        {
            throw new ArgumentException("Taking part needs a public display name.", nameof(name));
        }

        int number;
        try
        {
            var users = _db.Users.Where(u => u.Id == owner.Value);
            int changed;
            if (name is { } kept && takesPart)
            {
                var value = kept.Value;
                var key = kept.Key;
                changed = await users
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(u => u.TakesPartInCommunity, true)
                            .SetProperty(u => u.PublicDisplayName, value)
                            .SetProperty(u => u.PublicDisplayNameKey, key),
                        cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                changed = await users
                    .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.TakesPartInCommunity, false), cancellationToken)
                    .ConfigureAwait(false);
            }

            return changed == 0 ? ParticipationWriteOutcome.NoAccount : ParticipationWriteOutcome.Saved;
        }
        catch (SqlException exception) when (HabitMapping.IsUniqueIndexViolation(exception, HtDbContext.PublicDisplayNameKeyIndex))
        {
            return ParticipationWriteOutcome.NameTaken;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sql && HabitMapping.IsUniqueIndexViolation(sql, HtDbContext.PublicDisplayNameKeyIndex))
        {
            return ParticipationWriteOutcome.NameTaken;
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

        throw new InvalidOperationException($"{SaveFailed} (SQL error {number}).");
    }

    public Task<CommunityParticipantFacts?> ReadParticipantAsync(AccountId owner, DateOnly recordsFrom, CancellationToken cancellationToken) =>
        RunAsync(async () =>
        {
            var participants = await ReadAsync(owner.Value, recordsFrom, cancellationToken).ConfigureAwait(false);
            return participants is [var only] ? only : null;
        }, ReadFailed);

    public Task<IReadOnlyList<CommunityParticipantFacts>> ReadParticipantsAsync(DateOnly recordsFrom, CancellationToken cancellationToken) =>
        RunAsync(() => ReadAsync(null, recordsFrom, cancellationToken), ReadFailed);

    /// <summary>
    /// The three statements of research R-04, for every participant or, with <paramref name="owner"/>, for that account
    /// only. Statements 2 and 3 select by the same participant condition as statement 1 and keep only the rows of the
    /// goals statement 1 read, so a change committed between the statements never adds a goal that statement 1 did not
    /// see.
    /// </summary>
    private async Task<IReadOnlyList<CommunityParticipantFacts>> ReadAsync(Guid? owner, DateOnly recordsFrom, CancellationToken cancellationToken)
    {
        var participants = Participants(owner);
        var goals = _db.Goals;

        // (1) The participants' names and their catalog-habit goals with every attempt, ending and settings version.
        var accounts = await participants
            .AsSingleQuery()
            .Select(u => new ParticipantRow
            {
                PublicDisplayName = u.PublicDisplayName,
                PublicDisplayNameKey = u.PublicDisplayNameKey,
                Goals = goals
                    .Where(g => g.OwnerId == u.Id && g.CatalogHabitId != null)
                    .OrderBy(g => g.CreationSequence)
                    .Select(g => new GoalReadRow
                    {
                        Goal = new GoalRow
                        {
                            Id = g.Id,
                            OwnerId = g.OwnerId,
                            CatalogHabitId = g.CatalogHabitId,
                            StartDate = g.StartDate,
                        },
                        Versions = g.Versions.ToList(),
                        Attempts = g.Attempts
                            .Select(a => new GoalAttemptRow
                            {
                                GoalId = a.GoalId,
                                Number = a.Number,
                                StartDate = a.StartDate,
                                EndingDate = a.EndingDate,
                                Outcome = a.Outcome,
                            })
                            .ToList(),
                    })
                    .ToList(),
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var participantGoals = ParticipantGoals(participants);

        // (2) Their records dated on or after the first record date; a record has no note column.
        var records = await _db.GoalRecords.AsNoTracking()
            .Where(r => r.Date >= recordsFrom && participantGoals.Any(g => g.Id == r.GoalId))
            .OrderBy(r => r.GoalId)
            .ThenBy(r => r.Date)
            .ThenBy(r => r.Sequence)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // (3) Their excusals and pauses, without reasons, in one statement.
        var excusals = _db.GoalExcusals.AsNoTracking()
            .Where(e => participantGoals.Any(g => g.Id == e.GoalId))
            .Select(e => new ExemptionLine { PauseId = null, GoalId = e.GoalId, FirstDay = e.Date, LastDay = e.Date });
        var pauses = _db.GoalPauses.AsNoTracking()
            .Where(p => participantGoals.Any(g => g.Id == p.GoalId))
            .Select(p => new ExemptionLine { PauseId = p.Id, GoalId = p.GoalId, FirstDay = p.FirstDay, LastDay = p.LastDay });
        var exemptions = await excusals.Concat(pauses).ToListAsync(cancellationToken).ConfigureAwait(false);

        var recordsByGoal = records.ToLookup(r => r.GoalId);
        var exemptionsByGoal = exemptions.ToLookup(e => e.GoalId);
        return accounts
            .Select(account => new CommunityParticipantFacts(
                ParticipantName(account),
                account.Goals.Select(read => new CommunityGoalFacts(
                        GoalMapping.ToGoal(read),
                        recordsByGoal[read.Goal.Id].Select(RecordMapping.ToRecord).ToList(),
                        ExemptionsOf(exemptionsByGoal[read.Goal.Id])))
                    .ToList()))
            .ToList();
    }

    /// <summary>
    /// The accounts that take part, have the registered-user role and are not deactivated (slice 11 research R-06: a
    /// deactivated account's participation is suspended, its consent and name kept); with <paramref name="owner"/>, only
    /// that one.
    /// </summary>
    private IQueryable<HtUser> Participants(Guid? owner)
    {
        var users = _db.Users.AsNoTracking()
            .Where(u => u.TakesPartInCommunity && u.Role == Role.RegisteredUser && u.DeactivatedAt == null);
        return owner is { } id ? users.Where(u => u.Id == id) : users;
    }

    /// <summary>The goals on catalog habits of <paramref name="participants"/>.</summary>
    private IQueryable<GoalRow> ParticipantGoals(IQueryable<HtUser> participants) =>
        _db.Goals.AsNoTracking().Where(g => g.CatalogHabitId != null && participants.Any(u => u.Id == g.OwnerId));

    /// <summary>The excusals and pauses of one goal's lines, each built with no reason.</summary>
    private static GoalExemptions ExemptionsOf(IEnumerable<ExemptionLine> lines)
    {
        var list = lines.ToList();
        if (list.Count == 0)
        {
            return GoalExemptions.None;
        }

        var excusals = list
            .Where(l => l.PauseId is null)
            .OrderBy(l => l.FirstDay)
            .Select(l => ExemptionMapping.ToExcusal(new GoalExcusalRow { GoalId = l.GoalId, Date = l.FirstDay }));
        var pauses = list
            .Where(l => l.PauseId is not null)
            .OrderBy(l => l.FirstDay)
            .Select(l => ExemptionMapping.ToPause(new GoalPauseRow
            {
                Id = l.PauseId!.Value, GoalId = l.GoalId, FirstDay = l.FirstDay, LastDay = l.LastDay,
            }));
        return new GoalExemptions(excusals.ToList(), pauses.ToList());
    }

    /// <summary>A participant's name: a participant always has one.</summary>
    private static PublicDisplayName ParticipantName(ParticipantRow row) =>
        ToParticipation(true, row.PublicDisplayName, row.PublicDisplayNameKey).Name
        ?? throw new InvalidOperationException("A stored participant has no public display name.");

    /// <summary>
    /// The participation of a stored row (data-model.md "Tables"): the name and the key are both set or both null, the
    /// key is <see cref="PublicDisplayName.KeyOf"/> of the name, the name passes the name checks, and an account that
    /// takes part has a name. Each failure is a fault that names no value.
    /// </summary>
    private static CommunityParticipation ToParticipation(bool takesPart, string? name, string? key)
    {
        switch (name, key)
        {
            case (null, null):
                return takesPart
                    ? throw new InvalidOperationException("A stored participant has no public display name.")
                    : CommunityParticipation.None;
            case ({ } storedName, { } storedKey):
                if (!PublicDisplayName.TryCreate(storedName, out var parsed, out _))
                {
                    throw new InvalidOperationException("A stored public display name fails the name checks.");
                }

                if (!string.Equals(storedKey, PublicDisplayName.KeyOf(storedName), StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("A stored public display name key is not the key of its name.");
                }

                return new CommunityParticipation(takesPart, parsed);
            default:
                throw new InvalidOperationException("A stored public display name and its key are not both set or both null.");
        }
    }

    /// <summary>Runs a read; a database fault becomes an exception that names <paramref name="what"/> and the SQL error number only (HP-011).</summary>
    private static async Task<T> RunAsync<T>(Func<Task<T>> action, string what)
    {
        int number;
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (SqlException exception)
        {
            number = exception.Number;
        }
        catch (DbException)
        {
            number = 0;
        }

        throw new InvalidOperationException($"{what} (SQL error {number}).");
    }

    /// <summary>What statement 1 reads per participant: the name, its key and the catalog-habit goals. Never tracked.</summary>
    private sealed class ParticipantRow
    {
        public string? PublicDisplayName { get; init; }

        public string? PublicDisplayNameKey { get; init; }

        public required List<GoalReadRow> Goals { get; init; }
    }

    /// <summary>One row of statement 3: an excusal (no <see cref="PauseId"/>, its date as both days) or a pause. Never tracked.</summary>
    private sealed class ExemptionLine
    {
        public Guid? PauseId { get; init; }

        public Guid GoalId { get; init; }

        public DateOnly FirstDay { get; init; }

        public DateOnly LastDay { get; init; }
    }
}
