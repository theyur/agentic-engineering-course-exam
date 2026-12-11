using HT.Application;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Reports;
using HT.Domain.Time;
using HT.IntegrationTests.Habits;
using HT.IntegrationTests.Suggestions;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using static HT.IntegrationTests.Goals.GoalSamples;

namespace HT.IntegrationTests.Mcp;

[Collection(DatabaseCollection.Name)]
public sealed class McpHistoricalReadTests(DatabaseFixture database)
{
    private static readonly DateOnly Start = new(2026, 11, 2);
    private static readonly DateTimeOffset Created = new(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task Earlier_attempt_and_latest_attempt_are_scoped_separately_and_a_correction_replaces_the_figure()
    {
        var clock = new FakeTimeProvider(Created);
        await using var services = Services(clock);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-mcph-{suffix}@example.com");
        var habit = await CustomHabitAsync(services, user.AccountId!.Value, $"It-Mcph reading {suffix}");
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var goal = await CreateGoalAsync(provider, user, habit);
        var recording = provider.GetRequiredService<RecordingService>();
        var changed = provider.GetRequiredService<GoalChangeService>();
        var ranges = provider.GetRequiredService<McpRangeConsistencyReads>();
        var history = provider.GetRequiredService<McpAttemptReads>();
        var evaluation = provider.GetRequiredService<McpEvaluationReads>();
        var reports = provider.GetRequiredService<McpReportReads>();

        var record = await recording.RecordAsync(user, goal, Start, new RecordInput { Answer = YesNoAnswer.Yes }, None);
        Assert.Equal(RecordWriteOutcome.Recorded, record.Outcome);
        clock.SetUtcNow(Created.AddDays(1));
        Assert.Equal(GoalEndOutcome.Ended, (await changed.EndAsync(user, goal, Outcome.Achieved, "Earlier attempt ending note", None)).Outcome);
        clock.SetUtcNow(Created.AddDays(2));
        var restarted = await changed.StartAttemptAsync(user, goal, new NewAttemptInput { StartDate = Start.AddDays(3), Target = TargetFields() }, None);
        Assert.Equal(AttemptStartOutcome.Started, restarted.Outcome);
        var pending = await evaluation.ListAsync(user, new McpEvaluationScope(McpScopeKind.OwnGoals, null, null),
            Start, Start.AddDays(3), EvaluationState.Pending, clock.GetUtcNow().AddHours(-12), None);
        Assert.Equal(1, Assert.Single(pending.Value!).AttemptNumber);

        var gap = await evaluation.ListAsync(user, new McpEvaluationScope(McpScopeKind.OwnGoals, null, null),
            Start.AddDays(1), Start.AddDays(2), null, clock.GetUtcNow(), None);
        Assert.Empty(gap.Value!);
        clock.SetUtcNow(Created.AddDays(3));
        Assert.Equal(RecordWriteOutcome.Recorded,
            (await recording.RecordAsync(user, goal, Start.AddDays(3), new RecordInput { Answer = YesNoAnswer.No }, None)).Outcome);
        clock.SetUtcNow(Created.AddDays(4));
        Assert.Equal(RecordWriteOutcome.Recorded,
            (await recording.RecordAsync(user, goal, Start.AddDays(4), new RecordInput { Answer = YesNoAnswer.Yes }, None)).Outcome);
        clock.SetUtcNow(Created.AddDays(7));
        var now = clock.GetUtcNow();
        var latest = await ranges.GetAsync(user, goal, null, Start, Start.AddDays(4), now, None);
        var earlier = await ranges.GetAsync(user, goal, 1, Start, Start.AddDays(4), now, None);
        Assert.Equal((2, new McpConsistency(1, 2, 50)), (latest.Value!.AttemptNumber, latest.Value.Consistency));
        Assert.Equal((1, new McpConsistency(1, 1, 100)), (earlier.Value!.AttemptNumber, earlier.Value.Consistency));
        var ended = Assert.Single((await history.ListHistoryAsync(user, now, None)).Value!);
        var earlierFigures = new McpFigures(new McpConsistency(1, 1, 100), new McpStreaks(1, 1, StreakUnit.Commitments));
        var latestFigures = new McpFigures(new McpConsistency(1, 2, 50), new McpStreaks(1, 1, StreakUnit.Commitments));
        Assert.False(ended.IsLatest);
        Assert.Equal(earlierFigures, ended.Figures);
        Assert.Collection((await history.ListAttemptsAsync(user, goal, now, None)).Value!,
            latestAttempt => Assert.Equal((2, latestFigures), (latestAttempt.AttemptNumber, latestAttempt.Figures)),
            earlierAttempt => Assert.Equal((1, earlierFigures), (earlierAttempt.AttemptNumber, earlierAttempt.Figures)));
        Assert.Equal(earlierFigures, (await reports.GetAsync(user, goal, 1, now, None)).Value!.Figures);

        var correction = await recording.ChangeRecordAsync(user, goal, record.RecordId!.Value,
            new RecordInput { Answer = YesNoAnswer.No }, None);
        Assert.Equal(RecordWriteOutcome.Changed, correction.Outcome);
        var corrected = await ranges.GetAsync(user, goal, 1, Start, Start, now, None);
        Assert.Equal(new McpConsistency(0, 1, 0), corrected.Value!.Consistency);
        var correctedReport = (await reports.GetAsync(user, goal, 1, now, None)).Value!;
        Assert.Equal(new McpFigures(new McpConsistency(0, 1, 0), new McpStreaks(0, 0, StreakUnit.Commitments)),
            correctedReport.Figures);
        Assert.Equal(latestFigures, (await reports.GetAsync(user, goal, null, now, None)).Value!.Figures);
    }

    [Fact]
    public async Task A_calendar_boundary_failure_differs_from_a_successful_empty_window()
    {
        await using var services = Services(new FakeTimeProvider(Created));
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-mcpb-{suffix}@example.com");
        var owner = user.AccountId!.Value;
        var habit = await CustomHabitAsync(services, owner, $"It-Mcpb reading {suffix}");
        await using var scope = services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IGoalStore>();
        var last = DateOnly.MaxValue;
        var goal = await MakeBoundaryGoalAsync(last.DayOfWeek);
        var unscheduled = await MakeBoundaryGoalAsync(last.AddDays(-1).DayOfWeek);
        var reads = scope.ServiceProvider.GetRequiredService<McpRangeConsistencyReads>();

        var invalid = await reads.GetAsync(user, goal, null, last, last, Created, None);
        var empty = await reads.GetAsync(user, unscheduled, null, last, last, Created, None);

        Assert.Equal(McpReadOutcome.Invalid, invalid.Outcome);
        Assert.Equal("Choose a range of 1 to 366 days.", invalid.Message);
        Assert.Equal(McpReadOutcome.Found, empty.Outcome);
        Assert.Equal(new McpConsistency(0, 0, null), empty.Value!.Consistency);

        async Task<GoalId> MakeBoundaryGoalAsync(DayOfWeek day)
        {
            await store.CreateAsync(owner, new NewGoal(new GoalHabit(habit, HabitKind.Custom), last, null, YesNoOn(day)),
                NamedTimeZone.Utc, NamedTimeZone.Utc, None);
            var stored = await store.ListAsync(owner, None);
            return stored.Single(item => item.Goal.VersionsOf(item.Goal.Attempt.Number)[0].Settings.Target.Schedule.Days.Contains(day)).Goal.Id;
        }
    }

    [Fact]
    public async Task Overlapping_weeks_count_once_and_mixed_units_have_no_common_label()
    {
        var clock = new FakeTimeProvider(Created);
        await using var services = Services(clock);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-mcpw-{suffix}@example.com");
        var habit = await CustomHabitAsync(services, user.AccountId!.Value, $"It-Mcpw reading {suffix}");
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var participation = await provider.GetRequiredService<CommunityService>().GetParticipationAsync(user, None);
        Assert.False(Assert.IsType<ParticipationView>(participation.Participation).TakesPart);
        var goal = await CreateGoalAsync(provider, user, habit, WeekTarget(10, "pages"));
        var recording = provider.GetRequiredService<RecordingService>();
        var reads = provider.GetRequiredService<McpRangeConsistencyReads>();

        Assert.Equal(RecordWriteOutcome.Recorded,
            (await recording.RecordAsync(user, goal, Start, new RecordInput { Amount = 12 }, None)).Outcome);
        var changed = await provider.GetRequiredService<GoalChangeService>()
            .ChangeSettingsAsync(user, goal, new GoalSettingsInput { Target = WeekTarget(2, "chapters") }, None);
        Assert.Equal(SettingsChangeOutcome.Changed, changed.Outcome);
        var nextWeek = Start.AddDays(7);
        Assert.Equal(nextWeek, changed.AppliesFrom);
        var lastDayOfFirstWeek = nextWeek.AddDays(-1);
        var open = await reads.GetAsync(user, goal, null, lastDayOfFirstWeek, lastDayOfFirstWeek, Created, None);
        Assert.Equal(new McpConsistency(0, 0, null), open.Value!.Consistency);

        clock.SetUtcNow(Created.AddDays(7));
        Assert.Equal(RecordWriteOutcome.Recorded,
            (await recording.RecordAsync(user, goal, nextWeek, new RecordInput { Amount = 1 }, None)).Outcome);
        var now = Created.AddDays(16);
        var first = await reads.GetAsync(user, goal, null, lastDayOfFirstWeek, lastDayOfFirstWeek, now, None);
        Assert.Equal(("pages", new McpConsistency(1, 1, 100)), (first.Value!.CountUnit, first.Value.Consistency));
        var both = await reads.GetAsync(user, goal, null, lastDayOfFirstWeek, nextWeek, now, None);
        Assert.Null(both.Value!.CountUnit);
        Assert.Equal(new McpConsistency(1, 2, 50), both.Value.Consistency);
        foreach (var through in new[] { Start.AddDays(-1), Start.AddDays(366) })
        {
            var invalid = await reads.GetAsync(user, goal, null, Start, through, now, None);
            Assert.Equal(McpReadOutcome.Invalid, invalid.Outcome);
            Assert.Equal("Choose a range of 1 to 366 days.", invalid.Message);
        }
    }

    [Fact]
    public async Task Each_historical_read_refuses_ineligible_accounts_and_protects_foreign_goals()
    {
        await using var services = Services(new FakeTimeProvider(Created));
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var user = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-mcpa-{suffix}@example.com");
        var other = await HabitAccounts.RegisteredUserAsync(services, database.ConnectionString, $"it-mcpa-peer-{suffix}@example.com");
        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, $"it-mcpa-admin-{suffix}@example.com");
        var habit = await CustomHabitAsync(services, user.AccountId!.Value, $"It-Mcpa reading {suffix}");
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var goal = await CreateGoalAsync(provider, user, habit);
        var history = provider.GetRequiredService<McpAttemptReads>();
        var reports = provider.GetRequiredService<McpReportReads>();
        var ranges = provider.GetRequiredService<McpRangeConsistencyReads>();
        var unknown = new GoalId(Guid.NewGuid());

        var ended = await provider.GetRequiredService<GoalChangeService>().EndAsync(user, goal, Outcome.Achieved, null, None);
        Assert.Equal(GoalEndOutcome.Ended, ended.Outcome);
        Assert.Equal(goal, Assert.Single((await history.ListHistoryAsync(user, Created, None)).Value!).GoalId);
        Assert.Empty((await history.ListHistoryAsync(other, Created, None)).Value!);
        AssertUnavailable(await history.ListAttemptsAsync(other, goal, Created, None), McpReadOutcome.NotFound);
        AssertUnavailable(await reports.GetAsync(other, goal, null, Created, None), McpReadOutcome.NotFound);
        AssertUnavailable(await ranges.GetAsync(other, goal, null, Start, Start, Created, None), McpReadOutcome.NotFound);
        Assert.Equal(await history.ListAttemptsAsync(other, unknown, Created, None), await history.ListAttemptsAsync(other, goal, Created, None));
        Assert.Equal(await reports.GetAsync(other, unknown, null, Created, None), await reports.GetAsync(other, goal, null, Created, None));
        Assert.Equal(await ranges.GetAsync(other, unknown, null, Start, Start, Created, None),
            await ranges.GetAsync(other, goal, null, Start, Start, Created, None));
        AssertUnavailable(await reports.GetAsync(user, goal, 2, Created, None), McpReadOutcome.AttemptNotFound);
        AssertUnavailable(await ranges.GetAsync(user, goal, 2, Start, Start, Created, None), McpReadOutcome.AttemptNotFound);

        var deactivated = await provider.GetRequiredService<AccountAdministrationService>()
            .DeactivateAsync(admin, user.AccountId.Value, "Test deactivation", None);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        foreach (var (actor, outcome) in new[]
        {
            (ActingUser.Anonymous, McpReadOutcome.NotSignedIn),
            (admin, McpReadOutcome.NotForAdministrators),
            (user, McpReadOutcome.Deactivated),
        })
        {
            AssertUnavailable(await history.ListHistoryAsync(actor, Created, None), outcome);
            AssertUnavailable(await history.ListAttemptsAsync(actor, goal, Created, None), outcome);
            AssertUnavailable(await reports.GetAsync(actor, goal, null, Created, None), outcome);
            AssertUnavailable(await ranges.GetAsync(actor, goal, null, Start, Start, Created, None), outcome);
        }
    }

    private static void AssertUnavailable<T>(McpReadResult<T> result, McpReadOutcome outcome) where T : class
    {
        Assert.Equal(outcome, result.Outcome);
        Assert.Null(result.Value);
    }

    private static GoalTargetFields WeekTarget(int amount, string unit) => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Count, Amount = amount, CountUnit = unit,
        ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Week,
    };

    private ServiceProvider Services(TimeProvider clock) => new ServiceCollection()
        .AddLogging().AddHtApplication().AddHtPersistence(database.ConnectionString)
        .AddSingleton(clock).BuildServiceProvider();

    private static async Task<GoalId> CreateGoalAsync(IServiceProvider provider, ActingUser user, HabitId habit, GoalTargetFields? target = null)
    {
        var created = await provider.GetRequiredService<GoalService>().CreateAsync(user, new GoalInput
        {
            Habit = new GoalHabit(habit, HabitKind.Custom), Target = target ?? TargetFields(), StartDate = Start,
        }, None);
        Assert.Equal(GoalCreateOutcome.Created, created.Outcome);
        return created.GoalId!.Value;
    }

    private static GoalTargetFields TargetFields() => new()
    {
        BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
        Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
    };
}
