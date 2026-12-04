using System.Net;
using System.Text.RegularExpressions;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// US4 (HP-006, HP-013, FR-021, FR-022) through the real host on <c>HT-UI</c>, by GET: user B's <c>/custom-habits</c>
/// and <c>/profile?tab=custom-habits</c> show nothing of user A's suggestions (no habit name, message, reason, state Tag
/// or account name); an administrator on <c>/custom-habits</c> and <c>/custom-habits/{id}?suggest=1</c> gets the existing
/// Not found page; the administrator's prerendered <c>/admin/suggestions</c>, with A's waiting suggestion current and a
/// rejected one under "Decided", holds the sender's account name but no goal name, note, public display name or custom
/// habit identifier of the sender. A fault on the circuit cannot be reached with an <c>HttpClient</c> (tasks.md
/// Conventions, "Clicks are bUnit's"): HP-013's error-page part rests on <c>Suggestions/SuggestionLogTests</c> (no
/// exception message names a value) and <see cref="ErrorPagesTests"/> (the error page renders no exception text).
/// <para>
/// A's goal starts today (the host clock's date, read, never set) and gets today's record with a note, through the use
/// cases. The shared database holds other classes' suggestions, so this test finds its own by their prefixed names and
/// asserts no count or position. Emails start with "ui-sp-", habit names with "Ui-Sp".
/// </para>
/// </summary>
[Collection(HostCollection.Name)]
public sealed partial class SuggestionPrivacyHostTests(HostFixture host)
{
    private const string Password = "walking42";

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private async Task<T> WithAsync<TService, T>(Func<TService, Task<T>> call)
        where TService : notnull
    {
        await using var scope = host.Services.CreateAsyncScope();
        return await call(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>The waiting suggestion of the habit with this name, found in the administrator's queue.</summary>
    private Task<HabitSuggestionId> WaitingIdAsync(ActingUser administrator, string name) =>
        WithAsync<SuggestionReviewService, HabitSuggestionId>(async s =>
            (await s.ListQueueAsync(administrator, CancellationToken.None)).Entries.Single(e => e.Name == name).Id);

    private static string Text(string html) => WebUtility.HtmlDecode(CommentPattern().Replace(html, string.Empty));

    [Fact]
    public async Task FR_021_another_users_custom_habit_pages_show_nothing_of_a_suggestion()
    {
        var suffix = Suffix();
        var administrator = await host.CreateAccountAsync($"ui-sp-b-admin-{suffix}@example.com", Password, Role.Administrator);
        var admin = ActingUser.ForAccount(administrator.Id, Role.Administrator);
        var owner = await host.CreateAccountAsync($"ui-sp-b-owner-{suffix}@example.com", Password, name: $"Uispaccount {suffix}");
        var waitingName = $"Ui-Sp Uispwaiting {suffix}";
        var rejectedName = $"Ui-Sp Uisprejected {suffix}";
        var waiting = await host.ArrangeCustomHabitAsync(owner.Id, Definition(waitingName, Category.Body));
        var rejected = await host.ArrangeCustomHabitAsync(owner.Id, Definition(rejectedName, Category.Body));
        await host.SuggestCustomHabitAsync(owner.Id, waiting, $"Uispmessage {suffix}");
        await host.SuggestCustomHabitAsync(owner.Id, rejected, $"Uispmessage {suffix}");
        var rejectedId = await WaitingIdAsync(admin, rejectedName);
        var decided = await WithAsync<SuggestionReviewService, SuggestionRejectResult>(s =>
            s.RejectAsync(admin, rejectedId, $"Uispreason {suffix}", CancellationToken.None));
        Assert.Equal(SuggestionRejectOutcome.Rejected, decided.Outcome);

        var (browser, other) = await host.SignedInAccountAsync($"ui-sp-b-other-{suffix}@example.com", Role.RegisteredUser);
        using var _ = browser;
        await host.ArrangeCustomHabitAsync(other, Definition($"Ui-Sp Own {suffix}", Category.Home));

        foreach (var path in new[] { "/custom-habits", "/profile?tab=custom-habits" })
        {
            var (status, html) = await browser.GetPageAsync(path);

            Assert.Equal(HttpStatusCode.OK, status);
            var text = Text(html);
            Assert.Contains($"Ui-Sp Own {suffix}", text, StringComparison.Ordinal);
            foreach (var absent in new[] { "Uispwaiting", "Uisprejected", "Uispmessage", "Uispreason", "Uispaccount", waiting.Value.ToString(), rejected.Value.ToString() })
            {
                Assert.DoesNotContain(absent, text, StringComparison.OrdinalIgnoreCase);
            }

            Assert.DoesNotContain(">Suggested</span>", html, StringComparison.Ordinal);
            Assert.DoesNotContain(">Not accepted</span>", html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("/custom-habits")]
    [InlineData("/custom-habits/{id}?suggest=1")]
    public async Task US4_AS4_HP_006_an_administrator_gets_the_existing_Not_found_page(string template)
    {
        var suffix = Suffix();
        var owner = await host.CreateAccountAsync($"ui-sp-a-owner-{suffix}@example.com", Password);
        var name = $"Ui-Sp Uispadmin {suffix}";
        var habit = await host.ArrangeCustomHabitAsync(owner.Id, Definition(name, Category.Body));
        await host.SuggestCustomHabitAsync(owner.Id, habit, $"Uispmessage {suffix}");
        using var browser = await host.SignedInBrowserAsync($"ui-sp-a-admin-{suffix}@example.com", Role.Administrator);

        var (status, html) = await browser.GetPageAsync(template.Replace("{id}", habit.Value.ToString(), StringComparison.Ordinal));

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Uispadmin", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Uispmessage", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Suggest for catalog", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task FR_022_the_suggestions_page_holds_the_senders_name_but_no_goal_name_note_public_display_name_or_habit_identifier()
    {
        var suffix = Suffix();
        var accountName = $"Uispsender {suffix}";
        var goalName = $"Uispgoalmark {suffix}";
        var note = $"Uispnotemark {suffix}";
        var publicName = $"Ui-Sp Pub {suffix}";
        var (browser, administrator) = await host.SignedInAccountAsync($"ui-sp-c-admin-{suffix}@example.com", Role.Administrator);
        using var _ = browser;
        var admin = ActingUser.ForAccount(administrator, Role.Administrator);
        var owner = await host.CreateAccountAsync($"ui-sp-c-owner-{suffix}@example.com", Password, name: accountName);
        var sender = ActingUser.ForAccount(owner.Id, Role.RegisteredUser);
        var waitingName = $"Ui-Sp Waiting {suffix}";
        var rejectedName = $"Ui-Sp Rejected {suffix}";
        var waiting = await host.ArrangeCustomHabitAsync(owner.Id, Definition(waitingName, Category.Body));
        var rejected = await host.ArrangeCustomHabitAsync(owner.Id, Definition(rejectedName, Category.Body));

        // The sender's goal with a name and a noted record, and their community participation.
        var today = NamedTimeZone.Utc.DateAt(host.Services.GetRequiredService<TimeProvider>().GetUtcNow());
        var goal = await WithAsync<GoalService, GoalCreateResult>(s => s.CreateAsync(sender, new GoalInput
        {
            Habit = new GoalHabit(waiting, HabitKind.Custom), StartDate = today, Name = goalName,
            Target = new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.FixedDays,
                Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
            },
        }, CancellationToken.None));
        Assert.Equal(GoalCreateOutcome.Created, goal.Outcome);
        var recorded = await WithAsync<RecordingService, RecordWriteResult>(s => s.RecordAsync(sender, goal.GoalId!.Value, today,
            new RecordInput { Answer = YesNoAnswer.Yes, Note = note }, CancellationToken.None));
        Assert.Equal(RecordWriteOutcome.Recorded, recorded.Outcome);
        var participation = await WithAsync<CommunityService, ParticipationSaveResult>(s =>
            s.SaveParticipationAsync(sender, true, publicName, CancellationToken.None));
        Assert.Equal(ParticipationSaveOutcome.Saved, participation.Outcome);

        await host.SuggestCustomHabitAsync(owner.Id, waiting, $"Ui-Sp the message {suffix}");
        await host.SuggestCustomHabitAsync(owner.Id, rejected, $"Ui-Sp the message {suffix}");
        var waitingId = await WaitingIdAsync(admin, waitingName);
        var rejectedId = await WaitingIdAsync(admin, rejectedName);
        Assert.Equal(SuggestionRejectOutcome.Rejected, (await WithAsync<SuggestionReviewService, SuggestionRejectResult>(s =>
            s.RejectAsync(admin, rejectedId, $"Ui-Sp the reason {suffix}", CancellationToken.None))).Outcome);

        foreach (var path in new[] { "/admin/suggestions", $"/admin/suggestions?suggestion={waitingId.Value}" })
        {
            var (status, html) = await browser.GetPageAsync(path);

            Assert.Equal(HttpStatusCode.OK, status);
            var text = Text(html);
            Assert.Contains(rejectedName, text, StringComparison.Ordinal);
            Assert.Contains(accountName, text, StringComparison.Ordinal);
            foreach (var absent in new[] { "Uispgoalmark", "Uispnotemark", publicName, waiting.Value.ToString(), rejected.Value.ToString(), owner.Id.Value.ToString() })
            {
                Assert.DoesNotContain(absent, text, StringComparison.OrdinalIgnoreCase);
            }
        }

        // The review of the current suggestion names its sender and carries its message.
        var (_, review) = await browser.GetPageAsync($"/admin/suggestions?suggestion={waitingId.Value}");
        Assert.Contains($"Ui-Sp the message {suffix}", Text(review), StringComparison.Ordinal);
    }

    [GeneratedRegex("<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex CommentPattern();
}
