using HT.Application.Accounts;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Suggestions;

/// <summary>
/// US2 (FR-010, FR-011, FR-016, FR-017, US2-AS1 to AS3, AS6, AS7, AS9, AS11, SC-003):
/// <see cref="SuggestionReviewService"/>'s three reads over the fakes. The queue oldest first and the history latest
/// decision first, each with its fields, the read with its sender, <c>NotWaiting</c>, the dates in the acting
/// administrator's own zone or the installation's default, and the access refusals with their literal texts and no
/// store call. The account store is reached only with the acting administrator's id. Each test owns its world and its
/// clock.
/// </summary>
public sealed class SuggestionQueueTests
{
    private static readonly DateTimeOffset QueueRead = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At0900 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At1000 = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Noon1Dec = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Published2Dec = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Draft3Dec = new(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Rejected4Dec = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

    private static readonly AccountId SenderA = new(Guid.NewGuid());
    private static readonly AccountId SenderB = new(Guid.NewGuid());

    private readonly FakeCustomHabitStore _customHabits = new();
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly FakeAccountStore _accountStore = new();
    private readonly RecordingAccountStore _accounts;
    private readonly FakeTimeProvider _clock = new(QueueRead);
    private readonly ActingUser _admin;

    public SuggestionQueueTests()
    {
        _suggestions = new FakeHabitSuggestionStore(_customHabits);
        _accounts = new RecordingAccountStore(_accountStore);
        _admin = AdministratorWith(timeZone: "UTC");
        _suggestions.SetSender(SenderA, "Bohdan");
        _suggestions.SetSender(SenderB, "it-b@example.com");
    }

    private SuggestionReviewService Service(InstallationTimeZone? defaultZone = null) =>
        new(_suggestions, new FakeCatalogHabitStore(), _accounts, _clock, defaultZone ?? InstallationTimeZone.From(null));

    private ActingUser AdministratorWith(string? timeZone, string email = "admin@example.com")
    {
        var account = _accountStore.Add(email, "walking42", Role.Administrator, timeZone: timeZone);
        return ActingUser.ForAccount(account.Id, Role.Administrator);
    }

    private static HabitDefinition ColdShower(string name = "Cold shower") =>
        Definition(name, Category.Body, Intent.Build, "droplet", "At least 1 minute of cold water.");

    private Task<SuggestionQueueResult> Queue(ActingUser user, InstallationTimeZone? zone = null) =>
        Service(zone).ListQueueAsync(user, CancellationToken.None);

    private Task<WaitingSuggestionResult> Read(ActingUser user, HabitSuggestionId id, InstallationTimeZone? zone = null) =>
        Service(zone).GetWaitingAsync(user, id, CancellationToken.None);

    private Task<SuggestionHistoryResult> History(ActingUser user, InstallationTimeZone? zone = null) =>
        Service(zone).ListHistoryAsync(user, CancellationToken.None);

    [Fact]
    public async Task US2_AS1_the_queue_lists_the_waiting_suggestions_oldest_first_with_their_fields_message_and_date()
    {
        var later = _suggestions.SeedWaiting(SenderB, null, Definition("Gratitude notes"), At1000);
        var earlier = _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900, "Many of my friends try this.");

        var result = await Queue(_admin);

        Assert.Equal((SuggestionQueueOutcome.Found, (string?)null, 2), (result.Outcome, result.Message, result.Count));
        Assert.Equal(
            [
                new SuggestionQueueEntry(earlier, "Cold shower", "At least 1 minute of cold water.", Category.Body, Intent.Build, "droplet",
                    "Many of my friends try this.", At0900, new DateOnly(2026, 12, 1)),
                new SuggestionQueueEntry(later, "Gratitude notes", null, Category.Mind, Intent.Build, "book-open",
                    null, At1000, new DateOnly(2026, 12, 1)),
            ],
            result.Entries);
    }

