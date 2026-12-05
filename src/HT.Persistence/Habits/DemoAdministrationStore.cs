using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace HT.Persistence.Habits;

/// <summary>
/// The demo administration store (slice 11 FR-050, research R-12, ADR 0013, ADR 0035), through the same
/// <see cref="DemoAccountWriter"/> as the earlier demo stores: one transaction for the demo administration account with its
/// profile, its deactivation and its feedback items; <see cref="CreateDemoAdministrationAccountOutcome.AlreadyExists"/>
/// creating nothing; a fault rolling everything back and naming no message, note or reason (HP-010). Logs nothing.
/// </summary>
internal sealed class DemoAdministrationStore : IDemoAdministrationStore
{
    private readonly DemoAccountWriter _writer;

    public DemoAdministrationStore(HtDbContext db, UserManager<HtUser> users)
    {
        _writer = new DemoAccountWriter(db, users, "Demo administration account creation failed");
    }

    public Task<CreateDemoAdministrationAccountOutcome> CreateDemoAdministrationAccountAsync(
        Email email,
        string password,
        DemoAccountProfile profile,
        DemoDeactivation? deactivation,
        IReadOnlyList<DemoFeedback> feedback,
        CancellationToken cancellationToken) =>
        _writer.CreateAdministrationAccountAsync(email, password, profile, deactivation, feedback, cancellationToken);
}
