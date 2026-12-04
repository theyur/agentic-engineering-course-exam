using HT.Application.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// The one source of the habit suggestion texts (research R-06; contracts/application-api.md "Texts" and
/// contracts/host.md "Shared texts"): the four refusals, the four state words, and the texts of the Suggest for catalog
/// action and dialog, the custom habit page's privacy card, the Admin Tabs and the Suggestions page, worded as the spec
/// and the slice-10 states of <c>design/components/SuggestDialog.md</c> and <c>design/pages/PageAdminSuggestions.md</c>
/// give them. Pages build none of them. Pure and culture-invariant: dates go through <see cref="DateTexts.DayMonth"/>,
/// category and intent words are the enum names. The access refusals stay <see cref="AccountTexts.NotSignedIn"/>,
/// <c>CustomHabitTexts.NotForAdministrators</c>, <c>CustomHabitTexts.NotFound</c>, <c>CatalogTexts.NotAdministrator</c>
/// and <c>CatalogTexts.NameTaken</c>.
/// </summary>
public static class SuggestionTexts
{
    private const string Separator = " · ";

    // Refusals (FR-007, FR-016).

    /// <summary>FR-007 step 4: the message has more than 500 characters after trimming.</summary>
    public const string MessageTooLong = "The message can have at most 500 characters.";

    /// <summary>FR-007 step 5: the custom habit already has a waiting suggestion (HP-010).</summary>
    public const string AlreadyWaiting = "This custom habit is already waiting for review.";

    /// <summary>FR-016 step 3: no suggestion with the identifier is waiting (decided, deleted or unknown).</summary>
    public const string NotWaiting = "This suggestion is not waiting for review.";

    /// <summary>FR-016 step 4 of a rejection: the reason has more than 500 characters after trimming.</summary>
    public const string ReasonTooLong = "The reason can have at most 500 characters.";

    // State words (FR-006, FR-017).

    /// <summary>The state of a custom habit with a waiting suggestion.</summary>
    public const string Suggested = "Suggested";

    /// <summary>The state and the decision of a suggestion approved and published.</summary>
    public const string PublishedInCatalog = "Published in catalog";

    /// <summary>The state and the decision of a suggestion saved as a Draft catalog habit.</summary>
    public const string Accepted = "Accepted";

    /// <summary>The state and the decision of a rejected suggestion.</summary>
    public const string NotAccepted = "Not accepted";

