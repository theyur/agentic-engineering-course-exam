using HT.Application.Accounts;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.UnitTests.Fakes;

namespace HT.UnitTests.Application.Feedback;

/// <summary>
/// <see cref="FeedbackReviewService"/> (specs/012 FR-010 to FR-015, US2-AS1 to AS8, SC-005; research R-07, R-08): FR-015's
/// refusal order with no feedback store call before its check passes, the list's order, filters and search, the dates in
/// the acting administrator's zone, resolve and reopen with lost races, and the internal note's limits. Each test owns its
/// world; the service reads no clock.
/// </summary>
public sealed class FeedbackReviewServiceTests
{
    private const string Password = "walking42";
    private const string Reason = "Spam display name x7";

    private static readonly DateTimeOffset At10 = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset At11 = new(2026, 12, 4, 11, 0, 0, TimeSpan.Zero);

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeFeedbackStore _feedback;
    private readonly FeedbackReviewService _service;
    private readonly Account _admin;

    public FeedbackReviewServiceTests()
    {
        _feedback = new FakeFeedbackStore(_accounts);
        _service = new FeedbackReviewService(_feedback, _accounts, InstallationTimeZone.From("Europe/Kyiv"));
        _admin = _accounts.Add("adm-main@example.com", Password, Role.Administrator, timeZone: "Pacific/Auckland");
    }

    public enum Member
    {
        List,
        Get,
        Resolve,
        Reopen,
        SaveNote,
        CountOpen,
    }

    public static TheoryData<Member> Members =>
        new(Member.List, Member.Get, Member.Resolve, Member.Reopen, Member.SaveNote, Member.CountOpen);

    public static TheoryData<Member> MembersWithAnIdentifier => new(Member.Get, Member.Resolve, Member.Reopen, Member.SaveNote);

    // FR-015 steps 1 to 3, each before any feedback store call.

    [Theory]
    [MemberData(nameof(Members))]
    public async Task US2_AS6_an_anonymous_visitor_is_not_signed_in(Member member)
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var (outcome, message) = await CallAsync(member, ActingUser.Anonymous, id);

