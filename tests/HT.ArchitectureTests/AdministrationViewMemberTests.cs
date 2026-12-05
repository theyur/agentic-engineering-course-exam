using System.Reflection;
using HT.Application.Administration;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using Xunit;

namespace HT.ArchitectureTests;

/// <summary>
/// What the account administration use cases return (specs/012 research R-11, FR-022, ADR 0033): <see cref="AccountListEntry"/>
/// has exactly data-model.md's public members with their types, and no public member of a view or result type of
/// <c>HT.Application.Administration</c> has the type of an account, a goal, record, note, custom habit, figure, band or
/// community view, nor an <see cref="AccountId"/> except <see cref="AccountListEntry.Id"/>. The port's records
/// (<see cref="RegisteredAccountRecord"/>, <see cref="AccountTarget"/>), which never leave the service, the port, the
/// service and the texts are not results. US2 (T066) adds the feedback views: <see cref="FeedbackItem"/> and
/// <see cref="FeedbackDetails"/> have exactly data-model.md's members, and no view or result of <c>HT.Application.Feedback</c>
/// has an <see cref="AccountId"/> member or a forbidden type.
/// </summary>
public sealed class AdministrationViewMemberTests
{
    private const string Administration = "HT.Application.Administration";

    /// <summary>Namespaces whose types no result may expose: goals, records and notes, figures, exemptions, community, habits.</summary>
    private static readonly string[] ForbiddenNamespaces =
    [
        "HT.Domain.Goals",
        "HT.Domain.Records",
        "HT.Domain.Evaluation",
        "HT.Domain.Exemptions",
        "HT.Domain.Reports",
        "HT.Domain.Community",
        "HT.Domain.Habits",
        "HT.Domain.Suggestions",
        "HT.Application.Goals",
        "HT.Application.Records",
        "HT.Application.Exemptions",
        "HT.Application.Reports",
        "HT.Application.Community",
        "HT.Application.Habits",
        "HT.Application.Suggestions",
    ];

    /// <summary>Types of <c>HT.Domain.Accounts</c> no result may expose: the account itself and its private parts.</summary>
    private static readonly Type[] ForbiddenAccountTypes =
    [
        typeof(Account), typeof(AccountName), typeof(AccountDeactivation), typeof(SignInBlock), typeof(ActingUser), typeof(Email),
    ];

    /// <summary>The only member of type <see cref="AccountId"/>: the listed account's identifier, which deactivate and reactivate take.</summary>
    private static readonly string[] AllowedAccountIds = [$"{nameof(AccountListEntry)}.{nameof(AccountListEntry.Id)}"];

    /// <summary>The port, its records and outcomes, the service and the texts: not results.</summary>
    private static readonly Type[] NotResults =
    [
        typeof(IAccountAdministrationStore), typeof(RegisteredAccountRecord), typeof(AccountTarget),
        typeof(AccountAdministrationService), typeof(AdministrationTexts),
    ];

    private static readonly (string Name, Type Type)[] EntryMembers =
    [
        ("Id", typeof(AccountId)),
        ("Email", typeof(string)),
        ("RegisteredMonth", typeof(DateOnly?)),
        ("RegisteredMonthText", typeof(string)),
        ("State", typeof(AccountState)),
        ("StateText", typeof(string)),
        ("DeactivatedOn", typeof(DateOnly?)),
        ("DeactivationReason", typeof(string)),
        ("PublicDisplayName", typeof(string)),
        ("CommunityStateText", typeof(string)),
    ];

    /// <summary>data-model.md "Views": <see cref="FeedbackItem"/>'s members; <see cref="FeedbackDetails"/> adds the internal note.</summary>
    private static readonly (string Name, Type Type)[] ItemMembers =
    [
        ("Id", typeof(FeedbackId)),
        ("SentOn", typeof(DateOnly)),
        ("SentAtTime", typeof(TimeOnly)),
        ("SentAt", typeof(DateTimeOffset)),
        ("Topic", typeof(FeedbackTopic)),
        ("TopicText", typeof(string)),
        ("SenderEmail", typeof(string)),
        ("Message", typeof(string)),
        ("State", typeof(FeedbackState)),
        ("StateText", typeof(string)),
    ];

    /// <summary>The feedback port, its record (which holds the sender's <see cref="Email"/> and never leaves the services), the services and the texts: not results.</summary>
    private static readonly Type[] FeedbackNotResults =
    [
        typeof(IFeedbackStore), typeof(FeedbackRecord), typeof(FeedbackService), typeof(FeedbackReviewService), typeof(FeedbackTexts),
    ];

