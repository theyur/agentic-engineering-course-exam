using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 11 US5, FR-050, research R-12: demo administration loading checks the demo password as demo loading does, then,
/// for each of <c>demo19@example.com</c> to <c>demo22@example.com</c> in order, creates the account with no name, the zone
/// <c>Europe/Kyiv</c>, its creation time 10 days before the run, its deactivation and its feedback items dated whole days
/// before the run, or reports "already exists"; it never reads or changes an existing account.
/// </summary>
public sealed class DemoAdministrationServiceTests
{
    private const string DemoPassword = "example2026";

    /// <summary>FR-050's run time T (Conventions): Saturday 5 December 2026, 08:00 UTC.</summary>
    private static readonly DateTimeOffset Now = new(2026, 12, 5, 8, 0, 0, TimeSpan.Zero);

    private static readonly string[] Emails = ["demo19@example.com", "demo20@example.com", "demo21@example.com", "demo22@example.com"];

    private readonly FakeAccountStore _store = new();
    private readonly FakeDemoAdministrationStore _demoAdministration;
    private readonly DemoAdministrationService _service;

    public DemoAdministrationServiceTests()
    {
        _demoAdministration = new FakeDemoAdministrationStore(_store);
        _service = new DemoAdministrationService(_demoAdministration, _store, new FakeTimeProvider(Now));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task No_demo_password_gives_its_refusal_and_creates_nothing(string? password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoAdministrationLoadingOutcome.NoPassword, result.Outcome);
        Assert.Equal("no demo password configured", result.Message);
        AssertNothingDone(result);
    }

    [Theory]
    [InlineData("examplepass")]
    [InlineData("short1")]
    public async Task A_password_that_fails_the_rule_gives_its_refusal_and_creates_nothing(string password)
    {
        var result = await _service.LoadAsync(password, CancellationToken.None);

        Assert.Equal(DemoAdministrationLoadingOutcome.PasswordRuleNotMet, result.Outcome);
        Assert.Equal("demo password does not meet the password rule", result.Message);
        AssertNothingDone(result);
    }

