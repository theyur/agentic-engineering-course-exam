using HT.Application;
using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.IntegrationTests.Habits;
using HT.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using static HT.IntegrationTests.Habits.HabitSamples;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// HP-013 on SQL Server: suggesting, every <see cref="SuggestionReviewService"/> member, the store's refusals
/// (<see cref="SuggestWriteOutcome.AlreadyWaiting"/>, <see cref="DecideOutcome.NotWaiting"/>,
/// <see cref="DecideOutcome.NameTaken"/>, through the use cases and through the port) and a store fault run with every log
/// entry captured at <see cref="LogLevel.Trace"/> (<see cref="LogCapture"/>), and no captured message or exception text,
/// no thrown exception and no result text holds a custom-habit name, a message, a reason or the account name. Each value
/// carries a unique marker. The fault is a waiting suggestion row given a reason with plain SQL (a waiting suggestion has
/// none), which every read of that row must refuse with the mapping's exception, naming no value; the row is restored
/// afterwards, so the other tests of the collection, which run one at a time, never see it.
/// <para>
/// The test builds its own provider with its own <see cref="FakeTimeProvider"/> (Tuesday 1 December 2026, 09:00Z) over
/// the fixture's connection string, as <c>Community/CommunityLogTests</c> does. Shared database: emails start with
/// "it-sl-", habit names hold "It-Sl".
/// </para>
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SuggestionLogTests(DatabaseFixture database)
{
    private const string HabitMarker = "Zqslhabitmark";
    private const string MessageMarker = "Zqslmessagemark";
    private const string ReasonMarker = "Zqslreasonmark";
    private const string AccountMarker = "Zqslaccountmark";
    private const string CatalogMarker = "Zqslcatalogmark";

    private const string StateDisagrees = "A stored habit suggestion has a state that disagrees with its decision.";

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static CancellationToken None => CancellationToken.None;

    [Fact]
    public async Task HP_013_no_log_line_exception_or_result_text_of_suggesting_or_reviewing_holds_a_habit_name_a_message_a_reason_or_an_account_name()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var markers = new[] { HabitMarker, MessageMarker, ReasonMarker, AccountMarker, CatalogMarker };
        var capture = new LogCapture();
        await using var services = BuildServices(capture, new FakeTimeProvider(Now));

        var admin = await SuggestionAccounts.AdministratorAsync(services, database.ConnectionString, $"it-sl-admin-{suffix}@example.com");
        var user = await RegisterAsync(services, $"it-sl-user-{suffix}@example.com", $"{AccountMarker} {suffix}");
        var other = await RegisterAsync(services, $"it-sl-other-{suffix}@example.com", null);
        var names = Enumerable.Range(1, 5).Select(i => $"It-Sl {HabitMarker} {i} {suffix}").ToList();
        var habits = new List<HabitId>();
        foreach (var name in names)
        {
            habits.Add(await HabitAsync(services, user, name));
        }

        var message = $"{MessageMarker} {suffix}";
        var reason = $"{ReasonMarker} {suffix}";
        var takenCatalog = $"It-Sl {CatalogMarker} taken {suffix}";
        var texts = new List<string?>();

        // Suggesting: sent, and every refusal, each given a marked message.
        texts.Add(await SuggestAsync(services, user, habits[0], message, SuggestOutcome.Sent));
        texts.Add(await SuggestAsync(services, user, habits[0], message, SuggestOutcome.AlreadyWaiting));
        texts.Add(await SuggestAsync(services, user, habits[1], $"{MessageMarker} {new string('x', 500)}", SuggestOutcome.MessageTooLong));
        texts.Add(await SuggestAsync(services, other, habits[1], message, SuggestOutcome.NotFound));
        texts.Add(await SuggestAsync(services, admin, habits[1], message, SuggestOutcome.NotForAdministrators));
        texts.Add(await SuggestAsync(services, ActingUser.Anonymous, habits[1], message, SuggestOutcome.NotSignedIn));
        for (var i = 1; i < habits.Count; i++)
        {
            texts.Add(await SuggestAsync(services, user, habits[i], message, SuggestOutcome.Sent));
        }

        Assert.True(SuggestionMessage.TryCreate(message, out var checkedMessage, out _));
        Assert.Equal(SuggestWriteOutcome.AlreadyWaiting, await WithAsync<IHabitSuggestionStore, SuggestWriteOutcome>(services,
            s => s.TrySuggestAsync(user.AccountId!.Value, habits[0], checkedMessage, Now, None)));

        var waiting = (await WithAsync<IHabitSuggestionStore, IReadOnlyList<HabitSuggestionRecord>>(services, s => s.ListWaitingAsync(None)))
            .Where(r => r.Name.EndsWith(suffix, StringComparison.Ordinal))
            .ToDictionary(r => r.Name, r => r.Id);
        var ids = names.Select(n => waiting[n]).ToList();

        // The review members: reads, the three decisions, and their refusals.
        var queue = await WithAsync<SuggestionReviewService, SuggestionQueueResult>(services, s => s.ListQueueAsync(admin, None));
        Assert.Equal(SuggestionQueueOutcome.Found, queue.Outcome);
        texts.Add(queue.Message);
        var read = await WithAsync<SuggestionReviewService, WaitingSuggestionResult>(services, s => s.GetWaitingAsync(admin, ids[0], None));
        Assert.Equal(WaitingSuggestionOutcome.Found, read.Outcome);
        texts.Add(read.Message);
        await CatalogHabitAsync(services, admin, takenCatalog);
        texts.Add(await DecideAsync(services, admin, ids[0], publish: true, takenCatalog.ToUpperInvariant(), SuggestionDecisionOutcome.NameTaken));
        texts.Add(await DecideAsync(services, admin, ids[0], publish: true, string.Empty, SuggestionDecisionOutcome.NameMissing));
        texts.Add(await DecideAsync(services, admin, ids[0], publish: true, $"It-Sl {CatalogMarker} 1 {suffix}", SuggestionDecisionOutcome.Published));
        texts.Add(await DecideAsync(services, admin, ids[0], publish: false, $"It-Sl {CatalogMarker} 1b {suffix}", SuggestionDecisionOutcome.NotWaiting));
        texts.Add(await DecideAsync(services, admin, ids[1], publish: false, $"It-Sl {CatalogMarker} 2 {suffix}", SuggestionDecisionOutcome.SavedAsDraft));
        texts.Add(await RejectAsync(services, admin, ids[2], $"{ReasonMarker} {new string('x', 500)}", SuggestionRejectOutcome.ReasonTooLong));
        texts.Add(await RejectAsync(services, admin, ids[2], reason, SuggestionRejectOutcome.Rejected));
        texts.Add(await RejectAsync(services, admin, ids[2], reason, SuggestionRejectOutcome.NotWaiting));
        foreach (var refused in new[] { user, ActingUser.Anonymous })
        {
            texts.Add((await WithAsync<SuggestionReviewService, SuggestionQueueResult>(services, s => s.ListQueueAsync(refused, None))).Message);
            texts.Add((await WithAsync<SuggestionReviewService, WaitingSuggestionResult>(services, s => s.GetWaitingAsync(refused, ids[3], None))).Message);
            texts.Add((await WithAsync<SuggestionReviewService, SuggestionDecisionResult>(services,
                s => s.ApproveAsync(refused, ids[3], Input($"It-Sl {CatalogMarker} r {suffix}"), None))).Message);
            texts.Add((await WithAsync<SuggestionReviewService, SuggestionDecisionResult>(services,
                s => s.SaveAsDraftAsync(refused, ids[3], Input($"It-Sl {CatalogMarker} r {suffix}"), None))).Message);
            texts.Add((await WithAsync<SuggestionReviewService, SuggestionRejectResult>(services, s => s.RejectAsync(refused, ids[3], reason, None))).Message);
            texts.Add((await WithAsync<SuggestionReviewService, SuggestionHistoryResult>(services, s => s.ListHistoryAsync(refused, None))).Message);
        }

        var history = await WithAsync<SuggestionReviewService, SuggestionHistoryResult>(services, s => s.ListHistoryAsync(admin, None));
        Assert.Equal(SuggestionHistoryOutcome.Found, history.Outcome);
        texts.Add(history.Message);

        // The store's refusals through the port.
        Assert.Equal(new DecideResult(DecideOutcome.NotWaiting, null), await WithAsync<IHabitSuggestionStore, DecideResult>(services,
            s => s.TryDecideAsync(ids[2], SuggestionDecisionCommand.Reject(null), Now, None)));
        Assert.Equal(new DecideResult(DecideOutcome.NameTaken, null), await WithAsync<IHabitSuggestionStore, DecideResult>(services,
            s => s.TryDecideAsync(ids[3], SuggestionDecisionCommand.Publish(Definition(takenCatalog), SuggestedStartingGoals.None), Now, None)));

        var exceptions = await CorruptedRowAsync(services, admin, user, habits[4], ids[4], reason);

        Assert.All(texts.OfType<string>(), text => Assert.DoesNotContain(markers, marker => text.Contains(marker, StringComparison.OrdinalIgnoreCase)));
        Assert.All(exceptions, exception =>
            Assert.DoesNotContain(markers, marker => exception.ToString().Contains(marker, StringComparison.OrdinalIgnoreCase)));
        Assert.NotEmpty(capture.Entries);
        capture.AssertContainsNone(markers);
    }

    /// <summary>
    /// The waiting suggestion given a reason with plain SQL: the queue, the review read and the owner's custom-habit reads
    /// fail with the mapping's exception, which names no value. The reason is cleared afterwards and the queue read again.
    /// </summary>
    private async Task<IReadOnlyList<Exception>> CorruptedRowAsync(
        IServiceProvider services, ActingUser admin, ActingUser owner, HabitId habit, HabitSuggestionId suggestion, string reason)
    {
        var exceptions = new List<Exception>();
        var corrupted = await Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [HabitSuggestions] SET [Reason] = @reason WHERE [Id] = @id AND [State] = 'Waiting'",
            ("@reason", reason), ("@id", suggestion.Value));
        Assert.Equal(1, corrupted);
        try
        {
            var reads = new Func<IServiceProvider, Task>[]
            {
                p => WithAsync<IHabitSuggestionStore, IReadOnlyList<HabitSuggestionRecord>>(p, s => s.ListWaitingAsync(None)),
                p => WithAsync<IHabitSuggestionStore, HabitSuggestionRecord?>(p, s => s.FindWaitingAsync(suggestion, None)),
                p => WithAsync<SuggestionReviewService, WaitingSuggestionResult>(p, s => s.GetWaitingAsync(admin, suggestion, None)),
                p => WithAsync<SuggestionReviewService, SuggestionRejectResult>(p, s => s.RejectAsync(admin, suggestion, null, None)),
                p => WithAsync<CustomHabitService, CustomHabitListResult>(p, s => s.ListAsync(owner, None)),
                p => WithAsync<CustomHabitService, CustomHabitResult>(p, s => s.GetAsync(owner, habit, None)),
            };
            foreach (var read in reads)
            {
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => read(services));
                Assert.Equal(StateDisagrees, exception.Message);
                exceptions.Add(exception);
            }
        }
        finally
        {
            await Sql.ExecuteAsync(database.ConnectionString,
                "UPDATE [HabitSuggestions] SET [Reason] = NULL WHERE [Id] = @id AND [State] = 'Waiting'", ("@id", suggestion.Value));
        }

        Assert.NotNull(await WithAsync<IHabitSuggestionStore, HabitSuggestionRecord?>(services, s => s.FindWaitingAsync(suggestion, None)));
        return exceptions;
    }

    private static CatalogHabitInput Input(string name) => new()
    {
        Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet",
    };

    private static async Task<string?> SuggestAsync(IServiceProvider services, ActingUser user, HabitId habit, string message, SuggestOutcome expected)
    {
        var result = await WithAsync<HabitSuggestionService, SuggestResult>(services, s => s.SuggestAsync(user, habit, message, None));
        Assert.Equal(expected, result.Outcome);
        return result.Message;
    }

    private static async Task<string?> DecideAsync(
        IServiceProvider services, ActingUser admin, HabitSuggestionId id, bool publish, string name, SuggestionDecisionOutcome expected)
    {
        var result = await WithAsync<SuggestionReviewService, SuggestionDecisionResult>(services, s => publish
            ? s.ApproveAsync(admin, id, Input(name), None)
            : s.SaveAsDraftAsync(admin, id, Input(name), None));
        Assert.Equal(expected, result.Outcome);
        return result.Message;
    }

    private static async Task<string?> RejectAsync(
        IServiceProvider services, ActingUser admin, HabitSuggestionId id, string reason, SuggestionRejectOutcome expected)
    {
        var result = await WithAsync<SuggestionReviewService, SuggestionRejectResult>(services, s => s.RejectAsync(admin, id, reason, None));
        Assert.Equal(expected, result.Outcome);
        return result.Message;
    }

    private static async Task CatalogHabitAsync(IServiceProvider services, ActingUser admin, string name)
    {
        var created = await WithAsync<CatalogAdministrationService, CatalogHabitCreateResult>(services, s => s.CreateAsync(admin, Input(name), None));
        Assert.Equal(CatalogHabitCreateOutcome.Created, created.Outcome);
    }

    private static async Task<HabitId> HabitAsync(IServiceProvider services, ActingUser user, string name)
    {
        var created = await WithAsync<CustomHabitService, CustomHabitCreateResult>(services, s => s.CreateAsync(user,
            new HabitInput { Name = name, Category = Category.Body, Intent = Intent.Build, Icon = "droplet" }, None));
        Assert.Equal(CustomHabitCreateOutcome.Created, created.Outcome);
        return created.HabitId!.Value;
    }

    /// <summary>Registers through <see cref="AccountService"/> with an optional account name (deleting an earlier account).</summary>
    private async Task<ActingUser> RegisterAsync(IServiceProvider services, string email, string? name)
    {
        await Sql.DeleteUserAsync(database.ConnectionString, email);
        var registered = await WithAsync<AccountService, RegistrationResult>(services, s => s.RegisterAsync(email, HabitAccounts.Password, "UTC", name, None));
        Assert.Equal(RegistrationOutcome.Registered, registered.Outcome);
        return ActingUser.ForAccount(registered.AccountId!.Value, Role.RegisteredUser);
    }

    private static async Task<TResult> WithAsync<TService, TResult>(IServiceProvider services, Func<TService, Task<TResult>> call)
        where TService : notnull
    {
        await using var scope = services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>The application as the integration tests build it, with <paramref name="clock"/> and only <paramref name="capture"/> as its logger.</summary>
    private ServiceProvider BuildServices(LogCapture capture, FakeTimeProvider clock)
    {
        var services = new ServiceCollection()
            .AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.SetMinimumLevel(LogLevel.Trace);
                logging.AddProvider(capture);
            })
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(clock);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