    [Fact]
    public async Task Two_suggestions_sent_at_the_same_instant_are_listed_by_the_order_stored()
    {
        var second = _suggestions.SeedWaiting(SenderA, null, ColdShower("Second"), At0900, sentOrder: 20);
        var first = _suggestions.SeedWaiting(SenderB, null, ColdShower("First"), At0900, sentOrder: 10);

        var result = await Queue(_admin);

        Assert.Equal([first, second], result.Entries.Select(e => e.Id));
    }

    [Fact]
    public async Task An_empty_queue_is_found_with_no_entries_and_a_count_of_0()
    {
        _suggestions.SeedDecided(SenderA, null, ColdShower(), At0900, HabitSuggestionDecision.Published, Published2Dec);

        var result = await Queue(_admin);

        Assert.Equal((SuggestionQueueOutcome.Found, 0), (result.Outcome, result.Count));
        Assert.Empty(result.Entries);
    }

    [Fact]
    public async Task US2_AS3_a_decided_suggestion_is_not_in_the_queue_but_in_the_history()
    {
        var waiting = _suggestions.SeedWaiting(SenderA, null, ColdShower("Waiting one"), At0900);
        var decided = _suggestions.SeedDecided(SenderA, null, ColdShower("Decided one"), At1000, HabitSuggestionDecision.Rejected, Rejected4Dec);

        Assert.Equal([waiting], (await Queue(_admin)).Entries.Select(e => e.Id));
        Assert.Equal([decided], (await History(_admin)).Entries.Select(e => e.Id));
    }

    [Fact]
    public async Task US2_AS2_the_read_gives_the_fields_the_message_the_date_and_the_senders_name()
    {
        var id = _suggestions.SeedWaiting(SenderA, new HabitId(Guid.NewGuid()), ColdShower(), At0900, "Many of my friends try this.");

        var result = await Read(_admin, id);

        Assert.Equal((WaitingSuggestionOutcome.Found, (string?)null), (result.Outcome, result.Message));
        Assert.Equal(
            new WaitingSuggestion(id, "Cold shower", "At least 1 minute of cold water.", Category.Body, Intent.Build, "droplet",
                "Many of my friends try this.", At0900, new DateOnly(2026, 12, 1), "Bohdan"),
            result.Suggestion);
    }

    [Fact]
    public async Task US2_AS2_the_read_gives_the_senders_email_when_the_store_gives_it()
    {
        var id = _suggestions.SeedWaiting(SenderB, null, ColdShower(), At1000);

        var result = await Read(_admin, id);

        Assert.Equal("it-b@example.com", result.Suggestion!.Sender);
        Assert.Null(result.Suggestion.Message);
    }

    [Fact]
    public async Task US2_AS7_an_unknown_identifier_is_not_waiting()
    {
        _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900);

        var result = await Read(_admin, new HabitSuggestionId(Guid.NewGuid()));

