using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 10 US5-AS1, AS6 to AS9, FR-030, research R-09: demo suggestion loading checks the demo password as demo loading
/// does, then, for each of <c>demo16@example.com</c> to <c>demo18@example.com</c> in order, creates the account with its
/// account name and the habits of <see cref="DemoSuggestions.For"/> for the run time, or reports "already exists" or
/// "catalog habit name already taken"; it never reads or changes an existing account.
/// </summary>
public sealed class DemoSuggestionLoadingTests
{
    private const string DemoPassword = "example2026";

    /// <summary>FR-030's example run time T: Friday 4 December 2026, 08:00 UTC.</summary>
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    private static readonly string[] Emails = ["demo16@example.com", "demo17@example.com", "demo18@example.com"];

    private readonly FakeAccountStore _store = new();
    private readonly FakeDemoSuggestionStore _demoSuggestions;
    private readonly DemoSuggestionService _service;

    public DemoSuggestionLoadingTests()
    {
        _demoSuggestions = new FakeDemoSuggestionStore(_store);
        _service = new DemoSuggestionService(_demoSuggestions, _store, new FakeTimeProvider(Now), InstallationTimeZone.From(null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("        ")]
    public async Task US5_AS9_no_demo_password_gives_its_refusal_and_creates_nothing(string? password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoSuggestionLoadingOutcome.NoPassword, result.Outcome);
        Assert.Equal("no demo password configured", result.Message);
        AssertNothingDone(result);
    }

    [Theory]
    [InlineData("examplepass")]
    [InlineData("short1")]
    [InlineData("abc")]
    public async Task US5_AS9_a_password_that_fails_the_rule_gives_its_refusal_and_creates_nothing(string password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoSuggestionLoadingOutcome.PasswordRuleNotMet, result.Outcome);
        Assert.Equal("demo password does not meet the password rule", result.Message);
        AssertNothingDone(result);
    }