        Assert.Equal("NotSignedIn", outcome);
        Assert.Equal("You are not signed in.", message);
        Assert.Equal(0, _feedback.Calls);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task An_acting_user_with_no_stored_account_is_not_signed_in(Member member)
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var (outcome, message) = await CallAsync(member, ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator), id);

        Assert.Equal("NotSignedIn", outcome);
        Assert.Equal("You are not signed in.", message);
        Assert.Equal(0, _feedback.Calls);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task A_deactivated_acting_administrator_is_refused_before_the_role_check(Member member)
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);
        _accounts.Deactivate(_admin.Id, At10, Reason);

        var (outcome, message) = await CallAsync(member, Acting(_admin), id);

        Assert.Equal("Deactivated", outcome);
        Assert.Equal("This account is deactivated.", message);
        Assert.Equal(0, _feedback.Calls);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task US2_AS6_a_registered_user_cannot_review_feedback(Member member)
    {
        var user = _accounts.Add("fb-user@example.com", Password);
        var id = _feedback.Seed("fb-user@example.com", FeedbackTopic.Other, "Hello", At10);

        var (outcome, message) = await CallAsync(member, Acting(user), id);

        Assert.Equal("NotAdministrator", outcome);
        Assert.Equal("Only administrators can review feedback.", message);
        Assert.Equal(0, _feedback.Calls);
        Assert.Equal(FeedbackState.Open, Assert.Single(_feedback.Items).State);
        Assert.Null(Assert.Single(_feedback.Items).InternalNote);
    }

    [Fact]
    public async Task The_stored_role_counts_not_the_role_the_acting_user_claims()
    {
        var user = _accounts.Add("fb-claims@example.com", Password);

        var result = await _service.ListAsync(ActingUser.ForAccount(user.Id, Role.Administrator), FeedbackFilter.All, null, CancellationToken.None);

        Assert.Equal(FeedbackListOutcome.NotAdministrator, result.Outcome);
        Assert.Empty(result.Items);
        Assert.Equal(0, _feedback.Calls);
    }

    // FR-015 step 4: the members with an identifier read the item first; the list and the count have no step 4.

    [Theory]
    [MemberData(nameof(MembersWithAnIdentifier))]
    public async Task US2_AS7_an_unknown_identifier_does_not_exist(Member member)
    {
        var (outcome, message) = await CallAsync(member, Acting(_admin), new FeedbackId(Guid.NewGuid()));

        Assert.Equal("NotFound", outcome);
        Assert.Equal("This feedback does not exist.", message);
        Assert.Equal(1, _feedback.FindCalls);
        Assert.Equal(0, _feedback.ResolveCalls + _feedback.ReopenCalls + _feedback.SaveNoteCalls);
    }

    [Fact]
    public async Task The_list_and_the_Open_count_read_no_item_by_identifier()
    {
        _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var listed = await ListAsync(FeedbackFilter.Open);
        var counted = await _service.CountOpenAsync(Acting(_admin), CancellationToken.None);

        Assert.Equal(FeedbackListOutcome.Found, listed.Outcome);
        Assert.Null(listed.Message);
        Assert.Equal(FeedbackCountOutcome.Found, counted.Outcome);
        Assert.Null(counted.Message);
        Assert.Equal(1, counted.Count);
        Assert.Equal(0, _feedback.FindCalls);
        Assert.Equal(1, _feedback.ListCalls);
        Assert.Equal(1, _feedback.CountOpenCalls);
    }

    // The list: order, filters, search.

    [Fact]
    public async Task US2_AS1_the_11_00_item_comes_before_the_10_00_item()
    {
        var early = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "At ten", At10);
        var late = _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "At eleven", At11);

        var result = await ListAsync(FeedbackFilter.Open);

        Assert.Equal([late, early], Ids(result));
    }

    [Fact]
    public async Task Items_sent_at_the_same_time_are_in_the_store_order_by_identifier_descending()
    {
        var low = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Low", At10, id: new FeedbackId(new Guid("00000000-0000-0000-0000-000000000001")));
        var high = _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "High", At10, id: new FeedbackId(new Guid("00000000-0000-0000-0000-000000000002")));

        var result = await ListAsync(FeedbackFilter.All);

        Assert.Equal([high, low], Ids(result));
    }

    [Fact]
    public async Task The_filters_give_the_Open_the_Resolved_and_every_item()
    {
        var open = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Open one", At11);
        var resolved = _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "Resolved one", At10, FeedbackState.Resolved);

        Assert.Equal([open], Ids(await ListAsync(FeedbackFilter.Open)));
        Assert.Equal([resolved], Ids(await ListAsync(FeedbackFilter.Resolved)));
        Assert.Equal([open, resolved], Ids(await ListAsync(FeedbackFilter.All)));
    }

    [Fact]
    public async Task US2_AS5_a_search_matches_the_message_and_the_sender_email_ignoring_case()
    {
        var byMessage = _feedback.Seed("fb-a@example.com", FeedbackTopic.SomethingDoesNotWork, "The chart on my phone-k1 is cut off", At11);
        var byEmail = _feedback.Seed("phone-k1.user@example.com", FeedbackTopic.Other, "Please add a dark mode", At10);
        _feedback.Seed("fb-c@example.com", FeedbackTopic.IdeaForTheApp, "Weekly summary please", At10.AddMinutes(-5));

        var open = await ListAsync(FeedbackFilter.Open, "PHONE-K1");
        var resolved = await ListAsync(FeedbackFilter.Resolved, "phone-k1");

        Assert.Equal([byMessage, byEmail], Ids(open));
        Assert.Empty(resolved.Items);
    }

    [Fact]
    public async Task A_search_matches_the_topic_text()
    {
        var byTopic = _feedback.Seed("fb-a@example.com", FeedbackTopic.CatalogContent, "Yoga needs a better description", At11);
        _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "Something about content in general", At10);

        var result = await ListAsync(FeedbackFilter.All, "catalog content");

        Assert.Equal([byTopic], Ids(result));
    }

    [Fact]
    public async Task A_search_is_trimmed()
    {
        var match = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "My phone-k1 crashes", At11);
        _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "Nothing to see", At10);

        var result = await ListAsync(FeedbackFilter.Open, "  phone-k1  ");

        Assert.Equal([match], Ids(result));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task An_empty_or_spaces_only_search_is_ignored(string? search)
    {
        var first = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "One", At11);
        var second = _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "Two", At10);

        var result = await ListAsync(FeedbackFilter.Open, search);

        Assert.Equal([first, second], Ids(result));
    }

    [Fact]
    public async Task An_item_has_its_values_and_its_date_and_time_in_the_administrators_zone()
    {
        // Pacific/Auckland is UTC+13 in December: 11:00Z is 00:00 on 5 December.
        var id = _feedback.Seed("anna.k@example.com", FeedbackTopic.SomethingDoesNotWork, "The chart is cut off", At11);

        var item = Assert.Single((await ListAsync(FeedbackFilter.Open)).Items);

        Assert.Equal(id, item.Id);
        Assert.Equal(new DateOnly(2026, 12, 5), item.SentOn);
        Assert.Equal(new TimeOnly(0, 0), item.SentAtTime);
        Assert.Equal(At11, item.SentAt);
        Assert.Equal(FeedbackTopic.SomethingDoesNotWork, item.Topic);
        Assert.Equal("Something does not work", item.TopicText);
        Assert.Equal("anna.k@example.com", item.SenderEmail);
        Assert.Equal("The chart is cut off", item.Message);
        Assert.Equal(FeedbackState.Open, item.State);
        Assert.Equal("Open", item.StateText);
    }

    [Fact]
    public async Task An_administrator_without_a_stored_zone_has_the_installations_default()
    {
        // Europe/Kyiv is UTC+2 in December: 10:00Z is 12:00 on 4 December.
        var other = _accounts.Add("adm-nozone@example.com", Password, Role.Administrator);
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var listed = Assert.Single((await _service.ListAsync(Acting(other), FeedbackFilter.Open, null, CancellationToken.None)).Items);
        var read = (await _service.GetAsync(Acting(other), id, CancellationToken.None)).Feedback!;

        Assert.Equal(new DateOnly(2026, 12, 4), listed.SentOn);
        Assert.Equal(new TimeOnly(12, 0), listed.SentAtTime);
        Assert.Equal(new DateOnly(2026, 12, 4), read.SentOn);
        Assert.Equal(new TimeOnly(12, 0), read.SentAtTime);
    }

    [Fact]
    public async Task Reading_an_item_gives_its_details_with_the_internal_note()
    {
        var id = _feedback.Seed("anna.k@example.com", FeedbackTopic.Other, "Hello", At10, FeedbackState.Resolved, "No action needed.");

        var result = await _service.GetAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackReadOutcome.Found, result.Outcome);
        Assert.Null(result.Message);
        var details = result.Feedback!;
        Assert.Equal(id, details.Id);
        Assert.Equal(new DateOnly(2026, 12, 4), details.SentOn);
        Assert.Equal(new TimeOnly(23, 0), details.SentAtTime);
        Assert.Equal("Other", details.TopicText);
        Assert.Equal("anna.k@example.com", details.SenderEmail);
        Assert.Equal("Hello", details.Message);
        Assert.Equal(FeedbackState.Resolved, details.State);
        Assert.Equal("Resolved", details.StateText);
        Assert.Equal("No action needed.", details.InternalNote);
    }

    // Resolve and reopen (FR-012).

    [Fact]
    public async Task US2_AS2_resolving_an_open_item_moves_it_to_Resolved()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var result = await _service.ResolveAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.Resolved, result.Outcome);
        Assert.Equal("Feedback resolved.", result.Message);
        Assert.Empty((await ListAsync(FeedbackFilter.Open)).Items);
        Assert.Equal([id], Ids(await ListAsync(FeedbackFilter.Resolved)));
        Assert.Equal([id], Ids(await ListAsync(FeedbackFilter.All)));
        Assert.Equal("Resolved", Assert.Single((await ListAsync(FeedbackFilter.All)).Items).StateText);
    }

    [Fact]
    public async Task US2_AS3_reopening_a_resolved_item_moves_it_back_to_Open()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10, FeedbackState.Resolved);

        var result = await _service.ReopenAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.Reopened, result.Outcome);
        Assert.Equal("Feedback reopened.", result.Message);
        Assert.Equal([id], Ids(await ListAsync(FeedbackFilter.Open)));
    }

    [Fact]
    public async Task US2_AS8_resolving_a_resolved_item_changes_nothing()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10, FeedbackState.Resolved);

        var result = await _service.ResolveAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.AlreadyResolved, result.Outcome);
        Assert.Equal("This feedback is already resolved.", result.Message);
        Assert.Equal(0, _feedback.ResolveCalls);
        Assert.Equal(FeedbackState.Resolved, Assert.Single(_feedback.Items).State);
    }

    [Fact]
    public async Task US2_AS8_reopening_an_open_item_changes_nothing()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var result = await _service.ReopenAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.AlreadyOpen, result.Outcome);
        Assert.Equal("This feedback is already open.", result.Message);
        Assert.Equal(0, _feedback.ReopenCalls);
        Assert.Equal(FeedbackState.Open, Assert.Single(_feedback.Items).State);
    }

    [Fact]
    public async Task A_refused_reopen_changes_nothing()
    {
        // plan "Risks": acceptance.md AC-025 row 05 cannot show it, so the fake does.
        var user = _accounts.Add("fb-user@example.com", Password);
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10, FeedbackState.Resolved, "Kept note");

        var result = await _service.ReopenAsync(Acting(user), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.NotAdministrator, result.Outcome);
        var item = Assert.Single(_feedback.Items);
        Assert.Equal(FeedbackState.Resolved, item.State);
        Assert.Equal("Kept note", item.InternalNote);
        Assert.Equal(0, _feedback.ReopenCalls);
    }

    [Fact]
    public async Task A_lost_race_on_resolve_gives_already_resolved()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);
        _feedback.BeforeNextWrite = () => _feedback.SetState(id, FeedbackState.Resolved);

        var result = await _service.ResolveAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.AlreadyResolved, result.Outcome);
        Assert.Equal("This feedback is already resolved.", result.Message);
        Assert.Equal(1, _feedback.ResolveCalls);
    }

    [Fact]
    public async Task A_lost_race_on_reopen_gives_already_open()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10, FeedbackState.Resolved);
        _feedback.BeforeNextWrite = () => _feedback.SetState(id, FeedbackState.Open);

        var result = await _service.ReopenAsync(Acting(_admin), id, CancellationToken.None);

        Assert.Equal(FeedbackStateOutcome.AlreadyOpen, result.Outcome);
        Assert.Equal("This feedback is already open.", result.Message);
    }

    [Theory]
    [InlineData(Member.Resolve)]
    [InlineData(Member.Reopen)]
    public async Task An_item_gone_between_the_read_and_the_change_does_not_exist(Member member)
    {
        var id = _feedback.Seed(
            "fb-a@example.com", FeedbackTopic.Other, "Hello", At10, member == Member.Resolve ? FeedbackState.Open : FeedbackState.Resolved);
        _feedback.BeforeNextWrite = () => _feedback.Remove(id);

        var (outcome, message) = await CallAsync(member, Acting(_admin), id);

        Assert.Equal("NotFound", outcome);
        Assert.Equal("This feedback does not exist.", message);
    }

    // The internal note (FR-013).

    [Fact]
    public async Task US2_AS4_a_saved_note_is_read_back_and_an_empty_note_removes_it()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var saved = await _service.SaveNoteAsync(Acting(_admin), id, "  Asked on the forum, Android only ", CancellationToken.None);
        var afterSave = (await _service.GetAsync(Acting(_admin), id, CancellationToken.None)).Feedback!;
        var removed = await _service.SaveNoteAsync(Acting(_admin), id, "   ", CancellationToken.None);
        var afterRemove = (await _service.GetAsync(Acting(_admin), id, CancellationToken.None)).Feedback!;

        Assert.Equal(FeedbackNoteOutcome.Saved, saved.Outcome);
        Assert.Equal("Note saved.", saved.Message);
        Assert.Equal("Asked on the forum, Android only", afterSave.InternalNote);
        Assert.Equal(FeedbackNoteOutcome.Saved, removed.Outcome);
        Assert.Null(afterRemove.InternalNote);
    }

    [Fact]
    public async Task US2_AS4_a_note_of_500_characters_after_trimming_is_saved()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);

        var result = await _service.SaveNoteAsync(Acting(_admin), id, "  " + new string('n', 500) + "  ", CancellationToken.None);

        Assert.Equal(FeedbackNoteOutcome.Saved, result.Outcome);
        Assert.Equal(new string('n', 500), Assert.Single(_feedback.Items).InternalNote);
    }

    [Fact]
    public async Task US2_AS4_a_note_of_501_characters_after_trimming_is_refused()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10, internalNote: "Earlier note");

        var result = await _service.SaveNoteAsync(Acting(_admin), id, " " + new string('n', 501) + " ", CancellationToken.None);

        Assert.Equal(FeedbackNoteOutcome.NoteTooLong, result.Outcome);
        Assert.Equal("The note can have at most 500 characters.", result.Message);
        Assert.Equal(0, _feedback.SaveNoteCalls);
        Assert.Equal("Earlier note", Assert.Single(_feedback.Items).InternalNote);
    }

    [Fact]
    public async Task An_unknown_item_with_a_501_character_note_does_not_exist()
    {
        // acceptance.md AC-026 row 05: the unknown item wins over the long note.
        var result = await _service.SaveNoteAsync(Acting(_admin), new FeedbackId(Guid.NewGuid()), new string('n', 501), CancellationToken.None);

        Assert.Equal(FeedbackNoteOutcome.NotFound, result.Outcome);
        Assert.Equal("This feedback does not exist.", result.Message);
        Assert.Equal(0, _feedback.SaveNoteCalls);
    }

    [Fact]
    public async Task An_item_gone_between_the_read_and_the_note_write_does_not_exist()
    {
        var id = _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "Hello", At10);
        _feedback.BeforeNextWrite = () => _feedback.Remove(id);

        var result = await _service.SaveNoteAsync(Acting(_admin), id, "A note", CancellationToken.None);

        Assert.Equal(FeedbackNoteOutcome.NotFound, result.Outcome);
        Assert.Equal("This feedback does not exist.", result.Message);
        Assert.Equal(1, _feedback.SaveNoteCalls);
    }

    // The Open count (FR-014).

    [Fact]
    public async Task The_Open_count_counts_every_Open_item()
    {
        _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "One", At10);
        _feedback.Seed("fb-b@example.com", FeedbackTopic.Other, "Two", At11);
        _feedback.Seed("fb-c@example.com", FeedbackTopic.Other, "Three", At11, FeedbackState.Resolved);

        var result = await _service.CountOpenAsync(Acting(_admin), CancellationToken.None);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task A_refused_count_is_zero()
    {
        var user = _accounts.Add("fb-user@example.com", Password);
        _feedback.Seed("fb-a@example.com", FeedbackTopic.Other, "One", At10);

        var result = await _service.CountOpenAsync(Acting(user), CancellationToken.None);

        Assert.Equal(FeedbackCountOutcome.NotAdministrator, result.Outcome);
        Assert.Equal(0, result.Count);
    }

    private static ActingUser Acting(Account account) => ActingUser.ForAccount(account.Id, account.Role);

    private static FeedbackId[] Ids(FeedbackListResult result) => [.. result.Items.Select(i => i.Id)];

    private Task<FeedbackListResult> ListAsync(FeedbackFilter filter, string? search = null) =>
        _service.ListAsync(Acting(_admin), filter, search, CancellationToken.None);

    private async Task<(string Outcome, string? Message)> CallAsync(Member member, ActingUser actingUser, FeedbackId id)
    {
        switch (member)
        {
            case Member.List:
                var listed = await _service.ListAsync(actingUser, FeedbackFilter.All, null, CancellationToken.None);
                Assert.Empty(listed.Items);
                return (listed.Outcome.ToString(), listed.Message);
            case Member.Get:
                var read = await _service.GetAsync(actingUser, id, CancellationToken.None);
                Assert.Null(read.Feedback);
                return (read.Outcome.ToString(), read.Message);
            case Member.Resolve:
                var resolved = await _service.ResolveAsync(actingUser, id, CancellationToken.None);
                return (resolved.Outcome.ToString(), resolved.Message);
            case Member.Reopen:
                var reopened = await _service.ReopenAsync(actingUser, id, CancellationToken.None);
                return (reopened.Outcome.ToString(), reopened.Message);
            case Member.SaveNote:
                var noted = await _service.SaveNoteAsync(actingUser, id, new string('n', 501), CancellationToken.None);
                return (noted.Outcome.ToString(), noted.Message);
            default:
                var counted = await _service.CountOpenAsync(actingUser, CancellationToken.None);
                Assert.Equal(0, counted.Count);
                return (counted.Outcome.ToString(), counted.Message);
        }
    }
}
