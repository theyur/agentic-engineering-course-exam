using System.Reflection;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Exemptions;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using Xunit;

namespace HT.ArchitectureTests;

/// <summary>
/// Research R-12, constitution III: the parameters of the habit use cases and ports, checked by reflection. The
/// public catalog takes no acting user, or the acting user first for its goal information (slice 4 research R-09);
/// use cases for signed-in users take the acting user first and never an
/// account identifier; the custom-habit port and the goal port take the owner first, and the record port the owner
/// and then the goal (slice 5 research R-13). Slice 9: the community port takes the owner first, except its
/// consent-scoped read, the named exception of ADR 0030. Slice 10: the habit suggestion port takes the owner first for
/// sending, except its review members, the named exception of ADR 0031.
/// </summary>
public sealed class UseCaseParameterTests
{
    private const string CountAcrossOwners = "CountUsingCatalogHabitAsync";

    private static IEnumerable<MethodInfo> PublicMethods(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName);

    private static bool Takes(MethodInfo method, Type type) =>
        method.GetParameters().Any(p => p.ParameterType == type || Nullable.GetUnderlyingType(p.ParameterType) == type);

    public static TheoryData<Type> SignedInServices =>
        new(typeof(CatalogAdministrationService), typeof(CustomHabitService), typeof(GoalService), typeof(ProfileService),
            typeof(RecordingService), typeof(ReportService), typeof(ExcusalService), typeof(PauseService), typeof(GoalChangeService),
            typeof(AttemptService), typeof(HabitSuggestionService), typeof(SuggestionReviewService), typeof(AccountAdministrationService),
            typeof(FeedbackService), typeof(FeedbackReviewService));

    /// <summary>
    /// Slice 11 (specs/012 FR-025, research R-10, plan Complexity Tracking): the only use cases that take an account
    /// identifier, ADR 0033's named exception. Deactivating and reactivating act on a target account chosen by the acting
    /// administrator, so they take its identifier after the acting user; they return no data of the target. Every other
    /// method of the signed-in services, the account list included, takes none.
    /// </summary>
    private static readonly (Type Service, string Method)[] TargetAccountExceptions =
    [
        (typeof(AccountAdministrationService), nameof(AccountAdministrationService.DeactivateAsync)),
        (typeof(AccountAdministrationService), nameof(AccountAdministrationService.ReactivateAsync)),
    ];

