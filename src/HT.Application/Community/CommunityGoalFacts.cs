using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Records;

namespace HT.Application.Community;

/// <summary>
/// One goal on a catalog habit as <see cref="ICommunityStore"/> reads it (research R-04, ADR 0030): the Domain
/// <see cref="Domain.Goals.Goal"/> with no own name and endings with no note, its records dated on or after the read's
/// first record date, and its excusals and pauses with no reasons. The goal carries its <c>GoalId</c> and its owner's
/// <c>AccountId</c>, which the Domain constructors require, its targets and its records' values. Public because the port
/// is; none of these leaves <c>CommunityService</c>.
/// </summary>
public sealed record CommunityGoalFacts(Goal Goal, IReadOnlyList<GoalRecord> Records, GoalExemptions Exemptions);
