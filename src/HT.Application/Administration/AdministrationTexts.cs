using HT.Application.Accounts;

namespace HT.Application.Administration;

/// <summary>
/// The one source of the account administration texts (contracts/application-api.md "AccountAdministrationService",
/// contracts/host.md "Accounts tab" and "Shared texts"): the results, the state words, the Accounts tab's labels and
/// closing line, and the DeactivateDialog's texts, worded as the spec and the slice-11 states of
/// <c>design/pages/PageAdminAccounts.md</c> and <c>design/components/DeactivateDialog.md</c> give them. Pages build none
/// of them. Pure and culture-invariant: dates go through <see cref="DateTexts.DayMonthYear"/>. The first two refusals
/// stay <see cref="AccountTexts.NotSignedIn"/> and <see cref="AccountTexts.Deactivated"/>.
/// </summary>
public static class AdministrationTexts
{
    private const string Separator = " · ";

    // Results (FR-023 to FR-025).

    /// <summary>FR-025 step 3: a registered user lists, deactivates or reactivates accounts.</summary>
    public const string NotAdministrator = "Only administrators can manage accounts.";

    /// <summary>FR-025 step 4: no account has the identifier.</summary>
    public const string NotFound = "This account does not exist.";

    /// <summary>FR-025: deactivating an administrator account (D-3).</summary>
    public const string AdministratorAccount = "Administrator accounts cannot be deactivated.";

    /// <summary>FR-025: deactivating a deactivated account.</summary>
    public const string AlreadyDeactivated = "This account is already deactivated.";

    /// <summary>FR-025: reactivating an active account, an administrator account included.</summary>
    public const string AlreadyActive = "This account is already active.";

    /// <summary>FR-025: the reason is empty or spaces only.</summary>
    public const string ReasonMissing = "Enter a reason.";

    /// <summary>FR-025: the reason has more than 500 characters after trimming.</summary>
    public const string ReasonTooLong = "The reason can have at most 500 characters.";

    /// <summary>FR-023: the result of a deactivation.</summary>
    public const string AccountDeactivated = "Account deactivated.";

    /// <summary>FR-024: the result of a reactivation.</summary>
    public const string AccountReactivated = "Account reactivated.";

    // State words (FR-021).

    /// <summary>The state word of an active account.</summary>
    public const string ActiveState = "Active";

    /// <summary>The state word of a deactivated account.</summary>
    public const string DeactivatedState = "Deactivated";

    /// <summary>The community state of an active account whose participation is on.</summary>
    public const string TakingPart = "Taking part";

    /// <summary>The community state of an active account whose participation is off.</summary>
    public const string NotTakingPart = "Not taking part";

    /// <summary>The state word of <paramref name="state"/>.</summary>
    public static string StateText(AccountState state) => state switch
    {
        AccountState.Active => ActiveState,
        AccountState.Deactivated => DeactivatedState,
        _ => throw new ArgumentOutOfRangeException(nameof(state), "The account state is not defined."),
    };

    /// <summary>The community state of an active account: <see cref="TakingPart"/> or <see cref="NotTakingPart"/>.</summary>
    public static string CommunityStateText(bool takesPart) => takesPart ? TakingPart : NotTakingPart;

    // The Accounts tab (HP-004, design/pages/PageAdminAccounts.md, "Slice 11 state").

    /// <summary>The Admin Tabs' fourth tab, to <c>/admin/accounts</c>, with no count.</summary>
    public const string AccountsTab = "Accounts";

    /// <summary>The search field's placeholder and accessible name.</summary>
    public const string SearchLabel = "Search by email or public name";

    /// <summary>The <c>aria-label</c> of the filter's SegmentedControl.</summary>
    public const string FilterLabel = "Show";

    /// <summary>The filter's first choice, selected first.</summary>
    public const string FilterAll = "All";

    /// <summary>The filter's second choice.</summary>
    public const string FilterActive = "Active";

    /// <summary>The filter's third choice.</summary>
    public const string FilterDeactivated = "Deactivated";

