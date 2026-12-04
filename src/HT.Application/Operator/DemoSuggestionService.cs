using HT.Application.Accounts;
using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// Demo suggestion loading (slice 10 FR-030, research R-09, ADR 0032): the demo accounts of <see cref="DemoSuggestions"/>,
/// <c>demo16@example.com</c> to <c>demo18@example.com</c>, each created as a whole with its custom habits, its habit
/// suggestions dated relative to the run time and the catalog habits its decided suggestions created (ADR 0013). The
/// host runs it at every start, right after demo community loading; no page offers it, and an architecture rule keeps
/// every HT.Ui type outside <c>HT.Ui.Operator</c> away from this service. The earlier demo tasks are not changed by it.
/// Logs nothing.
/// </summary>
public sealed class DemoSuggestionService
{
    private readonly IDemoSuggestionStore _demoSuggestions;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;
    private readonly InstallationTimeZone _defaultZone;

    public DemoSuggestionService(
        IDemoSuggestionStore store, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _demoSuggestions = store;
        _accounts = accounts;
        _clock = clock;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// Checks the demo password as demo loading does, then, for each account of <see cref="DemoSuggestions.For"/> for
    /// the run time T (the supplied time, read once), in order: an existing account of its email (looked up ignoring
    /// case, either role) is reported as "already exists" and its data is neither read nor changed (ADR 0013); otherwise
    /// the store creates it as a registered user with the demo password, its account name, the installation's default
    /// time zone and T as its creation time, giving "created" with "demo custom habits added" and "demo suggestions
    /// added", "already exists" for a lost race on the email, or "catalog habit name already taken" when a catalog
    /// habit already has a name its decisions would create. One account's result does not stop the others. The results
    /// name the email and the result texts only.
    /// </summary>
    public async Task<DemoSuggestionLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            return DemoSuggestionLoadingResult.NoPassword;
        }

        if (!PasswordRule.IsMet(demoPassword))
        {
            return DemoSuggestionLoadingResult.PasswordRuleNotMet;
        }

        var now = _clock.GetUtcNow();
        var zone = _defaultZone.Value;
        var results = new List<DemoSuggestionAccountResult>();
        foreach (var account in DemoSuggestions.For(now))
        {
            var profile = new DemoAccountProfile(account.Name, zone, now);
            results.Add(await LoadAccountAsync(account, demoPassword, profile, cancellationToken).ConfigureAwait(false));
        }

        return DemoSuggestionLoadingResult.Loaded(results);
    }

    private async Task<DemoSuggestionAccountResult> LoadAccountAsync(
        DemoSuggesterAccount account, string demoPassword, DemoAccountProfile profile, CancellationToken cancellationToken)
    {
        // Stryker disable once Block,Statement : the demo emails are valid constants, so no test can reach the throw
        if (!Email.TryParse(account.Email, out var email))
        {
            throw new InvalidOperationException("A demo suggester email is not valid.");
        }

        if (await _accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false) is not null)
        {
            return DemoSuggestionAccountResult.AlreadyExists(email.Value);
        }

        // A registration or another start that takes the email in the meantime leaves its account as it is.
        var created = await _demoSuggestions
            .CreateDemoSuggesterAsync(email, demoPassword, profile, account.Habits, cancellationToken)
            .ConfigureAwait(false);
        return created switch
        {
            CreateDemoSuggesterOutcome.Created => DemoSuggestionAccountResult.Created(email.Value),
            CreateDemoSuggesterOutcome.EmailTaken => DemoSuggestionAccountResult.AlreadyExists(email.Value),
            CreateDemoSuggesterOutcome.CatalogHabitNameTaken => DemoSuggestionAccountResult.CatalogHabitNameTaken(email.Value),
            _ => throw new InvalidOperationException("The demo suggestion store gave an unknown outcome."),
        };
    }
}
