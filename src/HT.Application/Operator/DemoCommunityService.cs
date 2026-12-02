using HT.Application.Accounts;
using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// Demo community loading (slice 9 FR-031, research R-07, ADR 0029): the demo accounts of <see cref="DemoCommunity"/>,
/// <c>demo8@example.com</c> to <c>demo15@example.com</c>, each created as a whole with its participation, goals and
/// records relative to the run date (ADR 0013). The host runs it at every start, right after demo goal-change loading;
/// no page offers it, and an architecture rule keeps every HT.Ui type outside <c>HT.Ui.Operator</c> away from this
/// service. The earlier demo tasks are not changed by it (FR-030). Logs nothing.
/// </summary>
public sealed class DemoCommunityService
{
    private readonly IDemoCommunityStore _demoCommunity;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;
    private readonly InstallationTimeZone _defaultZone;

    public DemoCommunityService(
        IDemoCommunityStore demoCommunity, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(demoCommunity);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _demoCommunity = demoCommunity;
        _accounts = accounts;
        _clock = clock;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// Checks the demo password as demo loading does, then, for each account of <see cref="DemoCommunity.For"/> for the
    /// run date R (the date of the supplied time, read once, in the default zone), in order: an existing account of its
    /// email (looked up ignoring case, either role) is reported as "already exists" and its data is neither read nor
    /// changed (ADR 0013); otherwise the store creates it as a registered user with the demo password, no account name,
    /// the installation's default time zone and the supplied time as its creation time, giving "created" with "demo
    /// goals added" and "demo records added", "already exists" for a lost race on the email, or "public display name
    /// already taken" when another account holds its name. The results name the email and the result texts only.
    /// </summary>
    public async Task<DemoCommunityLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            return DemoCommunityLoadingResult.NoPassword;
        }

        if (!PasswordRule.IsMet(demoPassword))
        {
            return DemoCommunityLoadingResult.PasswordRuleNotMet;
        }

        var now = _clock.GetUtcNow();
        var zone = _defaultZone.Value;
        var profile = new DemoAccountProfile(null, zone, now);
        var results = new List<DemoCommunityAccountResult>();
        foreach (var account in DemoCommunity.For(zone.DateAt(now)))
        {
            results.Add(await LoadAccountAsync(account, demoPassword, profile, cancellationToken).ConfigureAwait(false));
        }

        return DemoCommunityLoadingResult.Loaded(results);
    }

    private async Task<DemoCommunityAccountResult> LoadAccountAsync(
        DemoParticipantAccount account, string demoPassword, DemoAccountProfile profile, CancellationToken cancellationToken)
    {
        // Stryker disable once Block,Statement : the demo emails are valid constants, so no test can reach the throw
        if (!Email.TryParse(account.Email, out var email))
        {
            throw new InvalidOperationException("A demo community email is not valid.");
        }

        if (await _accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false) is not null)
        {
            return DemoCommunityAccountResult.AlreadyExists(email.Value);
        }

        // A registration or another start that takes the email in the meantime leaves its account as it is.
        var created = await _demoCommunity
            .CreateDemoCommunityAccountAsync(email, demoPassword, profile, account.PublicDisplayName, account.Goals, cancellationToken)
            .ConfigureAwait(false);
        return created switch
        {
            CreateDemoCommunityAccountOutcome.Created => DemoCommunityAccountResult.Created(email.Value),
            CreateDemoCommunityAccountOutcome.EmailTaken => DemoCommunityAccountResult.AlreadyExists(email.Value),
            CreateDemoCommunityAccountOutcome.DisplayNameTaken => DemoCommunityAccountResult.DisplayNameTaken(email.Value),
            _ => throw new InvalidOperationException("The demo community store gave an unknown outcome."),
        };
    }
}
