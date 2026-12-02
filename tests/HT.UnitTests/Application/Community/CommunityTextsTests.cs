using HT.Application.Community;
using HT.Application.Habits;
using HT.Domain.Community;
using Xunit;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// The shared community texts (HP-006, research R-06): every constant as the spec and the slice-9 design states word it,
/// the band labels, counts and built texts, and the same numbers under cultures other than the invariant one.
/// </summary>
public sealed class CommunityTextsTests
{
    public static TheoryData<string, string> Constants => new()
    {
        { CommunityTexts.NotForAdministrators, "Community comparison is for registered users." },
        { CommunityTexts.NameMissing, "Enter a public display name." },
        { CommunityTexts.NameTooLong, "The public display name can have at most 30 characters." },
        { CommunityTexts.NameContainsAt, "The public display name cannot contain @." },
        { CommunityTexts.NameTaken, "This public display name is already taken." },
        { CommunityTexts.TakingPart, "You take part in community comparison." },
        { CommunityTexts.NoLongerTakingPart, "You no longer take part. Your private history stays." },
        { CommunityTexts.NotInABandYet, "Not in a band yet: you need at least 10 finalized results in the last 30 days." },
        { CommunityTexts.CatalogHabitNotFound, "This catalog habit does not exist." },
        { CommunityTexts.YourBandNow, "Your band now" },
        { CommunityTexts.InsufficientCommunityData, "Insufficient community data" },
        { CommunityTexts.FewerThanFive, "fewer than 5" },
        { CommunityTexts.CommunityHeading, "Community" },
        { CommunityTexts.CommunitySubline, "Last 30 days · only people who opted in" },
        { CommunityTexts.YouDoNotTakePart, "You do not take part." },
        { CommunityTexts.RegisterAndOptIn, "Register and opt in to appear here." },
        { CommunityTexts.ChangeInProfile, "Change in Profile" },
        { CommunityTexts.TakePart, "Take part" },
        { CommunityTexts.Register, "Register" },
        { CommunityTexts.ConsistencyBandsTitle, "Consistency Bands" },
        { CommunityTexts.NoOneInThisBandYet, "No one in this band yet." },
        { CommunityTexts.HowBandsWorkTitle, "How bands work" },
        {
            CommunityTexts.RuleWhatABandShows,
            "Your band shows how many of your finalized results were met over the last 30 days, across your goals on catalog habits."
        },
        { CommunityTexts.RuleMinimumResults, "You need at least 10 finalized results in that time to appear." },
        { CommunityTexts.RuleOwnCommitments, "Bands show how well people keep their own commitments, not how hard those are." },
        { CommunityTexts.RuleAlphabeticalAndPrivate, "No ranks: names are listed alphabetically. Goals, records and notes are never shown." },
        { CommunityTexts.CatalogHabitPerformanceTitle, "Catalog habit performance" },
        {
            CommunityTexts.PerformanceSentence,
            "Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors."
        },
        { CommunityTexts.CatalogHabitColumn, "Catalog habit" },
        { CommunityTexts.BandColumn, "Band" },
        { CommunityTexts.ContributorsColumn, "Contributors" },
        { CommunityTexts.NoCatalogHabitsYet, "No catalog habits yet." },
        { CommunityTexts.OpenConsistencyBands, "Open Consistency Bands →" },
        { CommunityTexts.HomeSentence, "Last 30 days · people who opted in · names listed alphabetically, never ranked." },
        { CommunityTexts.HabitCardEyebrow, "Community · last 30 days" },
        {
            CommunityTexts.HabitCardSentence,
            "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors."
        },
        { CommunityTexts.TakePartLabel, "Take part in community comparison" },
        {
            CommunityTexts.TakePartHelp,
            "Off by default. When you stop, you are removed from bands and statistics; your private history stays."
        },
        { CommunityTexts.PublicDisplayNameLabel, "Public display name" },
        { CommunityTexts.PublicDisplayNameHelp, "Shown in Consistency Bands. Your email is never shown." },
        { CommunityTexts.WhatOthersCanSeeTitle, "What others can see" },
        { CommunityTexts.OthersSeeYourName, "Your public name in one Consistency Band" },
        { CommunityTexts.OthersSeeInCatalogHabitStatistics, "An anonymous share in catalog habit statistics" },
        { CommunityTexts.OthersNeverSee, "Never: your goals, records, notes or custom habits" },
    };

    [Theory]
    [MemberData(nameof(Constants))]
    public void EachConstantIsTheSpecsText(string actual, string expected) => Assert.Equal(expected, actual);

