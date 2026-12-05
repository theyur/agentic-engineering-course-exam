using HT.Application.Feedback;
using HT.Domain.Feedback;

namespace HT.UnitTests.Application.Feedback;

/// <summary>
/// The shared feedback texts (specs/012 T050; FR-001, FR-002, FR-010, FR-012, FR-013, FR-015, HP-001, HP-003;
/// contracts/host.md "Shared texts"): every constant as the spec and the slice-11 design states word it, the topic and
/// state words, the built texts, and the same texts under cultures other than the invariant one.
/// </summary>
public sealed class FeedbackTextsTests
{
    private static readonly DateOnly October30 = new(2026, 10, 30);

    public static TheoryData<string, string> Constants => new()
    {
        { FeedbackTexts.SomethingDoesNotWork, "Something does not work" },
        { FeedbackTexts.IdeaForTheApp, "Idea for the app" },
        { FeedbackTexts.CatalogContent, "Catalog content" },
        { FeedbackTexts.Other, "Other" },
        { FeedbackTexts.OpenState, "Open" },
        { FeedbackTexts.ResolvedState, "Resolved" },
        { FeedbackTexts.NotRegisteredUser, "Feedback is for registered users." },
        { FeedbackTexts.TopicMissing, "Choose a topic." },
        { FeedbackTexts.MessageMissing, "Enter a message." },
        { FeedbackTexts.MessageTooLong, "The message can have at most 1000 characters." },
        { FeedbackTexts.Sent, "Thank you, your feedback was sent." },
        { FeedbackTexts.NotAdministrator, "Only administrators can review feedback." },
        { FeedbackTexts.NotFound, "This feedback does not exist." },
        { FeedbackTexts.AlreadyResolved, "This feedback is already resolved." },
        { FeedbackTexts.AlreadyOpen, "This feedback is already open." },
        { FeedbackTexts.Resolved, "Feedback resolved." },
        { FeedbackTexts.Reopened, "Feedback reopened." },
        { FeedbackTexts.NoteTooLong, "The note can have at most 500 characters." },
        { FeedbackTexts.NoteSaved, "Note saved." },
        { FeedbackTexts.SendFeedback, "Send feedback" },
        { FeedbackTexts.DialogSubtitle, "Admins read every message" },
        { FeedbackTexts.TopicLabel, "Topic" },
        { FeedbackTexts.ChooseTopic, "Choose a topic" },
        { FeedbackTexts.MessageLabel, "Message" },
        { FeedbackTexts.MessagePlaceholder, "What happened, or what would help you?" },
        { FeedbackTexts.MessageHelp, "Do not paste private notes. Admins see your account email with the message." },
        { FeedbackTexts.Send, "Send" },
        { FeedbackTexts.Cancel, "Cancel" },
        { FeedbackTexts.FeedbackTab, "Feedback" },
        { FeedbackTexts.SearchLabel, "Search feedback" },
        { FeedbackTexts.FilterLabel, "Show" },
        { FeedbackTexts.FilterOpen, "Open" },
        { FeedbackTexts.FilterResolved, "Resolved" },
        { FeedbackTexts.FilterAll, "All" },
        { FeedbackTexts.FeedbackTableLabel, "Feedback" },
        { FeedbackTexts.DateColumn, "Date" },
        { FeedbackTexts.TopicColumn, "Topic" },
        { FeedbackTexts.FromColumn, "From" },
        { FeedbackTexts.MessageColumn, "Message" },
        { FeedbackTexts.StatusColumn, "Status" },
        { FeedbackTexts.MarkResolved, "Mark resolved" },
        { FeedbackTexts.Reopen, "Reopen" },
        { FeedbackTexts.SelectedFeedbackLabel, "Selected feedback" },
        { FeedbackTexts.InternalNoteLabel, "Internal note (admins only)" },
        { FeedbackTexts.InternalNoteName, "Internal note" },
        { FeedbackTexts.AdminsOnly, "(admins only)" },
        { FeedbackTexts.NotePlaceholder, "What was done" },
        { FeedbackTexts.SaveNote, "Save note" },
        { FeedbackTexts.NoFeedback, "No feedback here" },
        { FeedbackTexts.NoFeedbackText, "Feedback that registered users send appears here, newest first." },
    };

    [Theory]
    [MemberData(nameof(Constants))]
    public void EachConstantIsTheSpecsText(string actual, string expected) => Assert.Equal(expected, actual);

    [Theory]
    [InlineData(FeedbackTopic.SomethingDoesNotWork, "Something does not work")]
    [InlineData(FeedbackTopic.IdeaForTheApp, "Idea for the app")]
    [InlineData(FeedbackTopic.CatalogContent, "Catalog content")]
    [InlineData(FeedbackTopic.Other, "Other")]
    public void EachTopicHasItsText(FeedbackTopic topic, string expected) => Assert.Equal(expected, FeedbackTexts.TopicText(topic));

    [Fact]
    public void AnUndefinedTopicHasNoText() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeedbackTexts.TopicText((FeedbackTopic)4));

    [Theory]
    [InlineData(FeedbackState.Open, "Open")]
    [InlineData(FeedbackState.Resolved, "Resolved")]
    public void EachStateHasItsWord(FeedbackState state, string expected) => Assert.Equal(expected, FeedbackTexts.StateText(state));

    [Fact]
    public void AnUndefinedStateHasNoWord() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeedbackTexts.StateText((FeedbackState)2));

    [Fact]
    public void TheColumnsAreTheFiveHeadersInOrder() =>
        Assert.Equal(["Date", "Topic", "From", "Message", "Status"], FeedbackTexts.FeedbackColumns);

    [Fact]
    public void TheActionsAccessibleNamesIncludeTheTopicAndTheDate()
    {
        Assert.Equal("Mark resolved: Something does not work, 30 Oct", FeedbackTexts.ResolveActionName(FeedbackTopic.SomethingDoesNotWork, October30));
        Assert.Equal("Reopen: Other, 21 Oct", FeedbackTexts.ReopenActionName(FeedbackTopic.Other, new DateOnly(2026, 10, 21)));
    }

    [Fact]
    public void TheSentLineNamesTheSenderTheDateAndThe24HourTime()
    {
        Assert.Equal("anna.k@example.com · 30 Oct, 18:42", FeedbackTexts.SentLine("anna.k@example.com", October30, new TimeOnly(18, 42)));
        Assert.Equal("anna.k@example.com · 1 Dec, 07:05", FeedbackTexts.SentLine("anna.k@example.com", new DateOnly(2026, 12, 1), new TimeOnly(7, 5)));
    }

    [Theory]
    [InlineData("ar-SA")]
    [InlineData("th-TH")]
    [InlineData("uk-UA")]
    public void TextsStayTheSameUnderAnotherCulture(string culture)
    {
        using var scope = new CultureScope(culture);

        Assert.Equal("anna.k@example.com · 30 Oct, 18:42", FeedbackTexts.SentLine("anna.k@example.com", October30, new TimeOnly(18, 42)));
        Assert.Equal("Reopen: Catalog content, 30 Oct", FeedbackTexts.ReopenActionName(FeedbackTopic.CatalogContent, October30));
    }
}
