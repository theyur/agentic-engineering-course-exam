using System.Reflection;
using Xunit;

namespace HT.ArchitectureTests;

/// <summary>
/// No public or protected member of HT.Domain or HT.Application has a NodaTime type in its signature, generic
/// arguments included, so the AC surface (ADR 0003) and every page use BCL dates and instants only (ADR 0017,
/// research R-01, R-13).
/// </summary>
public sealed class PublicSurfaceTests
{
    private const BindingFlags Declared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static TheoryData<string> SurfaceAssemblies =>
        new(ArchitectureModel.Domain.GetName().Name!, ArchitectureModel.Application.GetName().Name!);

    [Theory]
    [MemberData(nameof(SurfaceAssemblies))]
    public void NoPublicOrProtectedSignatureHasANodaTimeType(string assemblyName)
    {
        var assembly = new[] { ArchitectureModel.Domain, ArchitectureModel.Application }.Single(a => a.GetName().Name == assemblyName);

        Assert.Empty(assembly.GetExportedTypes().SelectMany(Violations));
    }

    /// <summary>
    /// Slice 5 (research R-13): the new public types of <c>HT.Domain.Records</c>, <c>HT.Domain.Evaluation</c> and
    /// <c>HT.Application.Records</c> are in the surface checked above and have no NodaTime type in a signature. The
    /// namespaces must be exported and hold the named types, so moving them cannot make the rule pass on nothing.
    /// <c>NoteWrite</c> and <c>NoteWriteKind</c> join them with specs/006-note-editing (research R-11), and the report
    /// types of <c>HT.Domain.Reports</c> with specs/007-personal-reports (research R-14), and the exemption types of
    /// <c>HT.Domain.Exemptions</c> and <c>TrendMark</c> with specs/008-excusals-and-pauses (research R-11), with the
    /// store write of <c>HT.Application.Records</c> and the texts of <c>HT.Application.Exemptions</c>. The attempt and
    /// ending types of <c>HT.Domain.Goals</c> join them with specs/009-goal-changes (research R-12), with the use cases,
    /// views and results of <c>HT.Application.Goals</c> and <c>HT.Application.Reports</c> and the demo goal-change types
    /// of <c>HT.Application.Operator</c> (research R-09). The community types of <c>HT.Domain.Community</c> join them with
    /// specs/010-community (research R-10), with the community port and its facts, the texts, the views and the results of <c>HT.Application.Community</c>.
    /// The habit suggestion types of <c>HT.Domain.Suggestions</c> join them with specs/011-suggest-for-catalog (research R-10),
    /// with the habit suggestion port, its contract types, the texts, the views, the results and the use cases
    /// <c>HabitSuggestionService</c> and <c>SuggestionReviewService</c> of <c>HT.Application.Suggestions</c> and the owner's <c>HabitSuggestionStatusView</c> on <c>CustomHabitView</c> of <c>HT.Application.Habits</c>.
    /// The deactivation types of <c>HT.Domain.Accounts</c> (with <c>Account</c>, which gains <c>Deactivation</c>) and the feedback
    /// types of the new <c>HT.Domain.Feedback</c> join them with specs/012-administration (research R-01, R-15), with the
    /// account administration port, its records, the texts, the views, the results and the use case
    /// <c>AccountAdministrationService</c> of the new <c>HT.Application.Administration</c> (research R-10), and the feedback
    /// texts, port, records, send result and the use case <c>FeedbackService</c> of the new <c>HT.Application.Feedback</c>,
    /// with its review views, results and the use case <c>FeedbackReviewService</c> (US2).
    /// </summary>
    [Theory]
    [InlineData("HT.Domain.Records", "RecordValue")]
    [InlineData("HT.Domain.Evaluation", "Evaluator")]
    [InlineData("HT.Application.Records", "RecordingText")]
    [InlineData("HT.Application.Records", "IRecordStore")]
    [InlineData("HT.Application.Records", "RecordPreview")]
    [InlineData("HT.Application.Records", "NoteWrite")]
    [InlineData("HT.Application.Records", "NoteWriteKind")]
    [InlineData("HT.Domain.Reports", "Consistency")]
    [InlineData("HT.Domain.Reports", "Streaks")]
    [InlineData("HT.Domain.Reports", "StreakUnit")]
    [InlineData("HT.Domain.Reports", "StreakUnits")]
    [InlineData("HT.Domain.Reports", "TrendKind")]
    [InlineData("HT.Domain.Reports", "TrendSpan")]
    [InlineData("HT.Domain.Reports", "TrendBar")]
    [InlineData("HT.Domain.Reports", "Trend")]
    [InlineData("HT.Domain.Reports", "TrendBuilder")]
    [InlineData("HT.Domain.Reports", "TrendMark")]
    [InlineData("HT.Domain.Exemptions", "ExemptionLimits")]
    [InlineData("HT.Domain.Exemptions", "ExemptionReason")]
    [InlineData("HT.Domain.Exemptions", "Excusal")]
    [InlineData("HT.Domain.Exemptions", "PauseId")]
    [InlineData("HT.Domain.Exemptions", "Pause")]
    [InlineData("HT.Domain.Exemptions", "PauseTiming")]
    [InlineData("HT.Domain.Exemptions", "GoalExemptions")]
    [InlineData("HT.Domain.Exemptions", "PauseProblem")]
    [InlineData("HT.Domain.Exemptions", "PauseResumption")]
    [InlineData("HT.Domain.Exemptions", "PauseRules")]
    [InlineData("HT.Application.Records", "ExemptionStoreWrite")]
    [InlineData("HT.Application.Records", "ExemptionStoreWriteOutcome")]
    [InlineData("HT.Application.Exemptions", "ExcusalTexts")]
    [InlineData("HT.Application.Exemptions", "PauseTexts")]
    [InlineData("HT.Application.Exemptions", "ExcusalService")]
    [InlineData("HT.Application.Exemptions", "ExcuseResult")]
    [InlineData("HT.Application.Exemptions", "RemoveExcusalResult")]
    [InlineData("HT.Application.Exemptions", "PauseService")]
    [InlineData("HT.Application.Exemptions", "PauseResult")]
    [InlineData("HT.Application.Exemptions", "ResumeResult")]
    [InlineData("HT.Application.Exemptions", "CancelPauseResult")]
    [InlineData("HT.Application.Exemptions", "PausesResult")]
    [InlineData("HT.Application.Exemptions", "PauseView")]
    [InlineData("HT.Domain.Goals", "Outcome")]
    [InlineData("HT.Domain.Goals", "EndingNote")]
    [InlineData("HT.Domain.Goals", "GoalEnding")]
    [InlineData("HT.Domain.Goals", "GoalAttemptVersions")]
    [InlineData("HT.Domain.Goals", "GoalSettingsChange")]
    [InlineData("HT.Domain.Goals", "GoalEndingEffect")]
    [InlineData("HT.Application.Goals", "GoalChangeTexts")]
    [InlineData("HT.Application.Records", "EntrySettings")]
    [InlineData("HT.Application.Goals", "GoalSettingsView")]
    [InlineData("HT.Application.Goals", "GoalChangeService")]
    [InlineData("HT.Application.Goals", "GoalSettingsInput")]
    [InlineData("HT.Application.Goals", "SettingsChangeResult")]
    [InlineData("HT.Application.Goals", "SettingsChangeOutcome")]
    [InlineData("HT.Application.Goals", "GoalEndResult")]
    [InlineData("HT.Application.Goals", "GoalEndOutcome")]
    [InlineData("HT.Application.Goals", "NewAttemptInput")]
    [InlineData("HT.Application.Goals", "NewAttemptValues")]
    [InlineData("HT.Application.Goals", "NewAttemptValuesResult")]
    [InlineData("HT.Application.Goals", "NewAttemptValuesOutcome")]
    [InlineData("HT.Application.Goals", "AttemptStartResult")]
    [InlineData("HT.Application.Goals", "AttemptStartOutcome")]
    [InlineData("HT.Application.Reports", "AttemptService")]
    [InlineData("HT.Application.Reports", "AttemptView")]
    [InlineData("HT.Application.Reports", "AttemptDetails")]
    [InlineData("HT.Application.Reports", "AttemptListResult")]
    [InlineData("HT.Application.Reports", "AttemptListOutcome")]
    [InlineData("HT.Application.Reports", "AttemptReadResult")]
    [InlineData("HT.Application.Reports", "AttemptReadOutcome")]
    [InlineData("HT.Application.Reports", "EndedAttemptView")]
    [InlineData("HT.Application.Reports", "GoalHistoryListResult")]
    [InlineData("HT.Application.Reports", "GoalHistoryListOutcome")]
    [InlineData("HT.Application.Operator", "DemoVersion")]
    [InlineData("HT.Application.Operator", "DemoAttempt")]
    [InlineData("HT.Application.Operator", "DemoGoalChangeGoal")]
    [InlineData("HT.Application.Operator", "DemoGoalChanges")]
    [InlineData("HT.Application.Operator", "IDemoGoalChangeStore")]
    [InlineData("HT.Application.Operator", "DemoGoalChangeService")]
    [InlineData("HT.Application.Operator", "DemoGoalChangeLoadingResult")]
    [InlineData("HT.Application.Operator", "DemoGoalChangeLoadingOutcome")]
    [InlineData("HT.Application.Operator", "DemoGoalChangeAccountResult")]
    [InlineData("HT.Domain.Community", "PublicDisplayName")]
    [InlineData("HT.Domain.Community", "PublicDisplayNameProblem")]
    [InlineData("HT.Domain.Community", "CommunityParticipation")]
    [InlineData("HT.Domain.Community", "ConsistencyBand")]
    [InlineData("HT.Domain.Community", "CommunityConsistency")]
    [InlineData("HT.Domain.Community", "CommunityRules")]
    [InlineData("HT.Domain.Community", "ConsistencyBands")]
    [InlineData("HT.Domain.Community", "Rolling30DayWindow")]
    [InlineData("HT.Domain.Community", "CountedResult")]
    [InlineData("HT.Domain.Community", "CountedResults")]
    [InlineData("HT.Domain.Community", "CommunityParticipant")]
    [InlineData("HT.Domain.Community", "BandMembers")]
    [InlineData("HT.Domain.Community", "CatalogHabitPerformance")]
    [InlineData("HT.Domain.Community", "CommunityFigures")]
    [InlineData("HT.Application.Community", "ICommunityStore")]
    [InlineData("HT.Application.Community", "CommunityParticipantFacts")]
    [InlineData("HT.Application.Community", "CommunityGoalFacts")]
    [InlineData("HT.Application.Community", "ParticipationWriteOutcome")]
    [InlineData("HT.Application.Community", "CommunityTexts")]
    [InlineData("HT.Application.Community", "ParticipationView")]
    [InlineData("HT.Application.Community", "BandView")]
    [InlineData("HT.Application.Community", "CommunityBandsView")]
    [InlineData("HT.Application.Community", "BandCount")]
    [InlineData("HT.Application.Community", "BandSummaryView")]
    [InlineData("HT.Application.Community", "CatalogHabitPerformanceView")]
    [InlineData("HT.Application.Community", "CommunityView")]
    [InlineData("HT.Application.Community", "ParticipationReadResult")]
    [InlineData("HT.Application.Community", "ParticipationReadOutcome")]
    [InlineData("HT.Application.Community", "ParticipationSaveResult")]
    [InlineData("HT.Application.Community", "ParticipationSaveOutcome")]
    [InlineData("HT.Application.Community", "CatalogHabitPerformanceResult")]
    [InlineData("HT.Application.Community", "CatalogHabitPerformanceOutcome")]
    [InlineData("HT.Application.Community", "CommunityViewOutcome")]
    [InlineData("HT.Application.Community", "CommunityBandsResult")]
    [InlineData("HT.Application.Community", "BandSummaryResult")]
    [InlineData("HT.Application.Community", "CatalogHabitPerformanceListResult")]
    [InlineData("HT.Application.Community", "CommunityResult")]
    [InlineData("HT.Application.Community", "CommunityService")]
    [InlineData("HT.Application.Operator", "DemoParticipantAccount")]
    [InlineData("HT.Application.Operator", "DemoCommunity")]
    [InlineData("HT.Application.Operator", "IDemoCommunityStore")]
    [InlineData("HT.Application.Operator", "CreateDemoCommunityAccountOutcome")]
    [InlineData("HT.Application.Operator", "DemoCommunityService")]
    [InlineData("HT.Application.Operator", "DemoCommunityLoadingResult")]
    [InlineData("HT.Application.Operator", "DemoCommunityLoadingOutcome")]
    [InlineData("HT.Application.Operator", "DemoCommunityAccountResult")]
    [InlineData("HT.Application.Operator", "DemoCommunityAccountOutcome")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionId")]
    [InlineData("HT.Domain.Suggestions", "SuggestionMessage")]
    [InlineData("HT.Domain.Suggestions", "RejectReason")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionDecision")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionState")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionStatusKind")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionFact")]
    [InlineData("HT.Domain.Suggestions", "HabitSuggestionStatus")]
    [InlineData("HT.Application.Suggestions", "IHabitSuggestionStore")]
    [InlineData("HT.Application.Suggestions", "HabitSuggestionRecord")]
    [InlineData("HT.Application.Suggestions", "SuggestWriteOutcome")]
    [InlineData("HT.Application.Suggestions", "DecideOutcome")]
    [InlineData("HT.Application.Suggestions", "DecideResult")]
    [InlineData("HT.Application.Suggestions", "SuggestionDecisionCommand")]
    [InlineData("HT.Application.Suggestions", "SuggestionTexts")]
    [InlineData("HT.Application.Suggestions", "SuggestionQueueEntry")]
    [InlineData("HT.Application.Suggestions", "WaitingSuggestion")]
    [InlineData("HT.Application.Suggestions", "DecidedSuggestion")]
    [InlineData("HT.Application.Suggestions", "SuggestResult")]
    [InlineData("HT.Application.Suggestions", "SuggestOutcome")]
    [InlineData("HT.Application.Suggestions", "SuggestionQueueResult")]
    [InlineData("HT.Application.Suggestions", "SuggestionQueueOutcome")]
    [InlineData("HT.Application.Suggestions", "WaitingSuggestionResult")]
    [InlineData("HT.Application.Suggestions", "WaitingSuggestionOutcome")]
    [InlineData("HT.Application.Suggestions", "SuggestionDecisionResult")]
    [InlineData("HT.Application.Suggestions", "SuggestionDecisionOutcome")]
    [InlineData("HT.Application.Suggestions", "SuggestionRejectResult")]
    [InlineData("HT.Application.Suggestions", "SuggestionRejectOutcome")]
    [InlineData("HT.Application.Suggestions", "SuggestionHistoryResult")]
    [InlineData("HT.Application.Suggestions", "SuggestionHistoryOutcome")]
    [InlineData("HT.Application.Suggestions", "HabitSuggestionService")]
    [InlineData("HT.Application.Suggestions", "SuggestionReviewService")]
    [InlineData("HT.Application.Habits", "HabitSuggestionStatusView")]
    [InlineData("HT.Application.Habits", "CustomHabitView")]
    [InlineData("HT.Application.Operator", "DemoSuggestions")]
    [InlineData("HT.Application.Operator", "DemoSuggesterAccount")]
    [InlineData("HT.Application.Operator", "DemoSuggestedHabit")]
    [InlineData("HT.Application.Operator", "DemoSuggestion")]
    [InlineData("HT.Application.Operator", "IDemoSuggestionStore")]
    [InlineData("HT.Application.Operator", "CreateDemoSuggesterOutcome")]
    [InlineData("HT.Application.Operator", "DemoSuggestionService")]
    [InlineData("HT.Application.Operator", "DemoSuggestionLoadingResult")]
    [InlineData("HT.Application.Operator", "DemoSuggestionLoadingOutcome")]
    [InlineData("HT.Application.Operator", "DemoSuggestionAccountResult")]
    [InlineData("HT.Application.Operator", "DemoSuggestionAccountOutcome")]
    [InlineData("HT.Domain.Accounts", "AccountDeactivation")]
    [InlineData("HT.Domain.Accounts", "DeactivationReason")]
    [InlineData("HT.Domain.Accounts", "DeactivationReasonProblem")]
    [InlineData("HT.Domain.Accounts", "Account")]
    [InlineData("HT.Domain.Feedback", "FeedbackId")]
    [InlineData("HT.Domain.Feedback", "FeedbackTopic")]
    [InlineData("HT.Domain.Feedback", "FeedbackState")]
    [InlineData("HT.Domain.Feedback", "FeedbackTextProblem")]
    [InlineData("HT.Domain.Feedback", "FeedbackMessage")]
    [InlineData("HT.Domain.Feedback", "InternalNote")]
    [InlineData("HT.Application.Administration", "AdministrationTexts")]
    [InlineData("HT.Application.Administration", "IAccountAdministrationStore")]
    [InlineData("HT.Application.Administration", "RegisteredAccountRecord")]
    [InlineData("HT.Application.Administration", "AccountTarget")]
    [InlineData("HT.Application.Administration", "AccountStateChangeOutcome")]
    [InlineData("HT.Application.Administration", "AccountStateFilter")]
    [InlineData("HT.Application.Administration", "AccountState")]
    [InlineData("HT.Application.Administration", "AccountListEntry")]
    [InlineData("HT.Application.Administration", "AccountListResult")]
    [InlineData("HT.Application.Administration", "AccountListOutcome")]
    [InlineData("HT.Application.Administration", "AccountDeactivateResult")]
    [InlineData("HT.Application.Administration", "AccountDeactivateOutcome")]
    [InlineData("HT.Application.Administration", "AccountReactivateResult")]
    [InlineData("HT.Application.Administration", "AccountReactivateOutcome")]
    [InlineData("HT.Application.Administration", "AccountAdministrationService")]
    [InlineData("HT.Application.Feedback", "FeedbackTexts")]
    [InlineData("HT.Application.Feedback", "IFeedbackStore")]
    [InlineData("HT.Application.Feedback", "FeedbackRecord")]
    [InlineData("HT.Application.Feedback", "FeedbackFilter")]
    [InlineData("HT.Application.Feedback", "FeedbackStateChangeOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackSendResult")]
    [InlineData("HT.Application.Feedback", "FeedbackSendOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackService")]
    [InlineData("HT.Application.Feedback", "FeedbackItem")]
    [InlineData("HT.Application.Feedback", "FeedbackDetails")]
    [InlineData("HT.Application.Feedback", "FeedbackListResult")]
    [InlineData("HT.Application.Feedback", "FeedbackListOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackReadResult")]
    [InlineData("HT.Application.Feedback", "FeedbackReadOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackStateResult")]
    [InlineData("HT.Application.Feedback", "FeedbackStateOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackNoteResult")]
    [InlineData("HT.Application.Feedback", "FeedbackNoteOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackCountResult")]
    [InlineData("HT.Application.Feedback", "FeedbackCountOutcome")]
    [InlineData("HT.Application.Feedback", "FeedbackReviewService")]
    [InlineData("HT.Application.Operator", "DemoAdministration")]
    [InlineData("HT.Application.Operator", "DemoAdministrationAccount")]
    [InlineData("HT.Application.Operator", "DemoDeactivation")]
    [InlineData("HT.Application.Operator", "DemoFeedback")]
    [InlineData("HT.Application.Operator", "IDemoAdministrationStore")]
    [InlineData("HT.Application.Operator", "CreateDemoAdministrationAccountOutcome")]
    [InlineData("HT.Application.Operator", "DemoAdministrationService")]
    [InlineData("HT.Application.Operator", "DemoAdministrationLoadingResult")]
    [InlineData("HT.Application.Operator", "DemoAdministrationLoadingOutcome")]
    [InlineData("HT.Application.Operator", "DemoAdministrationAccountResult")]
    [InlineData("HT.Application.Operator", "DemoAdministrationAccountOutcome")]
    [InlineData("HT.Application.Operator", "IDemoShowcaseStore")]
    [InlineData("HT.Application.Operator", "DemoShowcaseLoadingResult")]
    [InlineData("HT.Application.Operator", "DemoShowcaseLoadingOutcome")]
    [InlineData("HT.Application.Operator", "DemoShowcaseAccountResult")]
    [InlineData("HT.Application.Operator", "DemoShowcaseAccountOutcome")]
    [InlineData("HT.Application.Operator", "DemoShowcase")]
    [InlineData("HT.Application.Operator", "DemoShowcaseService")]
    [InlineData("HT.Application.Operator", "DemoCommunityExpectations")]
    public void TheNewRecordingTypesHaveNoNodaTimeTypeInTheirSignatures(string ns, string typeName)
    {
        var types = new[] { ArchitectureModel.Domain, ArchitectureModel.Application }
            .SelectMany(a => a.GetExportedTypes())
            .Where(t => t.Namespace == ns)
            .ToList();

        Assert.Contains(types, t => t.Name == typeName);
        Assert.Empty(types.SelectMany(Violations));
    }

    /// <summary>The check sees every kind of signature, so a gap in it cannot pass silently.</summary>
    [Fact]
    public void TheCheckRecognisesEveryKindOfSignature()
    {
        var violations = Violations(typeof(Canary)).ToList();

        string[] expected =
        [
            "Field", "Property", "get_Property", "Return", "Parameter", "ProtectedParameter", ".ctor", "Event", "add_Event",
            "Generic", "Constrained", "Array", "ByRef", "CompareTo", "op_Implicit",
        ];
        Assert.All(expected, member => Assert.Contains($"{typeof(Canary).FullName}::{member}", violations));
        Assert.Contains(violations, line => line.EndsWith("implements System.IComparable`1[NodaTime.LocalDate]", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, line => line.Contains("Hidden", StringComparison.Ordinal));
        Assert.Empty(Violations(typeof(CleanCanary)));
    }

    /// <summary>One line per public or protected signature of <paramref name="type"/> that mentions a NodaTime type.</summary>
    private static IEnumerable<string> Violations(Type type)
    {
        var name = type.FullName;
        if (type.BaseType is { } baseType && HasNodaTime(baseType))
        {
            yield return $"{name} derives from {baseType}";
        }

        foreach (var contract in type.GetInterfaces().Where(HasNodaTime))
        {
            yield return $"{name} implements {contract}";
        }

        foreach (var member in type.GetMembers(Declared))
        {
            Type[] types = member switch
            {
                FieldInfo field when field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly => [field.FieldType],
                PropertyInfo property when property.GetAccessors(true).Any(Visible) =>
                    [property.PropertyType, .. property.GetIndexParameters().Select(p => p.ParameterType)],
                EventInfo e when e.AddMethod is { } add && Visible(add) => [e.EventHandlerType!],
                MethodBase method when Visible(method) => Signature(method),
                _ => [],
            };

            if (types.Any(HasNodaTime))
            {
                yield return $"{name}::{member.Name}";
            }
        }
    }

    /// <summary>Parameters, the return type and the constraints of generic parameters.</summary>
    private static Type[] Signature(MethodBase method)
    {
        Type[] returnType = method is MethodInfo info ? [info.ReturnType] : [];
        IEnumerable<Type> constraints = method.IsGenericMethodDefinition
            ? method.GetGenericArguments().SelectMany(argument => argument.GetGenericParameterConstraints())
            : [];
        return [.. method.GetParameters().Select(p => p.ParameterType), .. returnType, .. constraints];
    }

    /// <summary>Public, protected or protected internal: what another assembly can see.</summary>
    private static bool Visible(MethodBase method) => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;

    /// <summary>The type, its element type (array, by-ref, pointer) and its generic arguments, at any depth.</summary>
    private static bool HasNodaTime(Type type)
    {
        if (type.HasElementType)
        {
            return HasNodaTime(type.GetElementType()!);
        }

        if (type.Namespace is { } ns && (ns == "NodaTime" || ns.StartsWith("NodaTime.", StringComparison.Ordinal)))
        {
            return true;
        }

        return type.IsGenericType && !type.IsGenericTypeDefinition && type.GetGenericArguments().Any(HasNodaTime);
    }

    /// <summary>One visible signature of each kind with a NodaTime type, and hidden ones, which are allowed.</summary>
    public class Canary : IComparable<NodaTime.LocalDate>
    {
        public readonly NodaTime.Instant Field = NodaTime.Instant.MinValue;

        public Canary(NodaTime.Duration duration) => _ = duration;

        public static event EventHandler<NodaTime.Period>? Event
        {
            add => _ = value;
            remove => _ = value;
        }

        public static NodaTime.LocalDate Property => NodaTime.LocalDate.MinIsoValue;

        public static implicit operator NodaTime.Instant(Canary canary) => canary.Field;

        public static NodaTime.Instant Return() => NodaTime.Instant.MinValue;

        public static void Parameter(NodaTime.Instant instant) => _ = instant;

        public static IReadOnlyList<KeyValuePair<string, NodaTime.LocalDate?>> Generic() => [];

        public static void Constrained<T>(T value)
            where T : IComparable<NodaTime.Instant> => _ = value;

        public static NodaTime.Offset[] Array() => [];

        public static void ByRef(out NodaTime.Instant instant) => instant = NodaTime.Instant.MinValue;

        public int CompareTo(NodaTime.LocalDate other) => Property.CompareTo(other);

        internal static NodaTime.Instant InternalHidden() => PrivateHidden();

        protected static void ProtectedParameter(NodaTime.DateTimeZone zone) => _ = zone;

        private static NodaTime.Instant PrivateHidden() => NodaTime.Instant.MaxValue;
    }

    /// <summary>A surface with BCL types only; its internal NodaTime member is allowed.</summary>
    public class CleanCanary
    {
        public DateOnly Date { get; } = DateOnly.MinValue;

        public static DateTimeOffset At(DateOnly date) => new(date, TimeOnly.MinValue, TimeSpan.Zero);

        internal static NodaTime.Instant InternalHidden() => NodaTime.Instant.MinValue;
    }
}
