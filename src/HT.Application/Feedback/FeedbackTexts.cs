using System.Globalization;
using HT.Application.Accounts;
using HT.Domain.Feedback;

namespace HT.Application.Feedback;

/// <summary>
/// The one source of the feedback texts (contracts/application-api.md "FeedbackService" and "FeedbackReviewService",
/// contracts/host.md "Send feedback", "Feedback tab" and "Shared texts"): the topics, the states, the results, the
/// FeedbackDialog's texts and the Feedback tab's labels, worded as the spec and the slice-11 states of
/// <c>design/components/FeedbackDialog.md</c> and <c>design/pages/PageAdminFeedback.md</c> give them. Pages build none
/// of them. Pure and culture-invariant: dates go through <see cref="DateTexts"/>. The first two refusals stay
/// <see cref="AccountTexts.NotSignedIn"/> and <see cref="AccountTexts.Deactivated"/>.
/// </summary>
public static class FeedbackTexts
{
    private const string Separator = " · ";

    // Topics (FR-001), in FR-001's order.

    /// <summary>The first topic.</summary>
    public const string SomethingDoesNotWork = "Something does not work";

    /// <summary>The second topic.</summary>
    public const string IdeaForTheApp = "Idea for the app";

    /// <summary>The third topic.</summary>
    public const string CatalogContent = "Catalog content";

    /// <summary>The fourth topic.</summary>
    public const string Other = "Other";

    /// <summary>The text of <paramref name="topic"/>; an undefined value throws.</summary>
    public static string TopicText(FeedbackTopic topic) => topic switch
    {
        FeedbackTopic.SomethingDoesNotWork => SomethingDoesNotWork,
        FeedbackTopic.IdeaForTheApp => IdeaForTheApp,
        FeedbackTopic.CatalogContent => CatalogContent,
        FeedbackTopic.Other => Other,
        _ => throw new ArgumentOutOfRangeException(nameof(topic), "The feedback topic is not defined."),
    };

    // States (FR-010, FR-012).

    /// <summary>The state word of an Open item.</summary>
    public const string OpenState = "Open";

    /// <summary>The state word of a Resolved item.</summary>
    public const string ResolvedState = "Resolved";

    /// <summary>The state word of <paramref name="state"/>; an undefined value throws.</summary>
    public static string StateText(FeedbackState state) => state switch
    {
        FeedbackState.Open => OpenState,
        FeedbackState.Resolved => ResolvedState,
        _ => throw new ArgumentOutOfRangeException(nameof(state), "The feedback state is not defined."),
    };

    // Send results (FR-002).

    /// <summary>FR-002 step 3: an administrator sends feedback (D-1).</summary>
    public const string NotRegisteredUser = "Feedback is for registered users.";

    /// <summary>FR-002 step 4: no topic, or one that is not defined.</summary>
    public const string TopicMissing = "Choose a topic.";

    /// <summary>FR-002 step 5: the message is empty or spaces only.</summary>
    public const string MessageMissing = "Enter a message.";

    /// <summary>FR-002 step 6: the message has more than 1000 characters after trimming.</summary>
    public const string MessageTooLong = "The message can have at most 1000 characters.";

    /// <summary>FR-002 step 7: the feedback was stored; the dialog's thank-you Notice.</summary>
    public const string Sent = "Thank you, your feedback was sent.";

    // Review results (FR-012, FR-013, FR-015).

    /// <summary>FR-015 step 3: a registered user reviews feedback.</summary>
    public const string NotAdministrator = "Only administrators can review feedback.";

    /// <summary>FR-015 step 4: no feedback has the identifier.</summary>
    public const string NotFound = "This feedback does not exist.";

    /// <summary>FR-012: marking a Resolved item resolved.</summary>
    public const string AlreadyResolved = "This feedback is already resolved.";

    /// <summary>FR-012: reopening an Open item.</summary>
    public const string AlreadyOpen = "This feedback is already open.";

    /// <summary>FR-012: the result of marking an item resolved.</summary>
    public const string Resolved = "Feedback resolved.";

    /// <summary>FR-012: the result of reopening an item.</summary>
    public const string Reopened = "Feedback reopened.";

    /// <summary>FR-013: the note has more than 500 characters after trimming.</summary>
    public const string NoteTooLong = "The note can have at most 500 characters.";

    /// <summary>FR-013: the result of saving (or removing) the note.</summary>
    public const string NoteSaved = "Note saved.";

    // "Send feedback" and the FeedbackDialog (HP-001, design/components/FeedbackDialog.md, "Slice 11 state").

    /// <summary>The Footer's button, the mobile menu's item and the dialog's title.</summary>
    public const string SendFeedback = "Send feedback";

    /// <summary>The dialog's sub line.</summary>
    public const string DialogSubtitle = "Admins read every message";

    /// <summary>The Topic select's label.</summary>
    public const string TopicLabel = "Topic";

