using HT.Domain.Feedback;

namespace HT.Application.Feedback;

/// <summary>
/// One feedback item in the administrator's list (FR-010, FR-011, research R-11; ADR 0033): only the values ADR 0033 lets
/// cross to administrators, the sender's email and no other value of the sender, never the sender's account identifier,
/// and no internal note. Pinned by <c>AdministrationViewMemberTests</c>.
/// </summary>
/// <param name="Id">The item's identifier, which the review members take.</param>
/// <param name="SentOn">The date of sending in the acting administrator's time zone.</param>
/// <param name="SentAtTime">The time of day of sending in the acting administrator's time zone.</param>
/// <param name="SentAt">The instant of sending.</param>
/// <param name="Topic">The topic.</param>
/// <param name="TopicText">The topic's text, "Something does not work".</param>
/// <param name="SenderEmail">The sender's email.</param>
/// <param name="Message">The whole message as sent.</param>
/// <param name="State">Open or Resolved.</param>
/// <param name="StateText">"Open" or "Resolved".</param>
public sealed record FeedbackItem(
    FeedbackId Id,
    DateOnly SentOn,
    TimeOnly SentAtTime,
    DateTimeOffset SentAt,
    FeedbackTopic Topic,
    string TopicText,
    string SenderEmail,
    string Message,
    FeedbackState State,
    string StateText);

/// <summary>
/// One feedback item for the administrator's detail card (FR-011, FR-013, research R-11; ADR 0033): the members of
/// <see cref="FeedbackItem"/> and the internal note. Pinned by <c>AdministrationViewMemberTests</c>.
/// </summary>
/// <param name="Id">The item's identifier, which the review members take.</param>
/// <param name="SentOn">The date of sending in the acting administrator's time zone.</param>
/// <param name="SentAtTime">The time of day of sending in the acting administrator's time zone.</param>
/// <param name="SentAt">The instant of sending.</param>
/// <param name="Topic">The topic.</param>
/// <param name="TopicText">The topic's text, "Something does not work".</param>
/// <param name="SenderEmail">The sender's email.</param>
/// <param name="Message">The whole message as sent.</param>
/// <param name="State">Open or Resolved.</param>
/// <param name="StateText">"Open" or "Resolved".</param>
/// <param name="InternalNote">The administrators' internal note; null without one.</param>
public sealed record FeedbackDetails(
    FeedbackId Id,
    DateOnly SentOn,
    TimeOnly SentAtTime,
    DateTimeOffset SentAt,
    FeedbackTopic Topic,
    string TopicText,
    string SenderEmail,
    string Message,
    FeedbackState State,
    string StateText,
    string? InternalNote);
