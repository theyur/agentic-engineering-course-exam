using HT.Application.Accounts;
using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// Demo showcase loading (slice 12 FR-001 to FR-003, research R-01 to R-03, ADR 0036): the showcase demo account,
/// <see cref="DemoEmail"/>, taking part in the community as <see cref="DemoShowcase.PublicName"/>, with the goals,
/// records, notes, excusals and pause of <see cref="DemoShowcase"/> relative to the run date, created as a whole with the
/// account (ADR 0013). The host runs it at every start, right after demo administration loading; no page offers it, and
/// an architecture rule keeps every HT.Ui type outside <c>HT.Ui.Operator</c> away from this service. The earlier demo
/// tasks are not changed by it (FR-011). Logs nothing.
/// </summary>
public sealed class DemoShowcaseService
{
    /// <summary>The demo email of the showcase account, in the reserved <c>example.com</c> domain.</summary>
    public const string DemoEmail = "demo23@example.com";

    private readonly IDemoShowcaseStore _demoShowcase;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;
    private readonly InstallationTimeZone _defaultZone;

    public DemoShowcaseService(
        IDemoShowcaseStore demoShowcase, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(demoShowcase);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _demoShowcase = demoShowcase;
        _accounts = accounts;
        _clock = clock;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// Checks the demo password as demo loading does, then creates <see cref="DemoEmail"/> when it has no account (looked
    /// up ignoring case), as a registered user with the demo password, no account name, the installation's default time
    /// zone and the supplied time as its creation time, taking part as <see cref="DemoShowcase.PublicName"/>, together
    /// with the goals, records, notes, excusals and pause of <see cref="DemoShowcase.For"/> for the run date R: the date
    /// of the supplied time, read once, in the default zone. "created" comes with "demo goals added" and "demo records
    /// added", also when goals were left out. An existing account, of either role, and a lost race on the email are
    /// reported as "already exists" and its data is neither read nor changed (ADR 0013); when another account holds the
    /// public display name nothing is created and the result is "public display name already taken". The results name
    /// the email and the result texts only (FR-003).
    /// </summary>
    public async Task<DemoShowcaseLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            return DemoShowcaseLoadingResult.NoPassword;
        }

        if (!PasswordRule.IsMet(demoPassword))
        {
            return DemoShowcaseLoadingResult.PasswordRuleNotMet;
        }

        var now = _clock.GetUtcNow();
        var zone = _defaultZone.Value;
        var runDate = zone.DateAt(now);

        // Stryker disable once Block,Statement : DemoEmail is a valid constant, so no test can reach the throw
        if (!Email.TryParse(DemoEmail, out var email))
        {
            throw new InvalidOperationException($"The demo email {DemoEmail} is not valid.");
        }

        if (await _accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false) is not null)
        {
            return DemoShowcaseLoadingResult.Loaded(DemoShowcaseAccountResult.AlreadyExists(email.Value));
        }

        // A registration or another start that takes the email in the meantime leaves its account as it is.
        var created = await _demoShowcase
            .CreateDemoShowcaseAccountAsync(
                email,
                demoPassword,
                new DemoAccountProfile(null, zone, now),
                DemoShowcase.PublicName,
                DemoShowcase.For(runDate),
                cancellationToken)
            .ConfigureAwait(false);
        return DemoShowcaseLoadingResult.Loaded(created switch
        {
            CreateDemoCommunityAccountOutcome.Created => DemoShowcaseAccountResult.Created(email.Value),
            CreateDemoCommunityAccountOutcome.EmailTaken => DemoShowcaseAccountResult.AlreadyExists(email.Value),
            CreateDemoCommunityAccountOutcome.DisplayNameTaken => DemoShowcaseAccountResult.DisplayNameTaken(email.Value),
            _ => throw new InvalidOperationException("The demo showcase store gave an unknown outcome."),
        });
    }
}
