using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 9 US6-AS1, AS5, AS6, AS8, FR-031, research R-07: demo community loading checks the demo password as demo loading
/// does, then, for each of <c>demo8@example.com</c> to <c>demo15@example.com</c> in order, creates the account with its
/// public display name and the goals of <see cref="DemoCommunity.For"/> for the run date in the default zone, or reports
/// "already exists" or "public display name already taken"; it never reads or changes an existing account.
/// </summary>
public sealed class DemoCommunityLoadingTests
{
    private const string DemoPassword = "example2026";

    /// <summary>Wednesday 25 November 2026, 10:00 UTC; with the UTC default, the run date is 25 November.</summary>
    private static readonly DateTimeOffset Now = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);

    private static readonly string[] Emails =
    [
        "demo8@example.com", "demo9@example.com", "demo10@example.com", "demo11@example.com", "demo12@example.com",
        "demo13@example.com", "demo14@example.com", "demo15@example.com",
    ];

    private readonly FakeAccountStore _store = new();
    private readonly FakeDemoCommunityStore _demoCommunity;
    private readonly DemoCommunityService _service;

    public DemoCommunityLoadingTests()
    {
        _demoCommunity = new FakeDemoCommunityStore(_store);
        _service = new DemoCommunityService(_demoCommunity, _store, new FakeTimeProvider(Now), InstallationTimeZone.From(null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("        ")]
    public async Task US6_AS6_no_demo_password_gives_its_refusal_and_creates_nothing(string? password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoCommunityLoadingOutcome.NoPassword, result.Outcome);
        Assert.Equal("no demo password configured", result.Message);
        AssertNothingDone(result);
    }

    [Theory]
    [InlineData("examplepass")]
    [InlineData("short1")]
    [InlineData("abc")]
    public async Task US6_AS6_a_password_that_fails_the_rule_gives_its_refusal_and_creates_nothing(string password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoCommunityLoadingOutcome.PasswordRuleNotMet, result.Outcome);
        Assert.Equal("demo password does not meet the password rule", result.Message);
        AssertNothingDone(result);
    }

    [Fact]
    public async Task US6_AS1_a_valid_password_creates_demo8_to_demo15_in_order_each_created_with_goals_and_records_added()
    {
        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertCreated);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoCommunity.Calls);
        Assert.All(Emails, email =>
        {
            var stored = _store.Find(email);
            Assert.NotNull(stored);
            Assert.Equal(Role.RegisteredUser, stored.Role);
            Assert.Equal(DemoPassword, _store.PasswordOf(stored.Id));
            Assert.Null(stored.Name);
        });
    }

    [Fact]
    public async Task US6_AS1_the_store_gets_each_accounts_name_and_goals_of_DemoCommunity_for_the_run_date_and_the_profile()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var expected = DemoCommunity.For(new DateOnly(2026, 11, 25));
        Assert.All(expected, account =>
        {
            var id = _store.Find(account.Email)!.Id;
            Assert.Equal(account.PublicDisplayName, _demoCommunity.NameOf(id));
            AssertSameGoals(account.Goals, _demoCommunity.GoalsOf(id));
            var profile = _demoCommunity.ProfileOf(id)!;
            Assert.Null(profile.Name);
            Assert.Equal("UTC", profile.TimeZone.Id);
            Assert.Equal(Now, profile.CreatedAt);
        });
        Assert.Null(_demoCommunity.NameOf(_store.Find("demo15@example.com")!.Id));
    }

    [Fact]
    public async Task US6_AS1_the_results_are_the_same_when_the_store_leaves_every_goal_out()
    {
        _demoCommunity.LeftOutHabits.UnionWith(["Yoga", "Reading", "Walking"]);

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.All(result.Accounts, AssertCreated);
        Assert.All(Emails, email => Assert.Empty(_demoCommunity.GoalsOf(_store.Find(email)!.Id)));
    }

    [Fact]
    public async Task US6_AS1_the_results_are_the_same_when_the_store_leaves_some_goals_out()
    {
        _demoCommunity.LeftOutHabits.Add("WALKING");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.All(result.Accounts, AssertCreated);
        Assert.Equal(["Yoga", "Reading"], _demoCommunity.GoalsOf(_store.Find("demo11@example.com")!.Id).Select(g => g.Goal.CatalogHabitName));
        Assert.Equal(["Reading"], _demoCommunity.GoalsOf(_store.Find("demo13@example.com")!.Id).Select(g => g.Goal.CatalogHabitName));
    }

    [Theory]
    [InlineData("demo9@example.com", Role.RegisteredUser)]
    [InlineData("DEMO9@Example.com", Role.RegisteredUser)]
    [InlineData("demo9@example.com", Role.Administrator)]
    [InlineData("Demo9@EXAMPLE.COM", Role.Administrator)]
    public async Task US6_AS5_an_existing_account_gives_already_exists_is_not_read_and_the_others_are_created(string email, Role role)
    {
        var owner = _store.Add(email, "owner2026", role, name: "A person", createdAt: Now.AddDays(-3));

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoCommunityLoadingOutcome.Loaded, result.Outcome);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        AssertAlreadyExists(result.Accounts[1]);
        Assert.All(result.Accounts.Where((_, i) => i != 1), AssertCreated);
        Assert.DoesNotContain("account demo9@example.com", _demoCommunity.Calls);
        Assert.Equal(7, _store.CreateCount);
        Assert.Equal(0, _store.PasswordCheckCount);
        Assert.Equal(0, _store.NameWriteCount);
        Assert.Equal("owner2026", _store.PasswordOf(owner.Id));
        Assert.Equal(owner, _store.Find("demo9@example.com"));
    }

    [Fact]
    public async Task US6_AS5_a_second_run_gives_already_exists_for_each_email_and_passes_nothing_more()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);
        var before = _demoCommunity.AllGoals;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertAlreadyExists);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoCommunity.Calls);
        Assert.Equal(before, _demoCommunity.AllGoals);
        Assert.Equal(8, _store.Accounts.Count);
    }

    [Fact]
    public async Task US6_AS5_the_stores_EmailTaken_a_lost_race_is_reported_as_already_exists()
    {
        _demoCommunity.EmailTakenEmails.Add("demo12@example.com");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[4]);
        Assert.All(result.Accounts.Where((_, i) => i != 4), AssertCreated);
        Assert.Null(_store.Find("demo12@example.com"));
    }

    [Fact]
    public async Task US6_AS5_a_lost_race_in_the_account_store_is_reported_as_already_exists()
    {
        _store.TakeEmailOnNextCreate();

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[0]);
        Assert.All(result.Accounts.Skip(1), AssertCreated);
        Assert.Empty(_demoCommunity.GoalsOf(_store.Find("demo8@example.com")!.Id));
    }

    [Fact]
    public async Task US6_AS8_DisplayNameTaken_gives_public_display_name_already_taken_and_the_other_accounts_are_still_created()
    {
        _demoCommunity.DisplayNameTakenEmails.Add("demo8@example.com");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var refused = result.Accounts[0];
        Assert.Equal("demo8@example.com", refused.Email);
        Assert.Equal(DemoCommunityAccountOutcome.DisplayNameTaken, refused.Outcome);
        Assert.Equal("public display name already taken", refused.Message);
        Assert.Null(refused.Goals);
        Assert.Null(refused.Records);
        Assert.Null(_store.Find("demo8@example.com"));
        Assert.All(result.Accounts.Skip(1), AssertCreated);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoCommunity.Calls);
    }

    [Fact]
    public async Task The_run_date_is_the_default_zones_date_at_the_supplied_time()
    {
        // 22:30 UTC on Sunday 22 November 2026 is 00:30 on Monday 23 November in Kyiv (UTC+2), so the run date is the
        // Monday: the goals start on R − 30, Saturday 24 October, while the UTC date would give Friday 23 October.
        var now = new DateTimeOffset(2026, 11, 22, 22, 30, 0, TimeSpan.Zero);
        var service = new DemoCommunityService(_demoCommunity, _store, new FakeTimeProvider(now), InstallationTimeZone.From("Europe/Kyiv"));

        await service.LoadAsync(DemoPassword, CancellationToken.None);

        var id = _store.Find("demo8@example.com")!.Id;
        var goals = _demoCommunity.GoalsOf(id);
        AssertSameGoals(DemoCommunity.For(new DateOnly(2026, 11, 23))[0].Goals, goals);
        Assert.Equal(new DateOnly(2026, 10, 24), goals[0].Goal.StartDate);
        Assert.Equal(new DateOnly(2026, 11, 13), _demoCommunity.GoalsOf(_store.Find("demo14@example.com")!.Id)[0].Goal.StartDate);
        var profile = _demoCommunity.ProfileOf(id)!;
        Assert.Equal("Europe/Kyiv", profile.TimeZone.Id);
        Assert.Equal(now, profile.CreatedAt);
        Assert.Equal("Europe/Kyiv", _store.Find("demo8@example.com")!.StoredTimeZone);
    }

    [Fact]
    public async Task US6_AS1_no_result_text_names_a_goal_habit_record_band_or_public_display_name()
    {
        // "Demo " alone is not checked: "demo goals added" and "demo records added" start with it.
        string[] values =
        [
            "Yoga", "Reading", "Walking", "Ada", "Ben", "Cleo", "Dan", "Eva", "Finn", "Gia", "90%", "70%", "50%",
            "Below", "Yes", "record:", "contributor",
        ];
        _demoCommunity.DisplayNameTakenEmails.Add("demo10@example.com");

        var texts = new List<string?>();
        foreach (var password in new[] { DemoPassword, DemoPassword, null, "examplepass" })
        {
            var result = await _service.LoadAsync(password, CancellationToken.None);
            texts.Add(result.Message);
            foreach (var account in result.Accounts)
            {
                texts.AddRange([account.Message, account.Goals?.Message, account.Records?.Message]);
                Assert.Contains(account.Email, Emails);
            }
        }

        Assert.Contains("public display name already taken", texts);
        Assert.All(texts.OfType<string>(), text => Assert.DoesNotContain(values, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void The_service_refuses_a_null_dependency()
    {
        var clock = new FakeTimeProvider(Now);
        var zone = InstallationTimeZone.From(null);

        Assert.Throws<ArgumentNullException>(() => new DemoCommunityService(null!, _store, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoCommunityService(_demoCommunity, null!, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoCommunityService(_demoCommunity, _store, null!, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoCommunityService(_demoCommunity, _store, clock, null!));
    }

    private static void AssertCreated(DemoCommunityAccountResult account)
    {
        Assert.Equal(DemoCommunityAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal(DemoGoalsOutcome.Added, account.Goals!.Outcome);
        Assert.Equal("demo goals added", account.Goals.Message);
        Assert.Equal("demo records added", account.Records!.Message);
    }

    private static void AssertAlreadyExists(DemoCommunityAccountResult account)
    {
        Assert.Equal(DemoCommunityAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.Goals);
        Assert.Null(account.Records);
    }

    private static void AssertSameGoals(IReadOnlyList<DemoHistoryGoal> expected, IReadOnlyList<DemoHistoryGoal> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        Assert.All(expected.Zip(actual), pair =>
        {
            var (first, second) = pair;
            Assert.Equal(first.Goal.CatalogHabitName, second.Goal.CatalogHabitName);
            Assert.Equal(first.Goal.AcceptedStates, second.Goal.AcceptedStates);
            Assert.Equal(first.Goal.Target, second.Goal.Target);
            Assert.Equal(first.Goal.StartDate, second.Goal.StartDate);
            Assert.Equal(first.Records.Select(r => (r.Date, r.Value.Answer)), second.Records.Select(r => (r.Date, r.Value.Answer)));
            Assert.Equal(first.Notes, second.Notes);
        });
    }

    private void AssertNothingDone(DemoCommunityLoadingResult result)
    {
        Assert.Empty(result.Accounts);
        Assert.Empty(_demoCommunity.Calls);
        Assert.Empty(_store.Accounts);
        Assert.Equal(0, _store.CreateCount);
    }
}
