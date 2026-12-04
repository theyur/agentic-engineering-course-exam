namespace HT.Application.Operator;

/// <summary>What <see cref="IDemoSuggestionStore.CreateDemoSuggesterAsync"/> did with one demo suggester account (slice 10 FR-030).</summary>
public enum CreateDemoSuggesterOutcome
{
    /// <summary>The account, its custom habits, its suggestions and the catalog habits of its decided suggestions exist.</summary>
    Created,

    /// <summary>The email already had an account; nothing was created.</summary>
    EmailTaken,

    /// <summary>A catalog habit, in any state, already has a name one of its decisions would create; nothing was created.</summary>
    CatalogHabitNameTaken,
}