    /// <summary>The word of the owner's suggestion state (FR-006).</summary>
    public static string StatusText(HabitSuggestionStatusKind kind) => kind switch
    {
        HabitSuggestionStatusKind.Suggested => Suggested,
        HabitSuggestionStatusKind.PublishedInCatalog => PublishedInCatalog,
        HabitSuggestionStatusKind.Accepted => Accepted,
        HabitSuggestionStatusKind.NotAccepted => NotAccepted,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), "The suggestion state is not defined."),
    };

    /// <summary>The word of a decision in the Decided history (FR-017).</summary>
    public static string DecisionText(HabitSuggestionDecision decision) => decision switch
    {
        HabitSuggestionDecision.Published => PublishedInCatalog,
        HabitSuggestionDecision.SavedAsDraft => Accepted,
        HabitSuggestionDecision.Rejected => NotAccepted,
        _ => throw new ArgumentOutOfRangeException(nameof(decision), "The decision is not defined."),
    };

    // The action and the dialog (HP-002, design/components/SuggestDialog.md, "Slice 10 state").

    /// <summary>The ghost action on a custom-habit card, in the custom habit page's head and on the Profile.</summary>
    public const string SuggestAction = "Suggest for catalog";

    /// <summary>The action's accessible name: "Suggest Cold shower for catalog".</summary>
    public static string SuggestActionName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return "Suggest " + name + " for catalog";
    }

    /// <summary>The dialog's title.</summary>
    public const string DialogTitle = "Suggest for catalog";

    /// <summary>The dialog's sub line: "Custom habit · Cold shower".</summary>
    public static string DialogSubtitle(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return "Custom habit" + Separator + name;
    }

    /// <summary>The dialog's privacy text (FR-001, FR-020).</summary>
    public const string DialogPrivacy =
        "Administrators will see this habit's name, description, category, intent and icon, your message, and your "
        + "account name (or your email if you have no name). Your goals, records and notes stay private and unchanged.";

    /// <summary>The message field's label; <see cref="Optional"/> follows it in <c>ht-muted</c>.</summary>
    public const string MessageLabel = "Why is it useful for others?";

    /// <summary>The marker after the label of an optional field, in <c>ht-muted</c>, as the existing forms show it.</summary>
    public const string Optional = "(optional)";

    /// <summary>The dialog's primary button.</summary>
    public const string SendSuggestion = "Send suggestion";

    /// <summary>The secondary button of the Suggest for catalog and the Reject dialogs.</summary>
    public const string Cancel = "Cancel";

    /// <summary>The custom habit page's privacy card's added line (HP-003).</summary>
    public const string PrivacyLine =
        "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or "
        + "email. An administrator may publish an independent copy; your habit and goals stay private.";

    // The Admin Tabs (HP-004, design/pages/PageAdmin.md, "Slice 10 state").

    /// <summary>The <c>aria-label</c> of the Admin Tabs.</summary>
    public const string AdminTabsLabel = "Administration sections";

    /// <summary>The Admin Tabs' first tab, to <c>/admin</c>.</summary>
    public const string CatalogTab = "Catalog";

    /// <summary>The Admin Tabs' second tab, to <c>/admin/suggestions</c>.</summary>
    public const string SuggestionsTab = "Suggestions";

    // The Suggestions page (HP-005, design/pages/PageAdminSuggestions.md, "Slice 10 state").

    /// <summary>The queue's heading.</summary>
    public const string QueueHeading = "Waiting for review" + Separator + "oldest first";

    /// <summary>The date part of a queue row: "suggested 29 Oct".</summary>
    public static string SuggestedOn(DateOnly date) => "suggested " + DateTexts.DayMonth(date);

    /// <summary>A queue row's meta line: "Body · Build · suggested 29 Oct".</summary>
    public static string QueueMeta(Category category, Intent intent, DateOnly date) =>
        category.ToString() + Separator + intent.ToString() + Separator + SuggestedOn(date);

    /// <summary>The review card's heading.</summary>
    public const string ReviewHeading = "Review suggestion";

    /// <summary>The review card's line: "from Demo Hana · 29 Oct", the sender being the account name or else its email.</summary>
    public static string From(string sender, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return "from " + sender + Separator + DateTexts.DayMonth(date);
    }

    /// <summary>The review form's independence statement (FR-014).</summary>
    public const string Independence =
        "Publishing creates a new, independent catalog habit. The person's custom habit and goals are not changed or linked.";

    /// <summary>The review form's primary action.</summary>
    public const string ApprovePublish = "Approve & publish";

    /// <summary>The review form's secondary action; it creates a Draft catalog habit.</summary>
    public const string SaveAsDraft = "Save as draft";

    /// <summary>The review form's danger action, which opens the Reject dialog, and the dialog's danger button.</summary>
    public const string Reject = "Reject";

    /// <summary>The Reject dialog's title.</summary>
    public const string RejectTitle = "Reject this suggestion?";

    /// <summary>The Reject dialog's sub line: "Cold shower · from Bohdan · 29 Oct".</summary>
    public static string RejectSubtitle(string name, string sender, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name + Separator + From(sender, date);
    }

    /// <summary>The reason field's label; <see cref="Optional"/> follows it in <c>ht-muted</c>.</summary>
    public const string ReasonLabel = "Reason";

    /// <summary>The reason field's help.</summary>
    public const string ReasonHelp = "The person sees it with \"Not accepted\".";

    /// <summary>The text before the new catalog habit's linked name in the Notice after "Approve &amp; publish".</summary>
    public const string PublishedNoticeLead = "Published in catalog:";

    /// <summary>The text before the new catalog habit's linked name in the Notice after "Save as draft".</summary>
    public const string SavedAsDraftNoticeLead = "Saved as a draft:";

    /// <summary>The text after the linked name in both Notices.</summary>
    public const string NoticeEnd = ".";

    /// <summary>The Notice after "Approve &amp; publish": "Published in catalog: Cold shower.".</summary>
    public static string PublishedNotice(string name) => Notice(PublishedNoticeLead, name);

    /// <summary>The Notice after "Save as draft": "Saved as a draft: Cold shower.".</summary>
    public static string SavedAsDraftNotice(string name) => Notice(SavedAsDraftNoticeLead, name);

    /// <summary>The EmptyState's title with nothing waiting, in place of the grid.</summary>
    public const string NoSuggestionsWaiting = "No suggestions waiting";

    /// <summary>The EmptyState's text with nothing waiting.</summary>
    public const string NoSuggestionsWaitingText = "Habits that registered users suggest for the catalog appear here, oldest first.";

    /// <summary>The heading of the Decided section.</summary>
    public const string DecidedHeading = "Decided";

    /// <summary>The <c>aria-label</c> of the Decided table.</summary>
    public const string DecidedTableLabel = "Decided suggestions";

    /// <summary>The EmptyState's title with nothing decided, in place of the table.</summary>
    public const string NoDecidedSuggestions = "No decided suggestions";

    /// <summary>The EmptyState's text with nothing decided.</summary>
    public const string NoDecidedSuggestionsText = "Suggestions you publish, save as draft or reject are listed here.";

    /// <summary>The Decided table's first column header: the name as sent.</summary>
    public const string HabitColumn = "Habit";

    /// <summary>The Decided table's second column header: the sender.</summary>
    public const string FromColumn = "From";

    /// <summary>The Decided table's third column header: the date sent.</summary>
    public const string SentColumn = "Sent";

    /// <summary>The Decided table's fourth column header: the decision's word.</summary>
    public const string DecisionColumn = "Decision";

    /// <summary>The Decided table's fifth column header: the date decided.</summary>
    public const string DecidedColumn = "Decided";

    /// <summary>The Decided table's sixth column header: the rejection's reason.</summary>
    public const string ReasonColumn = "Reason";

    /// <summary>The Decided table's six column headers, in their order.</summary>
    public static IReadOnlyList<string> DecidedColumns { get; } =
        [HabitColumn, FromColumn, SentColumn, DecisionColumn, DecidedColumn, ReasonColumn];

    /// <summary>The Reason cell of a decided suggestion without a reason.</summary>
    public const string NoReason = "—";

    private static string Notice(string lead, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return lead + " " + name + NoticeEnd;
    }
}
