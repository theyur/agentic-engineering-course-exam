using HT.Application.Suggestions;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.UnitTests.Application.Suggestions;

/// <summary>
/// The shared habit suggestion texts (research R-06; contracts/application-api.md "Texts", contracts/host.md "Shared
/// texts"): every constant as the spec, the contracts and the slice-10 design states word it, the state and decision
/// words, the built texts, and the same dates under cultures other than the invariant one.
/// </summary>
public sealed class SuggestionTextsTests
{
    private static readonly DateOnly October29 = new(2026, 10, 29);

    public static TheoryData<string, string> Constants => new()
    {
        { SuggestionTexts.MessageTooLong, "The message can have at most 500 characters." },
        { SuggestionTexts.AlreadyWaiting, "This custom habit is already waiting for review." },
        { SuggestionTexts.NotWaiting, "This suggestion is not waiting for review." },
        { SuggestionTexts.ReasonTooLong, "The reason can have at most 500 characters." },
        { SuggestionTexts.Suggested, "Suggested" },
        { SuggestionTexts.PublishedInCatalog, "Published in catalog" },
        { SuggestionTexts.Accepted, "Accepted" },
        { SuggestionTexts.NotAccepted, "Not accepted" },
        { SuggestionTexts.SuggestAction, "Suggest for catalog" },
        { SuggestionTexts.DialogTitle, "Suggest for catalog" },
        {
            SuggestionTexts.DialogPrivacy,
            "Administrators will see this habit's name, description, category, intent and icon, your message, and your account name (or your email if you have no name). Your goals, records and notes stay private and unchanged."
        },
        { SuggestionTexts.MessageLabel, "Why is it useful for others?" },
        { SuggestionTexts.Optional, "(optional)" },
        { SuggestionTexts.SendSuggestion, "Send suggestion" },
        { SuggestionTexts.Cancel, "Cancel" },
        {
            SuggestionTexts.PrivacyLine,
            "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or email. An administrator may publish an independent copy; your habit and goals stay private."
        },
        { SuggestionTexts.AdminTabsLabel, "Administration sections" },
        { SuggestionTexts.CatalogTab, "Catalog" },
        { SuggestionTexts.SuggestionsTab, "Suggestions" },
        { SuggestionTexts.QueueHeading, "Waiting for review · oldest first" },
        { SuggestionTexts.ReviewHeading, "Review suggestion" },
        {
            SuggestionTexts.Independence,
            "Publishing creates a new, independent catalog habit. The person's custom habit and goals are not changed or linked."
        },
        { SuggestionTexts.ApprovePublish, "Approve & publish" },
        { SuggestionTexts.SaveAsDraft, "Save as draft" },
        { SuggestionTexts.Reject, "Reject" },
        { SuggestionTexts.RejectTitle, "Reject this suggestion?" },
        { SuggestionTexts.ReasonLabel, "Reason" },
        { SuggestionTexts.ReasonHelp, "The person sees it with \"Not accepted\"." },
        { SuggestionTexts.PublishedNoticeLead, "Published in catalog:" },
        { SuggestionTexts.SavedAsDraftNoticeLead, "Saved as a draft:" },
        { SuggestionTexts.NoticeEnd, "." },
        { SuggestionTexts.NoSuggestionsWaiting, "No suggestions waiting" },
        { SuggestionTexts.NoSuggestionsWaitingText, "Habits that registered users suggest for the catalog appear here, oldest first." },
        { SuggestionTexts.DecidedHeading, "Decided" },
        { SuggestionTexts.DecidedTableLabel, "Decided suggestions" },
        { SuggestionTexts.NoDecidedSuggestions, "No decided suggestions" },
        { SuggestionTexts.NoDecidedSuggestionsText, "Suggestions you publish, save as draft or reject are listed here." },
        { SuggestionTexts.HabitColumn, "Habit" },
        { SuggestionTexts.FromColumn, "From" },
        { SuggestionTexts.SentColumn, "Sent" },
        { SuggestionTexts.DecisionColumn, "Decision" },
        { SuggestionTexts.DecidedColumn, "Decided" },
        { SuggestionTexts.ReasonColumn, "Reason" },
        { SuggestionTexts.NoReason, "—" },
    };

