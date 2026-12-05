using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Time;

namespace HT.Application.Operator;

/// <summary>
/// Demo administration loading (slice 11 FR-050, research R-12, ADR 0035): the demo accounts of
/// <see cref="DemoAdministration"/>, <c>demo19@example.com</c> to <c>demo22@example.com</c>, each created as a whole with
/// its deactivation and its feedback items dated relative to the run time (ADR 0013). The host runs it at every start,
/// right after demo suggestion loading; no page offers it, and an architecture rule keeps every HT.Ui type outside
/// <c>HT.Ui.Operator</c> away from this service. The earlier demo tasks are not changed by it. Logs nothing.
/// </summary>
public sealed class DemoAdministrationService
{
    private readonly IDemoAdministrationStore _demoAdministration;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;

    public DemoAdministrationService(IDemoAdministrationStore store, IAccountStore accounts, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        _demoAdministration = store;
        _accounts = accounts;
        _clock = clock;
    }

    /// <summary>
    /// Checks the demo password as demo loading does, then, for each account of <see cref="DemoAdministration.Accounts"/>
    /// for the run time T (the supplied time, read once), in order: an existing account of its email (looked up ignoring
    /// case, either role) is reported as "already exists" and its data is neither read nor changed (ADR 0013); otherwise
    /// the store creates it as a registered user with the demo password, no account name, the time zone
    /// <see cref="DemoAdministration.TimeZoneId"/>, T minus <see cref="DemoAdministration.RegisteredDaysBefore"/> days as
    /// its creation time, its deactivation and its feedback items with their times as T minus whole days, giving
    /// "created", or "already exists" for a lost race on the email. One account's result does not stop the others. The
    /// results name the email and the result text only.
    /// </summary>
    public async Task<DemoAdministrationLoadingResult> LoadAsync(string? demoPassword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            return DemoAdministrationLoadingResult.NoPassword;
        }

        if (!PasswordRule.IsMet(demoPassword))
        {
            return DemoAdministrationLoadingResult.PasswordRuleNotMet;
        }

        var now = _clock.GetUtcNow();
        // Stryker disable once Block,Statement : the zone is a valid constant, so no test can reach the throw
        if (!NamedTimeZone.TryParse(DemoAdministration.TimeZoneId, out var zone))
        {
            throw new InvalidOperationException("The demo administration time zone is not valid.");
        }

        var profile = new DemoAccountProfile(null, zone, now.AddDays(-DemoAdministration.RegisteredDaysBefore));
        var results = new List<DemoAdministrationAccountResult>();
        foreach (var account in DemoAdministration.Accounts)
        {
            results.Add(await LoadAccountAsync(account, demoPassword, profile, now, cancellationToken).ConfigureAwait(false));
        }

        return DemoAdministrationLoadingResult.Loaded(results);
    }

    private async Task<DemoAdministrationAccountResult> LoadAccountAsync(
        DemoAdministrationAccount account,
        string demoPassword,
        DemoAccountProfile profile,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Stryker disable once Block,Statement : the demo emails are valid constants, so no test can reach the throw
        if (!Email.TryParse(account.Email, out var email))
        {
            throw new InvalidOperationException("A demo administration email is not valid.");
        }

        if (await _accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false) is not null)
        {
            return DemoAdministrationAccountResult.AlreadyExists(email.Value);
        }

        var deactivation = account.Deactivation is { } d
            ? new DemoDeactivation(now.AddDays(-d.DaysBefore), ReasonOf(d.Reason))
            : null;
        var feedback = account.Feedback
            .Select(f => new DemoFeedback(f.Topic, MessageOf(f.Message), now.AddDays(-f.SentDaysBefore), f.Resolved, NoteOf(f.InternalNote)))
            .ToList();

        // A registration or another start that takes the email in the meantime leaves its account as it is.
        var created = await _demoAdministration
            .CreateDemoAdministrationAccountAsync(email, demoPassword, profile, deactivation, feedback, cancellationToken)
            .ConfigureAwait(false);
        return created switch
        {
            CreateDemoAdministrationAccountOutcome.Created => DemoAdministrationAccountResult.Created(email.Value),
            CreateDemoAdministrationAccountOutcome.AlreadyExists => DemoAdministrationAccountResult.AlreadyExists(email.Value),
            _ => throw new InvalidOperationException("The demo administration store gave an unknown outcome."),
        };
    }

    private static DeactivationReason ReasonOf(string text) =>
        DeactivationReason.TryCreate(text, out var reason, out _)
            ? reason
            : throw new InvalidOperationException("A demo deactivation reason fails the reason checks.");

    private static FeedbackMessage MessageOf(string text) =>
        FeedbackMessage.TryCreate(text, out var message, out _)
            ? message
            : throw new InvalidOperationException("A demo feedback message fails the message checks.");

    private static InternalNote? NoteOf(string? text) =>
        InternalNote.TryCreate(text, out var note, out _)
            ? note
            : throw new InvalidOperationException("A demo internal note fails the note checks.");
}
