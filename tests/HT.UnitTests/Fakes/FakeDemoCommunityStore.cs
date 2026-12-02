using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IDemoCommunityStore"/> (ADR 0006, slice 9 research R-07), following
/// <see cref="FakeDemoGoalChangeStore"/>. It creates each demo account in the test's <see cref="FakeAccountStore"/> with the
/// profile it is given, so sign-in over that fake works and its counters and
/// <see cref="FakeAccountStore.TakeEmailOnNextCreate"/> (the lost race) still apply. It records, per created account,
/// the profile, the public display name and the goals it keeps, and the order of the calls. A goal whose catalog habit
/// name is in <see cref="LeftOutHabits"/> is left out with its records, as the real store leaves out a goal whose habit
/// is not Published. An email in <see cref="DisplayNameTakenEmails"/> gives
/// <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/> and one in <see cref="EmailTakenEmails"/>
/// <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>, both creating nothing. Safe to call from parallel tasks.
/// </summary>
public sealed class FakeDemoCommunityStore(FakeAccountStore accounts) : IDemoCommunityStore
{
    private readonly object _gate = new();
    private readonly Dictionary<AccountId, IReadOnlyList<DemoHistoryGoal>> _goals = [];
    private readonly Dictionary<AccountId, DemoAccountProfile> _profiles = [];
    private readonly Dictionary<AccountId, PublicDisplayName?> _names = [];
    private readonly List<string> _calls = [];

    /// <summary>The catalog habit names, compared ignoring case, whose goals the fake leaves out.</summary>
    public ISet<string> LeftOutHabits { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The emails, compared ignoring case, for which the fake gives <see cref="CreateDemoCommunityAccountOutcome.DisplayNameTaken"/>.</summary>
    public ISet<string> DisplayNameTakenEmails { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The emails, compared ignoring case, for which the fake gives <see cref="CreateDemoCommunityAccountOutcome.EmailTaken"/>.</summary>
    public ISet<string> EmailTakenEmails { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The calls in order: <c>account {email}</c> for each account creation.</summary>
    public IReadOnlyList<string> Calls
    {
        get
        {
            lock (_gate)
            {
                return [.. _calls];
            }
        }
    }

    /// <summary>Every account the fake created, with the goals it kept.</summary>
    public IReadOnlyDictionary<AccountId, IReadOnlyList<DemoHistoryGoal>> AllGoals
    {
        get
        {
            lock (_gate)
            {
                return new Dictionary<AccountId, IReadOnlyList<DemoHistoryGoal>>(_goals);
            }
        }
    }

    /// <summary>The goals kept for this account; empty when the fake did not create it.</summary>
    public IReadOnlyList<DemoHistoryGoal> GoalsOf(AccountId id)
    {
        lock (_gate)
        {
            return _goals.TryGetValue(id, out var goals) ? goals : [];
        }
    }

    /// <summary>The profile this account was created with, or null when the fake did not create it.</summary>
    public DemoAccountProfile? ProfileOf(AccountId id)
    {
        lock (_gate)
        {
            return _profiles.GetValueOrDefault(id);
        }
    }

    /// <summary>The public display name this account was created with; null when it does not take part or the fake did not create it.</summary>
    public PublicDisplayName? NameOf(AccountId id)
    {
        lock (_gate)
        {
            return _names.GetValueOrDefault(id);
        }
    }

    public async Task<CreateDemoCommunityAccountOutcome> CreateDemoCommunityAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName? publicDisplayName,
        IReadOnlyList<DemoHistoryGoal> goals,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(goals);
        lock (_gate)
        {
            _calls.Add($"account {email.Value}");
        }

        if (DisplayNameTakenEmails.Contains(email.Value))
        {
            return CreateDemoCommunityAccountOutcome.DisplayNameTaken;
        }

        if (EmailTakenEmails.Contains(email.Value))
        {
            return CreateDemoCommunityAccountOutcome.EmailTaken;
        }

        if (!AccountName.TryCreate(profile.Name, out var name, out _))
        {
            throw new ArgumentException("The demo profile's name fails the account-name checks.", nameof(profile));
        }

        var created = await accounts.CreateAsync(
            email, Role.RegisteredUser, password, new NewAccountProfile(name, profile.TimeZone, profile.CreatedAt), cancellationToken);
        if (created.IsEmailTaken)
        {
            return CreateDemoCommunityAccountOutcome.EmailTaken;
        }

        lock (_gate)
        {
            var id = created.Account!.Id;
            _goals.Add(id, [.. goals.Where(g => !LeftOutHabits.Contains(g.Goal.CatalogHabitName!))]);
            _profiles.Add(id, profile);
            _names.Add(id, publicDisplayName);
        }

        return CreateDemoCommunityAccountOutcome.Created;
    }
}
