using HT.Application.Accounts;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Feedback;

/// <summary>
/// The spec's edge case and research R-07 on SQL Server: two resolves of one item started together from two scopes give
/// one "Feedback resolved." and one "This feedback is already resolved."; two reopens likewise. Each race runs 20 times.
/// <c>HT-IT</c> is shared, so emails start with "it-frc-" and the message carries a fresh suffix; the fixture's clock is
/// never set.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class FeedbackRaceTests(DatabaseFixture database)
{
    private const int Rounds = 20;

    private static CancellationToken None => CancellationToken.None;

    private async Task<T> RunAsync<T>(Func<FeedbackReviewService, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<FeedbackReviewService>());
    }

    private Task<FeedbackStateResult> ResolveAsync(ActingUser admin, FeedbackId id) => RunAsync(s => s.ResolveAsync(admin, id, None));

    private Task<FeedbackStateResult> ReopenAsync(ActingUser admin, FeedbackId id) => RunAsync(s => s.ReopenAsync(admin, id, None));

    [Fact]
    public async Task Two_resolves_give_one_success_and_one_already_resolved_and_two_reopens_likewise()
    {
        var admin = await SuggestionAccounts.AdministratorAsync(database.Services, database.ConnectionString, "it-frc-admin@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, "it-frc-user@example.com");
        var message = $"It-Frc race {Guid.NewGuid():N}";
        await using (var scope = database.CreateScope())
        {
            var sent = await scope.ServiceProvider.GetRequiredService<FeedbackService>().SendAsync(user, FeedbackTopic.Other, message, None);
            Assert.Equal(FeedbackSendOutcome.Sent, sent.Outcome);
        }

        var id = Assert.Single((await RunAsync(s => s.ListAsync(admin, FeedbackFilter.Open, message, None))).Items).Id;

        for (var i = 0; i < Rounds; i++)
        {
            var resolves = await Task.WhenAll(
                Task.Run(() => ResolveAsync(admin, id)),
                Task.Run(() => ResolveAsync(admin, id)));

            Assert.Equal("Feedback resolved.", Assert.Single(resolves, r => r.Outcome == FeedbackStateOutcome.Resolved).Message);
            Assert.Equal("This feedback is already resolved.",
                Assert.Single(resolves, r => r.Outcome == FeedbackStateOutcome.AlreadyResolved).Message);
            Assert.Equal(FeedbackState.Resolved, (await RunAsync(s => s.GetAsync(admin, id, None))).Feedback!.State);

            var reopens = await Task.WhenAll(
                Task.Run(() => ReopenAsync(admin, id)),
                Task.Run(() => ReopenAsync(admin, id)));

            Assert.Equal("Feedback reopened.", Assert.Single(reopens, r => r.Outcome == FeedbackStateOutcome.Reopened).Message);
            Assert.Equal("This feedback is already open.",
                Assert.Single(reopens, r => r.Outcome == FeedbackStateOutcome.AlreadyOpen).Message);
            Assert.Equal(FeedbackState.Open, (await RunAsync(s => s.GetAsync(admin, id, None))).Feedback!.State);
        }
    }
}
