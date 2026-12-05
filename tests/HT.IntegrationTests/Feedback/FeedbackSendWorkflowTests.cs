using HT.Application;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Feedback;

/// <summary>
/// US1 on SQL Server (specs/012 US1-AS1, FR-003, HP-010): a registered user sends feedback through
/// <see cref="FeedbackService"/> and the store holds it with the supplied time; an account with goals, records and notes
/// gets the same result as one with none, and the port has no read by sender; and with every log entry captured
/// (<see cref="LogCapture"/>) no line holds the message. The provider is built per test over the fixture's connection
/// string with the test's own clock, Friday 4 December 2026, 10:00Z (the fixture's clock is never used). <c>HT-IT</c> is
/// shared, so emails start with "it-fsw-" and messages carry a fresh suffix.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class FeedbackSendWorkflowTests(DatabaseFixture database) : IAsyncLifetime
{
    private const string Question = "Could the week start on Sunday?";

    private static readonly DateTimeOffset Now = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Fri4 = new(2026, 12, 4);

    private readonly ServiceProvider _services = BuildServices(database.ConnectionString);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _services.DisposeAsync().AsTask();

    /// <summary>The application as the integration tests build it, with this class's own clock.</summary>
    private static ServiceProvider BuildServices(string connectionString)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(connectionString);
        services.AddSingleton<TimeProvider>(new FakeTimeProvider(Now));
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(_services, database.ConnectionString, email);

    private Task<FeedbackSendResult> SendAsync(ActingUser user, FeedbackTopic topic, string message) =>
        WithAsync<FeedbackService, FeedbackSendResult>(s => s.SendAsync(user, topic, message, None));

    private async Task<FeedbackRecord> StoredAsync(string message) =>
        Assert.Single(await WithAsync<IFeedbackStore, IReadOnlyList<FeedbackRecord>>(s => s.ListAsync(FeedbackFilter.All, None)),
            r => r.Message == message);

    [Fact]
    public async Task US1_AS1_a_registered_user_sends_an_idea_and_the_store_holds_it_with_the_supplied_time()
    {
        var suffix = Suffix();
        var email = $"it-fsw-anna-{suffix}@example.com";
        var user = await UserAsync(email);
        var message = $"{Question} {suffix}";

        var result = await SendAsync(user, FeedbackTopic.IdeaForTheApp, message);

        Assert.Equal((FeedbackSendOutcome.Sent, "Thank you, your feedback was sent."), (result.Outcome, result.Message));
        var stored = await StoredAsync(message);
        Assert.Equal((email, FeedbackTopic.IdeaForTheApp, Now, FeedbackState.Open), (stored.SenderEmail.Value, stored.Topic, stored.SentAt, stored.State));
        Assert.Null(stored.InternalNote);
    }

    [Fact]
    public async Task FR_003_an_account_with_goals_records_and_notes_gets_the_same_result_and_no_port_member_reads_by_sender()
    {
        var suffix = Suffix();
        var empty = await UserAsync($"it-fsw-empty-{suffix}@example.com");
        var busy = await UserAsync($"it-fsw-busy-{suffix}@example.com");
        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(busy,
            new HabitInput { Name = $"It-Fsw habit {suffix}", Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        for (var i = 0; i < 3; i++)
        {
            var created = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(busy, new GoalInput
            {
                Habit = new GoalHabit(habit, HabitKind.Custom),
                Target = new GoalTargetFields
                {
                    BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                    Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
                },
                StartDate = Fri4,
            }, None));
            Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
            Assert.Equal(RecordWriteOutcome.Recorded, (await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(busy, created.GoalId!.Value, Fri4,
                new RecordInput { Answer = YesNoAnswer.Yes, Note = $"It-Fsw note {i} {suffix}" }, None))).Outcome);
        }

        var fromEmpty = await SendAsync(empty, FeedbackTopic.Other, $"It-Fsw empty {suffix}");
        var fromBusy = await SendAsync(busy, FeedbackTopic.Other, $"It-Fsw busy {suffix}");

        Assert.Equal((fromEmpty.Outcome, fromEmpty.Message), (fromBusy.Outcome, fromBusy.Message));
        Assert.Equal(FeedbackSendOutcome.Sent, fromBusy.Outcome);
        Assert.Equal($"It-Fsw busy {suffix}", (await StoredAsync($"It-Fsw busy {suffix}")).Message);

        // No member of the port takes a sender's account identifier except the write (FR-004).
        Assert.All(
            typeof(IFeedbackStore).GetMethods().Where(m => m.Name != nameof(IFeedbackStore.AddAsync)),
            method => Assert.DoesNotContain(method.GetParameters(), p => p.ParameterType == typeof(AccountId)));
    }

    [Fact]
    public async Task HP_010_no_log_line_holds_the_message()
    {
        var suffix = Suffix();
        var message = $"Zqfsw private message {suffix}";
        var capture = new LogCapture();
        await using var services = capture.BuildServices(database.ConnectionString);
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-fsw-log-{suffix}@example.com");

        await using var scope = services.CreateAsyncScope();
        var feedback = scope.ServiceProvider.GetRequiredService<FeedbackService>();
        var sent = await feedback.SendAsync(user, FeedbackTopic.SomethingDoesNotWork, message, None);
        var refused = await feedback.SendAsync(user, null, message, None);

        Assert.Equal(FeedbackSendOutcome.Sent, sent.Outcome);
        Assert.Equal(FeedbackSendOutcome.TopicMissing, refused.Outcome);
        Assert.DoesNotContain(message, refused.Message, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(capture.Entries);
        capture.AssertContainsNone(message, "Zqfsw");
    }
}
