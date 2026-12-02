using System.Globalization;
using HT.Application.Habits;
using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// The one source of the community texts (HP-006, research R-06): the participation refusals and success texts, the
/// band labels and counts, and the texts of the Community page, the Profile's Community tab, the visitor Home's
/// Community section and the catalog habit page's card, worded as the spec and the slice-9 states of
/// <c>design/pages/PageCommunity.md</c>, <c>PageProfile.md</c>, <c>PageHomeVisitor.md</c> and
/// <c>PageHabitDetail.md</c> give them. Pages build none of them. Pure and culture-invariant: numbers use the invariant
/// culture. No text names a percentage, a result count or a goal of any participant. The not-signed-in text stays
/// <see cref="Accounts.AccountTexts.NotSignedIn"/>.
/// </summary>
public static class CommunityTexts
{
    private const string Separator = " · ";

    // Participation refusals (FR-002 steps 2 to 6) and success texts.

    /// <summary>FR-002 step 2: an administrator reads or changes participation.</summary>
    public const string NotForAdministrators = "Community comparison is for registered users.";

    /// <summary>FR-002 step 3: the public display name is missing, empty or blank.</summary>
    public const string NameMissing = "Enter a public display name.";

    /// <summary>FR-002 step 4: more than 30 characters after trimming.</summary>
    public const string NameTooLong = "The public display name can have at most 30 characters.";

    /// <summary>FR-002 step 5: the name contains "@".</summary>
    public const string NameContainsAt = "The public display name cannot contain @.";

    /// <summary>FR-002 step 6: another account holds the name, ignoring case, also a former participant (D-5).</summary>
    public const string NameTaken = "This public display name is already taken.";

    /// <summary>The success text of turning participation on, or of saving it on with a name.</summary>
    public const string TakingPart = "You take part in community comparison.";

    /// <summary>The success text of turning participation off.</summary>
    public const string NoLongerTakingPart = "You no longer take part. Your private history stays.";

    /// <summary>
    /// FR-001: the band text of a participant with fewer than 10 counted results, and the Profile's "Your band now" line
    /// in no band (<c>PageProfile.md</c>, "Slice 9 state").
    /// </summary>
    public const string NotInABandYet = "Not in a band yet: you need at least 10 finalized results in the last 30 days.";

    /// <summary>FR-012: no Published catalog habit has the identifier. The same constant as <see cref="CatalogTexts.NotFound"/>.</summary>
    public const string CatalogHabitNotFound = CatalogTexts.NotFound;

    // Bands and counts (FR-008 to FR-010, FR-015).

    /// <summary>The label of a band, in words (HP-007): "90%+", "70%+", "50%+" or "Below 50%".</summary>
    public static string BandLabel(ConsistencyBand band) => band switch
    {
        ConsistencyBand.NinetyPlus => "90%+",
        ConsistencyBand.SeventyPlus => "70%+",
        ConsistencyBand.FiftyPlus => "50%+",
        ConsistencyBand.BelowFifty => "Below 50%",
        _ => throw new ArgumentOutOfRangeException(nameof(band), "The band is not defined."),
    };

    /// <summary>A participant count (FR-010): "1 participant" for exactly 1, "{n} participants" otherwise, "0 participants" too.</summary>
    public static string Participants(int count) =>
        count == 1 ? "1 participant" : Number(count) + " participants";

    /// <summary>A contributor count of a catalog habit with enough contributors (FR-015): "{n} contributors".</summary>
    public static string Contributors(int count) => Number(count) + " contributors";

    /// <summary>FR-015: a catalog habit with fewer than 5 contributors, in place of its band.</summary>
    public const string InsufficientCommunityData = "Insufficient community data";

    /// <summary>FR-015: a catalog habit with fewer than 5 contributors, in place of its contributor count.</summary>
    public const string FewerThanFive = "fewer than 5";

    /// <summary>The Profile's "What others can see" line before the band (HP-003).</summary>
    public const string YourBandNow = "Your band now";

    // The Community page (HP-002, design/pages/PageCommunity.md, "Slice 9 state").

    /// <summary>The Community page's <c>heading-1</c> and the visitor Home's section head: "Community".</summary>
    public const string CommunityHeading = "Community";

    /// <summary>The line under the Community page's heading.</summary>
    public const string CommunitySubline = "Last 30 days · only people who opted in";

    /// <summary>The Notice of a participant in a band (US4-AS5): "You take part as Anna K. · your band now: 90%+".</summary>
    public static string YouTakePartAs(string name, ConsistencyBand band)
    {
        ArgumentNullException.ThrowIfNull(name);
        return "You take part as " + name + Separator + "your band now: " + BandLabel(band);
    }

    /// <summary>
    /// The Notice of a participant in no band (US4-AS5): "You take part as Bohdan · not in a band yet: you need at least
    /// 10 finalized results in the last 30 days.".
    /// </summary>
    public static string YouTakePartNotInABand(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return "You take part as " + name + Separator
            + "not in a band yet: you need at least 10 finalized results in the last 30 days.";
    }

    /// <summary>The Notice of a registered user who does not take part (US4-AS5), and the Profile's line while off (HP-003).</summary>
    public const string YouDoNotTakePart = "You do not take part.";

    /// <summary>The Notice of an anonymous visitor (US4-AS5).</summary>
    public const string RegisterAndOptIn = "Register and opt in to appear here.";

    /// <summary>The action of a participant's Notice, to <c>/profile?tab=community</c>.</summary>
    public const string ChangeInProfile = "Change in Profile";