    /// <summary>The Topic select's empty, disabled first option, selected on open (settled in T008).</summary>
    public const string ChooseTopic = "Choose a topic";

    /// <summary>The Message field's label.</summary>
    public const string MessageLabel = "Message";

    /// <summary>The Message field's placeholder.</summary>
    public const string MessagePlaceholder = "What happened, or what would help you?";

    /// <summary>The Message field's help.</summary>
    public const string MessageHelp = "Do not paste private notes. Admins see your account email with the message.";

    /// <summary>The dialog's primary button.</summary>
    public const string Send = "Send";

    /// <summary>The dialog's secondary button.</summary>
    public const string Cancel = "Cancel";

    // The Feedback tab (HP-003, design/pages/PageAdminFeedback.md, "Slice 11 state").

    /// <summary>The Admin Tabs' third tab, to <c>/admin/feedback</c>, with the Open count (HP-002).</summary>
    public const string FeedbackTab = "Feedback";

    /// <summary>The search field's placeholder and accessible name.</summary>
    public const string SearchLabel = "Search feedback";

    /// <summary>The <c>aria-label</c> of the filter's SegmentedControl.</summary>
    public const string FilterLabel = "Show";

    /// <summary>The filter's first choice, selected first (FR-010).</summary>
    public const string FilterOpen = "Open";

    /// <summary>The filter's second choice.</summary>
    public const string FilterResolved = "Resolved";

    /// <summary>The filter's third choice.</summary>
    public const string FilterAll = "All";

    /// <summary>The <c>aria-label</c> of the feedback table.</summary>
    public const string FeedbackTableLabel = "Feedback";

    /// <summary>The table's first column header: the date of sending.</summary>
    public const string DateColumn = "Date";

    /// <summary>The table's second column header: the topic.</summary>
    public const string TopicColumn = "Topic";

    /// <summary>The table's third column header: the sender's email.</summary>
    public const string FromColumn = "From";

    /// <summary>The table's fourth column header: the message on one line.</summary>
    public const string MessageColumn = "Message";

    /// <summary>The table's fifth column header: the state Tag.</summary>
    public const string StatusColumn = "Status";

    /// <summary>The table's five titled column headers, in their order; the action column has no title.</summary>
    public static IReadOnlyList<string> FeedbackColumns { get; } =
        [DateColumn, TopicColumn, FromColumn, MessageColumn, StatusColumn];

    /// <summary>The row action and the detail card's primary button on an Open item.</summary>
    public const string MarkResolved = "Mark resolved";

    /// <summary>The row action and the detail card's primary button on a Resolved item.</summary>
    public const string Reopen = "Reopen";

    /// <summary>The "Mark resolved" action's accessible name: "Mark resolved: Something does not work, 30 Oct".</summary>
    public static string ResolveActionName(FeedbackTopic topic, DateOnly sentOn) => ActionName(MarkResolved, topic, sentOn);

    /// <summary>The "Reopen" action's accessible name: "Reopen: Other, 21 Oct".</summary>
    public static string ReopenActionName(FeedbackTopic topic, DateOnly sentOn) => ActionName(Reopen, topic, sentOn);

    /// <summary>The <c>aria-label</c> of the selected row's detail card.</summary>
    public const string SelectedFeedbackLabel = "Selected feedback";

    /// <summary>The detail card's head line: "anna.k@example.com · 30 Oct, 18:42" (24-hour time).</summary>
    public static string SentLine(string senderEmail, DateOnly sentOn, TimeOnly sentAtTime)
    {
        ArgumentNullException.ThrowIfNull(senderEmail);
        // Stryker disable once String : equivalent, the invariant culture's default time format is also "HH:mm"
        var time = sentAtTime.ToString("HH:mm", CultureInfo.InvariantCulture);
        return senderEmail + Separator + DateTexts.DayMonth(sentOn) + ", " + time;
    }

    /// <summary>The internal note field's whole label, as one text.</summary>
    public const string InternalNoteLabel = InternalNoteName + " " + AdminsOnly;

    /// <summary>The first part of the note field's label.</summary>
    public const string InternalNoteName = "Internal note";

    /// <summary>The second part of the note field's label, shown muted.</summary>
    public const string AdminsOnly = "(admins only)";

    /// <summary>The note field's placeholder.</summary>
    public const string NotePlaceholder = "What was done";

    /// <summary>The detail card's secondary button.</summary>
    public const string SaveNote = "Save note";

    /// <summary>The EmptyState's title when the list is empty (settled in T005).</summary>
    public const string NoFeedback = "No feedback here";

    /// <summary>The EmptyState's text when the list is empty (settled in T005).</summary>
    public const string NoFeedbackText = "Feedback that registered users send appears here, newest first.";

    private static string ActionName(string action, FeedbackTopic topic, DateOnly sentOn) =>
        action + ": " + TopicText(topic) + ", " + DateTexts.DayMonth(sentOn);
}