    [Fact]
    public async Task US5_AS1_a_valid_password_creates_demo16_to_demo18_in_order_with_custom_habits_and_suggestions_added()
    {
        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertCreated);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoSuggestions.Calls);
        Assert.Equal(["Demo Hana", null, "Demo Ivo"], Emails.Select(email =>
        {
            var stored = _store.Find(email);
            Assert.NotNull(stored);
            Assert.Equal(Role.RegisteredUser, stored.Role);
            Assert.Equal(DemoPassword, _store.PasswordOf(stored.Id));
            Assert.Equal("UTC", stored.StoredTimeZone);
            Assert.Equal(Now, stored.CreatedAt);
            return stored.Name;
        }));
    }

    [Fact]
    public async Task US5_AS1_the_store_gets_each_accounts_habits_of_DemoSuggestions_for_the_run_time_and_its_own_profile()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.All(DemoSuggestions.For(Now), account =>
        {
            var id = _store.Find(account.Email)!.Id;
            Assert.Equal(Fields(account.Habits), Fields(_demoSuggestions.HabitsOf(id)));
            var profile = _demoSuggestions.ProfileOf(id)!;
            Assert.Equal(account.Name, profile.Name);
            Assert.Equal("UTC", profile.TimeZone.Id);
            Assert.Equal(Now, profile.CreatedAt);
        });
        var coldShower = _demoSuggestions.HabitsOf(_store.Find("demo16@example.com")!.Id)[0];
        Assert.Equal(new DateTimeOffset(2026, 12, 3, 8, 0, 0, TimeSpan.Zero), coldShower.Suggestion.SentAt);
    }

    [Fact]
    public async Task The_profile_has_the_default_zone_and_the_dates_are_relative_to_the_supplied_instant_not_to_a_date()
    {
        // 22:30 UTC on 3 December 2026 is 00:30 on 4 December in Kyiv; the dates are instants k days before it, not dates.
        var now = new DateTimeOffset(2026, 12, 3, 22, 30, 0, TimeSpan.Zero);
        var service = new DemoSuggestionService(_demoSuggestions, _store, new FakeTimeProvider(now), InstallationTimeZone.From("Europe/Kyiv"));

        await service.LoadAsync(DemoPassword, CancellationToken.None);

        var id = _store.Find("demo18@example.com")!.Id;
        var profile = _demoSuggestions.ProfileOf(id)!;
        Assert.Equal(("Demo Ivo", "Europe/Kyiv", now), (profile.Name, profile.TimeZone.Id, profile.CreatedAt));
        Assert.Equal("Europe/Kyiv", _store.Find("demo18@example.com")!.StoredTimeZone);
        var nightJogging = _demoSuggestions.HabitsOf(id)[1].Suggestion;
        Assert.Equal(new DateTimeOffset(2026, 11, 27, 22, 30, 0, TimeSpan.Zero), nightJogging.SentAt);
        Assert.Equal(new DateTimeOffset(2026, 11, 28, 22, 30, 0, TimeSpan.Zero), nightJogging.DecidedAt);
    }

    [Theory]
    [InlineData("demo17@example.com", Role.RegisteredUser)]
    [InlineData("DEMO17@Example.com", Role.RegisteredUser)]
    [InlineData("demo17@example.com", Role.Administrator)]
    [InlineData("Demo17@EXAMPLE.COM", Role.Administrator)]
    public async Task US5_AS7_an_existing_account_gives_already_exists_is_not_read_and_the_others_are_created(string email, Role role)
    {
        var owner = _store.Add(email, "owner2026", role, name: "A person", createdAt: Now.AddDays(-3));

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoSuggestionLoadingOutcome.Loaded, result.Outcome);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        AssertAlreadyExists(result.Accounts[1]);
        AssertCreated(result.Accounts[0]);
        AssertCreated(result.Accounts[2]);
        Assert.DoesNotContain("account demo17@example.com", _demoSuggestions.Calls);
        Assert.Equal(2, _store.CreateCount);
        Assert.Equal(0, _store.PasswordCheckCount);
        Assert.Equal(0, _store.NameWriteCount);
        Assert.Equal("owner2026", _store.PasswordOf(owner.Id));
        Assert.Equal(owner, _store.Find("demo17@example.com"));
        Assert.Empty(_demoSuggestions.HabitsOf(owner.Id));
    }

    [Fact]
    public async Task US5_AS6_a_second_run_gives_already_exists_for_each_email_and_passes_nothing_more()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);
        var before = _demoSuggestions.AllHabits;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertAlreadyExists);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoSuggestions.Calls);
        Assert.Equal(before, _demoSuggestions.AllHabits);
        Assert.Equal(3, _store.Accounts.Count);
    }

    [Fact]
    public async Task US5_AS7_the_stores_EmailTaken_a_lost_race_is_reported_as_already_exists()
    {
        _demoSuggestions.EmailTakenEmails.Add("demo18@example.com");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[2]);
        Assert.All(result.Accounts.Take(2), AssertCreated);
        Assert.Null(_store.Find("demo18@example.com"));
    }

    [Fact]
    public async Task US5_AS7_a_lost_race_in_the_account_store_is_reported_as_already_exists()
    {
        _store.TakeEmailOnNextCreate();

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[0]);
        Assert.All(result.Accounts.Skip(1), AssertCreated);
        Assert.Empty(_demoSuggestions.HabitsOf(_store.Find("demo16@example.com")!.Id));
    }

    [Fact]
    public async Task US5_AS8_CatalogHabitNameTaken_gives_catalog_habit_name_already_taken_and_the_other_accounts_are_still_created()
    {
        _demoSuggestions.CatalogHabitNameTakenEmails.Add("demo17@example.com");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var refused = result.Accounts[1];
        Assert.Equal("demo17@example.com", refused.Email);
        Assert.Equal(DemoSuggestionAccountOutcome.CatalogHabitNameTaken, refused.Outcome);
        Assert.Equal("catalog habit name already taken", refused.Message);
        Assert.Null(refused.CustomHabitsMessage);
        Assert.Null(refused.SuggestionsMessage);
        Assert.Null(_store.Find("demo17@example.com"));
        AssertCreated(result.Accounts[0]);
        AssertCreated(result.Accounts[2]);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoSuggestions.Calls);
    }

    [Fact]
    public async Task FR_030_no_result_text_names_a_habit_message_reason_or_account_name()
    {
        // "Demo " alone is not checked: "demo custom habits added" and "demo suggestions added" start with it.
        var accounts = DemoSuggestions.For(Now);
        var values = accounts.SelectMany(a => a.Habits)
            .SelectMany(h => new[] { h.Habit.Name.Value, h.Habit.Description, h.Suggestion.Message?.Value, h.Suggestion.Reason?.Value })
            .Concat(accounts.Select(a => a.Name))
            .Concat(["Hana", "Ivo", "Walking", "Suggested", "Published", "Accepted", "Not accepted", "draft"])
            .OfType<string>()
            .ToList();
        _demoSuggestions.CatalogHabitNameTakenEmails.Add("demo18@example.com");

        var texts = new List<string?>();
        foreach (var password in new[] { DemoPassword, DemoPassword, null, "examplepass" })
        {
            var result = await _service.LoadAsync(password, CancellationToken.None);
            texts.Add(result.Message);
            foreach (var account in result.Accounts)
            {
                texts.AddRange([account.Message, account.CustomHabitsMessage, account.SuggestionsMessage]);
                Assert.Contains(account.Email, Emails);
            }
        }

        Assert.Contains("catalog habit name already taken", texts);
        Assert.Contains("demo suggestions added", texts);
        Assert.All(texts.OfType<string>(), text => Assert.DoesNotContain(values, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void The_service_refuses_a_null_dependency()
    {
        var clock = new FakeTimeProvider(Now);
        var zone = InstallationTimeZone.From(null);

        Assert.Throws<ArgumentNullException>(() => new DemoSuggestionService(null!, _store, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoSuggestionService(_demoSuggestions, null!, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoSuggestionService(_demoSuggestions, _store, null!, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoSuggestionService(_demoSuggestions, _store, clock, null!));
    }

    /// <summary>Each habit's fields with its suggestion, which is compared by value.</summary>
    private static List<(string Name, string? Description, Category Category, Intent Intent, string Icon, DemoSuggestion Suggestion)> Fields(
        IReadOnlyList<DemoSuggestedHabit> habits) =>
        [.. habits.Select(h => (h.Habit.Name.Value, h.Habit.Description, h.Habit.Category, h.Habit.Intent, h.Habit.Icon.Name, h.Suggestion))];

    private static void AssertCreated(DemoSuggestionAccountResult account)
    {
        Assert.Equal(DemoSuggestionAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal("demo custom habits added", account.CustomHabitsMessage);
        Assert.Equal("demo suggestions added", account.SuggestionsMessage);
    }

    private static void AssertAlreadyExists(DemoSuggestionAccountResult account)
    {
        Assert.Equal(DemoSuggestionAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.CustomHabitsMessage);
        Assert.Null(account.SuggestionsMessage);
    }

    private void AssertNothingDone(DemoSuggestionLoadingResult result)
    {
        Assert.Empty(result.Accounts);
        Assert.Empty(_demoSuggestions.Calls);
        Assert.Empty(_store.Accounts);
        Assert.Equal(0, _store.CreateCount);
    }
}