        Assert.Equal(
            (WaitingSuggestionOutcome.NotWaiting, "This suggestion is not waiting for review.", (WaitingSuggestion?)null),
            (result.Outcome, result.Message, result.Suggestion));
    }

    [Fact]
    public async Task US2_AS3_a_decided_suggestion_is_not_waiting()
    {
        var id = _suggestions.SeedDecided(SenderA, null, ColdShower(), At0900, HabitSuggestionDecision.SavedAsDraft, Draft3Dec);

        var result = await Read(_admin, id);

        Assert.Equal((WaitingSuggestionOutcome.NotWaiting, "This suggestion is not waiting for review."), (result.Outcome, result.Message));
        Assert.Null(result.Suggestion);
    }

    [Fact]
    public async Task US2_AS9_the_history_lists_the_latest_decision_first_with_its_word_dates_sender_and_reason()
    {
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 4, 18, 0, 0, TimeSpan.Zero));
        var published = _suggestions.SeedDecided(
            SenderA, null, ColdShower(), At0900, HabitSuggestionDecision.Published, Published2Dec, message: "Many of my friends try this.");
        var draft = _suggestions.SeedDecided(
            SenderB, null, Definition("Plant care", Category.Home, Intent.Build, "sprout"), At1000, HabitSuggestionDecision.SavedAsDraft, Draft3Dec);
        var rejected = _suggestions.SeedDecided(
            SenderA, null, Definition("Night jogging", Category.Body, Intent.Build, "footprints"), Noon1Dec, HabitSuggestionDecision.Rejected,
            Rejected4Dec, reason: "Too close to Swimming.");

        var result = await History(_admin);

        Assert.Equal((SuggestionHistoryOutcome.Found, (string?)null), (result.Outcome, result.Message));
        Assert.Equal(
            [
                new DecidedSuggestion(rejected, "Night jogging", null, Category.Body, Intent.Build, "footprints", "Bohdan", null,
                    Noon1Dec, new DateOnly(2026, 12, 1), HabitSuggestionDecision.Rejected, "Not accepted", Rejected4Dec,
                    new DateOnly(2026, 12, 4), "Too close to Swimming."),
                new DecidedSuggestion(draft, "Plant care", null, Category.Home, Intent.Build, "sprout", "it-b@example.com", null,
                    At1000, new DateOnly(2026, 12, 1), HabitSuggestionDecision.SavedAsDraft, "Accepted", Draft3Dec,
                    new DateOnly(2026, 12, 3), null),
                new DecidedSuggestion(published, "Cold shower", "At least 1 minute of cold water.", Category.Body, Intent.Build, "droplet",
                    "Bohdan", "Many of my friends try this.", At0900, new DateOnly(2026, 12, 1), HabitSuggestionDecision.Published,
                    "Published in catalog", Published2Dec, new DateOnly(2026, 12, 2), null),
            ],
            result.Entries);
    }

    [Fact]
    public async Task Two_decisions_at_the_same_instant_list_the_later_decision_first()
    {
        var earlier = _suggestions.SeedDecided(SenderA, null, ColdShower("Earlier"), At0900, HabitSuggestionDecision.Published, Draft3Dec, decidedOrder: 10);
        var later = _suggestions.SeedDecided(SenderA, null, ColdShower("Later"), At0900, HabitSuggestionDecision.Rejected, Draft3Dec, decidedOrder: 20);

        var result = await History(_admin);

        Assert.Equal([later, earlier], result.Entries.Select(e => e.Id));
    }

    [Fact]
    public async Task US2_AS11_a_decided_suggestion_without_its_custom_habit_is_still_in_the_history()
    {
        var id = _suggestions.SeedDecided(SenderA, null, ColdShower(), At0900, HabitSuggestionDecision.Published, Published2Dec);

        var entry = Assert.Single((await History(_admin)).Entries);

        Assert.Equal((id, "Cold shower", "Published in catalog"), (entry.Id, entry.Name, entry.DecisionText));
    }

    [Fact]
    public async Task An_empty_history_is_found_with_no_entries()
    {
        _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900);

        var result = await History(_admin);

        Assert.Equal(SuggestionHistoryOutcome.Found, result.Outcome);
        Assert.Empty(result.Entries);
    }

    [Fact]
    public async Task The_dates_are_in_the_administrators_stored_zone()
    {
        var auckland = AdministratorWith("Pacific/Auckland", "admin-nz@example.com");
        var waiting = _suggestions.SeedWaiting(SenderA, null, ColdShower("Waiting"), Noon1Dec);
        _suggestions.SeedDecided(SenderA, null, ColdShower("Decided"), Noon1Dec, HabitSuggestionDecision.Rejected,
            new DateTimeOffset(2026, 12, 3, 11, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 12, 2), Assert.Single((await Queue(auckland)).Entries).SentOn);
        Assert.Equal(new DateOnly(2026, 12, 2), (await Read(auckland, waiting)).Suggestion!.SentOn);
        var decided = Assert.Single((await History(auckland)).Entries);
        Assert.Equal((new DateOnly(2026, 12, 2), new DateOnly(2026, 12, 4)), (decided.SentOn, decided.DecidedOn));
        Assert.Equal((Noon1Dec, new DateTimeOffset(2026, 12, 3, 11, 30, 0, TimeSpan.Zero)), (decided.SentAt, decided.DecidedAt));
    }

    [Fact]
    public async Task The_stored_zone_wins_over_the_installations_default()
    {
        _suggestions.SeedWaiting(SenderA, null, ColdShower(), Noon1Dec);

        var result = await Queue(_admin, InstallationTimeZone.From("Pacific/Auckland"));

        Assert.Equal(new DateOnly(2026, 12, 1), Assert.Single(result.Entries).SentOn);
    }

    [Fact]
    public async Task An_administrator_without_a_stored_zone_gets_the_installations_default()
    {
        var noZone = AdministratorWith(null, "admin-none@example.com");
        var waiting = _suggestions.SeedWaiting(SenderA, null, ColdShower("Waiting"), Noon1Dec);
        _suggestions.SeedDecided(SenderA, null, ColdShower("Decided"), Noon1Dec, HabitSuggestionDecision.Published, Noon1Dec);
        var auckland = InstallationTimeZone.From("Pacific/Auckland");

        Assert.Equal(new DateOnly(2026, 12, 2), Assert.Single((await Queue(noZone, auckland)).Entries).SentOn);
        Assert.Equal(new DateOnly(2026, 12, 2), (await Read(noZone, waiting, auckland)).Suggestion!.SentOn);
        var decided = Assert.Single((await History(noZone, auckland)).Entries);
        Assert.Equal((new DateOnly(2026, 12, 2), new DateOnly(2026, 12, 2)), (decided.SentOn, decided.DecidedOn));

        Assert.Equal(new DateOnly(2026, 12, 1), Assert.Single((await Queue(noZone)).Entries).SentOn);
    }

    public static TheoryData<string, string> Refusals => new()
    {
        { "registered", "Only administrators can manage the catalog." },
        { "anonymous", "You are not signed in." },
    };

    private static ActingUser Refused(string who) =>
        who == "registered" ? ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser) : ActingUser.Anonymous;

    [Theory]
    [MemberData(nameof(Refusals))]
    public async Task US2_AS6_a_registered_user_and_an_anonymous_visitor_are_refused_by_all_three_reads_with_no_store_call(string who, string text)
    {
        var user = Refused(who);
        var id = _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900);
        _suggestions.SeedDecided(SenderA, null, ColdShower("Decided"), At0900, HabitSuggestionDecision.Published, Published2Dec);
        var registered = who == "registered";

        var queue = await Queue(user);
        var read = await Read(user, id);
        var history = await History(user);

        Assert.Equal(
            (registered ? SuggestionQueueOutcome.NotAdministrator : SuggestionQueueOutcome.NotSignedIn, text, 0),
            (queue.Outcome, queue.Message, queue.Count));
        Assert.Empty(queue.Entries);
        Assert.Equal(
            (registered ? WaitingSuggestionOutcome.NotAdministrator : WaitingSuggestionOutcome.NotSignedIn, text, (WaitingSuggestion?)null),
            (read.Outcome, read.Message, read.Suggestion));
        Assert.Equal(
            (registered ? SuggestionHistoryOutcome.NotAdministrator : SuggestionHistoryOutcome.NotSignedIn, text),
            (history.Outcome, history.Message));
        Assert.Empty(history.Entries);
        Assert.Equal(0, _suggestions.Calls);
        // Slice 11 (FR-031, research R-03): the deactivated check reads the acting user's own account, and only it,
        // before the role check; the anonymous visitor is refused with no read.
        AccountId[] ownReads = registered ? [user.AccountId!.Value, user.AccountId!.Value, user.AccountId!.Value] : [];
        Assert.Equal(ownReads, _accounts.FoundIds);
        Assert.Equal(0, _accounts.OtherCalls);
    }

    [Fact]
    public async Task US2_AS6_a_registered_user_with_a_decided_id_gets_not_administrator()
    {
        var registered = Refused("registered");
        var id = _suggestions.SeedDecided(SenderA, null, ColdShower(), At0900, HabitSuggestionDecision.Published, Published2Dec);

        var result = await Read(registered, id);

        Assert.Equal((WaitingSuggestionOutcome.NotAdministrator, "Only administrators can manage the catalog."), (result.Outcome, result.Message));
        Assert.Equal(0, _suggestions.Calls);
    }

    [Fact]
    public async Task An_administrator_whose_account_is_no_longer_stored_is_not_signed_in_by_all_three_reads()
    {
        var removed = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);
        var id = _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900);

        var queue = await Queue(removed);
        var read = await Read(removed, id);
        var history = await History(removed);

        Assert.Equal((SuggestionQueueOutcome.NotSignedIn, "You are not signed in."), (queue.Outcome, queue.Message));
        Assert.Empty(queue.Entries);
        Assert.Equal((WaitingSuggestionOutcome.NotSignedIn, "You are not signed in."), (read.Outcome, read.Message));
        Assert.Null(read.Suggestion);
        Assert.Equal((SuggestionHistoryOutcome.NotSignedIn, "You are not signed in."), (history.Outcome, history.Message));
        Assert.Empty(history.Entries);
        Assert.Equal(0, _suggestions.Calls);
    }

    [Fact]
    public async Task The_account_store_is_called_only_with_the_acting_administrators_id()
    {
        var id = _suggestions.SeedWaiting(SenderA, null, ColdShower(), At0900);
        _suggestions.SeedDecided(SenderB, null, ColdShower("Decided"), At0900, HabitSuggestionDecision.Rejected, Rejected4Dec);

        await Queue(_admin);
        await Read(_admin, id);
        await History(_admin);

        Assert.Equal([_admin.AccountId!.Value, _admin.AccountId!.Value, _admin.AccountId!.Value], _accounts.FoundIds);
        Assert.Equal(0, _accounts.OtherCalls);
        Assert.Equal((1, 1, 1, 0), (_suggestions.ListWaitingCalls, _suggestions.FindWaitingCalls, _suggestions.ListDecidedCalls, _suggestions.DecideCalls));
    }

    /// <summary>The account fake, recording the identifiers <see cref="FindByIdAsync"/> is called with and counting every other call.</summary>
    private sealed class RecordingAccountStore(FakeAccountStore inner) : IAccountStore
    {
        private readonly List<AccountId> _foundIds = [];

        public IReadOnlyList<AccountId> FoundIds => _foundIds;

        public int OtherCalls { get; private set; }

        public Task<Account?> FindByIdAsync(AccountId id, CancellationToken cancellationToken)
        {
            _foundIds.Add(id);
            return inner.FindByIdAsync(id, cancellationToken);
        }

        public Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.FindByEmailAsync(email, cancellationToken);
        }

        public Task<CreateAccountOutcome> CreateAsync(
            Email email, Role role, string password, NewAccountProfile profile, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.CreateAsync(email, role, password, profile, cancellationToken);
        }

        public Task<PasswordVersion?> CheckPasswordAsync(AccountId id, string password, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.CheckPasswordAsync(id, password, cancellationToken);
        }

        public Task<bool> ChangePasswordAsync(AccountId id, string currentPassword, string newPassword, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.ChangePasswordAsync(id, currentPassword, newPassword, cancellationToken);
        }

        public Task<bool> TrySaveSignInBlockAsync(
            AccountId id, SignInBlock expected, SignInBlock next, PasswordVersion? passwordVersion, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.TrySaveSignInBlockAsync(id, expected, next, passwordVersion, cancellationToken);
        }

        public Task<bool> TrySetNameAsync(AccountId id, AccountName? name, CancellationToken cancellationToken)
        {
            OtherCalls++;
            return inner.TrySetNameAsync(id, name, cancellationToken);
        }
    }
}
