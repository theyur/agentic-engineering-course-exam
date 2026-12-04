using HT.Domain.Accounts;

namespace HT.Application.Operator;

/// <summary>
/// The demo suggestion port (slice 10 FR-030, research R-09, ADR 0013, ADR 0032): one member, one database transaction,
/// so a demo suggester account is created with its profile, custom habits, habit suggestions and the catalog habits its
/// decided suggestions created as a whole or not at all. Its only read is whether a catalog habit name's key is held,
/// which is public catalog data. Public for the AC reference export; architecture rules keep every HT.Ui type, and every
/// HT.Application type other than <see cref="DemoSuggestionService"/>, away from it.
/// </summary>
public interface IDemoSuggestionStore
{
    /// <summary>
    /// In one transaction: a registered-user account with this email, password and profile (name, time zone, creation
    /// time); its custom habits in list order; for each Published or SavedAsDraft suggestion, its catalog habit's name key
    /// checked under <c>UPDLOCK, HOLDLOCK</c> (held by any catalog habit, in any state, gives
    /// <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/>), then the catalog habit with the custom habit's
    /// fields unchanged, Published or Draft, with no suggested starting goal; then each suggestion row with its given
    /// state, instants, message and reason, its orders taken from the sequence in the order of its instants. An email
    /// that already has an account gives <see cref="CreateDemoSuggesterOutcome.EmailTaken"/>. Both refusals create
    /// nothing. Any other failure rolls everything back, and its exception names no habit, message, reason or name
    /// (HP-013).
    /// </summary>
    Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoSuggestedHabit> habits,
        CancellationToken cancellationToken);
}
