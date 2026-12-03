using HT.Domain.Community;

namespace HT.Application.Operator;

/// <summary>
/// One account of demo community loading (slice 9 FR-031, research R-07), as it is passed to
/// <see cref="IDemoCommunityStore"/>: its demo email, its public display name when it takes part (null when it does not),
/// and its goals on seed catalog habits with their "Yes" records. Immutable data; it is never logged (HP-011).
/// </summary>
/// <param name="Email">The demo email, in normal form.</param>
/// <param name="PublicDisplayName">The name it takes part under; null for an account that does not take part.</param>
/// <param name="Goals">Its goals, in creation order.</param>
public sealed record DemoParticipantAccount(string Email, PublicDisplayName? PublicDisplayName, IReadOnlyList<DemoHistoryGoal> Goals)
{
    public string Email { get; } = string.IsNullOrWhiteSpace(Email)
        ? throw new ArgumentException("A demo participant account has an email.", nameof(Email))
        : Email;

    public IReadOnlyList<DemoHistoryGoal> Goals { get; } = Goals ?? throw new ArgumentNullException(nameof(Goals));
}
