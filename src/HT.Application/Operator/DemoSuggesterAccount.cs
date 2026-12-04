namespace HT.Application.Operator;

/// <summary>
/// One account of demo suggestion loading (slice 10 FR-030, research R-09): its demo email, its account name or none,
/// and its custom habits with their suggestions. The name reaches the store only inside the account's
/// <see cref="DemoAccountProfile"/>, as slice 4's demo accounts carry theirs. Immutable data; it is never logged (HP-013).
/// </summary>
/// <param name="Email">The demo email, in normal form.</param>
/// <param name="Name">The account name; null for an account without one.</param>
/// <param name="Habits">Its custom habits with their suggestions, in creation order.</param>
public sealed record DemoSuggesterAccount(string Email, string? Name, IReadOnlyList<DemoSuggestedHabit> Habits)
{
    public string Email { get; } = string.IsNullOrWhiteSpace(Email)
        ? throw new ArgumentException("A demo suggester account has an email.", nameof(Email))
        : Email;

    public IReadOnlyList<DemoSuggestedHabit> Habits { get; } = Habits ?? throw new ArgumentNullException(nameof(Habits));
}
