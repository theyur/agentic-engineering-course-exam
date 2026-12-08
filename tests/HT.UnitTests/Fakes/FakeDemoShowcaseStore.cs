using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.UnitTests.Fakes;

/// <summary>
/// A hand-written in-memory <see cref="IDemoShowcaseStore"/> (ADR 0006, slice 12 research R-01), following
/// <see cref="FakeDemoCommunityStore"/>. It records every call's arguments in order and gives <see cref="Outcome"/>,
/// <see cref="CreateDemoCommunityAccountOutcome.Created"/> unless a test sets another. It writes nothing. Safe to call
/// from parallel tasks.
/// </summary>
public sealed class FakeDemoShowcaseStore : IDemoShowcaseStore
{
    private readonly object _gate = new();
    private readonly List<Call> _calls = [];

    /// <summary>The outcome every call gives; <see cref="CreateDemoCommunityAccountOutcome.Created"/> by default.</summary>
    public CreateDemoCommunityAccountOutcome Outcome { get; set; } = CreateDemoCommunityAccountOutcome.Created;

    /// <summary>Every call's arguments, in call order.</summary>
    public IReadOnlyList<Call> Calls
    {
        get
        {
            lock (_gate)
            {
                return [.. _calls];
            }
        }
    }

    public Task<CreateDemoCommunityAccountOutcome> CreateDemoShowcaseAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        PublicDisplayName publicDisplayName,
        IReadOnlyList<DemoPauseGoal> goals,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(goals);
        lock (_gate)
        {
            _calls.Add(new Call(email, password, profile, publicDisplayName, goals));
        }

        return Task.FromResult(Outcome);
    }

    /// <summary>The arguments of one <see cref="CreateDemoShowcaseAccountAsync"/> call.</summary>
    public sealed record Call(
        Email Email,
        string Password,
        DemoAccountProfile Profile,
        PublicDisplayName PublicDisplayName,
        IReadOnlyList<DemoPauseGoal> Goals);
}
