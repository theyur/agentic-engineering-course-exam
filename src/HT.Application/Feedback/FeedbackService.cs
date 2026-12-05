using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Feedback;

namespace HT.Application.Feedback;

/// <summary>
/// A registered user's feedback to the administrators (FR-001 to FR-004; research R-07). <see cref="SendAsync"/> checks,
/// in FR-002's order, a signed-in acting user with a stored account, an active acting account and the stored
/// registered-user role from one read of its own identifier (<see cref="ActingAccountCheck"/>), then the topic and the
/// message, and stores the feedback with the supplied time. It reads nothing else of the sender (FR-003) and gives the
/// sender nothing back (FR-004). Logs nothing (HP-010).
/// </summary>
public sealed class FeedbackService
{
    private readonly IFeedbackStore _feedback;
    private readonly IAccountStore _accounts;
    private readonly TimeProvider _clock;

    public FeedbackService(IFeedbackStore feedback, IAccountStore accounts, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(feedback);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(clock);
        _feedback = feedback;
        _accounts = accounts;
        _clock = clock;
    }

    /// <summary>
    /// Sends feedback (FR-001, FR-002): an anonymous visitor or no stored account, a deactivated account, an
    /// administrator, no or an undefined topic, an empty message and one of more than 1000 characters after trimming are
    /// refused in that order, and nothing is stored; otherwise the topic, the trimmed message, the acting account and the
    /// clock's instant are stored as an Open item.
    /// </summary>
    public async Task<FeedbackSendResult> SendAsync(
        ActingUser actingUser, FeedbackTopic? topic, string? message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var acting = await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return FeedbackSendResult.Deactivated;
        }

        if (acting.Account is not { } sender)
        {
            return FeedbackSendResult.NotSignedIn;
        }

        if (sender.Role != Role.RegisteredUser)
        {
            return FeedbackSendResult.NotRegisteredUser;
        }

        if (topic is not { } chosen || !Enum.IsDefined(chosen))
        {
            return FeedbackSendResult.TopicMissing;
        }

        if (!FeedbackMessage.TryCreate(message, out var checkedMessage, out var problem))
        {
            return problem == FeedbackTextProblem.TooLong ? FeedbackSendResult.MessageTooLong : FeedbackSendResult.MessageMissing;
        }

        await _feedback.AddAsync(sender.Id, chosen, checkedMessage, _clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);
        return FeedbackSendResult.Sent;
    }
}