    [Fact]
    public async Task US5_AS1_a_valid_password_creates_demo19_to_demo22_in_order_as_registered_users()
    {
        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoAdministrationLoadingOutcome.Loaded, result.Outcome);
        Assert.Null(result.Message);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertCreated);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoAdministration.Calls);
        Assert.All(Emails, email =>
        {
            var stored = _store.Find(email);
            Assert.NotNull(stored);
            Assert.Equal(Role.RegisteredUser, stored.Role);
            Assert.Equal(DemoPassword, _store.PasswordOf(stored.Id));
            Assert.Null(stored.Name);
            Assert.Equal("Europe/Kyiv", stored.StoredTimeZone);
            Assert.Equal(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero), stored.CreatedAt);
        });
    }

    [Fact]
    public async Task FR_050_the_port_receives_exactly_the_specs_values_with_the_instants_of_Conventions()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var demo19 = Passed("demo19@example.com");
        var demo20 = Passed("demo20@example.com");
        var demo21 = Passed("demo21@example.com");
        var demo22 = Passed("demo22@example.com");
        Assert.All([demo19, demo20, demo21, demo22], created =>
        {
            Assert.Null(created.Profile.Name);
            Assert.Equal("Europe/Kyiv", created.Profile.TimeZone.Id);
            Assert.Equal(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero), created.Profile.CreatedAt);
        });

        Assert.NotNull(demo19.Deactivation);
        Assert.Equal(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero), demo19.Deactivation.At);
        Assert.Equal("Demo: misuse of the community display name.", demo19.Deactivation.Reason.Value);
        Assert.Empty(demo19.Feedback);

        Assert.All([demo20, demo21, demo22], created => Assert.Null(created.Deactivation));
        Assert.Equal(
            [
                (FeedbackTopic.SomethingDoesNotWork, "The Record button on Today does nothing on my phone.", new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero), false, (string?)null),
                (FeedbackTopic.Other, "Thanks, a calm and clear app.", new DateTimeOffset(2026, 11, 27, 8, 0, 0, TimeSpan.Zero), true, "No action needed."),
            ],
            Fields(demo20.Feedback));
        Assert.Equal(
            [(FeedbackTopic.IdeaForTheApp, "Could the week start on Sunday for me?", new DateTimeOffset(2026, 12, 3, 8, 0, 0, TimeSpan.Zero), false, (string?)null)],
            Fields(demo21.Feedback));
        Assert.Equal(
            [(FeedbackTopic.CatalogContent, "Please add Stretching to the catalog.", new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero), false, (string?)null)],
            Fields(demo22.Feedback));
    }

    [Fact]
    public async Task The_times_follow_the_supplied_instant_not_a_date()
    {
        var other = new DateTimeOffset(2027, 3, 1, 23, 30, 0, TimeSpan.Zero);
        var store = new FakeAccountStore();
        var demoAdministration = new FakeDemoAdministrationStore(store);
        var service = new DemoAdministrationService(demoAdministration, store, new FakeTimeProvider(other));

        await service.LoadAsync(DemoPassword, CancellationToken.None);

        var demo19 = demoAdministration.Of(store.Find("demo19@example.com")!.Id)!;
        var demo20 = demoAdministration.Of(store.Find("demo20@example.com")!.Id)!;
        Assert.Equal(new DateTimeOffset(2027, 2, 19, 23, 30, 0, TimeSpan.Zero), demo19.Profile.CreatedAt);
        Assert.Equal(new DateTimeOffset(2027, 2, 28, 23, 30, 0, TimeSpan.Zero), demo19.Deactivation!.At);
        Assert.Equal(
            [new DateTimeOffset(2027, 2, 28, 23, 30, 0, TimeSpan.Zero), new DateTimeOffset(2027, 2, 21, 23, 30, 0, TimeSpan.Zero)],
            demo20.Feedback.Select(f => f.SentAt));
    }

    [Theory]
    [InlineData("demo19@example.com", Role.RegisteredUser)]
    [InlineData("DEMO20@Example.com", Role.RegisteredUser)]
    [InlineData("demo21@example.com", Role.Administrator)]
    public async Task An_existing_account_gives_already_exists_is_not_read_or_changed_and_the_others_are_created(string email, Role role)
    {
        var owner = _store.Add(email, "owner2026", role, name: "A person", createdAt: Now.AddDays(-3));
        var index = Array.FindIndex(Emails, e => string.Equals(e, email, StringComparison.OrdinalIgnoreCase));

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(DemoAdministrationLoadingOutcome.Loaded, result.Outcome);
        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        AssertAlreadyExists(result.Accounts[index]);
        Assert.All(result.Accounts.Where((_, i) => i != index), AssertCreated);
        Assert.DoesNotContain($"account {Emails[index]}", _demoAdministration.Calls);
        Assert.Equal(3, _store.CreateCount);
        Assert.Equal(0, _store.PasswordCheckCount);
        Assert.Equal("owner2026", _store.PasswordOf(owner.Id));
        Assert.Equal(owner, _store.Find(Emails[index]));
        Assert.Null(_demoAdministration.Of(owner.Id));
    }

    [Fact]
    public async Task US5_AS2_a_second_run_gives_already_exists_for_each_email_and_passes_nothing_more()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);
        var before = _store.Accounts;

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        Assert.Equal(Emails, result.Accounts.Select(a => a.Email));
        Assert.All(result.Accounts, AssertAlreadyExists);
        Assert.Equal(Emails.Select(e => $"account {e}"), _demoAdministration.Calls);
        Assert.Equal(before, _store.Accounts);
    }

    [Fact]
    public async Task The_stores_AlreadyExists_a_lost_race_is_passed_through_as_already_exists()
    {
        _demoAdministration.AlreadyExistsEmails.Add("demo22@example.com");

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[3]);
        Assert.All(result.Accounts.Take(3), AssertCreated);
        Assert.Null(_store.Find("demo22@example.com"));
    }

    [Fact]
    public async Task A_lost_race_in_the_account_store_is_reported_as_already_exists()
    {
        _store.TakeEmailOnNextCreate();

        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        AssertAlreadyExists(result.Accounts[0]);
        Assert.All(result.Accounts.Skip(1), AssertCreated);
    }

    [Fact]
    public async Task US5_AS5_demo19_is_stored_deactivated_and_the_others_active()
    {
        await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var demo19 = _store.Find("demo19@example.com");
        Assert.NotNull(demo19?.Deactivation);
        Assert.Equal(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero), demo19.Deactivation.At);
        Assert.All(Emails.Skip(1), email => Assert.Null(_store.Find(email)!.Deactivation));
    }

    [Fact]
    public async Task HP_010_no_result_text_names_a_message_note_or_reason()
    {
        var result = await _service.LoadAsync(DemoPassword, CancellationToken.None);

        var texts = result.Accounts.Select(a => a.Message).ToList();
        Assert.All(texts, text => Assert.Equal("created", text));
        string[] secrets =
        [
            DemoAdministration.DeactivationReasonText,
            DemoAdministration.ResolvedNote,
            .. DemoAdministration.Accounts.SelectMany(a => a.Feedback).Select(f => f.Message),
        ];
        Assert.All(texts, text => Assert.All(secrets, secret => Assert.DoesNotContain(secret, text, StringComparison.Ordinal)));
    }

    [Fact]
    public void FR_050_DemoAdministrations_texts_equal_the_specs()
    {
        Assert.Equal(Emails, DemoAdministration.Emails);
        Assert.Equal(Emails, DemoAdministration.Accounts.Select(a => a.Email));
        Assert.Equal("demo19@example.com", DemoAdministration.DeactivatedEmail);
        Assert.Equal("Europe/Kyiv", DemoAdministration.TimeZoneId);
        Assert.Equal(10, DemoAdministration.RegisteredDaysBefore);
        Assert.Equal("Demo: misuse of the community display name.", DemoAdministration.DeactivationReasonText);
        Assert.Equal("No action needed.", DemoAdministration.ResolvedNote);
        Assert.Equal((1, "Demo: misuse of the community display name."), DemoAdministration.Accounts[0].Deactivation);
        Assert.All(DemoAdministration.Accounts.Skip(1), a => Assert.Null(a.Deactivation));
        Assert.Equal(
            [
                ("demo20@example.com", FeedbackTopic.SomethingDoesNotWork, "The Record button on Today does nothing on my phone.", 1, false, (string?)null),
                ("demo20@example.com", FeedbackTopic.Other, "Thanks, a calm and clear app.", 8, true, "No action needed."),
                ("demo21@example.com", FeedbackTopic.IdeaForTheApp, "Could the week start on Sunday for me?", 2, false, (string?)null),
                ("demo22@example.com", FeedbackTopic.CatalogContent, "Please add Stretching to the catalog.", 3, false, (string?)null),
            ],
            DemoAdministration.Accounts.SelectMany(a => a.Feedback.Select(f => (a.Email, f.Topic, f.Message, f.SentDaysBefore, f.Resolved, f.InternalNote))));
    }

    [Fact]
    public void The_service_refuses_a_null_dependency()
    {
        var clock = new FakeTimeProvider(Now);

        Assert.Throws<ArgumentNullException>("store", () => new DemoAdministrationService(null!, _store, clock));
        Assert.Throws<ArgumentNullException>("accounts", () => new DemoAdministrationService(_demoAdministration, null!, clock));
        Assert.Throws<ArgumentNullException>("clock", () => new DemoAdministrationService(_demoAdministration, _store, null!));
    }

    [Fact]
    public void The_port_records_check_their_values()
    {
        Assert.True(DeactivationReason.TryCreate("A reason", out var reason, out _));
        Assert.True(FeedbackMessage.TryCreate("A message", out var message, out _));

        Assert.Throws<ArgumentException>("Reason", () => new DemoDeactivation(Now, default));
        Assert.Throws<ArgumentOutOfRangeException>("Topic", () => new DemoFeedback((FeedbackTopic)99, message, Now, false, null));
        Assert.Throws<ArgumentException>("Message", () => new DemoFeedback(FeedbackTopic.Other, default, Now, false, null));
        Assert.Equal(reason, new DemoDeactivation(Now, reason).Reason);
        Assert.Throws<ArgumentException>("Email", () => new DemoAdministrationAccount(" ", null, []));
        Assert.Throws<ArgumentNullException>("Feedback", () => new DemoAdministrationAccount("a@example.com", null, null!));
    }

    private FakeDemoAdministrationStore.Created Passed(string email)
    {
        var stored = _store.Find(email);
        Assert.NotNull(stored);
        var created = _demoAdministration.Of(stored.Id);
        Assert.NotNull(created);
        return created;
    }

    private static List<(FeedbackTopic Topic, string Message, DateTimeOffset SentAt, bool Resolved, string? Note)> Fields(IReadOnlyList<DemoFeedback> feedback) =>
        [.. feedback.Select(f => (f.Topic, f.Message.Value, f.SentAt, f.Resolved, f.Note?.Value))];

    private static void AssertCreated(DemoAdministrationAccountResult account)
    {
        Assert.Equal(DemoAdministrationAccountOutcome.Created, account.Outcome);
        Assert.Equal("created", account.Message);
    }

    private static void AssertAlreadyExists(DemoAdministrationAccountResult account)
    {
        Assert.Equal(DemoAdministrationAccountOutcome.AlreadyExists, account.Outcome);
        Assert.Equal("already exists", account.Message);
    }

    private void AssertNothingDone(DemoAdministrationLoadingResult result)
    {
        Assert.Empty(result.Accounts);
        Assert.Empty(_demoAdministration.Calls);
        Assert.Empty(_store.Accounts);
        Assert.Equal(0, _store.CreateCount);
    }
}
