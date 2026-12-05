using System.Data.SqlTypes;
using HT.Application.Feedback;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.IntegrationTests.Habits;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Feedback;

/// <summary>
/// The feedback store on SQL Server (specs/012 research R-07), through <see cref="IFeedbackStore"/> from the fixture's
/// container (the store is internal): every column read back with the sender's email, the filtered lists newest first by
/// time of sending and then by identifier, the Open count, resolve and reopen with their refusals, the internal note
/// saved, replaced and removed, and the cascade when the sender's account is deleted. <c>HT-IT</c> is shared: emails
/// start with "it-fs-" and messages with "It-Fs" and a fresh suffix, so the lists are checked by inclusion and relative
/// order of this test's items; the Open count by a before and an after read in one test.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class FeedbackStoreTests(DatabaseFixture database)
{
    private static readonly DateTimeOffset TenAm = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ElevenAm = new(2026, 12, 4, 11, 0, 0, TimeSpan.Zero);

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static FeedbackMessage MessageOf(string text)
    {
        Assert.True(FeedbackMessage.TryCreate(text, out var message, out _));
        return message;
    }

    private static InternalNote NoteOf(string text)
    {
        Assert.True(InternalNote.TryCreate(text, out var note, out _));
        return note!.Value;
    }

    private async Task<T> WithStoreAsync<T>(Func<IFeedbackStore, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<IFeedbackStore>());
    }

    private async Task<AccountId> SenderAsync(string email) =>
        (await HabitAccounts.RegisteredUserAsync(database.Services, database.ConnectionString, email)).AccountId!.Value;

    /// <summary>Adds an item and finds it by its unique message in the All list.</summary>
    private async Task<FeedbackRecord> AddAsync(AccountId sender, FeedbackTopic topic, string message, DateTimeOffset sentAt)
    {
        await WithStoreAsync(async s =>
        {
            await s.AddAsync(sender, topic, MessageOf(message), sentAt, None);
            return true;
        });
        return Assert.Single(await OwnAsync(FeedbackFilter.All, message));
    }

    private async Task<IReadOnlyList<FeedbackRecord>> OwnAsync(FeedbackFilter filter, string marker) =>
        (await WithStoreAsync(s => s.ListAsync(filter, None))).Where(r => r.Message.Contains(marker, StringComparison.Ordinal)).ToList();

    [Fact]
    public async Task AddAsync_then_FindAsync_gives_every_column_with_the_senders_email()
    {
        var suffix = Suffix();
        var email = $"it-fs-find-{suffix}@example.com";
        var sender = await SenderAsync(email);
        var message = $"It-Fs {suffix} Could the week start on Sunday?";

        var added = await AddAsync(sender, FeedbackTopic.IdeaForTheApp, message, TenAm);
        var found = await WithStoreAsync(s => s.FindAsync(added.Id, None));

        Assert.NotNull(found);
        Assert.Equal(added, found);
        Assert.Equal(email, found.SenderEmail.Value);
        Assert.Equal((FeedbackTopic.IdeaForTheApp, message, TenAm, FeedbackState.Open), (found.Topic, found.Message, found.SentAt, found.State));
        Assert.Null(found.InternalNote);
        Assert.Null(await WithStoreAsync(s => s.FindAsync(new FeedbackId(Guid.NewGuid()), None)));
    }

    [Fact]
    public async Task The_lists_are_newest_first_by_time_then_by_identifier_and_keep_to_their_filter()
    {
        var suffix = Suffix();
        var marker = $"It-Fs {suffix}";
        var sender = await SenderAsync($"it-fs-order-{suffix}@example.com");
        var ten = await AddAsync(sender, FeedbackTopic.Other, $"{marker} ten", TenAm);
        var eleven = await AddAsync(sender, FeedbackTopic.Other, $"{marker} eleven", ElevenAm);
        var tenB = await AddAsync(sender, FeedbackTopic.Other, $"{marker} ten b", TenAm);
        Assert.Equal(FeedbackStateChangeOutcome.Changed, await WithStoreAsync(s => s.TryResolveAsync(tenB.Id, None)));
        var tenC = await AddAsync(sender, FeedbackTopic.Other, $"{marker} ten c", TenAm);

        // Equal times: the identifier descending, as SQL Server orders a uniqueidentifier.
        var tens = new[] { ten, tenB, tenC }.OrderByDescending(r => new SqlGuid(r.Id.Value)).Select(r => r.Id).ToList();
        var all = await OwnAsync(FeedbackFilter.All, marker);
        Assert.Equal(new[] { eleven.Id }.Concat(tens), all.Select(r => r.Id));
        Assert.Equal(new[] { eleven.Id }.Concat(tens.Where(id => id != tenB.Id)), (await OwnAsync(FeedbackFilter.Open, marker)).Select(r => r.Id));
        var resolved = Assert.Single(await OwnAsync(FeedbackFilter.Resolved, marker));
        Assert.Equal((tenB.Id, FeedbackState.Resolved), (resolved.Id, resolved.State));
    }

    [Fact]
    public async Task CountOpenAsync_changes_by_one_after_an_add_and_after_a_resolve()
    {
        var suffix = Suffix();
        var sender = await SenderAsync($"it-fs-count-{suffix}@example.com");

        var before = await WithStoreAsync(s => s.CountOpenAsync(None));
        var added = await AddAsync(sender, FeedbackTopic.CatalogContent, $"It-Fs {suffix} count", TenAm);
        var afterAdd = await WithStoreAsync(s => s.CountOpenAsync(None));
        await WithStoreAsync(s => s.TryResolveAsync(added.Id, None));
        var afterResolve = await WithStoreAsync(s => s.CountOpenAsync(None));

        Assert.Equal(before + 1, afterAdd);
        Assert.Equal(before, afterResolve);
    }

    [Fact]
    public async Task Resolve_and_reopen_change_the_state_once_and_refuse_the_repeat_and_an_unknown_item()
    {
        var suffix = Suffix();
        var sender = await SenderAsync($"it-fs-state-{suffix}@example.com");
        var item = await AddAsync(sender, FeedbackTopic.SomethingDoesNotWork, $"It-Fs {suffix} state", TenAm);
        var unknown = new FeedbackId(Guid.NewGuid());

        Assert.Equal(FeedbackStateChangeOutcome.AlreadyOpen, await WithStoreAsync(s => s.TryReopenAsync(item.Id, None)));
        Assert.Equal(FeedbackStateChangeOutcome.Changed, await WithStoreAsync(s => s.TryResolveAsync(item.Id, None)));
        Assert.Equal(FeedbackState.Resolved, (await WithStoreAsync(s => s.FindAsync(item.Id, None)))!.State);
        Assert.Equal(FeedbackStateChangeOutcome.AlreadyResolved, await WithStoreAsync(s => s.TryResolveAsync(item.Id, None)));
        Assert.Equal(FeedbackStateChangeOutcome.Changed, await WithStoreAsync(s => s.TryReopenAsync(item.Id, None)));
        Assert.Equal(FeedbackState.Open, (await WithStoreAsync(s => s.FindAsync(item.Id, None)))!.State);
        Assert.Equal(FeedbackStateChangeOutcome.NotFound, await WithStoreAsync(s => s.TryResolveAsync(unknown, None)));
        Assert.Equal(FeedbackStateChangeOutcome.NotFound, await WithStoreAsync(s => s.TryReopenAsync(unknown, None)));
    }

    [Fact]
    public async Task The_note_is_saved_replaced_and_removed_and_an_unknown_item_gives_false()
    {
        var suffix = Suffix();
        var sender = await SenderAsync($"it-fs-note-{suffix}@example.com");
        var item = await AddAsync(sender, FeedbackTopic.Other, $"It-Fs {suffix} note", TenAm);

        Assert.True(await WithStoreAsync(s => s.TrySaveNoteAsync(item.Id, NoteOf("Asked for details"), None)));
        Assert.Equal("Asked for details", (await WithStoreAsync(s => s.FindAsync(item.Id, None)))!.InternalNote);
        Assert.True(await WithStoreAsync(s => s.TrySaveNoteAsync(item.Id, NoteOf("No action needed."), None)));
        Assert.Equal("No action needed.", (await WithStoreAsync(s => s.FindAsync(item.Id, None)))!.InternalNote);
        Assert.True(await WithStoreAsync(s => s.TrySaveNoteAsync(item.Id, null, None)));
        Assert.Null((await WithStoreAsync(s => s.FindAsync(item.Id, None)))!.InternalNote);
        Assert.False(await WithStoreAsync(s => s.TrySaveNoteAsync(new FeedbackId(Guid.NewGuid()), NoteOf("Lost"), None)));
    }

    [Fact]
    public async Task Deleting_the_senders_account_deletes_its_feedback()
    {
        var suffix = Suffix();
        var email = $"it-fs-delete-{suffix}@example.com";
        var sender = await SenderAsync(email);
        var item = await AddAsync(sender, FeedbackTopic.Other, $"It-Fs {suffix} delete", TenAm);

        await Sql.DeleteUserAsync(database.ConnectionString, email);

        Assert.Null(await WithStoreAsync(s => s.FindAsync(item.Id, None)));
        Assert.Empty(await OwnAsync(FeedbackFilter.All, $"It-Fs {suffix}"));
    }
}