    /// <summary>The action of the Notice of a registered user who does not take part, to <c>/profile?tab=community</c>.</summary>
    public const string TakePart = "Take part";

    /// <summary>The action of an anonymous visitor's Notice, to <c>/register</c>.</summary>
    public const string Register = "Register";

    /// <summary>The title of the card of the bands.</summary>
    public const string ConsistencyBandsTitle = "Consistency Bands";

    /// <summary>
    /// The sub line of the card of the bands (HP-002), n counting participants in a band: "{n} participants · names in
    /// alphabetical order", and "1 participant · names in alphabetical order" for one.
    /// </summary>
    public static string ParticipantsInAlphabeticalOrder(int count) =>
        Participants(count) + Separator + "names in alphabetical order";

    /// <summary>The BandList button that shows a band's names after its first 6: "+ {n} more", n the hidden names.</summary>
    public static string MoreNames(int count) => "+ " + Number(count) + " more";

    /// <summary>A band with no participant in the BandList.</summary>
    public const string NoOneInThisBandYet = "No one in this band yet.";

    /// <summary>The title of the card of the rules.</summary>
    public const string HowBandsWorkTitle = "How bands work";

    /// <summary>The first rule of "How bands work" [D-2].</summary>
    public const string RuleWhatABandShows =
        "Your band shows how many of your finalized results were met over the last 30 days, across your goals on catalog habits.";

    /// <summary>The second rule of "How bands work" (FR-007).</summary>
    public const string RuleMinimumResults = "You need at least 10 finalized results in that time to appear.";

    /// <summary>The third rule of "How bands work".</summary>
    public const string RuleOwnCommitments = "Bands show how well people keep their own commitments, not how hard those are.";

    /// <summary>The fourth rule of "How bands work" (FR-009, FR-016), worded as the design gives it.</summary>
    public const string RuleAlphabeticalAndPrivate = "No ranks: names are listed alphabetically. Goals, records and notes are never shown.";

    /// <summary>The four rules of "How bands work", in their order.</summary>
    public static IReadOnlyList<string> HowBandsWorkRules { get; } =
        [RuleWhatABandShows, RuleMinimumResults, RuleOwnCommitments, RuleAlphabeticalAndPrivate];

    /// <summary>
    /// The title of the Community page's section, the <c>aria-label</c> of its table, and the title of the catalog habit
    /// page's card.
    /// </summary>
    public const string CatalogHabitPerformanceTitle = "Catalog habit performance";

    /// <summary>The sentence of the Community page's section "Catalog habit performance".</summary>
    public const string PerformanceSentence =
        "Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors.";

    /// <summary>The table's first column header.</summary>
    public const string CatalogHabitColumn = "Catalog habit";

    /// <summary>The table's second column header.</summary>
    public const string BandColumn = "Band";

    /// <summary>The table's third column header.</summary>
    public const string ContributorsColumn = "Contributors";

    /// <summary>The section's text with no Published catalog habit, in place of the table.</summary>
    public const string NoCatalogHabitsYet = "No catalog habits yet.";

    // The visitor Home (HP-004, design/pages/PageHomeVisitor.md, "Slice 9 state"); its section head is CommunityHeading.

    /// <summary>The link of the Home's Community section head, to <c>/community</c>.</summary>
    public const string OpenConsistencyBands = "Open Consistency Bands →";

    /// <summary>The sentence under the Home's BandSummary, worded as the spec quotes it.</summary>
    public const string HomeSentence = "Last 30 days · people who opted in · names listed alphabetically, never ranked.";

    // The catalog habit page's card (HP-005, design/pages/PageHabitDetail.md, "Slice 9 state"); its title is
    // CatalogHabitPerformanceTitle.

    /// <summary>The eyebrow of the catalog habit page's card.</summary>
    public const string HabitCardEyebrow = "Community · last 30 days";

    /// <summary>The sentence of the catalog habit page's card.</summary>
    public const string HabitCardSentence =
        "Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors.";

    /// <summary>The card's line from 5 contributors (US3-AS12): "90%+ band · 5 contributors".</summary>
    public static string HabitBandLine(ConsistencyBand band, int contributors) =>
        BandLabel(band) + " band" + Separator + Contributors(contributors);

    // The Profile's Community tab (HP-003, design/pages/PageProfile.md, "Slice 9 state"); the tab reads CommunityHeading.

    /// <summary>The Toggle's visible label.</summary>
    public const string TakePartLabel = "Take part in community comparison";

    /// <summary>The Toggle's help.</summary>
    public const string TakePartHelp =
        "Off by default. When you stop, you are removed from bands and statistics; your private history stays.";

    /// <summary>The name field's label.</summary>
    public const string PublicDisplayNameLabel = "Public display name";

    /// <summary>The name field's help.</summary>
    public const string PublicDisplayNameHelp = "Shown in Consistency Bands. Your email is never shown.";

    /// <summary>The title of the right card.</summary>
    public const string WhatOthersCanSeeTitle = "What others can see";

    /// <summary>The right card's first line.</summary>
    public const string OthersSeeYourName = "Your public name in one Consistency Band";

    /// <summary>The right card's second line, worded as the spec quotes it (HP-003).</summary>
    public const string OthersSeeInCatalogHabitStatistics = "An anonymous share in catalog habit statistics";

    /// <summary>The right card's third line.</summary>
    public const string OthersNeverSee = "Never: your goals, records, notes or custom habits";

    /// <summary>The right card's three lines, in their order.</summary>
    public static IReadOnlyList<string> WhatOthersCanSeeLines { get; } =
        [OthersSeeYourName, OthersSeeInCatalogHabitStatistics, OthersNeverSee];

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}
