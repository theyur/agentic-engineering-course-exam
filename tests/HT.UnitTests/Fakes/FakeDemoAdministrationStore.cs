using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IDemoAdministrationStore"/> (ADR 0006, slice 11 research R-12), following
/// <see cref="FakeDemoSuggestionStore"/>. It creates each demo account in the test's <see cref="FakeAccountStore"/> with the
/// profile it is given and, when one is given, its deactivation, so sign-in over that fake works and its counters and
/// <see cref="FakeAccountStore.TakeEmailOnNextCreate"/> (the lost race) still apply. It records, per created account, the
/// profile, the deactivation and the feedback items, and the order of the calls. An email in
/// <see cref="AlreadyExistsEmails"/> gives <see cref="CreateDemoAdministrationAccountOutcome.AlreadyExists"/>, creating
/// nothing. Safe to call from parallel tasks.
/// </summary>
public sealed class FakeDemoAdministrationStore(FakeAccountStore accounts) : IDemoAdministrationStore
{
    private readonly object _gate = new();
    private readonly Dictionary<AccountId, Created> _created = [];
    private readonly List<string> _calls = [];

    /// <summary>The emails, compared ignoring case, for which the fake gives <see cref="CreateDemoAdministrationAccountOutcome.AlreadyExists"/>.</summary>
    public ISet<string> AlreadyExistsEmails { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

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

    /// <summary>What was passed for this account, or null when the fake did not create it.</summary>
    public Created? Of(AccountId id)
    {
        lock (_gate)
        {
            return _created.GetValueOrDefault(id);
        }
    }

    public async Task<CreateDemoAdministrationAccountOutcome> CreateDemoAdministrationAccountAsync(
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
        lock (_gate)
        {
            _calls.Add($"account {email.Value}");
        }

        if (AlreadyExistsEmails.Contains(email.Value))
        {
            return CreateDemoAdministrationAccountOutcome.AlreadyExists;
        }

        if (!AccountName.TryCreate(profile.Name, out var name, out _))
        {
            throw new ArgumentException("The demo profile's name fails the account-name checks.", nameof(profile));
        }

        var created = await accounts.CreateAsync(
            email, Role.RegisteredUser, password, new NewAccountProfile(name, profile.TimeZone, profile.CreatedAt), cancellationToken);
        if (created.IsEmailTaken)
        {
            return CreateDemoAdministrationAccountOutcome.AlreadyExists;
        }

        var id = created.Account!.Id;
        if (deactivation is not null)
        {
            accounts.Deactivate(id, deactivation.At, deactivation.Reason.Value);
        }

        lock (_gate)
        {
            _created.Add(id, new Created(profile, deactivation, [.. feedback]));
        }

        return CreateDemoAdministrationAccountOutcome.Created;
    }

    /// <summary>What the fake was given for one created account.</summary>
    public sealed record Created(DemoAccountProfile Profile, DemoDeactivation? Deactivation, IReadOnlyList<DemoFeedback> Feedback);
}
