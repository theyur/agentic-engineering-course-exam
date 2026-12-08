using ArchUnitNET.xUnit;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Operator;
using HT.Application.Records;
using HT.Application.Suggestions;
using Xunit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HT.ArchitectureTests;

public sealed class UiDependencyTests
{
    [Fact]
    public void BlazorComponentsMustNotDependOnPersistenceTypes()
    {
        var components = Types().That()
            .ResideInNamespaceMatching(@"^HT\.Ui\.Components(\..*)?$");

        var persistence = Types(true).That()
            .ResideInNamespaceMatching(@"^HT\.Persistence(\..*)?$");

        Types().That().Are(components)
            .Should().NotDependOnAny(persistence)
            .Because("Blazor components must use Application abstractions, not Persistence implementations")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void BlazorComponentsMustNotDependOnIdentityManagers()
    {
        Types().That().ResideInNamespaceMatching(@"^HT\.Ui\.Components(\..*)?$")
            .Should().NotDependOnAny(Types(true).That()
                .HaveFullNameMatching(@"^Microsoft\.AspNetCore\.Identity\.(SignInManager|UserManager)`1$"))
            .Because("only AccountSession writes the cookie; components never touch Identity's managers (research R-13)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheAccountStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IAccountStore)))
            .Because("the port is persistence plumbing, not a use case; the host reaches accounts only through the use cases (ADR 0010)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheCatalogHabitStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(ICatalogHabitStore)))
            .Because("the port is persistence plumbing; pages reach catalog habits only through the use cases (ADR 0010, research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheCustomHabitStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(ICustomHabitStore)))
            .Because("custom habits are private; pages reach them only through CustomHabitService, which scopes every call to the acting user (constitution III, research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheGoalStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IGoalStore)))
            .Because("goals are private; pages reach them only through the use cases, which scope every call to the acting user (constitution III, slice 4 research R-13)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheRecordStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IRecordStore), typeof(NoteWrite)))
            .Because("records and notes are private; pages reach them only through RecordingService, which scopes every call to the acting user and the goal, and NoteWrite is the port's plumbing (constitution III, slice 5 research R-13, specs/006-note-editing research R-11)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoDataStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoDataStore)))
            .Because("the port writes private demo data without an acting user; the host reaches it only through DemoDataService (ADR 0010, ADR 0013, research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoHistoryStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoHistoryStore)))
            .Because("the port writes private demo records and notes without an acting user; the host reaches it only through DemoHistoryService (ADR 0010, ADR 0013, slice 5 research R-13)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoReportStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoReportStore)))
            .Because("the port writes private demo records and notes without an acting user; the host reaches it only through DemoReportService (ADR 0010, ADR 0013, ADR 0021, slice 6 research R-14)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoPauseStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoPauseStore)))
            .Because("the port writes private demo records, notes, excusals and pauses without an acting user; the host reaches it only through DemoPauseService (ADR 0010, ADR 0013, ADR 0023, slice 7 research R-08)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoGoalChangeStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoGoalChangeStore)))
            .Because("the port writes private demo settings versions, attempts, endings, records and notes without an acting user; the host reaches it only through DemoGoalChangeService (ADR 0010, ADR 0013, ADR 0026, slice 8 research R-09)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoCommunityStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoCommunityStore)))
            .Because("the port writes private demo records and participation without an acting user; the host reaches it only through DemoCommunityService (ADR 0010, ADR 0013, ADR 0029, slice 9 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoShowcaseStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoShowcaseStore)))
            .Because("the port writes private demo records, notes, excusals, pauses and participation without an acting user; the host reaches it only through the demo showcase service (ADR 0010, ADR 0013, ADR 0036, specs/013 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoSuggestionStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoSuggestionStore)))
            .Because("the port writes private demo custom habits, habit suggestions and catalog habits without an acting user; the host reaches it only through DemoSuggestionService (ADR 0010, ADR 0013, ADR 0032, slice 10 research R-09)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheDemoAdministrationStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoAdministrationStore)))
            .Because("the port writes demo feedback and a deactivation without an acting user; the host reaches it only through DemoAdministrationService (ADR 0010, ADR 0013, ADR 0035, specs/012 research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheCommunityStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(ICommunityStore)))
            .Because("the port's consent-scoped read returns private facts of several owners without an acting user; the host reaches community data only through CommunityService's views (ADR 0010, ADR 0030, slice 9 research R-04)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheHabitSuggestionStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IHabitSuggestionStore)))
            .Because("the port's review members read and decide the suggestions of every sender without an acting user, ADR 0031's named exception; the host reaches suggestions only through HabitSuggestionService and SuggestionReviewService, which check the acting user first (ADR 0010, ADR 0031, specs/011 research R-04)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheAccountAdministrationStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IAccountAdministrationStore)))
            .Because("the port lists, deactivates and reactivates every registered user without an acting user, ADR 0033's named exception; the host reaches account administration only through AccountAdministrationService, which checks the acting administrator first (ADR 0010, ADR 0033, specs/012 research R-10)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayDependOnTheFeedbackStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IFeedbackStore)))
            .Because("the port's review members read and change the feedback of every sender without an acting user, ADR 0033's named exception; the host reaches feedback only through FeedbackService and FeedbackReviewService, which check the acting user first (ADR 0010, ADR 0033, specs/012 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheHostsOperatorTypesMayDependOnTheOperatorServices()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .And().DoNotResideInNamespaceMatching(@"^HT\.Ui\.Operator(\..*)?$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(OperatorService), typeof(DemoDataService), typeof(DemoHistoryService), typeof(DemoReportService), typeof(DemoPauseService), typeof(DemoGoalChangeService), typeof(DemoCommunityService), typeof(DemoSuggestionService), typeof(DemoAdministrationService), typeof(DemoShowcaseService)))
            .Because("no page offers administrator creation, demo loading, demo history loading, demo report loading, demo pause loading, demo goal-change loading, demo community loading, demo suggestion loading, demo administration loading or demo showcase loading; only the startup tasks run them (FR-014, FR-016, research R-13, slice 5 research R-13, slice 6 research R-14, slice 7 research R-08, slice 8 research R-09, slice 9 research R-07, slice 10 research R-09, slice 11 research R-12, slice 12 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoUiTypeMayCallTheKeptConstructorsThatSkipTheDeactivatedCheck()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Ui)
            .Should().NotCallAny(KeptConstructors.All)
            .Because("a service built with a kept constructor skips FR-031's deactivated check; the host gets the four services from AddHtApplication, which builds them with the constructors that take the account store (ADR 0034, plan Complexity Tracking)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void TheKeptConstructorsAreTheFiveEarlierConstructorsOfTheFourServices()
    {
        var kept = KeptConstructors.All.GetObjects(ArchitectureModel.Architecture)
            .Select(member => $"{member.DeclaringType.Name}({string.Join(", ", member.Parameters.Select(p => p.Name))})")
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(
        [
            "CatalogAdministrationService(ICatalogHabitStore, IGoalStore)",
            "CatalogService(ICatalogHabitStore, IGoalStore)",
            "CatalogService(ICatalogHabitStore, IGoalStore, TimeProvider)",
            "CustomHabitService(ICustomHabitStore, IGoalStore)",
            "HabitSuggestionService(IHabitSuggestionStore, ICustomHabitStore, TimeProvider)",
        ], kept);
    }
}
