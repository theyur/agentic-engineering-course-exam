using HT.Domain.Accounts;

namespace HT.Application.Administration;

/// <summary>
/// One registered-user account as <see cref="IAccountAdministrationStore.ListRegisteredAsync"/> returns it (data-model.md
/// "Store records", research R-09). The stored time zone serves only to compute the registration month and never leaves
/// <c>AccountAdministrationService</c>, which maps the record to <see cref="AccountListEntry"/>. No account name, no role,
/// nothing of goals, records, notes or figures.
/// </summary>
/// <param name="Id">The account's identifier.</param>
/// <param name="Email">The account's email.</param>
/// <param name="CreatedAt">When the account was created; null for accounts created before slice 4.</param>
/// <param name="StoredTimeZone">The stored named time zone; null for none (the installation's default applies).</param>
/// <param name="Deactivation">The deactivation; null while Active.</param>
/// <param name="TakesPartInCommunity">The consent to community comparison.</param>
/// <param name="PublicDisplayName">The kept public display name; null until the first opt-in.</param>
public sealed record RegisteredAccountRecord(
    AccountId Id,
    Email Email,
    DateTimeOffset? CreatedAt,
    string? StoredTimeZone,
    AccountDeactivation? Deactivation,
    bool TakesPartInCommunity,
    string? PublicDisplayName);
