using ArchUnitNET.xUnit;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HT.ArchitectureTests;

public sealed class PersistenceDependencyTests
{
    [Fact]
    public void PersistenceMustNotDependOnUi()
    {
        Types().That().ResideInAssembly(ArchitectureModel.Persistence)
            .Should().NotDependOnAny(Types(true).That().ResideInNamespaceMatching(@"^HT\.Ui(\..*)?$"))
            .Because("HT.Persistence implements inward contracts and knows nothing of the host")
            .Check(ArchitectureModel.Architecture);
    }

    /// <summary>
    /// Slice 5 (research R-13): the record store, its mapping and its rows are internal, so records and notes are reached
    /// only through the owner-scoped <c>IRecordStore</c> (constitution III, ADR 0010). The named types must exist, so a
    /// rename cannot make the rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheRecordStoreItsMappingAndItsRowsAreInternal()
    {
        string[] named =
        [
            "HT.Persistence.Records.RecordStore",
            "HT.Persistence.Records.RecordMapping",
            "HT.Persistence.Records.GoalRecordRow",
            "HT.Persistence.Records.GoalNoteRow",
        ];
        var records = ArchitectureModel.Persistence.GetTypes()
            .Where(t => t.Namespace == "HT.Persistence.Records" && !t.IsNested)
            .ToList();

        Assert.All(named, name => Assert.Contains(records, t => t.FullName == name));
        Assert.All(records, t => Assert.False(t.IsPublic, $"{t.FullName} is public."));
        Assert.DoesNotContain(ArchitectureModel.Persistence.GetExportedTypes(), t => t.Namespace == "HT.Persistence.Records");
    }

    /// <summary>
    /// Slice 9 (research R-04, R-10, ADR 0030): the community store is internal, so the consent-scoped read is reached
    /// only through <c>ICommunityStore</c>, which the Application rules fence to <c>CommunityService</c> (ADR 0010). The
    /// named type must exist, so a rename cannot make the rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheCommunityStoreIsInternal()
    {
        var community = ArchitectureModel.Persistence.GetTypes()
            .Where(t => t.Namespace == "HT.Persistence.Community" && !t.IsNested)
            .ToList();

        Assert.Contains(community, t => t.FullName == "HT.Persistence.Community.CommunityStore");
        Assert.All(community, t => Assert.False(t.IsPublic, $"{t.FullName} is public."));
        Assert.DoesNotContain(ArchitectureModel.Persistence.GetExportedTypes(), t => t.Namespace == "HT.Persistence.Community");
    }

    /// <summary>
    /// Slice 10 (specs/011 research R-04, R-10, ADR 0031): the habit suggestion store and its rows are internal, so the
    /// suggestions of every sender are reached only through <c>IHabitSuggestionStore</c>, which the Application rules
    /// fence to <c>HabitSuggestionService</c> and <c>SuggestionReviewService</c> (ADR 0010). The named type must exist, so
    /// a rename cannot make the rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheHabitSuggestionStoreIsInternal()
    {
        var suggestions = ArchitectureModel.Persistence.GetTypes()
            .Where(t => t.Namespace == "HT.Persistence.Suggestions" && !t.IsNested)
            .ToList();

        Assert.Contains(suggestions, t => t.FullName == "HT.Persistence.Suggestions.HabitSuggestionStore");
        Assert.All(suggestions, t => Assert.False(t.IsPublic, $"{t.FullName} is public."));
        Assert.DoesNotContain(ArchitectureModel.Persistence.GetExportedTypes(), t => t.Namespace == "HT.Persistence.Suggestions");
    }

    /// <summary>
    /// Slice 11 (specs/012 research R-02, R-10, ADR 0033): the account administration store is internal, so every
    /// registered user's state is listed and changed only through <c>IAccountAdministrationStore</c>, which the Application
    /// rules fence to <c>AccountAdministrationService</c> (ADR 0010). The named type must exist, so a rename cannot make the
    /// rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheAccountAdministrationStoreIsInternal()
    {
        var administration = ArchitectureModel.Persistence.GetTypes()
            .Where(t => t.Namespace == "HT.Persistence.Administration" && !t.IsNested)
            .ToList();

        Assert.Contains(administration, t => t.FullName == "HT.Persistence.Administration.AccountAdministrationStore");
        Assert.All(administration, t => Assert.False(t.IsPublic, $"{t.FullName} is public."));
        Assert.DoesNotContain(ArchitectureModel.Persistence.GetExportedTypes(), t => t.Namespace == "HT.Persistence.Administration");
    }