    [Fact]
    public void TheCatalogHabitNotFoundTextIsTheCatalogsConstant() =>
        Assert.Equal(CatalogTexts.NotFound, CommunityTexts.CatalogHabitNotFound);

    [Theory]
    [InlineData(ConsistencyBand.NinetyPlus, "90%+")]
    [InlineData(ConsistencyBand.SeventyPlus, "70%+")]
    [InlineData(ConsistencyBand.FiftyPlus, "50%+")]
    [InlineData(ConsistencyBand.BelowFifty, "Below 50%")]
    public void EachBandHasItsLabel(ConsistencyBand band, string expected) =>
        Assert.Equal(expected, CommunityTexts.BandLabel(band));

    [Fact]
    public void AnUndefinedBandHasNoLabel() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CommunityTexts.BandLabel((ConsistencyBand)4));

    [Theory]
    [InlineData(0, "0 participants")]
    [InlineData(1, "1 participant")]
    [InlineData(2, "2 participants")]
    public void ParticipantsAreCountedWithTheirNumber(int count, string expected) =>
        Assert.Equal(expected, CommunityTexts.Participants(count));

    [Theory]
    [InlineData(5, "5 contributors")]
    [InlineData(6, "6 contributors")]
    public void ContributorsAreCountedWithTheirNumber(int count, string expected) =>
        Assert.Equal(expected, CommunityTexts.Contributors(count));

    [Fact]
    public void MoreNamesGivesTheHiddenCount() => Assert.Equal("+ 3 more", CommunityTexts.MoreNames(3));

    [Theory]
    [InlineData(0, "0 participants · names in alphabetical order")]
    [InlineData(1, "1 participant · names in alphabetical order")]
    [InlineData(7, "7 participants · names in alphabetical order")]
    public void TheBandsCardSubLineCountsParticipantsInABand(int count, string expected) =>
        Assert.Equal(expected, CommunityTexts.ParticipantsInAlphabeticalOrder(count));

    [Fact]
    public void TheHabitCardLineNamesTheBandAndTheContributors() =>
        Assert.Equal("90%+ band · 5 contributors", CommunityTexts.HabitBandLine(ConsistencyBand.NinetyPlus, 5));

    [Fact]
    public void TheNoticeOfAParticipantInABandNamesTheNameAndTheBand() =>
        Assert.Equal(
            "You take part as Anna K. · your band now: 70%+",
            CommunityTexts.YouTakePartAs("Anna K.", ConsistencyBand.SeventyPlus));

    [Fact]
    public void TheNoticeOfAParticipantInNoBandNamesTheNameAndTheMinimum() =>
        Assert.Equal(
            "You take part as Bohdan · not in a band yet: you need at least 10 finalized results in the last 30 days.",
            CommunityTexts.YouTakePartNotInABand("Bohdan"));

    [Fact]
    public void TheRulesOfHowBandsWorkAreTheFourRulesInOrder() =>
        Assert.Equal(
            [
                CommunityTexts.RuleWhatABandShows,
                CommunityTexts.RuleMinimumResults,
                CommunityTexts.RuleOwnCommitments,
                CommunityTexts.RuleAlphabeticalAndPrivate,
            ],
            CommunityTexts.HowBandsWorkRules);

    [Fact]
    public void TheLinesOfWhatOthersCanSeeAreTheThreeLinesInOrder() =>
        Assert.Equal(
            [CommunityTexts.OthersSeeYourName, CommunityTexts.OthersSeeInCatalogHabitStatistics, CommunityTexts.OthersNeverSee],
            CommunityTexts.WhatOthersCanSeeLines);

    [Theory]
    [InlineData("ar-SA")]
    [InlineData("sv-SE")]
    [InlineData("uk-UA")]
    public void NumbersStayInvariantUnderAnotherCulture(string culture)
    {
        using var scope = new CultureScope(culture);

        Assert.Equal("1234 participants", CommunityTexts.Participants(1234));
        Assert.Equal("1234 contributors", CommunityTexts.Contributors(1234));
        Assert.Equal("+ 1234 more", CommunityTexts.MoreNames(1234));
        Assert.Equal("1234 participants · names in alphabetical order", CommunityTexts.ParticipantsInAlphabeticalOrder(1234));
        Assert.Equal("Below 50% band · 1234 contributors", CommunityTexts.HabitBandLine(ConsistencyBand.BelowFifty, 1234));
    }
}
