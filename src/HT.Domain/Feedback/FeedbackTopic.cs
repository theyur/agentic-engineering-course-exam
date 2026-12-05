namespace HT.Domain.Feedback;

/// <summary>The topic a registered user picks for a feedback item (FR-001), in FR-001's order; stored as 0 to 3.</summary>
public enum FeedbackTopic
{
    /// <summary>"Something does not work".</summary>
    SomethingDoesNotWork,

    /// <summary>"Idea for the app".</summary>
    IdeaForTheApp,

    /// <summary>"Catalog content".</summary>
    CatalogContent,

    /// <summary>"Other".</summary>
    Other,
}
