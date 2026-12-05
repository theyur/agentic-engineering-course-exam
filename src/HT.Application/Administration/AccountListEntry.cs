using HT.Domain.Accounts;

namespace HT.Application.Administration;

/// <summary>
/// One registered-user account in the administrator's account list (FR-021, FR-022, research R-11; ADR 0033): only the
/// values ADR 0033 lets cross to administrators. No account name, time zone, goal, record, note, custom habit, figure,
/// band or consistency. Pinned by <c>AdministrationViewMemberTests</c>.
/// </summary>
/// <param name="Id">The account's identifier, which deactivate and reactivate take.</param>
/// <param name="Email">The account's email.</param>
/// <param name="RegisteredMonth">The first day of the registration month in the account's own time zone; null without a creation time.</param>
/// <param name="RegisteredMonthText">The registration month, "November 2026"; null without a creation time.</param>
/// <param name="State">Active or Deactivated.</param>
/// <param name="StateText">"Active" or "Deactivated".</param>
/// <param name="DeactivatedOn">The date of the deactivation in the acting administrator's time zone; null while Active.</param>
/// <param name="DeactivationReason">The deactivation's reason; null while Active.</param>
/// <param name="PublicDisplayName">The public display name while participation is on, also while deactivated; null otherwise.</param>
/// <param name="CommunityStateText">"Taking part" or "Not taking part" while Active; null while Deactivated.</param>
public sealed record AccountListEntry(
    AccountId Id,
    string Email,
    DateOnly? RegisteredMonth,
    string? RegisteredMonthText,
    AccountState State,
    string StateText,
    DateOnly? DeactivatedOn,
    string? DeactivationReason,
    string? PublicDisplayName,
    string? CommunityStateText);
