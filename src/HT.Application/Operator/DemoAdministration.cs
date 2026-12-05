using HT.Application.Feedback;
using HT.Domain.Feedback;

namespace HT.Application.Operator;

/// <summary>
/// The demo data of demo administration loading (slice 11 FR-050, research R-12, ADR 0035): the four accounts
/// <c>demo19@example.com</c> to <c>demo22@example.com</c>, each a registered user with no account name, the time zone
/// <see cref="TimeZoneId"/>, registered <see cref="RegisteredDaysBefore"/> days before the run and not taking part in the
/// community; <c>demo19</c> deactivated, <c>demo20</c> to <c>demo22</c> with three Open and one Resolved feedback item.
/// Times are whole-day offsets before the run time T: "k days before" is <c>T.AddDays(-k)</c>, which
/// <see cref="DemoAdministrationService"/> computes. The texts are the spec's, word for word; the smoke check takes its
/// expected feedback, reason and note from here (HP-008), with the words of <see cref="FeedbackTexts"/>, so no expected
/// text is typed twice. Pure data; none of its texts is ever logged (HP-010).
/// </summary>
public static class DemoAdministration
{
    /// <summary>The deactivated demo account (FR-050; smoke check 12's line and its refused sign-in).</summary>
    public const string DeactivatedEmail = "demo19@example.com";

    /// <summary>The time zone of every demo administration account (FR-050).</summary>
    public const string TimeZoneId = "Europe/Kyiv";

    /// <summary>How many whole days before the run every demo administration account is registered (FR-050).</summary>
    public const int RegisteredDaysBefore = 10;

    /// <summary>The reason of the deactivation of <c>demo19</c> (FR-050).</summary>
    public const string DeactivationReasonText = "Demo: misuse of the community display name.";

    /// <summary>The internal note of the Resolved feedback item of <c>demo20</c> (FR-050).</summary>
    public const string ResolvedNote = "No action needed.";

    private const string Demo20 = "demo20@example.com";
    private const string Demo21 = "demo21@example.com";
    private const string Demo22 = "demo22@example.com";

    /// <summary>The four demo emails of FR-050, in creation order: <c>demo19@example.com</c> to <c>demo22@example.com</c>.</summary>
    public static IReadOnlyList<string> Emails { get; } = [DeactivatedEmail, Demo20, Demo21, Demo22];

    /// <summary>The four accounts of FR-050, in the order of <see cref="Emails"/>.</summary>
    public static IReadOnlyList<DemoAdministrationAccount> Accounts { get; } =
    [
        new(DeactivatedEmail, (1, DeactivationReasonText), []),
        new(Demo20, null,
        [
            (FeedbackTopic.SomethingDoesNotWork, "The Record button on Today does nothing on my phone.", 1, false, null),
            (FeedbackTopic.Other, "Thanks, a calm and clear app.", 8, true, ResolvedNote),
        ]),
        new(Demo21, null,
        [
            (FeedbackTopic.IdeaForTheApp, "Could the week start on Sunday for me?", 2, false, null),
        ]),
        new(Demo22, null,
        [
            (FeedbackTopic.CatalogContent, "Please add Stretching to the catalog.", 3, false, null),
        ]),
    ];
}
