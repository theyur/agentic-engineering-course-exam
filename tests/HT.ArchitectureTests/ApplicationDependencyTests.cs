using ArchUnitNET.xUnit;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Operator;
using HT.Application.Suggestions;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HT.ArchitectureTests;

public sealed class ApplicationDependencyTests
{
    [Fact]
    public void ApplicationMustDependOnlyOnDomainAmongHtAssemblies()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .Should().NotDependOnAny(Types(true).That().ResideInNamespaceMatching(@"^HT\.(Persistence|Ui)(\..*)?$"))
            .Because("HT.Application references only HT.Domain")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void ApplicationMustNotDependOnEfCoreAspNetCoreOrIdentity()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .Should().NotDependOnAny(Types(true).That().ResideInNamespaceMatching(
                @"^(Microsoft\.EntityFrameworkCore|Microsoft\.AspNetCore|Microsoft\.Extensions\.Identity)(\..*)?$"))
            .Because("no EF, SQL, web or Identity details belong in HT.Application (ADR 0004)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void ApplicationMustNotDependOnNodaTime()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .Should().NotDependOnAny(Types(true).That().ResideInNamespaceMatching(@"^NodaTime(\..*)?$"))
            .Because("NodaTime stays inside HT.Domain; Application uses NamedTimeZone and BCL dates (research R-01)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheOperatorTypesOfApplicationMayDependOnTheDemoDataStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotResideInNamespaceMatching(@"^HT\.Application\.Operator(\..*)?$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoDataStore)))
            .Because("the demo data port writes private data without an acting user; only demo loading may use it (ADR 0013, research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheOperatorTypesOfApplicationMayDependOnTheDemoHistoryStorePort()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotResideInNamespaceMatching(@"^HT\.Application\.Operator(\..*)?$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoHistoryStore)))
            .Because("the demo history port writes private records and notes without an acting user; only demo history loading may use it (ADR 0013, slice 5 research R-13)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoReportServiceMayDependOnTheDemoReportStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoReportService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoReportStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoReportStore)))
            .Because("the demo report port writes private records and notes without an acting user; only demo report loading may use it (ADR 0013, ADR 0021, slice 6 research R-14)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoPauseServiceMayDependOnTheDemoPauseStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoPauseService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoPauseStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoPauseStore)))
            .Because("the demo pause port writes private records, notes, excusals and pauses without an acting user; only demo pause loading may use it (ADR 0013, ADR 0023, slice 7 research R-08)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoGoalChangeServiceMayDependOnTheDemoGoalChangeStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoGoalChangeService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoGoalChangeStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoGoalChangeStore)))
            .Because("the demo goal-change port writes private settings versions, attempts, endings, records and notes without an acting user; only demo goal-change loading may use it (ADR 0013, ADR 0026, slice 8 research R-09)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoCommunityServiceMayDependOnTheDemoCommunityStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoCommunityService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoCommunityStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoCommunityStore)))
            .Because("the demo community port writes private records and participation without an acting user; only demo community loading may use it (ADR 0013, ADR 0029, slice 9 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoShowcaseServiceMayDependOnTheDemoShowcaseStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoShowcaseService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoShowcaseStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoShowcaseStore)))
            .Because("the demo showcase port writes private records, notes, excusals, pauses and participation without an acting user; only demo showcase loading may use it (ADR 0013, ADR 0036, specs/013 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoSuggestionServiceMayDependOnTheDemoSuggestionStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoSuggestionService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoSuggestionStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoSuggestionStore)))
            .Because("the demo suggestion port writes private custom habits, habit suggestions and catalog habits without an acting user; only demo suggestion loading may use it (ADR 0013, ADR 0032, slice 10 research R-09)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheDemoAdministrationServiceMayDependOnTheDemoAdministrationStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.DemoAdministrationService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Operator\.IDemoAdministrationStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IDemoAdministrationStore)))
            .Because("the demo administration port writes feedback and a deactivation without an acting user; only demo administration loading may use it (ADR 0013, ADR 0035, specs/012 research R-12)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheCommunityServiceMayDependOnTheCommunityStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix. The
        // port's facts and ParticipationWriteOutcome do not depend on the port, so only the port itself is let through.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Community\.CommunityService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Community\.ICommunityStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(ICommunityStore)))
            .Because("the community port's consent-scoped read returns private facts of several owners without an acting user; only the community service may use it, and its facts never leave that service (ADR 0030, slice 9 research R-04)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheSuggestionServicesMayDependOnTheHabitSuggestionStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the names allow a nested suffix. The
        // port's contract types (HabitSuggestionRecord, SuggestWriteOutcome, DecideOutcome, DecideResult,
        // SuggestionDecisionCommand) do not depend on the port, so only the port itself is let through.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Suggestions\.(HabitSuggestionService|SuggestionReviewService)([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Suggestions\.IHabitSuggestionStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IHabitSuggestionStore)))
            .Because("the habit suggestion port's review members read and decide the suggestions of every sender without an acting user; only the two suggestion services, which check the acting user first, may use it (ADR 0031, specs/011 research R-04)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheAccountAdministrationServiceMayDependOnTheAccountAdministrationStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the name allows a nested suffix. The
        // port's contract types (RegisteredAccountRecord, AccountTarget, AccountStateChangeOutcome, AccountStateFilter) do
        // not depend on the port, so only the port itself is let through.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Administration\.AccountAdministrationService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Administration\.IAccountAdministrationStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IAccountAdministrationStore)))
            .Because("the account administration port lists, deactivates and reactivates every registered user without an acting user; only the account administration service, which checks the acting administrator first, may use it (ADR 0033, specs/012 research R-02, R-10)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheFeedbackServicesMayDependOnTheFeedbackStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the names allow a nested suffix. The
        // port's contract types (FeedbackRecord, FeedbackFilter, FeedbackStateChangeOutcome) do not depend on the port, so
        // only the port itself is let through (FeedbackReviewService since specs/012 T062).
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Feedback\.(FeedbackService|FeedbackReviewService)([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Feedback\.IFeedbackStore$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IFeedbackStore)))
            .Because("the feedback port's review members read and change the feedback of every sender without an acting user; only the two feedback services, which check the acting user first, may use it (ADR 0033, specs/012 research R-07)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyDesignatedApplicationUseCasesMayDependOnTheGoalStorePort()
    {
        // Nested types (async state machines, closures) belong to their service, so the names allow a nested suffix.
        Types().That().ResideInAssembly(ArchitectureModel.Application)
            .And().DoNotResideInNamespaceMatching(@"^HT\.Application\.Goals(\..*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Habits\.(CatalogService|CatalogAdministrationService|CustomHabitService)([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Accounts\.ProfileService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Records\.RecordingService([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Reports\.(ReportService|AttemptService)([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Exemptions\.(ExcusalService|PauseService)([+/].*)?$")
            .And().DoNotHaveFullNameMatching(@"^HT\.Application\.Mcp\.(McpAttemptReads|McpCurrentGoalReads|McpEvaluationReads|McpRangeConsistencyReads|McpReportReads)([+/].*)?$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IGoalStore)))
            .Because("goals are private and reached only through owner-scoped use cases; the habit services need counts and the delete rule, the profile service the time-zone change, the recording service the owner's goal, the report service the owner's goals, the attempt service the owner's goal with its attempts, the excusal and pause services the owner's goal, and the MCP reads the owner's goals and attempts (F014 HP-008, constitution III, slice 4 research R-13, slice 5 research R-13, slice 6 research R-14, slice 7 research R-11, slice 8 research R-06)")
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void NoOperatorTypeOfApplicationMayDependOnTheGoalStorePort()
    {
        Types().That().ResideInNamespaceMatching(@"^HT\.Application\.Operator(\..*)?$")
            .Should().NotDependOnAny(Types(true).That().Are(typeof(IGoalStore)))
            .Because("demo goals go through the demo data port, not the goal store (ADR 0013, slice 4 research R-13)")
            .Check(ArchitectureModel.Architecture);
    }
}
