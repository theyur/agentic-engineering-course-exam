using HT.Application.Accounts;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 12 FR-001, FR-003, US3-AS1 to AS3 (the service paths), research R-01 to R-03: demo showcase loading checks the
/// demo password as demo loading does, then creates <c>demo23@example.com</c> once through one store call, with the
/// public display name "John Doe" and the goals of <see cref="DemoShowcase.For"/> for the run date in the default zone,
/// and never reads or changes an existing account. The store is <see cref="FakeDemoShowcaseStore"/>.
/// </summary>
public sealed class DemoShowcaseLoadingTests
{
    private const string Demo23 = "demo23@example.com";
    private const string DemoPassword = "example2026";

    /// <summary>Monday 14 December 2026, 10:00 UTC; with the UTC default, the run date is 14 December.</summary>
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private readonly FakeAccountStore _store = new();
    private readonly FakeDemoShowcaseStore _demoShowcase = new();
    private readonly DemoShowcaseService _service;

    public DemoShowcaseLoadingTests()
    {
        _service = new DemoShowcaseService(_demoShowcase, _store, new FakeTimeProvider(Now), InstallationTimeZone.From(null));
    }

    [Fact]
    public void The_demo_email_is_demo23_at_example_com()
    {
        Assert.Equal(Demo23, DemoShowcaseService.DemoEmail);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("        ")]
    public async Task FR_001_no_demo_password_gives_its_refusal_and_calls_no_store(string? password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.NoPassword, result.Outcome);
        Assert.Equal("no demo password configured", result.Message);
        AssertNothingDone(result);
    }

    [Theory]
    [InlineData("examplepass")]
    [InlineData("short1")]
    [InlineData("abc")]
    public async Task FR_001_a_password_that_fails_the_rule_gives_its_refusal_and_calls_no_store(string password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.PasswordRuleNotMet, result.Outcome);
        Assert.Equal("demo password does not meet the password rule", result.Message);
        AssertNothingDone(result);
    }

    [Fact]
    public async Task US3_AS1_a_new_account_is_one_store_call_with_the_email_password_profile_John_Doe_and_the_goals_of_the_run_date()
    {
        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        AssertCreated(Assert.Single(result.Accounts));
        var call = Assert.Single(_demoShowcase.Calls);
        Assert.Equal(Demo23, call.Email.Value);
        Assert.Equal(DemoShowcaseService.DemoEmail, call.Email.Value);
        Assert.Equal(DemoPassword, call.Password);
        Assert.Null(call.Profile.Name);
        Assert.Equal("UTC", call.Profile.TimeZone.Id);
        Assert.Equal(Now, call.Profile.CreatedAt);
        Assert.Equal("John Doe", call.PublicDisplayName.Value);
        Assert.Equal(DemoShowcase.PublicName, call.PublicDisplayName);
        AssertSameGoals(DemoShowcase.For(new DateOnly(2026, 12, 14)), call.Goals);
        Assert.Equal(0, _store.CreateCount);
    }

    [Fact]
    public async Task FR_003_Created_gives_created_with_demo_goals_added_and_demo_records_added()
    {
        _demoShowcase.Outcome = CreateDemoCommunityAccountOutcome.Created;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var account = Assert.Single(result.Accounts);
        Assert.Equal(Demo23, account.Email);
        AssertCreated(account);
    }

    [Fact]
    public async Task US3_AS2_the_stores_EmailTaken_a_lost_race_gives_already_exists_without_goals_or_records()
    {
        _demoShowcase.Outcome = CreateDemoCommunityAccountOutcome.EmailTaken;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, result.Outcome);
        AssertAlreadyExists(Assert.Single(result.Accounts));
        Assert.Single(_demoShowcase.Calls);
    }

    [Fact]
    public async Task US3_AS3_DisplayNameTaken_gives_public_display_name_already_taken_without_goals_or_records()
    {
        _demoShowcase.Outcome = CreateDemoCommunityAccountOutcome.DisplayNameTaken;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, result.Outcome);
        var account = Assert.Single(result.Accounts);
        Assert.Equal(Demo23, account.Email);
        Assert.Equal(DemoShowcaseAccountOutcome.DisplayNameTaken, account.Outcome);
        Assert.Equal("public display name already taken", account.Message);
        Assert.Null(account.Goals);
        Assert.Null(account.Records);
    }

    [Fact]
    public async Task An_unknown_store_outcome_is_a_programming_error()
    {
        _demoShowcase.Outcome = (CreateDemoCommunityAccountOutcome)99;

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.LoadAsync(DemoPassword, CancellationToken.None));
    }

    [Theory]
    [InlineData("demo23@example.com", Role.RegisteredUser)]
    [InlineData("DEMO23@Example.com", Role.RegisteredUser)]
    [InlineData("demo23@example.com", Role.Administrator)]
    [InlineData("Demo23@EXAMPLE.COM", Role.Administrator)]
    public async Task US3_AS2_an_existing_account_gives_already_exists_is_not_read_and_calls_no_store(string email, Role role)
    {
        var owner = _store.Add(email, "owner2026", role, name: "A person", createdAt: Now.AddDays(-3));

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoShowcaseLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        AssertAlreadyExists(Assert.Single(result.Accounts));
        Assert.Empty(_demoShowcase.Calls);
        Assert.Equal(0, _store.CreateCount);
        Assert.Equal(0, _store.PasswordCheckCount);
        Assert.Equal(0, _store.NameWriteCount);
        Assert.Equal("owner2026", _store.PasswordOf(owner.Id));
        Assert.Equal(owner, _store.Find(Demo23));
    }

    [Fact]
    public async Task The_run_date_is_the_default_zones_date_at_the_supplied_time()
    {
        // 22:30 UTC on Sunday 13 December 2026 is 00:30 on Monday 14 December in Kyiv (UTC+2), so the run date is the
        // Monday: the goals start on R − 104, Tuesday 1 September, while the UTC date would give Monday 31 August.
        var now = new DateTimeOffset(2026, 12, 13, 22, 30, 0, TimeSpan.Zero);
        var service = new DemoShowcaseService(_demoShowcase, _store, new FakeTimeProvider(now), InstallationTimeZone.From("Europe/Kyiv"));

        await service.LoadAsync(DemoPassword, CancellationToken.None);

        var call = Assert.Single(_demoShowcase.Calls);
        AssertSameGoals(DemoShowcase.For(new DateOnly(2026, 12, 14)), call.Goals);
        Assert.Equal(new DateOnly(2026, 9, 1), call.Goals[0].History.Goal.StartDate);
        Assert.Equal("Europe/Kyiv", call.Profile.TimeZone.Id);
        Assert.Equal(now, call.Profile.CreatedAt);
    }

    [Fact]
    public async Task FR_003_no_result_text_contains_a_goal_habit_note_reason_unit_amount_band_or_public_display_name()
    {
        string[] values =
        [
            DemoShowcase.DentistReason, DemoShowcase.WorkTripReason, DemoShowcase.VacationReason, DemoShowcase.BackPainNote,
            DemoShowcase.TiredNote, DemoShowcase.ForgotNote, DemoShowcase.BonusMonthNote, DemoShowcase.CarRepairNote,
            DemoShowcase.VacationNote, DemoShowcase.BirthdayNote, DemoShowcase.DryWeekNote, DemoShowcase.NoTvNote,
            DemoShowcase.FootballNote, DemoShowcase.MovieMarathonNote, .. DemoShowcase.GoalNames,
            "Yoga", "Language practice", "Saving money", "Alcohol", "Watching TV", DemoShowcase.PublicName.Value,
            "John", "dollars", "drinks", "min", "90%",
        ];

        var texts = new List<string?>();
        foreach (var outcome in Enum.GetValues<CreateDemoCommunityAccountOutcome>())
        {
            _demoShowcase.Outcome = outcome;
            foreach (var password in new[] { DemoPassword, null, "examplepass" })
            {
                var result = await _service.LoadAsync(password, CancellationToken.None);
                texts.Add(result.Message);
                foreach (var account in result.Accounts)
                {
                    texts.AddRange([account.Message, account.Goals?.Message, account.Records?.Message]);
                    Assert.Equal(Demo23, account.Email);
                }
            }
        }

        Assert.Contains("public display name already taken", texts);
        Assert.Contains("demo records added", texts);
        Assert.All(texts.OfType<string>(), text => Assert.DoesNotContain(values, value => text.Contains(value, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void The_service_refuses_a_null_dependency()
    {
        var clock = new FakeTimeProvider(Now);
        var zone = InstallationTimeZone.From(null);

        Assert.Throws<ArgumentNullException>(() => new DemoShowcaseService(null!, _store, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoShowcaseService(_demoShowcase, null!, clock, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoShowcaseService(_demoShowcase, _store, null!, zone));
        Assert.Throws<ArgumentNullException>(() => new DemoShowcaseService(_demoShowcase, _store, clock, null!));
    }

    private static void AssertCreated(DemoShowcaseAccountResult account)
    {
        Assert.Equal(DemoShowcaseAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
        Assert.Equal(DemoGoalsOutcome.Added, account.Goals!.Outcome);
        Assert.Equal("demo goals added", account.Goals.Message);
        Assert.Equal("demo records added", account.Records!.Message);
    }

    private static void AssertAlreadyExists(DemoShowcaseAccountResult account)
    {
        Assert.Equal(Demo23, account.Email);
        Assert.Equal(DemoShowcaseAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
        Assert.Null(account.Goals);
        Assert.Null(account.Records);
    }

    private static void AssertSameGoals(IReadOnlyList<DemoPauseGoal> expected, IReadOnlyList<DemoPauseGoal> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        Assert.All(expected.Zip(actual), pair =>
        {
            var (first, second) = pair;
            Assert.Equal(first.History.Goal.CatalogHabitName, second.History.Goal.CatalogHabitName);
            Assert.Equal(first.History.Goal.AcceptedStates, second.History.Goal.AcceptedStates);
            Assert.Equal(first.History.Goal.Target, second.History.Goal.Target);
            Assert.Equal(first.History.Goal.StartDate, second.History.Goal.StartDate);
            Assert.Equal(first.History.Records, second.History.Records);
            Assert.Equal(first.History.Notes, second.History.Notes);
            Assert.Equal(first.Excusals, second.Excusals);
            Assert.Equal(first.Pauses, second.Pauses);
        });
    }

    private void AssertNothingDone(DemoShowcaseLoadingResult result)
    {
        Assert.Empty(result.Accounts);
        Assert.Empty(_demoShowcase.Calls);
        Assert.Empty(_store.Accounts);
        Assert.Equal(0, _store.CreateCount);
    }
}