    [Fact]
    public void AccountListEntryHasExactlyTheListedMembers() => AssertMembers(typeof(AccountListEntry), EntryMembers);

    [Fact]
    public void FeedbackItemAndFeedbackDetailsHaveExactlyTheListedMembers()
    {
        AssertMembers(typeof(FeedbackItem), ItemMembers);
        AssertMembers(typeof(FeedbackDetails), [.. ItemMembers, ("InternalNote", typeof(string))]);
    }

    /// <summary>
    /// US2 (T066): no view or result of <c>HT.Application.Feedback</c> has an <see cref="AccountId"/> member (the sender's
    /// identifier never crosses, FR-040), an account type or a goal, record, note, custom habit, figure or community type.
    /// </summary>
    [Fact]
    public void NoFeedbackResultExposesAnAccountIdentifierAnAccountOrPrivateTrackingData()
    {
        var results = ArchitectureModel.Application.GetExportedTypes()
            .Where(t => t.Namespace == "HT.Application.Feedback" && !t.IsInterface && !t.IsEnum && !FeedbackNotResults.Contains(t))
            .ToList();
        Assert.Contains(typeof(FeedbackItem), results);
        Assert.Contains(typeof(FeedbackDetails), results);
        Assert.Contains(typeof(FeedbackListResult), results);
        Assert.Contains(typeof(FeedbackReadResult), results);
        Assert.Contains(typeof(FeedbackStateResult), results);
        Assert.Contains(typeof(FeedbackNoteResult), results);
        Assert.Contains(typeof(FeedbackCountResult), results);
        Assert.Contains(typeof(FeedbackSendResult), results);

        Assert.Empty(results.SelectMany(Violations));
    }

    private static void AssertMembers(Type view, IEnumerable<(string Name, Type Type)> members)
    {
        Assert.True(view.IsSealed, $"{view.Name} is sealed");
        Assert.Equal(
            members.Select(m => Line(m.Name, m.Type)).Order(StringComparer.Ordinal),
            view.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(p => Line(p.Name, p.PropertyType))
                .Order(StringComparer.Ordinal));
    }

    [Fact]
    public void NoAdministrationResultExposesAnAccountPrivateTrackingDataOrAnotherAccountIdentifier()
    {
        var results = ResultTypes();
        Assert.Contains(typeof(AccountListEntry), results);
        Assert.Contains(typeof(AccountListResult), results);
        Assert.Contains(typeof(AccountDeactivateResult), results);
        Assert.Contains(typeof(AccountReactivateResult), results);

        Assert.Empty(results.SelectMany(Violations));
    }

    /// <summary>The check sees through nullable values and lists, so a forbidden type hidden in one cannot pass.</summary>
    [Fact]
    public void TheCheckSeesForbiddenTypesInsideNullableValuesAndLists()
    {
        var violations = Violations(typeof(Canary)).ToList();

        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Owner)}", violations);
        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Accounts)}", violations);
        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Goals)}", violations);
        Assert.Contains($"{nameof(Canary)}.{nameof(Canary.Habits)}", violations);
        Assert.DoesNotContain($"{nameof(Canary)}.{nameof(Canary.Name)}", violations);
    }

    private static List<Type> ResultTypes() =>
    [
        .. ArchitectureModel.Application.GetExportedTypes()
            .Where(t => t.Namespace == Administration && !t.IsInterface && !t.IsEnum && !NotResults.Contains(t)),
    ];

    private static IEnumerable<string> Violations(Type type)
    {
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
        {
            var member = $"{type.Name}.{property.Name}";
            var parts = Parts(property.PropertyType).ToList();
            var hasAccountId = parts.Contains(typeof(AccountId)) && !AllowedAccountIds.Contains(member);
            var hasAccountType = parts.Any(ForbiddenAccountTypes.Contains);
            var hasForbidden = parts.Any(t => t.Namespace is { } ns && ForbiddenNamespaces.Contains(ns));
            if (hasAccountId || hasAccountType || hasForbidden)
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

    private static string Line(string name, Type type) => $"{name}: {type.FullName}";

    private sealed class Canary
    {
        public AccountId? Owner { get; init; }

        public IReadOnlyList<Account> Accounts { get; init; } = [];

        public GoalId[] Goals { get; init; } = [];

        public IReadOnlyList<HabitId> Habits { get; init; } = [];

        public string Name { get; init; } = "";
    }
}
