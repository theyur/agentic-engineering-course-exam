using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace HT.Persistence.Habits;

/// <summary>
/// The demo suggestion store (slice 10 FR-030, research R-09, ADR 0013, ADR 0032), through the same
/// <see cref="DemoAccountWriter"/> as the earlier demo stores: one transaction for the demo suggester account with its
/// profile, custom habits, catalog habits and habit suggestions; a catalog habit name key held by any catalog habit gives
/// <see cref="CreateDemoSuggesterOutcome.CatalogHabitNameTaken"/> with nothing written;
/// <see cref="CreateDemoSuggesterOutcome.EmailTaken"/> creating nothing; a fault rolling everything back and naming no
/// habit, message, reason or name (HP-013). Logs nothing.
/// </summary>
internal sealed class DemoSuggestionStore : IDemoSuggestionStore
{
    private readonly DemoAccountWriter _writer;

    public DemoSuggestionStore(HtDbContext db, UserManager<HtUser> users)
    {
        _writer = new DemoAccountWriter(db, users, "Demo suggester account creation failed");
    }

    public Task<CreateDemoSuggesterOutcome> CreateDemoSuggesterAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        IReadOnlyList<DemoSuggestedHabit> habits,
        CancellationToken cancellationToken) =>
        _writer.CreateSuggesterAsync(email, password, profile, habits, cancellationToken);
}
