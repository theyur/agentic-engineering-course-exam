using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Time;

namespace HT.Application.Administration;

/// <summary>
/// The administrator's account administration (FR-020 to FR-026; research R-02, R-09, R-11; ADR 0033). Every member
/// checks, in FR-025's order, a signed-in acting user with a stored account, an active acting account, then the stored
/// administrator role, before any administration store call; the acting account comes from one read of its own
/// identifier (<see cref="ActingAccountCheck"/>), whose stored zone gives the deactivation dates. <see cref="DeactivateAsync"/>
/// and <see cref="ReactivateAsync"/> take the target's identifier, ADR 0033's named exception, and return no data of the
/// target. Logs nothing (HP-010).
/// </summary>
public sealed class AccountAdministrationService
{
    private readonly IAccountAdministrationStore _administration;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;
    private readonly InstallationTimeZone _defaultZone;

    public AccountAdministrationService(
        IAccountAdministrationStore administration, IAccountStore accounts, TimeProvider clock, InstallationTimeZone defaultZone)
    {
        ArgumentNullException.ThrowIfNull(administration);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(defaultZone);
        _administration = administration;
        _accounts = accounts;
        _clock = clock;
        _defaultZone = defaultZone;
    }

    /// <summary>
    /// The registered users (never administrators) in <paramref name="filter"/> (FR-020, FR-021), in email order as the
    /// store gives them, those matching <paramref name="search"/>: trimmed, ignoring case, contained in the email or in
    /// the public display name the list shows; a search of only spaces is ignored. Each entry has the registration month
    /// in the account's own zone, the deactivation date in the acting administrator's zone, the public display name only
    /// while participation is on, and the community state only while active.
    /// </summary>
    public async Task<AccountListResult> ListAsync(
        ActingUser actingUser, AccountStateFilter filter, string? search, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, administrator) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return AccountListResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => AccountListOutcome.NotSignedIn,
                    Access.Deactivated => AccountListOutcome.Deactivated,
                    _ => AccountListOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        var zone = ZoneOf(administrator!.StoredTimeZone);
        var rows = await _administration.ListRegisteredAsync(filter, cancellationToken).ConfigureAwait(false);
        var text = search?.Trim();
        return AccountListResult.Found(rows
            .Where(r => string.IsNullOrEmpty(text) || Matches(r, text))
            .Select(r => Entry(r, zone))
            .ToList());
    }

    /// <summary>
    /// Deactivates a registered user (FR-023, FR-025): after the access checks, an unknown account, an administrator
    /// account, an already deactivated account, then the reason (1 to 500 characters after trimming); the account then
    /// becomes Deactivated with the supplied time and the trimmed reason. A lost race maps to the same refusals.
    /// </summary>
    public async Task<AccountDeactivateResult> DeactivateAsync(
        ActingUser actingUser, AccountId account, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return AccountDeactivateResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => AccountDeactivateOutcome.NotSignedIn,
                    Access.Deactivated => AccountDeactivateOutcome.Deactivated,
                    _ => AccountDeactivateOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        var target = await _administration.FindTargetAsync(account, cancellationToken).ConfigureAwait(false);
        if (target is null)
        {
            return NotFoundDeactivation();
        }

        if (target.Role == Role.Administrator)
        {
            return AccountDeactivateResult.Refused(AccountDeactivateOutcome.AdministratorAccount, AdministrationTexts.AdministratorAccount);
        }

        if (target.IsDeactivated)
        {
            return AlreadyDeactivated();
        }

        if (!DeactivationReason.TryCreate(reason, out var checkedReason, out var problem))
        {
            return problem == DeactivationReasonProblem.TooLong
                ? AccountDeactivateResult.Refused(AccountDeactivateOutcome.ReasonTooLong, AdministrationTexts.ReasonTooLong)
                : AccountDeactivateResult.Refused(AccountDeactivateOutcome.ReasonMissing, AdministrationTexts.ReasonMissing);
        }

        var changed = await _administration
            .TryDeactivateAsync(account, _clock.GetUtcNow(), checkedReason, cancellationToken)
            .ConfigureAwait(false);
        return changed switch
        {
            AccountStateChangeOutcome.Changed => AccountDeactivateResult.AccountDeactivated,
            AccountStateChangeOutcome.NotFound => NotFoundDeactivation(),
            AccountStateChangeOutcome.Administrator =>
                AccountDeactivateResult.Refused(AccountDeactivateOutcome.AdministratorAccount, AdministrationTexts.AdministratorAccount),

            // A lost race: another administrator deactivated the account first (and, at the latest, it was reactivated
            // again before the store's second read).
            _ => AlreadyDeactivated(),
        };
    }

    /// <summary>
    /// Reactivates a deactivated registered user (FR-024, FR-025): after the access checks, an unknown account, then an
    /// active account (an administrator account is always active); the account then becomes Active with its stored
    /// reason and date cleared. A lost race maps to the same refusals.
    /// </summary>
    public async Task<AccountReactivateResult> ReactivateAsync(
        ActingUser actingUser, AccountId account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var (refusal, _) = await AccessAsync(actingUser, cancellationToken).ConfigureAwait(false);
        if (refusal is { } refused)
        {
            return AccountReactivateResult.Refused(
                refused switch
                {
                    Access.NotSignedIn => AccountReactivateOutcome.NotSignedIn,
                    Access.Deactivated => AccountReactivateOutcome.Deactivated,
                    _ => AccountReactivateOutcome.NotAdministrator,
                },
                MessageOf(refused));
        }

        var target = await _administration.FindTargetAsync(account, cancellationToken).ConfigureAwait(false);
        if (target is null)
        {
            return NotFoundReactivation();
        }

        if (target.Role == Role.Administrator || !target.IsDeactivated)
        {
            return AlreadyActive();
        }

        var changed = await _administration.TryReactivateAsync(account, cancellationToken).ConfigureAwait(false);
        return changed switch
        {
            AccountStateChangeOutcome.Changed => AccountReactivateResult.Reactivated,
            AccountStateChangeOutcome.NotFound => NotFoundReactivation(),

            // A lost race: another administrator reactivated the account first.
            _ => AlreadyActive(),
        };
    }

    private enum Access
    {
        NotSignedIn,
        Deactivated,
        NotAdministrator,
    }

    /// <summary>
    /// FR-025 steps 1 to 3 from one read of the acting user's own account: no account identifier or no stored account is
    /// not signed in, a deactivated account is refused, and the stored role must be Administrator. Gives the stored
    /// administrator account when every check passes.
    /// </summary>
    private async Task<(Access? Refusal, Account? Administrator)> AccessAsync(ActingUser actingUser, CancellationToken cancellationToken)
    {
        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        return acting.State switch
        {
            ActingAccountState.Active when acting.Account!.Role == Role.Administrator => (null, acting.Account),
            ActingAccountState.Active => (Access.NotAdministrator, null),
            ActingAccountState.Deactivated => (Access.Deactivated, null),
            _ => (Access.NotSignedIn, null),
        };
    }

    private static string MessageOf(Access refusal) => refusal switch
    {
        Access.NotSignedIn => AccountTexts.NotSignedIn,
        Access.Deactivated => AccountTexts.Deactivated,
        _ => AdministrationTexts.NotAdministrator,
    };

    private static AccountDeactivateResult NotFoundDeactivation() =>
        AccountDeactivateResult.Refused(AccountDeactivateOutcome.NotFound, AdministrationTexts.NotFound);

    private static AccountDeactivateResult AlreadyDeactivated() =>
        AccountDeactivateResult.Refused(AccountDeactivateOutcome.AlreadyDeactivated, AdministrationTexts.AlreadyDeactivated);

    private static AccountReactivateResult NotFoundReactivation() =>
        AccountReactivateResult.Refused(AccountReactivateOutcome.NotFound, AdministrationTexts.NotFound);

    private static AccountReactivateResult AlreadyActive() =>
        AccountReactivateResult.Refused(AccountReactivateOutcome.AlreadyActive, AdministrationTexts.AlreadyActive);

    /// <summary>FR-020's search: the email, or the public display name only while the list shows it.</summary>
    private static bool Matches(RegisteredAccountRecord row, string text) =>
        row.Email.Value.Contains(text, StringComparison.OrdinalIgnoreCase)
        || (ShownName(row) is { } name && name.Contains(text, StringComparison.OrdinalIgnoreCase));

    /// <summary>The public display name while participation is on, also while deactivated (FR-021, FR-034); null otherwise.</summary>
    private static string? ShownName(RegisteredAccountRecord row) => row.TakesPartInCommunity ? row.PublicDisplayName : null;

    private AccountListEntry Entry(RegisteredAccountRecord row, NamedTimeZone administratorZone)
    {
        DateOnly? month = null;
        if (row.CreatedAt is { } createdAt)
        {
            var created = ZoneOf(row.StoredTimeZone).DateAt(createdAt);
            month = new DateOnly(created.Year, created.Month, 1);
        }

        var state = row.Deactivation is null ? AccountState.Active : AccountState.Deactivated;
        return new AccountListEntry(
            row.Id,
            row.Email.Value,
            month,
            month is { } first ? DateTexts.MonthYear(first) : null,
            state,
            AdministrationTexts.StateText(state),
            row.Deactivation is { } deactivation ? administratorZone.DateAt(deactivation.At) : null,
            row.Deactivation?.Reason.Value,
            ShownName(row),
            row.Deactivation is null ? AdministrationTexts.CommunityStateText(row.TakesPartInCommunity) : null);
    }

    /// <summary>A stored named time zone, or the installation's default for none (as slice 4's "member since").</summary>
    private NamedTimeZone ZoneOf(string? storedTimeZone) =>
        NamedTimeZone.TryParse(storedTimeZone, out var zone) ? zone : _defaultZone.Value;
}
