using HT.Application;
using HT.Application.Accounts;
using HT.Application.Administration;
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
using HT.IntegrationTests.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Feedback;

/// <summary>
/// US2 on SQL Server (specs/012 US1-AS1, US2-AS1 to AS8, FR-040, FR-041, HP-010, spec Edge Cases): registered users send
/// feedback through <see cref="FeedbackService"/> and the administrator reviews it through
/// <see cref="FeedbackReviewService"/>: the relative order, filters, search, note, resolve and reopen; no view value
/// holds the sender's account name, goal name, note text or custom habit name (research R-11); a deactivated sender's
/// feedback stays listed with the email; a registered user, the sender included, is refused by every member; and no log
/// line holds a message or a note. The provider is built per test over the fixture's connection string with the test's
/// own clock (the fixture's clock is never used). <c>HT-IT</c> is shared, so emails start with "it-frw-", messages carry
/// a fresh suffix, and the lists are checked by inclusion and relative order only.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class FeedbackReviewWorkflowTests(DatabaseFixture database) : IAsyncLifetime
{
    private static readonly DateTimeOffset At10 = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At11 = new(2026, 12, 4, 11, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Fri4 = new(2026, 12, 4);

    private readonly FakeTimeProvider _clock = new(At10);
    private ServiceProvider _services = null!;

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    public Task InitializeAsync()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(_clock);
        _services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => _services.DisposeAsync().AsTask();

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private Task<T> ReviewAsync<T>(Func<FeedbackReviewService, Task<T>> call) => WithAsync(call);

    private Task<ActingUser> UserAsync(string email) => HabitAccounts.RegisteredUserAsync(_services, database.ConnectionString, email);

    private Task<ActingUser> AdminAsync(string email) => SuggestionAccounts.AdministratorAsync(_services, database.ConnectionString, email);

    private async Task SendAsync(ActingUser user, FeedbackTopic topic, string message, DateTimeOffset at)
    {
        _clock.SetUtcNow(at);
        var sent = await WithAsync<FeedbackService, FeedbackSendResult>(s => s.SendAsync(user, topic, message, None));
        Assert.Equal(FeedbackSendOutcome.Sent, sent.Outcome);
    }

    private async Task<List<FeedbackItem>> ListAsync(ActingUser admin, FeedbackFilter filter, string? search = null)
    {
        var result = await ReviewAsync(s => s.ListAsync(admin, filter, search, None));
        Assert.Equal(FeedbackListOutcome.Found, result.Outcome);
        return [.. result.Items];
    }

    private static FeedbackItem Find(IEnumerable<FeedbackItem> items, string message) => Assert.Single(items, i => i.Message == message);

    [Fact]
    public async Task US2_AS1_to_AS5_an_administrator_lists_filters_searches_notes_resolves_and_reopens()
    {
        var suffix = Suffix();
        var admin = await AdminAsync("it-frw-admin1@example.com");
        var anna = await UserAsync("it-frw-anna@example.com");
        var phone = await UserAsync($"it-frw-phone-k1-{suffix}@example.com");
        var early = $"It-Frw early {suffix}";
        var late = $"It-Frw late phone-k1 {suffix}";
        var neither = $"It-Frw neither {suffix}";
        await SendAsync(anna, FeedbackTopic.Other, early, At10);
        await SendAsync(phone, FeedbackTopic.IdeaForTheApp, $"It-Frw by email {suffix}", At10.AddMinutes(30));
        await SendAsync(anna, FeedbackTopic.Other, neither, At10.AddMinutes(45));
        await SendAsync(anna, FeedbackTopic.SomethingDoesNotWork, late, At11);

        // US2-AS1: the 11:00 item comes before the 10:00 item, with the date and time in the administrator's zone (UTC).
        var open = await ListAsync(admin, FeedbackFilter.Open);
        Assert.True(open.IndexOf(Find(open, late)) < open.IndexOf(Find(open, early)));
        var lateItem = Find(open, late);
        Assert.Equal((Fri4, new TimeOnly(11, 0), At11), (lateItem.SentOn, lateItem.SentAtTime, lateItem.SentAt));
        Assert.Equal(("it-frw-anna@example.com", "Something does not work", "Open"), (lateItem.SenderEmail, lateItem.TopicText, lateItem.StateText));

        // US2-AS5: "PHONE-K1" matches the message and the sender email, not the third item.
        var searched = await ListAsync(admin, FeedbackFilter.Open, "PHONE-K1");
        Assert.Contains(searched, i => i.Message == late);
        Assert.Contains(searched, i => i.Message == $"It-Frw by email {suffix}");
        Assert.DoesNotContain(searched, i => i.Message == neither);
        Assert.DoesNotContain(await ListAsync(admin, FeedbackFilter.Resolved, "phone-k1"), i => i.Message.EndsWith(suffix, StringComparison.Ordinal));

        // US2-AS4: the note is read back, an empty note removes it, 501 characters are refused.
        var id = lateItem.Id;
        var saved = await ReviewAsync(s => s.SaveNoteAsync(admin, id, "Asked on the forum, Android only", None));
        Assert.Equal((FeedbackNoteOutcome.Saved, "Note saved."), (saved.Outcome, saved.Message));
        Assert.Equal("Asked on the forum, Android only", (await ReviewAsync(s => s.GetAsync(admin, id, None))).Feedback!.InternalNote);
        var tooLong = await ReviewAsync(s => s.SaveNoteAsync(admin, id, new string('n', 501), None));
        Assert.Equal((FeedbackNoteOutcome.NoteTooLong, "The note can have at most 500 characters."), (tooLong.Outcome, tooLong.Message));
        Assert.Equal("Asked on the forum, Android only", (await ReviewAsync(s => s.GetAsync(admin, id, None))).Feedback!.InternalNote);
        Assert.Equal(FeedbackNoteOutcome.Saved, (await ReviewAsync(s => s.SaveNoteAsync(admin, id, "  ", None))).Outcome);
        Assert.Null((await ReviewAsync(s => s.GetAsync(admin, id, None))).Feedback!.InternalNote);

        // US2-AS2 and AS8: resolve moves it out of Open into Resolved and All; resolving again changes nothing.
        var resolved = await ReviewAsync(s => s.ResolveAsync(admin, id, None));
        Assert.Equal((FeedbackStateOutcome.Resolved, "Feedback resolved."), (resolved.Outcome, resolved.Message));
        Assert.DoesNotContain(await ListAsync(admin, FeedbackFilter.Open), i => i.Id == id);
        Assert.Equal("Resolved", Assert.Single(await ListAsync(admin, FeedbackFilter.Resolved), i => i.Id == id).StateText);
        Assert.Contains(await ListAsync(admin, FeedbackFilter.All), i => i.Id == id);
        var again = await ReviewAsync(s => s.ResolveAsync(admin, id, None));
        Assert.Equal((FeedbackStateOutcome.AlreadyResolved, "This feedback is already resolved."), (again.Outcome, again.Message));
        Assert.Contains(await ListAsync(admin, FeedbackFilter.Resolved, "phone-k1"), i => i.Id == id);

        // US2-AS3 and AS8: reopen brings it back to Open; reopening again changes nothing.
        var reopened = await ReviewAsync(s => s.ReopenAsync(admin, id, None));
        Assert.Equal((FeedbackStateOutcome.Reopened, "Feedback reopened."), (reopened.Outcome, reopened.Message));
        Assert.Contains(await ListAsync(admin, FeedbackFilter.Open), i => i.Id == id);
        var openAgain = await ReviewAsync(s => s.ReopenAsync(admin, id, None));
        Assert.Equal((FeedbackStateOutcome.AlreadyOpen, "This feedback is already open."), (openAgain.Outcome, openAgain.Message));
    }

    [Fact]
    public async Task US2_AS7_an_unknown_identifier_does_not_exist()
    {
        var admin = await AdminAsync("it-frw-admin2@example.com");
        var unknown = new FeedbackId(Guid.NewGuid());

        var read = await ReviewAsync(s => s.GetAsync(admin, unknown, None));
        var resolved = await ReviewAsync(s => s.ResolveAsync(admin, unknown, None));
        var reopened = await ReviewAsync(s => s.ReopenAsync(admin, unknown, None));
        var noted = await ReviewAsync(s => s.SaveNoteAsync(admin, unknown, new string('n', 501), None));

        Assert.Equal((FeedbackReadOutcome.NotFound, "This feedback does not exist."), (read.Outcome, read.Message));
        Assert.Equal((FeedbackStateOutcome.NotFound, "This feedback does not exist."), (resolved.Outcome, resolved.Message));
        Assert.Equal((FeedbackStateOutcome.NotFound, "This feedback does not exist."), (reopened.Outcome, reopened.Message));
        Assert.Equal((FeedbackNoteOutcome.NotFound, "This feedback does not exist."), (noted.Outcome, noted.Message));
    }

    [Fact]
    public async Task R_11_no_view_value_holds_the_senders_name_goal_name_note_text_or_custom_habit_name()
    {
        var suffix = Suffix();
        var admin = await AdminAsync("it-frw-admin3@example.com");
        var sender = await UserAsync("it-frw-private@example.com");
        var accountName = $"Zqfrwname {suffix}";
        var habitName = $"Zqfrwhabit {suffix}";
        var goalName = $"Zqfrwgoal {suffix}";
        var noteText = $"Zqfrwnote {suffix}";
        Assert.Equal(NameChangeOutcome.Changed, (await WithAsync<ProfileService, NameChangeResult>(s => s.ChangeNameAsync(sender, accountName, None))).Outcome);
        var habit = (await WithAsync<CustomHabitService, CustomHabitCreateResult>(s => s.CreateAsync(sender,
            new HabitInput { Name = habitName, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None))).HabitId!.Value;
        _clock.SetUtcNow(At10);
        var goal = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(sender, new GoalInput
        {
            Habit = new GoalHabit(habit, HabitKind.Custom),
            Name = goalName,
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
            },
            StartDate = Fri4,
        }, None));
        Assert.Equal(GoalCreateOutcome.Created, goal.Outcome);
        Assert.Equal(RecordWriteOutcome.Recorded, (await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(sender, goal.GoalId!.Value, Fri4,
            new RecordInput { Answer = YesNoAnswer.Yes, Note = noteText }, None))).Outcome);
        var message = $"It-Frw private {suffix}";
        await SendAsync(sender, FeedbackTopic.Other, message, At11);

        var item = Find(await ListAsync(admin, FeedbackFilter.All, suffix), message);
        var details = (await ReviewAsync(s => s.GetAsync(admin, item.Id, None))).Feedback!;

        var values = typeof(FeedbackItem).GetProperties().Select(p => p.GetValue(item)?.ToString() ?? "")
            .Concat(typeof(FeedbackDetails).GetProperties().Select(p => p.GetValue(details)?.ToString() ?? ""))
            .ToList();
        foreach (var secret in new[] { accountName, habitName, goalName, noteText })
        {
            Assert.DoesNotContain(values, v => v.Contains(secret, StringComparison.OrdinalIgnoreCase));
        }

        Assert.Equal("it-frw-private@example.com", details.SenderEmail);
    }

    [Fact]
    public async Task The_feedback_of_an_account_deactivated_later_stays_listed_with_its_email()
    {
        var suffix = Suffix();
        var admin = await AdminAsync("it-frw-admin4@example.com");
        var sender = await UserAsync("it-frw-later@example.com");
        var message = $"It-Frw before deactivation {suffix}";
        await SendAsync(sender, FeedbackTopic.Other, message, At10);
        var deactivated = await WithAsync<AccountAdministrationService, AccountDeactivateResult>(
            s => s.DeactivateAsync(admin, sender.AccountId!.Value, "Spam display name x7", None));
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);

        var item = Find(await ListAsync(admin, FeedbackFilter.Open), message);

        Assert.Equal("it-frw-later@example.com", item.SenderEmail);
        Assert.Equal(FeedbackReadOutcome.Found, (await ReviewAsync(s => s.GetAsync(admin, item.Id, None))).Outcome);
    }

    [Fact]
    public async Task FR_041_a_registered_user_the_sender_included_is_refused_by_every_member()
    {
        var suffix = Suffix();
        var admin = await AdminAsync("it-frw-admin5@example.com");
        var sender = await UserAsync("it-frw-sender@example.com");
        var message = $"It-Frw own feedback {suffix}";
        await SendAsync(sender, FeedbackTopic.Other, message, At10);
        var id = Find(await ListAsync(admin, FeedbackFilter.Open), message).Id;
        const string Refusal = "Only administrators can review feedback.";

        var listed = await ReviewAsync(s => s.ListAsync(sender, FeedbackFilter.All, null, None));
        var read = await ReviewAsync(s => s.GetAsync(sender, id, None));
        var resolved = await ReviewAsync(s => s.ResolveAsync(sender, id, None));
        var reopened = await ReviewAsync(s => s.ReopenAsync(sender, id, None));
        var noted = await ReviewAsync(s => s.SaveNoteAsync(sender, id, "Mine", None));
        var counted = await ReviewAsync(s => s.CountOpenAsync(sender, None));

        Assert.Equal((FeedbackListOutcome.NotAdministrator, Refusal), (listed.Outcome, listed.Message));
        Assert.Empty(listed.Items);
        Assert.Equal((FeedbackReadOutcome.NotAdministrator, Refusal), (read.Outcome, read.Message));
        Assert.Null(read.Feedback);
        Assert.Equal((FeedbackStateOutcome.NotAdministrator, Refusal), (resolved.Outcome, resolved.Message));
        Assert.Equal((FeedbackStateOutcome.NotAdministrator, Refusal), (reopened.Outcome, reopened.Message));
        Assert.Equal((FeedbackNoteOutcome.NotAdministrator, Refusal), (noted.Outcome, noted.Message));
        Assert.Equal((FeedbackCountOutcome.NotAdministrator, Refusal), (counted.Outcome, counted.Message));
        Assert.Equal(0, counted.Count);
        var details = (await ReviewAsync(s => s.GetAsync(admin, id, None))).Feedback!;
        Assert.Equal((FeedbackState.Open, (string?)null), (details.State, details.InternalNote));
    }

    [Fact]
    public async Task HP_010_no_log_line_holds_a_message_or_a_note()
    {
        var suffix = Suffix();
        var message = $"Zqfrwlog message {suffix}";
        var note = $"Zqfrwlog note {suffix}";
        var capture = new LogCapture();
        await using var services = capture.BuildServices(database.ConnectionString);
        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, "it-frw-admin6@example.com");
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, "it-frw-log@example.com");

        await using var scope = services.CreateAsyncScope();
        var feedback = scope.ServiceProvider.GetRequiredService<FeedbackService>();
        var review = scope.ServiceProvider.GetRequiredService<FeedbackReviewService>();
        Assert.Equal(FeedbackSendOutcome.Sent, (await feedback.SendAsync(user, FeedbackTopic.Other, message, None)).Outcome);
        var id = Assert.Single((await review.ListAsync(admin, FeedbackFilter.Open, suffix, None)).Items).Id;
        Assert.Equal(FeedbackNoteOutcome.Saved, (await review.SaveNoteAsync(admin, id, note, None)).Outcome);
        Assert.Equal(FeedbackNoteOutcome.NoteTooLong, (await review.SaveNoteAsync(admin, id, note + new string('n', 500), None)).Outcome);
        Assert.Equal(FeedbackStateOutcome.Resolved, (await review.ResolveAsync(admin, id, None)).Outcome);
        Assert.Equal(FeedbackReadOutcome.Found, (await review.GetAsync(admin, id, None)).Outcome);

        Assert.NotEmpty(capture.Entries);
        capture.AssertContainsNone(message, note, "Zqfrwlog");
    }
}
