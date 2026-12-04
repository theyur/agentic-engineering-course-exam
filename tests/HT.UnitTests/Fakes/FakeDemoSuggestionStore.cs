using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IDemoSuggestionStore"/> (ADR 0006, slice 10 research R-09), following
/// <see cref="FakeDemoCommunityStore"/>. It creates each demo account in the test's <see cref="FakeAccountStore"/> with the
/// profile it is given, so sign-in over that fake works and its counters and
/// <see cref="FakeAccountStore.TakeEmailOnNextCreate"/> (the lost race) still apply. It records, per created account, the
/// profile and the habits with their suggestions, and the order of the calls. An email in
/// <see cref="CatalogHabitNameTakenEmails"/> gives <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/> and one
/// in <see cref="EmailTakenEmails"/> <see cref="CreateDemoSuggesterOutcome.EmailTaken"/>, both creating nothing. Safe to
/// call from parallel tasks.
/// </summary>
public sealed class FakeDemoSuggestionStore(FakeAccountStore accounts) : IDemoSuggestionStore
{
    private readonly object _gate = new();
    private readonly Dictionary<AccountId, IReadOnlyList<DemoSuggestedHabit>> _habits = [];
    private readonly Dictionary<AccountId, DemoAccountProfile> _profiles = [];
    private readonly List<string> _calls = [];

    /// <summary>The emails, compared ignoring case, for which the fake gives <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/>.</summary>
    public ISet<string> CatalogHabitNameTakenEmails { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The emails, compared ignoring case, for which the fake gives <see cref="CreateDemoSuggesterOutcome.EmailTaken"/>.</summary>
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

    /// <summary>Every account the fake created, with its habits.</summary>
    public IReadOnlyDictionary<AccountId, IReadOnlyList<DemoSuggestedHabit>> AllHabits
    {
        get
        {
            lock (_gate)
            {
                return new Dictionary<AccountId, IReadOnlyList<DemoSuggestedHabit>>(_habits);
            }
        }
    }

    /// <summary>The habits with their suggestions passed for this account; empty when the fake did not create it.</summary>
    public IReadOnlyList<DemoSuggestedHabit> HabitsOf(AccountId id)
    {
        lock (_gate)
        {
            return _habits.TryGetValue(id, out var habits) ? habits : [];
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

    public async Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoSuggestedHabit> habits,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(habits);
        lock (_gate)
        {
            _calls.Add($"account {email.Value}");
        }

        if (CatalogHabitNameTakenEmails.Contains(email.Value))
        {
            return CreateDemoSuggesterOutcome.CatalogHabitNameTaken;
        }

        if (EmailTakenEmails.Contains(email.Value))
        {
            return CreateDemoSuggesterOutcome.EmailTaken;
        }

        if (!AccountName.TryCreate(profile.Name, out var name, out _))
        {
            throw new ArgumentException("The demo profile's name fails the account-name checks.", nameof(profile));
        }

        var created = await accounts.CreateAsync(
            email, Role.RegisteredUser, password, new NewAccountProfile(name, profile.TimeZone, profile.CreatedAt), cancellationToken);
        if (created.IsEmailTaken)
        {
            return CreateDemoSuggesterOutcome.EmailTaken;
        }

        lock (_gate)
        {
            var id = created.Account!.Id;
            _habits.Add(id, [.. habits]);
            _profiles.Add(id, profile);
        }

        return CreateDemoSuggesterOutcome.Created;
    }
}
