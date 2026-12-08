using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.SmokeCheck;

/// <summary>
/// One data parameter of a demo data port, <see cref="IDemoDataStore"/>, <see cref="IDemoHistoryStore"/>,
/// <see cref="IDemoReportStore"/>, <see cref="IDemoPauseStore"/>, <see cref="IDemoGoalChangeStore"/>,
/// <see cref="IDemoCommunityStore"/>, <see cref="IDemoSuggestionStore"/>, <see cref="IDemoAdministrationStore"/> or
/// <see cref="IDemoShowcaseStore"/>, and the smoke check that verifies what it writes (contracts/smoke-check.md
/// "Coverage rule").
/// </summary>
/// <param name="Port">The demo data port.</param>
/// <param name="Method">The port method's name.</param>
/// <param name="Parameter">The parameter's name.</param>
/// <param name="Type">The parameter's type.</param>
/// <param name="Check">The check that verifies it.</param>
public sealed record CoverageEntry(Type Port, string Method, string Parameter, Type Type, string Check);

/// <summary>
/// The coverage map of contracts/smoke-check.md "Coverage rule": every data parameter of every method of the demo data
/// ports <see cref="IDemoDataStore"/>, <see cref="IDemoHistoryStore"/>, <see cref="IDemoReportStore"/>,
/// <see cref="IDemoPauseStore"/>, <see cref="IDemoGoalChangeStore"/>, <see cref="IDemoCommunityStore"/>,
/// <see cref="IDemoSuggestionStore"/>, <see cref="IDemoAdministrationStore"/> and <see cref="IDemoShowcaseStore"/>, with
/// the check that verifies it. A test fails
/// when a port gains a method or a parameter, or changes a parameter's type, without an entry here, so a slice that adds
/// demo data extends the checks.
/// </summary>
public static class SmokeCheckCoverage
{
    public static IReadOnlyList<CoverageEntry> Entries { get; } =
    [
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.CreateDemoAccountAsync), "email", typeof(Email), "5 demo <email>: the sign-in"),
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.CreateDemoAccountAsync), "password", typeof(string), "5 demo <email>: the sign-in"),
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.CreateDemoAccountAsync), "customHabits", typeof(IReadOnlyList<HabitDefinition>), "5 demo <email>: the custom habit names"),
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.CreateDemoAccountAsync), "profile", typeof(DemoAccountProfile), "5 demo <email>: the account name on Profile"),
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.CreateDemoAccountAsync), "goals", typeof(IReadOnlyList<DemoGoal>), "5 demo <email>: the goal names on Goals"),
        new(typeof(IDemoDataStore), nameof(IDemoDataStore.TryCreateSeedCatalogAsync), "habits", typeof(IReadOnlyList<SeedCatalogHabit>), "3 catalog"),
        new(typeof(IDemoHistoryStore), nameof(IDemoHistoryStore.CreateDemoHistoryAccountAsync), "email", typeof(Email), "6 demo history: the sign-in"),
        new(typeof(IDemoHistoryStore), nameof(IDemoHistoryStore.CreateDemoHistoryAccountAsync), "password", typeof(string), "6 demo history: the sign-in"),
        new(typeof(IDemoHistoryStore), nameof(IDemoHistoryStore.CreateDemoHistoryAccountAsync), "profile", typeof(DemoAccountProfile), "6 demo history: the sign-in"),
        new(typeof(IDemoHistoryStore), nameof(IDemoHistoryStore.CreateDemoHistoryAccountAsync), "goals", typeof(IReadOnlyList<DemoHistoryGoal>),
            "6 demo history: the goal names, and the states, partial amount and note on the goal pages"),
        new(typeof(IDemoReportStore), nameof(IDemoReportStore.CreateDemoReportAccountAsync), "email", typeof(Email), "7 demo report: the sign-in"),
        new(typeof(IDemoReportStore), nameof(IDemoReportStore.CreateDemoReportAccountAsync), "password", typeof(string), "7 demo report: the sign-in"),
        new(typeof(IDemoReportStore), nameof(IDemoReportStore.CreateDemoReportAccountAsync), "profile", typeof(DemoAccountProfile), "7 demo report: the sign-in"),
        new(typeof(IDemoReportStore), nameof(IDemoReportStore.CreateDemoReportAccountAsync), "goals", typeof(IReadOnlyList<DemoHistoryGoal>),
            "7 demo report: the goal names on Goals, the weeks streak label on a goal page, and a Missed result this week on the Home"),
        new(typeof(IDemoPauseStore), nameof(IDemoPauseStore.CreateDemoPauseAccountAsync), "email", typeof(Email), "8 demo pause: the sign-in"),
        new(typeof(IDemoPauseStore), nameof(IDemoPauseStore.CreateDemoPauseAccountAsync), "password", typeof(string), "8 demo pause: the sign-in"),
        new(typeof(IDemoPauseStore), nameof(IDemoPauseStore.CreateDemoPauseAccountAsync), "profile", typeof(DemoAccountProfile), "8 demo pause: the sign-in"),
        new(typeof(IDemoPauseStore), nameof(IDemoPauseStore.CreateDemoPauseAccountAsync), "goals", typeof(IReadOnlyList<DemoPauseGoal>),
            "8 demo pause: an Excused result on a goal page, and the paused goal with its Paused until meta on the Paused tab"),
        new(typeof(IDemoGoalChangeStore), nameof(IDemoGoalChangeStore.CreateDemoGoalChangeAccountAsync), "email", typeof(Email), "9 demo goal changes: the sign-in"),
        new(typeof(IDemoGoalChangeStore), nameof(IDemoGoalChangeStore.CreateDemoGoalChangeAccountAsync), "password", typeof(string), "9 demo goal changes: the sign-in"),
        new(typeof(IDemoGoalChangeStore), nameof(IDemoGoalChangeStore.CreateDemoGoalChangeAccountAsync), "profile", typeof(DemoAccountProfile), "9 demo goal changes: the sign-in"),
        new(typeof(IDemoGoalChangeStore), nameof(IDemoGoalChangeStore.CreateDemoGoalChangeAccountAsync), "goals", typeof(IReadOnlyList<DemoGoalChangeGoal>),
            "9 demo goal changes: the ended goal on the Ended tab, the attempt line and the later settings row on goal pages, and an Abandoned outcome in the Goal history"),
        new(typeof(IDemoCommunityStore), nameof(IDemoCommunityStore.CreateDemoCommunityAccountAsync), "email", typeof(Email), "10 demo community: the sign-in"),
        new(typeof(IDemoCommunityStore), nameof(IDemoCommunityStore.CreateDemoCommunityAccountAsync), "password", typeof(string), "10 demo community: the sign-in"),
        new(typeof(IDemoCommunityStore), nameof(IDemoCommunityStore.CreateDemoCommunityAccountAsync), "profile", typeof(DemoAccountProfile), "10 demo community: the sign-in"),
        new(typeof(IDemoCommunityStore), nameof(IDemoCommunityStore.CreateDemoCommunityAccountAsync), "publicDisplayName", typeof(PublicDisplayName?),
            "10 demo community: the names in their bands, and the Profile's band"),
        new(typeof(IDemoCommunityStore), nameof(IDemoCommunityStore.CreateDemoCommunityAccountAsync), "goals", typeof(IReadOnlyList<DemoHistoryGoal>),
            "10 demo community: the bands and the catalog habit performance of Yoga, Reading and Walking"),
        new(typeof(IDemoSuggestionStore), nameof(IDemoSuggestionStore.CreateDemoSuggesterAsync), "email", typeof(Email), "11 demo suggestions: part 2, the sign-in"),
        new(typeof(IDemoSuggestionStore), nameof(IDemoSuggestionStore.CreateDemoSuggesterAsync), "password", typeof(string), "11 demo suggestions: part 2, the sign-in"),
        new(typeof(IDemoSuggestionStore), nameof(IDemoSuggestionStore.CreateDemoSuggesterAsync), "profile", typeof(DemoAccountProfile),
            "11 demo suggestions: part 2, the sign-in, and part 3, the account name as the sender of the review"),
        new(typeof(IDemoSuggestionStore), nameof(IDemoSuggestionStore.CreateDemoSuggesterAsync), "habits", typeof(IReadOnlyList<DemoSuggestedHabit>),
            "11 demo suggestions: part 1, the published and unpublished habits in the catalog; part 2, the suggestion states; part 3, the queue, the review and the Decided history"),
        new(typeof(IDemoAdministrationStore), nameof(IDemoAdministrationStore.CreateDemoAdministrationAccountAsync), "email", typeof(Email),
            "12 demo administration: part 1, the refused sign-in; part 2, the feedback senders; part 3, the listed accounts"),
        new(typeof(IDemoAdministrationStore), nameof(IDemoAdministrationStore.CreateDemoAdministrationAccountAsync), "password", typeof(string),
            "12 demo administration: part 1, the deactivated result, which needs the correct password"),
        new(typeof(IDemoAdministrationStore), nameof(IDemoAdministrationStore.CreateDemoAdministrationAccountAsync), "profile", typeof(DemoAccountProfile),
            "12 demo administration: part 3, listed as registered users, Not taking part, with one Joined month"),
        new(typeof(IDemoAdministrationStore), nameof(IDemoAdministrationStore.CreateDemoAdministrationAccountAsync), "deactivation", typeof(DemoDeactivation),
            "12 demo administration: part 1, the deactivated Notice at sign-in, and part 3, Deactivated with its reason"),
        new(typeof(IDemoAdministrationStore), nameof(IDemoAdministrationStore.CreateDemoAdministrationAccountAsync), "feedback", typeof(IReadOnlyList<DemoFeedback>),
            "12 demo administration: part 2, the four items with their topics, senders, states and dates, and the Resolved item's note"),
        new(typeof(IDemoShowcaseStore), nameof(IDemoShowcaseStore.CreateDemoShowcaseAccountAsync), "email", typeof(Email), "13 demo showcase: the sign-in"),
        new(typeof(IDemoShowcaseStore), nameof(IDemoShowcaseStore.CreateDemoShowcaseAccountAsync), "password", typeof(string), "13 demo showcase: the sign-in"),
        new(typeof(IDemoShowcaseStore), nameof(IDemoShowcaseStore.CreateDemoShowcaseAccountAsync), "profile", typeof(DemoAccountProfile), "13 demo showcase: the sign-in"),
        new(typeof(IDemoShowcaseStore), nameof(IDemoShowcaseStore.CreateDemoShowcaseAccountAsync), "publicDisplayName", typeof(PublicDisplayName),
            "13 demo showcase: the name in its band on the Community page"),
        new(typeof(IDemoShowcaseStore), nameof(IDemoShowcaseStore.CreateDemoShowcaseAccountAsync), "goals", typeof(IReadOnlyList<DemoPauseGoal>),
            "13 demo showcase: the goal names on Goals, and the name's band on the Community page; 10 demo community: the contributors of Yoga in the catalog habit performance"),
    ];
}