    /// <summary>
    /// Slice 11 (specs/012 research R-07, ADR 0033): the feedback store is internal, so feedback is stored, listed and
    /// changed only through <c>IFeedbackStore</c>, which the Application rules fence to the two feedback services (ADR
    /// 0010). The named type must exist, so a rename cannot make the rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheFeedbackStoreIsInternal()
    {
        var feedback = ArchitectureModel.Persistence.GetTypes()
            .Where(t => t.Namespace == "HT.Persistence.Feedback" && !t.IsNested)
            .ToList();

        Assert.Contains(feedback, t => t.FullName == "HT.Persistence.Feedback.FeedbackStore");
        Assert.All(feedback, t => Assert.False(t.IsPublic, $"{t.FullName} is public."));
        Assert.DoesNotContain(ArchitectureModel.Persistence.GetExportedTypes(), t => t.Namespace == "HT.Persistence.Feedback");
    }

    /// <summary>
    /// Slice 6 (research R-09, R-14), slice 7 (research R-08), slice 8 (research R-09), slice 9 (research R-07) and slice
    /// 10 (specs/011 research R-09): the shared demo account writer, the demo report store, the demo pause store, the demo
    /// goal-change store, the demo community store and the demo suggestion store are internal, so the demo report data is
    /// written only through <c>IDemoReportStore</c>, the demo pause data only through <c>IDemoPauseStore</c>, the demo
    /// goal-change data only through <c>IDemoGoalChangeStore</c>, the demo community data only through
    /// <c>IDemoCommunityStore</c> and the demo suggestion data only through <c>IDemoSuggestionStore</c> (ADR 0010,
    /// ADR 0013, ADR 0023, ADR 0026, ADR 0029, ADR 0032). Slice 12 (specs/013 research R-07): the demo showcase store
    /// too, so the demo showcase data is written only through <c>IDemoShowcaseStore</c> (ADR 0036). The named types must
    /// exist, so a rename cannot make the rule pass on nothing.
    /// </summary>
    [Theory]
    [InlineData("HT.Persistence.Habits.DemoAccountWriter")]
    [InlineData("HT.Persistence.Habits.DemoReportStore")]
    [InlineData("HT.Persistence.Habits.DemoPauseStore")]
    [InlineData("HT.Persistence.Habits.DemoGoalChangeStore")]
    [InlineData("HT.Persistence.Habits.DemoCommunityStore")]
    [InlineData("HT.Persistence.Habits.DemoShowcaseStore")]
    [InlineData("HT.Persistence.Habits.DemoSuggestionStore")]
    public void TheDemoAccountWriterAndTheDemoReportPauseGoalChangeCommunityAndSuggestionStoresAreInternal(string name)
    {
        var type = ArchitectureModel.Persistence.GetType(name);

        Assert.NotNull(type);
        Assert.False(type.IsPublic, $"{name} is public.");
        Assert.False(type.IsNestedPublic, $"{name} is public.");
    }

    /// <summary>
    /// Slice 11 (specs/012 research R-12): the demo administration store is internal, so the demo administration data is
    /// written only through <c>IDemoAdministrationStore</c> (ADR 0010, ADR 0013, ADR 0035). The type must exist, so a
    /// rename cannot make the rule pass on nothing.
    /// </summary>
    [Fact]
    public void TheDemoAdministrationStoreIsInternal()
    {
        var type = ArchitectureModel.Persistence.GetType("HT.Persistence.Habits.DemoAdministrationStore");

        Assert.NotNull(type);
        Assert.False(type.IsPublic, "DemoAdministrationStore is public.");
        Assert.False(type.IsNestedPublic, "DemoAdministrationStore is public.");
    }
}
