using HT.Domain.Feedback;

namespace HT.Application.Operator;

/// <summary>
/// One account of demo administration loading (slice 11 FR-050, research R-12): its demo email, its deactivation as whole
/// days before the run with its reason, or none, and its feedback items, each with its topic, message, whole days before
/// the run, state and internal note. The texts are the spec's raw texts; <see cref="DemoAdministrationService"/> creates
/// the domain values and absolute times from them. Immutable data; it is never logged (HP-010).
/// </summary>
/// <param name="Email">The demo email, in normal form.</param>
/// <param name="Deactivation">The deactivation, whole days before the run with its reason; null for an active account.</param>
/// <param name="Feedback">The feedback items in creation order; empty for none.</param>
public sealed record DemoAdministrationAccount(
    string Email,
    (int DaysBefore, string Reason)? Deactivation,
    IReadOnlyList<(FeedbackTopic Topic, string Message, int SentDaysBefore, bool Resolved, string? InternalNote)> Feedback)
{
    public string Email { get; } = string.IsNullOrWhiteSpace(Email)
        ? throw new ArgumentException("A demo administration account has an email.", nameof(Email))
        : Email;

    public IReadOnlyList<(FeedbackTopic Topic, string Message, int SentDaysBefore, bool Resolved, string? InternalNote)> Feedback { get; } =
        Feedback ?? throw new ArgumentNullException(nameof(Feedback));
}
