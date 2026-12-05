namespace HT.Application.Feedback;

/// <summary>
/// The one source of the feedback texts (contracts/host.md "Send feedback", "Feedback tab" and "Shared texts"). Pages
/// build none of them. Slice 11's T041 adds the Admin Tabs' label; T050 adds the topics, the dialog, the results and the
/// Feedback tab's texts.
/// </summary>
public static class FeedbackTexts
{
    /// <summary>The Admin Tabs' third tab, to <c>/admin/feedback</c>, with the Open count (HP-002).</summary>
    public const string FeedbackTab = "Feedback";
}
