namespace HT.Domain.Feedback;

/// <summary>
/// The identifier of a feedback item (FR-001). Created by the store at insert, as habit suggestion identifiers are; an
/// identifier may belong to no feedback item.
/// </summary>
public readonly record struct FeedbackId(Guid Value)
{
    public override string ToString() => Value.ToString();
}
