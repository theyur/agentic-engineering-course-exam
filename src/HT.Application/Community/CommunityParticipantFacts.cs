using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>
/// One participant's facts as <see cref="ICommunityStore"/> reads them (research R-04, ADR 0030): the public display
/// name and the goals on catalog habits. It holds no account identifier, email, account name or role. Public because the
/// port is; the facts never leave <c>CommunityService</c>.
/// </summary>
public sealed record CommunityParticipantFacts(PublicDisplayName Name, IReadOnlyList<CommunityGoalFacts> Goals);
