using System.Reflection;
using ArchUnitNET.xUnit;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using Xunit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HT.ArchitectureTests;

public sealed class McpBoundaryTests
{
    private const string McpHostNamespace = @"^HT\.Ui\.Mcp(\..*)?$";

    [Fact]
    public void McpHostUsesUseCasesRatherThanPersistenceOrIdentity()
    {
        Types().That().ResideInNamespaceMatching(McpHostNamespace)
            .Should().NotDependOnAny(Types(true).That().HaveFullNameMatching(
                @"^(HT\.Persistence\.|Microsoft\.EntityFrameworkCore\.|Microsoft\.AspNetCore\.Identity\.|HT\.Application\..*\.I\w*Store$)"))
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void OnlyTheMcpTransportMayUseTheSdk()
    {
        Types().That().DoNotResideInNamespaceMatching(McpHostNamespace)
            .Should().NotDependOnAny(Types(true).That().HaveFullNameMatching(@"^ModelContextProtocol\."))
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void PersonalToolsDoNotCallWebUseCasesOrUseWebReadModels()
    {
        Types().That().HaveFullNameMatching(@"^HT\.Ui\.Mcp\.McpPersonalTools([+/].*)?$")
            .Should().NotDependOnAny(Types(true).That().HaveFullNameMatching(@"^HT\.Application\.(?!Mcp\.)"))
            .Check(ArchitectureModel.Architecture);
    }

    [Fact]
    public void PersonalReadsTakeTypedInputsAndReturnDedicatedViews()
    {
        AssertRead<IReadOnlyList<McpCurrentGoal>>(typeof(McpCurrentGoalReads), "ListAsync");
        AssertRead<IReadOnlyList<McpEndedAttempt>>(typeof(McpAttemptReads), "ListHistoryAsync");
        AssertRead<IReadOnlyList<McpGoalAttempt>>(typeof(McpAttemptReads), "ListAttemptsAsync", typeof(GoalId));
        AssertRead<IReadOnlyList<McpEvaluationResult>>(typeof(McpEvaluationReads), "ListAsync",
            typeof(McpEvaluationScope), typeof(DateOnly), typeof(DateOnly), typeof(EvaluationState?));
        AssertRead<McpPersonalReport>(typeof(McpReportReads), "GetAsync", typeof(GoalId), typeof(int?));
        AssertRead<McpRangeConsistency>(typeof(McpRangeConsistencyReads), "GetAsync",
            typeof(GoalId), typeof(int?), typeof(DateOnly), typeof(DateOnly));

        Assert.Equal(typeof(GoalId?), typeof(McpEvaluationScope).GetProperty("GoalId")?.PropertyType);
        Assert.Equal(typeof(int?), typeof(McpEvaluationScope).GetProperty("AttemptNumber")?.PropertyType);
        Assert.Equal(typeof(McpScopeKind), typeof(McpEvaluationScope).GetProperty("Kind")?.PropertyType);
    }

    [Fact]
    public void PersonalViewsExposeOnlyAllowlistedFieldsAndTypes()
    {
        const string goalFields = "GoalId OwnGoalName HabitName AttemptNumber ";
        (Type View, string Fields)[] allowlist =
        [
            (typeof(McpTarget), "Direction Measurement Amount CountUnit DurationUnit"),
            (typeof(McpSchedule), "Kind Days Times Period"),
            (typeof(McpProgress), "Kind Value Of Unit"),
            (typeof(McpConsistency), "MetCount FinalCount Percent"),
            (typeof(McpStreaks), "Current Longest Unit"),
            (typeof(McpFigures), "Consistency Streaks"),
            (typeof(McpEvaluationResult), goalFields + "Kind FirstDate LastDate StartsAt EndsAt GraceEndsAt Target Progress State"),
            (typeof(McpCurrentGoal), goalFields + "Schedule Target CurrentResult Figures"),
            (typeof(McpEndedAttempt), goalFields + "AttemptName StartDate LastDate EndingDate Outcome IsLatest CountUnit Figures"),
            (typeof(McpGoalAttempt), goalFields + "AttemptName StartDate IsLatest LastDate EndingDate Outcome Schedule Target Figures"),
            (typeof(McpPersonalReport), goalFields + "Schedule Target Figures RecentResults Trend"),
            (typeof(McpRecentResults), "Results Counts"),
            (typeof(McpRecentResult), "FirstDate LastDate State Progress"),
            (typeof(McpTrend), "Kind Span Target TargetUnit MaxBars Bars"),
            (typeof(McpTrendBar), "FirstDate LastDate Value Target Unit Mark"),
            (typeof(McpRangeConsistency), goalFields + "From Through CountUnit Consistency"),
        ];

        var allowedTypes = allowlist.Select(entry => entry.View).ToHashSet();
        allowedTypes.UnionWith([typeof(GoalId), typeof(string), typeof(int), typeof(bool), typeof(DateOnly), typeof(DateTimeOffset)]);
        foreach (var (view, fields) in allowlist)
        {
            var properties = view.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            Assert.Equal(fields.Split(' ').Order(StringComparer.Ordinal),
                properties.Select(property => property.Name).Order(StringComparer.Ordinal));
            Assert.Empty(view.GetFields(BindingFlags.Public | BindingFlags.Instance));

            foreach (var property in properties)
            {
                Assert.True(IsAllowedViewType(property.PropertyType, allowedTypes), $"{view.Name}.{property.Name}: {property.PropertyType}");
            }
        }
    }

    private static void AssertRead<T>(Type service, string name, params Type[] inputs) where T : class
    {
        var method = Assert.Single(service.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
            method => method.Name == name);
        Type[] expected = [typeof(ActingUser), .. inputs, typeof(DateTimeOffset), typeof(CancellationToken)];
        Assert.Equal(expected, method.GetParameters().Select(parameter => parameter.ParameterType));
        Assert.Equal(typeof(Task<McpReadResult<T>>), method.ReturnType);
    }

    private static bool IsAllowedViewType(Type type, HashSet<Type> allowedTypes)
    {
        if (type.IsGenericType)
        {
            var container = type.GetGenericTypeDefinition();
            return (container == typeof(Nullable<>) || container == typeof(IReadOnlyList<>) || container == typeof(IReadOnlyDictionary<,>))
                && type.GetGenericArguments().All(argument => IsAllowedViewType(argument, allowedTypes));
        }

        return allowedTypes.Contains(type)
            || (type.IsEnum && (type.Assembly == ArchitectureModel.Domain || type == typeof(DayOfWeek)
                || type == typeof(McpEvaluationKind)));
    }
}