    /// <summary>The <c>aria-label</c> of the accounts table.</summary>
    public const string AccountsTableLabel = "Registered accounts";

    /// <summary>The table's first column header: the email.</summary>
    public const string AccountColumn = "Account";

    /// <summary>The table's second column header: the public display name.</summary>
    public const string PublicNameColumn = "Public name";

    /// <summary>The table's third column header: the registration month.</summary>
    public const string JoinedColumn = "Joined";

    /// <summary>The table's fourth column header: the community state.</summary>
    public const string CommunityColumn = "Community";

    /// <summary>The table's fifth column header: the state Tag.</summary>
    public const string StatusColumn = "Status";

    /// <summary>The table's five titled column headers, in their order; the action column has no title.</summary>
    public static IReadOnlyList<string> AccountColumns { get; } =
        [AccountColumn, PublicNameColumn, JoinedColumn, CommunityColumn, StatusColumn];

    /// <summary>A cell with no value: no public name, no registration month, no community state.</summary>
    public const string None = "—";

    /// <summary>The line under a "Deactivated" Tag: "2 Dec 2026 · Offensive community display name.".</summary>
    public static string DeactivationLine(DateOnly deactivatedOn, string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return DateTexts.DayMonthYear(deactivatedOn) + Separator + reason;
    }

    /// <summary>The closing line under the table (FR-022).</summary>
    public const string ClosingLine =
        "Accounts show only sign-in and community data. Goals, records, notes and reports of a person are never shown here.";

    /// <summary>The EmptyState's title when no account is in the filter and search.</summary>
    public const string NoAccounts = "No accounts";

    /// <summary>The EmptyState's text when no account is in the filter and search.</summary>
    public const string NoAccountsText = "No registered account matches this filter and search.";

    /// <summary>The danger row action on an active account, and the dialog's danger button.</summary>
    public const string Deactivate = "Deactivate";

    /// <summary>The secondary row action on a deactivated account, and the dialog's primary button.</summary>
    public const string Reactivate = "Reactivate";

    /// <summary>The Deactivate action's accessible name: "Deactivate anna.k@example.com".</summary>
    public static string DeactivateActionName(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        return Deactivate + " " + email;
    }

    /// <summary>The Reactivate action's accessible name: "Reactivate spam.bot@example.com".</summary>
    public static string ReactivateActionName(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        return Reactivate + " " + email;
    }

    // The DeactivateDialog (HP-005, design/components/DeactivateDialog.md, "Slice 11 state").

    /// <summary>The Deactivate variant's title.</summary>
    public const string DeactivateTitle = "Deactivate account?";

    /// <summary>The Reactivate variant's title.</summary>
    public const string ReactivateTitle = "Reactivate account?";

    /// <summary>
    /// The Deactivate variant's sub line: the email and, only when the account list shows a public display name for the
    /// row, " · " and that name ("anna.k@example.com · Anna K.", or "chen.w@example.com").
    /// </summary>
    public static string DeactivateSubtitle(string email, string? publicDisplayName)
    {
        ArgumentNullException.ThrowIfNull(email);
        return string.IsNullOrEmpty(publicDisplayName) ? email : email + Separator + publicDisplayName;
    }

    /// <summary>The Deactivate variant's explanation.</summary>
    public const string DeactivateExplanation =
        "The person cannot sign in until you reactivate the account. Their data is kept, and they are removed from "
        + "community views while deactivated.";

    /// <summary>The Deactivate variant's required field's label.</summary>
    public const string ReasonLabel = "Reason";

    /// <summary>The Reason field's placeholder.</summary>
    public const string ReasonPlaceholder = "Required. Shown to administrators only.";

    /// <summary>The Reactivate variant's date line: "Deactivated 4 Dec 2026".</summary>
    public static string DeactivatedOnText(DateOnly deactivatedOn) => DeactivatedState + " " + DateTexts.DayMonthYear(deactivatedOn);

    /// <summary>The dialog's secondary button in both variants.</summary>
    public const string Cancel = "Cancel";
}
