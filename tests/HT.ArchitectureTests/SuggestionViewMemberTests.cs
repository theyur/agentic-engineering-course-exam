using System.Reflection;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using Xunit;

namespace HT.ArchitectureTests;

/// <summary>
/// What the habit suggestion use cases return (research R-07, R-10; FR-022, ADR 0031): the three review view records
/// have exactly data-model.md's public members with their types, and no public member of a type of
/// <c>HT.Application.Suggestions</c> has the type of an account or a custom habit identifier, a goal, record, note,
/// figure, exemption or community type. The only <see cref="HabitId"/> members are the new catalog habit's identifier
/// for the administrator, <see cref="SuggestionDecisionResult.CatalogHabitId"/> and the port's
/// <see cref="DecideResult.CatalogHabit"/>, never the custom habit's.
/// </summary>
public sealed class SuggestionViewMemberTests
{
    private const string Suggestions = "HT.Application.Suggestions";

    /// <summary>Namespaces whose types no suggestion type may expose: accounts, goals, records and notes, figures, exemptions, community.</summary>
    private static readonly string[] ForbiddenNamespaces =
    [
        "HT.Domain.Accounts",
        "HT.Domain.Goals",
        "HT.Domain.Records",
        "HT.Domain.Evaluation",
        "HT.Domain.Exemptions",
        "HT.Domain.Reports",
        "HT.Domain.Community",
        "HT.Application.Accounts",
        "HT.Application.Goals",
        "HT.Application.Records",
        "HT.Application.Exemptions",
        "HT.Application.Reports",
        "HT.Application.Community",
    ];

    /// <summary>The only members of type <see cref="HabitId"/>: the new catalog habit's identifier.</summary>
    private static readonly string[] AllowedHabitIds =
    [
        $"{nameof(SuggestionDecisionResult)}.{nameof(SuggestionDecisionResult.CatalogHabitId)}",
        $"{nameof(DecideResult)}.{nameof(DecideResult.CatalogHabit)}",
    ];

    private static readonly (string Name, Type Type)[] QueueEntryMembers =
    [
        ("Id", typeof(HabitSuggestionId)),
        ("Name", typeof(string)),
        ("Description", typeof(string)),
        ("Category", typeof(Category)),
        ("Intent", typeof(Intent)),
        ("Icon", typeof(string)),
        ("Message", typeof(string)),
        ("SentAt", typeof(DateTimeOffset)),
        ("SentOn", typeof(DateOnly)),
    ];

    public static TheoryData<Type, string[]> ViewMembers => new()
    {
        { typeof(SuggestionQueueEntry), Describe(QueueEntryMembers) },
        { typeof(WaitingSuggestion), Describe([.. QueueEntryMembers, ("Sender", typeof(string))]) },
        {
            typeof(DecidedSuggestion),
            Describe(
            [
                ("Id", typeof(HabitSuggestionId)),
                ("Name", typeof(string)),
                ("Description", typeof(string)),
                ("Category", typeof(Category)),
                ("Intent", typeof(Intent)),
                ("Icon", typeof(string)),
                ("Sender", typeof(string)),
                ("Message", typeof(string)),
                ("SentAt", typeof(DateTimeOffset)),
                ("SentOn", typeof(DateOnly)),
                ("Decision", typeof(HabitSuggestionDecision)),
                ("DecisionText", typeof(string)),
                ("DecidedAt", typeof(DateTimeOffset)),
                ("DecidedOn", typeof(DateOnly)),
                ("Reason", typeof(string)),
            ])
        },
    };

    [Theory]
    [MemberData(nameof(ViewMembers))]
    public void EachReviewViewHasExactlyTheListedMembers(Type view, string[] expected)
    {
        Assert.True(view.IsSealed, $"{view.Name} is sealed");
        Assert.Equal(expected.Order(StringComparer.Ordinal), Describe(view).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void NoSuggestionTypeExposesAnAccountACustomHabitOrPrivateTrackingData()
    {
        var types = SuggestionTypes();
        Assert.Contains(typeof(SuggestResult), types);
        Assert.Contains(typeof(SuggestionHistoryResult), types);
        Assert.Contains(typeof(HabitSuggestionRecord), types);

        Assert.Empty(types.SelectMany(Violations));
    }

    /// <summary>The check sees through nullable values and lists, so an identifier hidden in one cannot pass.</summary>
    [Fact]
    public void TheCheckSeesIdentifiersInsideNullableValuesAndLists()
    {
        var violations = Violations(typeof(Canary)).ToList();

        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Owner)}", violations);
        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Habits)}", violations);
        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Goals)}", violations);
        Assert.DoesNotContain($"{nameof(Canary)}.{nameof(Canary.Name)}", violations);
    }

    private static List<Type> SuggestionTypes() =>
        [.. ArchitectureModel.Application.GetExportedTypes().Where(t => t.Namespace == Suggestions && !t.IsInterface && !t.IsEnum)];

    private static IEnumerable<string> Violations(Type type)
    {
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
        {
            var member = $"{type.Name}.{property.Name}";
            var parts = Parts(property.PropertyType).ToList();
            var hasHabitId = parts.Contains(typeof(HabitId)) && !AllowedHabitIds.Contains(member);
            var hasForbidden = parts.Any(t => t.Namespace is { } ns && ForbiddenNamespaces.Contains(ns));
            if (hasHabitId || hasForbidden)
            {
                yield return member;
            }
        }
    }

    /// <summary>The type, and recursively its element type and generic arguments (nullable values, lists).</summary>
    private static IEnumerable<Type> Parts(Type type)
    {
        yield return type;

        var inner = type.IsArray ? [type.GetElementType()!] : type.IsGenericType ? type.GetGenericArguments() : [];
        foreach (var part in inner.SelectMany(Parts))
        {
            yield return part;
        }
    }

    private static string[] Describe((string Name, Type Type)[] members) => [.. members.Select(m => Line(m.Name, m.Type))];

    private static IEnumerable<string> Describe(Type view) =>
        view.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(p => Line(p.Name, p.PropertyType));

    private static string Line(string name, Type type) => $"{name}: {type.FullName}";

    private sealed class Canary
    {
        public AccountId? Owner { get; init; }

        public IReadOnlyList<HabitId> Habits { get; init; } = [];

        public GoalId[] Goals { get; init; } = [];

        public string Name { get; init; } = "";
    }
}