    [Fact]
    public void Every_public_method_of_GoalChangeService_takes_the_acting_user_first_and_the_cancellation_token_last()
    {
        // Slice 8 (T061, contracts/application-api.md "GoalChangeService"): every use case is async, the acting user
        // first and the token last.
        var methods = PublicMethods(typeof(GoalChangeService)).ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, .., { } last]
                || first.ParameterType != typeof(ActingUser)
                || last.ParameterType != typeof(CancellationToken)
                || !typeof(Task).IsAssignableFrom(m.ReturnType))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Theory]
    [InlineData(nameof(GoalChangeService.ChangeSettingsAsync))]
    [InlineData(nameof(GoalChangeService.EndAsync))]
    [InlineData(nameof(GoalChangeService.GetNewAttemptValuesAsync))]
    [InlineData(nameof(GoalChangeService.StartAttemptAsync))]
    public void GoalChangeService_has_the_use_case(string name)
    {
        // Slice 8 (T061, T071): each use case of contracts/application-api.md "GoalChangeService" is a public method, so
        // the rule above covers it.
        Assert.Single(PublicMethods(typeof(GoalChangeService)), m => m.Name == name);
    }

    [Fact]
    public void Every_public_method_of_AttemptService_takes_the_acting_user_first_and_the_cancellation_token_last()
    {
        // Slice 8 (T083, contracts/application-api.md "AttemptService"): every use case is async, the acting user first and
        // the token last.
        var methods = PublicMethods(typeof(AttemptService)).ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, .., { } last]
                || first.ParameterType != typeof(ActingUser)
                || last.ParameterType != typeof(CancellationToken)
                || !typeof(Task).IsAssignableFrom(m.ReturnType))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Theory]
    [InlineData(nameof(AttemptService.GetAttemptsAsync))]
    [InlineData(nameof(AttemptService.GetAttemptAsync))]
    [InlineData(nameof(AttemptService.GetGoalHistoryAsync))]
    public void AttemptService_has_the_use_case(string name)
    {
        // Slice 8 (T083, T093): each use case of contracts/application-api.md "AttemptService" is a public method,
        // so the rule above covers it.
        Assert.Single(PublicMethods(typeof(AttemptService)), m => m.Name == name);
    }

    [Fact]
    public void Every_method_of_the_custom_habit_port_takes_the_owner_first()
    {
        var methods = typeof(ICustomHabitStore).GetMethods();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, ..] || first.ParameterType != typeof(AccountId))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_method_of_the_goal_port_takes_the_owner_first_except_the_count_across_owners()
    {
        var methods = typeof(IGoalStore).GetMethods();
        Assert.NotEmpty(methods);

        // The one exception (slice 4 research R-08, R-13): a count across owners for the unpublish confirmation.
        var offenders = methods
            .Where(m => m.Name != CountAcrossOwners)
            .Where(m => m.GetParameters() is not [{ } first, ..] || first.ParameterType != typeof(AccountId))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_method_of_the_record_port_takes_the_owner_first_and_the_goal_second_with_no_exception()
    {
        var methods = typeof(IRecordStore).GetMethods();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, { } second, ..]
                || first.ParameterType != typeof(AccountId)
                || second.ParameterType != typeof(GoalId))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_method_of_the_community_port_takes_the_owner_first_except_the_consent_scoped_read()
    {
        // Slice 9 (ADR 0030, plan Constitution Check V): the three owner members act only on the given owner's row, so
        // they take the owner first. ReadParticipantsAsync takes no owner: it is the named exception of ADR 0030, the one
        // consent-scoped read across accounts, which the Application rules fence to CommunityService. No other member is
        // excepted by analogy.
        var methods = typeof(ICommunityStore).GetMethods();
        string[] members =
        [
            nameof(ICommunityStore.ReadParticipantAsync),
            nameof(ICommunityStore.ReadParticipantsAsync),
            nameof(ICommunityStore.ReadParticipationAsync),
            nameof(ICommunityStore.TrySaveParticipationAsync),
        ];
        Assert.Equal(members, methods.Select(m => m.Name).Order(StringComparer.Ordinal));

        var offenders = methods
            .Where(m => m.Name != nameof(ICommunityStore.ReadParticipantsAsync))
            .Where(m => m.GetParameters() is not [{ } first, ..] || first.ParameterType != typeof(AccountId))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);

        var consentScopedRead = Assert.Single(methods, m => m.Name == nameof(ICommunityStore.ReadParticipantsAsync));
        Assert.False(Takes(consentScopedRead, typeof(AccountId)));
    }

    [Fact]
    public void Every_method_of_the_habit_suggestion_port_takes_the_owner_first_except_the_review_members()
    {
        // Slice 10 (ADR 0031, plan Complexity Tracking): TrySuggestAsync acts only on the given owner's custom habit, so it
        // takes the owner first. ListWaitingAsync, FindWaitingAsync, ListDecidedAsync and TryDecideAsync take no owner: they
        // are ADR 0031's named exception, the administrator's review of the suggestions of every sender, which the
        // Application rules fence to the two suggestion services. No other member is excepted by analogy.
        var methods = typeof(IHabitSuggestionStore).GetMethods();
        string[] review =
        [
            nameof(IHabitSuggestionStore.FindWaitingAsync),
            nameof(IHabitSuggestionStore.ListDecidedAsync),
            nameof(IHabitSuggestionStore.ListWaitingAsync),
            nameof(IHabitSuggestionStore.TryDecideAsync),
        ];
        Assert.Equal(
            review.Append(nameof(IHabitSuggestionStore.TrySuggestAsync)).Order(StringComparer.Ordinal),
            methods.Select(m => m.Name).Order(StringComparer.Ordinal));

        var offenders = methods
            .Where(m => !review.Contains(m.Name))
            .Where(m => m.GetParameters() is not [{ } first, ..] || first.ParameterType != typeof(AccountId))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);

        Assert.All(methods.Where(m => review.Contains(m.Name)), m => Assert.False(Takes(m, typeof(AccountId)), m.Name));
        Assert.All(methods, m => Assert.Equal(typeof(CancellationToken), m.GetParameters()[^1].ParameterType));
    }

    [Fact]
    public void The_participation_members_of_CommunityService_take_the_acting_user_first_and_the_cancellation_token_last()
    {
        // Slice 9 (T038, FR-005, contracts/application-api.md "CommunityService"): reading and saving one's own
        // participation are async, the acting user first and the token last.
        string[] participation = [nameof(CommunityService.GetParticipationAsync), nameof(CommunityService.SaveParticipationAsync)];
        var methods = PublicMethods(typeof(CommunityService)).Where(m => participation.Contains(m.Name)).ToList();
        Assert.Equal(participation.Order(StringComparer.Ordinal), methods.Select(m => m.Name).Order(StringComparer.Ordinal));

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, .., { } last]
                || first.ParameterType != typeof(ActingUser)
                || last.ParameterType != typeof(CancellationToken)
                || !typeof(Task).IsAssignableFrom(m.ReturnType))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void No_public_member_of_CommunityService_takes_an_account_identifier()
    {
        // Slice 9 (T038, FR-005, D-8): the participation members act on the acting user's own account only, and the view
        // members take no acting user at all; no member takes an AccountId, for any role. The constructors are checked
        // too.
        var methods = PublicMethods(typeof(CommunityService)).Cast<MethodBase>()
            .Concat(typeof(CommunityService).GetConstructors())
            .ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters().Any(p => p.ParameterType == typeof(AccountId) || Nullable.GetUnderlyingType(p.ParameterType) == typeof(AccountId)))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_public_member_of_SuggestionReviewService_takes_the_acting_user_first_the_cancellation_token_last_and_no_account_identifier()
    {
        // Slice 10 (T047, FR-016, FR-017, ADR 0031, contracts/application-api.md "SuggestionReviewService"): every review
        // use case is async, the acting user first and the token last; no member, and no constructor, takes an AccountId,
        // so the cross-sender reads cannot be aimed at an account. SignedInServices covers the methods too.
        var methods = PublicMethods(typeof(SuggestionReviewService)).ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, .., { } last]
                || first.ParameterType != typeof(ActingUser)
                || last.ParameterType != typeof(CancellationToken)
                || !typeof(Task).IsAssignableFrom(m.ReturnType)
                || Takes(m, typeof(AccountId)))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
        Assert.DoesNotContain(
            typeof(SuggestionReviewService).GetConstructors().SelectMany(c => c.GetParameters()),
            p => p.ParameterType == typeof(AccountId) || Nullable.GetUnderlyingType(p.ParameterType) == typeof(AccountId));
    }

    [Theory]
    [InlineData(nameof(SuggestionReviewService.ListQueueAsync))]
    [InlineData(nameof(SuggestionReviewService.GetWaitingAsync))]
    [InlineData(nameof(SuggestionReviewService.ListHistoryAsync))]
    public void SuggestionReviewService_has_the_review_read(string name)
    {
        // Slice 10 (T047): each read of contracts/application-api.md "SuggestionReviewService" is a public method, so the
        // rule above covers it.
        Assert.Single(PublicMethods(typeof(SuggestionReviewService)), m => m.Name == name);
    }

    [Fact]
    public void SuggestAsync_takes_the_acting_user_first_and_the_cancellation_token_last()
    {
        // Slice 10 (T035, FR-007, contracts/application-api.md "HabitSuggestionService"): the one use case is async, the
        // acting user first and the token last; SignedInServices also keeps every AccountId out of it, and no constructor
        // takes one.
        var method = Assert.Single(PublicMethods(typeof(HabitSuggestionService)));
        Assert.Equal(nameof(HabitSuggestionService.SuggestAsync), method.Name);
        Assert.True(
            method.GetParameters() is [{ } first, .., { } last]
                && first.ParameterType == typeof(ActingUser)
                && last.ParameterType == typeof(CancellationToken)
                && typeof(Task).IsAssignableFrom(method.ReturnType),
            method.Name);
        Assert.DoesNotContain(
            typeof(HabitSuggestionService).GetConstructors().SelectMany(c => c.GetParameters()),
            p => p.ParameterType == typeof(AccountId));
    }

    [Theory]
    [MemberData(nameof(SignedInServices))]
    public void Every_public_method_takes_the_acting_user_first_and_no_account_identifier(Type service)
    {
        var methods = PublicMethods(service).ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => m.GetParameters() is not [{ } first, ..]
                || first.ParameterType != typeof(ActingUser)
                || (Takes(m, typeof(AccountId)) && !TargetAccountExceptions.Contains((service, m.Name))))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Only_deactivate_and_reactivate_take_a_target_account_after_the_acting_user()
    {
        // Slice 11 (ADR 0033's named exception): each exception exists, takes the acting user first, the target's
        // identifier second and the token last, so the exception list cannot let a renamed or reshaped method through.
        Assert.All(TargetAccountExceptions, exception =>
        {
            var method = Assert.Single(PublicMethods(exception.Service), m => m.Name == exception.Method);
            Assert.True(
                method.GetParameters() is [{ } first, { } second, .., { } last]
                    && first.ParameterType == typeof(ActingUser)
                    && second.ParameterType == typeof(AccountId)
                    && last.ParameterType == typeof(CancellationToken)
                    && method.GetParameters().Count(p => p.ParameterType == typeof(AccountId)) == 1,
                method.Name);
        });
        Assert.DoesNotContain(
            typeof(AccountAdministrationService).GetConstructors().SelectMany(c => c.GetParameters()),
            p => p.ParameterType == typeof(AccountId));
    }

    [Fact]
    public void Every_public_method_of_CatalogService_takes_no_acting_user_or_the_acting_user_first_and_no_account_identifier()
    {
        // Slice 4 research R-09: the slice 2 overloads take no acting user (every audience, FR-019); the overloads with
        // the user's own goal information take the acting user first (FR-031, FR-032).
        var methods = PublicMethods(typeof(CatalogService)).ToList();
        Assert.NotEmpty(methods);

        var offenders = methods
            .Where(m => Takes(m, typeof(AccountId))
                || (Takes(m, typeof(ActingUser)) && (m.GetParameters() is not [{ } first, ..] || first.ParameterType != typeof(ActingUser))))
            .Select(m => m.Name)
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void CatalogService_has_both_kinds_of_browsing_and_details()
    {
        var methods = PublicMethods(typeof(CatalogService)).ToList();

        foreach (var name in new[] { nameof(CatalogService.BrowseAsync), nameof(CatalogService.GetDetailsAsync) })
        {
            var overloads = methods.Where(m => m.Name == name).ToList();
            Assert.Contains(overloads, m => !Takes(m, typeof(ActingUser)));
            Assert.Contains(overloads, m => m.GetParameters() is [{ } first, ..] && first.ParameterType == typeof(ActingUser));
        }
    }
}
