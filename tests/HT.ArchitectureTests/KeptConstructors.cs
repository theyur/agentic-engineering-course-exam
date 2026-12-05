using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HT.ArchitectureTests;

/// <summary>
/// Slice 11 (FR-031, ADR 0034, plan Complexity Tracking): the earlier public constructors of <see cref="CatalogService"/>
/// (two), <see cref="CatalogAdministrationService"/>, <see cref="CustomHabitService"/> and
/// <see cref="HabitSuggestionService"/>, kept for the locked acceptance-test code. They take no <see cref="IAccountStore"/>,
/// so a service built with one skips the deactivated check; only the constructors that take it may be used by the host
/// and the smoke check.
/// </summary>
internal static class KeptConstructors
{
    private static readonly string[] Services =
    [
        typeof(CatalogService).FullName!,
        typeof(CatalogAdministrationService).FullName!,
        typeof(CustomHabitService).FullName!,
        typeof(HabitSuggestionService).FullName!,
    ];

    /// <summary>The constructors of the four services that take no account store.</summary>
    public static IObjectProvider<MethodMember> All { get; } = MethodMembers().That()
        .FollowCustomPredicate(IsKept, "are the kept constructors that skip the deactivated check");

    private static bool IsKept(MethodMember member) =>
        member.MethodForm == MethodForm.Constructor
        && Services.Contains(member.DeclaringType.FullName, StringComparer.Ordinal)
        && !member.Parameters.Any(parameter => parameter.FullName == typeof(IAccountStore).FullName);
}
