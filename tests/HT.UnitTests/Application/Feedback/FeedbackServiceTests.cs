using HT.Application.Accounts;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Feedback;

/// <summary>
/// <see cref="FeedbackService"/> (specs/012 FR-001 to FR-003, US1-AS1 to AS7, SC-005): FR-002's refusal order with no
/// stored item for a refusal, the message's limits after trimming, and what is stored: the topic, the trimmed message,
/// the acting account, the clock's instant and the Open state. Each test owns its world and its clock.
/// </summary>
public sealed class FeedbackServiceTests
{
    private const string Password = "walking42";
    private const string Question = "Could the week start on Sunday?";

    private static readonly DateTimeOffset Now = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeFeedbackStore _feedback;
    private readonly FeedbackService _service;
    private readonly Account _user;

    public FeedbackServiceTests()
    {
        _feedback = new FakeFeedbackStore(_accounts);
        _service = new FeedbackService(_feedback, _accounts, new FakeTimeProvider(Now));
        _user = _accounts.Add("fb-user@example.com", Password);
    }

    private static ActingUser Acting(Account account) => ActingUser.ForAccount(account.Id, account.Role);

    private Task<FeedbackSendResult> SendAsync(ActingUser actingUser, FeedbackTopic? topic, string? message) =>
        _service.SendAsync(actingUser, topic, message, CancellationToken.None);

    private void AssertRefused(FeedbackSendResult result, FeedbackSendOutcome outcome, string message)
    {
        Assert.Equal((outcome, message), (result.Outcome, result.Message));
        Assert.Equal(0, _feedback.AddCalls);
        Assert.Empty(_feedback.Items);
    }

    // FR-002 steps 1 to 6, in order, each with an otherwise valid request where the later checks would pass.

    [Fact]
    public async Task US1_AS4_an_anonymous_visitor_is_not_signed_in() =>
        AssertRefused(await SendAsync(ActingUser.Anonymous, FeedbackTopic.IdeaForTheApp, Question),
            FeedbackSendOutcome.NotSignedIn, "You are not signed in.");

    [Fact]
    public async Task An_acting_user_with_no_stored_account_is_not_signed_in() =>
        AssertRefused(await SendAsync(ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser), FeedbackTopic.IdeaForTheApp, Question),
            FeedbackSendOutcome.NotSignedIn, "You are not signed in.");

    [Fact]
    public async Task US1_AS6_a_deactivated_account_is_refused_before_every_other_check()
    {
        _accounts.Deactivate(_user.Id, Now.AddDays(-1), "Spam display name x7");

        AssertRefused(await SendAsync(Acting(_user), null, "   "), FeedbackSendOutcome.Deactivated, "This account is deactivated.");
    }

    [Fact]
    public async Task US1_AS5_an_administrator_is_refused_before_the_topic_and_message_checks()
    {
        var admin = _accounts.Add("fb-admin@example.com", Password, Role.Administrator);

        AssertRefused(await SendAsync(Acting(admin), null, ""), FeedbackSendOutcome.NotRegisteredUser, "Feedback is for registered users.");
    }

    [Fact]
    public async Task The_stored_role_decides_not_the_claimed_one()
    {
        var admin = _accounts.Add("fb-admin2@example.com", Password, Role.Administrator);

        AssertRefused(await SendAsync(ActingUser.ForAccount(admin.Id, Role.RegisteredUser), FeedbackTopic.Other, Question),
            FeedbackSendOutcome.NotRegisteredUser, "Feedback is for registered users.");
    }

    [Fact]
    public async Task US1_AS2_no_topic_is_refused_before_the_message() =>
        AssertRefused(await SendAsync(Acting(_user), null, ""), FeedbackSendOutcome.TopicMissing, "Choose a topic.");

    [Fact]
    public async Task An_undefined_topic_is_refused_as_no_topic() =>
        AssertRefused(await SendAsync(Acting(_user), (FeedbackTopic)9, Question), FeedbackSendOutcome.TopicMissing, "Choose a topic.");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t \n ")]
    public async Task US1_AS3_an_empty_or_blank_message_is_refused(string? message) =>
        AssertRefused(await SendAsync(Acting(_user), FeedbackTopic.Other, message), FeedbackSendOutcome.MessageMissing, "Enter a message.");

    [Fact]
    public async Task US1_AS7_a_message_of_1001_characters_after_trimming_is_refused() =>
        AssertRefused(await SendAsync(Acting(_user), FeedbackTopic.Other, "  " + new string('a', 1001) + "  "),
            FeedbackSendOutcome.MessageTooLong, "The message can have at most 1000 characters.");

    // Sent.

    [Fact]
    public async Task US1_AS1_the_feedback_is_stored_with_its_topic_message_sender_time_and_the_Open_state()
    {
        var result = await SendAsync(Acting(_user), FeedbackTopic.IdeaForTheApp, Question);

        Assert.Equal((FeedbackSendOutcome.Sent, "Thank you, your feedback was sent."), (result.Outcome, result.Message));
        var added = Assert.Single(_feedback.Added);
        Assert.Equal((_user.Id, FeedbackTopic.IdeaForTheApp, Question, Now), (added.Sender, added.Topic, added.Message, added.SentAt));
        var stored = Assert.Single(_feedback.Items);
        Assert.Equal(FeedbackState.Open, stored.State);
        Assert.Equal("fb-user@example.com", stored.SenderEmail.Value);
        Assert.Null(stored.InternalNote);
    }

    [Fact]
    public async Task A_message_of_1000_characters_after_trimming_is_sent_and_stored_trimmed()
    {
        var text = new string('b', 1000);

        var result = await SendAsync(Acting(_user), FeedbackTopic.SomethingDoesNotWork, "   " + text + "\n ");

        Assert.Equal(FeedbackSendOutcome.Sent, result.Outcome);
        Assert.Equal(text, Assert.Single(_feedback.Added).Message);
    }

    [Fact]
    public async Task Surrounding_spaces_are_stored_trimmed_and_line_breaks_inside_are_kept()
    {
        await SendAsync(Acting(_user), FeedbackTopic.Other, "  First line\nsecond line  ");

        Assert.Equal("First line\nsecond line", Assert.Single(_feedback.Added).Message);
    }

    [Theory]
    [InlineData(FeedbackTopic.SomethingDoesNotWork)]
    [InlineData(FeedbackTopic.IdeaForTheApp)]
    [InlineData(FeedbackTopic.CatalogContent)]
    [InlineData(FeedbackTopic.Other)]
    public async Task Each_topic_is_stored(FeedbackTopic topic)
    {
        var result = await SendAsync(Acting(_user), topic, Question);

        Assert.Equal(FeedbackSendOutcome.Sent, result.Outcome);
        Assert.Equal(topic, Assert.Single(_feedback.Added).Topic);
    }

    [Fact]
    public async Task Each_send_stores_a_new_item_and_the_store_is_called_once_per_send()
    {
        await SendAsync(Acting(_user), FeedbackTopic.Other, "One");
        await SendAsync(Acting(_user), FeedbackTopic.Other, "Two");

        Assert.Equal(2, _feedback.AddCalls);
        Assert.Equal(2, _feedback.Calls);
        Assert.Equal(2, _feedback.Added.Select(a => a.Id).Distinct().Count());
    }
}