    [Theory]
    [MemberData(nameof(Constants))]
    public void EachConstantIsTheSpecsText(string actual, string expected) => Assert.Equal(expected, actual);

    [Theory]
    [InlineData(HabitSuggestionStatusKind.Suggested, "Suggested")]
    [InlineData(HabitSuggestionStatusKind.PublishedInCatalog, "Published in catalog")]
    [InlineData(HabitSuggestionStatusKind.Accepted, "Accepted")]
    [InlineData(HabitSuggestionStatusKind.NotAccepted, "Not accepted")]
    public void EachStateHasItsWord(HabitSuggestionStatusKind kind, string expected) =>
        Assert.Equal(expected, SuggestionTexts.StatusText(kind));

    [Fact]
    public void AnUndefinedStateHasNoWord() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SuggestionTexts.StatusText((HabitSuggestionStatusKind)4));

    [Theory]
    [InlineData(HabitSuggestionDecision.Published, "Published in catalog")]
    [InlineData(HabitSuggestionDecision.SavedAsDraft, "Accepted")]
    [InlineData(HabitSuggestionDecision.Rejected, "Not accepted")]
    public void EachDecisionHasItsWord(HabitSuggestionDecision decision, string expected) =>
        Assert.Equal(expected, SuggestionTexts.DecisionText(decision));

    [Fact]
    public void AnUndefinedDecisionHasNoWord() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SuggestionTexts.DecisionText((HabitSuggestionDecision)3));

    [Fact]
    public void TheActionsAccessibleNameNamesTheHabit() =>
        Assert.Equal("Suggest Cold shower for catalog", SuggestionTexts.SuggestActionName("Cold shower"));

    [Fact]
    public void TheDialogsSubLineNamesTheCustomHabit() =>
        Assert.Equal("Custom habit · Cold shower", SuggestionTexts.DialogSubtitle("Cold shower"));

    [Fact]
    public void TheReviewLineNamesTheSenderAndTheDateSent() =>
        Assert.Equal("from Demo Hana · 29 Oct", SuggestionTexts.From("Demo Hana", October29));

    [Fact]
    public void TheRejectDialogsSubLineNamesTheHabitTheSenderAndTheDateSent() =>
        Assert.Equal("Cold shower · from Bohdan · 29 Oct", SuggestionTexts.RejectSubtitle("Cold shower", "Bohdan", October29));

    [Fact]
    public void AQueueRowsDateIsTheDaySuggested() => Assert.Equal("suggested 29 Oct", SuggestionTexts.SuggestedOn(October29));

    [Fact]
    public void AQueueRowsMetaLineNamesTheCategoryTheIntentAndTheDay() =>
        Assert.Equal("Health · Reduce · suggested 25 Oct", SuggestionTexts.QueueMeta(Category.Health, Intent.Reduce, new DateOnly(2026, 10, 25)));

    [Fact]
    public void TheNoticesNameTheNewCatalogHabit()
    {
        Assert.Equal("Published in catalog: Cold shower.", SuggestionTexts.PublishedNotice("Cold shower"));
        Assert.Equal("Saved as a draft: Cold shower.", SuggestionTexts.SavedAsDraftNotice("Cold shower"));
    }

    [Fact]
    public void TheDecidedColumnsAreTheSixHeadersInOrder() =>
        Assert.Equal(["Habit", "From", "Sent", "Decision", "Decided", "Reason"], SuggestionTexts.DecidedColumns);

    [Theory]
    [InlineData("ar-SA")]
    [InlineData("th-TH")]
    [InlineData("uk-UA")]
    public void DatesStayTheSameUnderAnotherCulture(string culture)
    {
        using var scope = new CultureScope(culture);

        Assert.Equal("suggested 29 Oct", SuggestionTexts.SuggestedOn(October29));
        Assert.Equal("Body · Build · suggested 29 Oct", SuggestionTexts.QueueMeta(Category.Body, Intent.Build, October29));
        Assert.Equal("from Demo Hana · 29 Oct", SuggestionTexts.From("Demo Hana", October29));
    }
}
