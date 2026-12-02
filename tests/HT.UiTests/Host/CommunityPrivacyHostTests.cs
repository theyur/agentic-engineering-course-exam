using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using HT.Application.Goals;
using HT.Application.Records;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// Slice 9 T069 (HP-003, HP-005, HP-011, US5-AS1) through the real host on <c>HT-UI</c>: a participant whose goal name,
/// note, custom habit name and recorded amount are unique markers takes part on the Profile, and <c>/community</c>,
/// <c>/</c>, <c>/catalog/{id}</c> and <c>/profile?tab=community</c> hold none of them for an anonymous visitor, another
/// registered user and an administrator (the participant's own Home shows their goals by design, so the participant is
/// checked on <c>/community</c> and the Community tab only). The administrator's <c>/profile?tab=community</c> shows
/// nothing of any participation. With the host's log capture over these requests, the Profile form's posts (taken, too
/// long, saved) and a Not found page, no log line and no error page holds a marker.
/// <para>
/// The participant's goals are stored, past-dated, through the host's goal and record stores (a goal's start date
/// cannot be in the past through the use cases), as <c>GoalPrivacyHostTests</c> does: a count goal of at least 5 every
/// day on a Published catalog habit from 14 days before the host clock's date, with the marked amount and a marked note
/// on each of those days up to yesterday, so at least 10 results are final and the participant is in a band; and a goal
/// on the marked custom habit with one record. The host clock is read, never set. Shared database: emails start with
/// "ui-cp-", public display names with "Ui-Cp", the catalog habit name with "Ui-Cp".
/// </para>
/// </summary>
[Collection(HostCollection.Name)]
public sealed partial class CommunityPrivacyHostTests(HostFixture host)
{
    private const string Profile = "/profile?tab=community";

    /// <summary>The recorded amount, within the count limit of 9999.</summary>
    private const int Amount = 9137;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    [Fact]
    public async Task US5_AS1_HP_011_no_page_of_any_audience_and_no_log_line_holds_the_participants_private_values()
    {
        var suffix = Suffix();
        var goalName = $"Uicpgoalmark {suffix}";
        var note = $"Uicpnotemark {suffix}";
        var customName = $"Uicpcustommark {suffix}";
        var publicName = $"Ui-Cp {suffix} Ann";
        var textMarkers = new[] { "Uicpgoalmark", "Uicpnotemark", "Uicpcustommark" };

        var habit = await host.ArrangeCatalogHabitAsync(Definition($"Ui-Cp Reading {suffix}"));
        var (participantBrowser, owner) = await host.SignedInAccountAsync($"ui-cp-owner-{suffix}@example.com", Role.RegisteredUser);
        using var participant = participantBrowser;
        var custom = await host.ArrangeCustomHabitAsync(owner, Definition(customName, Category.Body));
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var services = scope.ServiceProvider;
            var today = NamedTimeZone.Utc.DateAt(services.GetRequiredService<TimeProvider>().GetUtcNow());
            var first = today.AddDays(-14);
            var catalogGoal = await StoreGoalAsync(services, owner, new GoalHabit(habit, HabitKind.Catalog), goalName, first);
            for (var date = first; date < today; date = date.AddDays(1))
            {
                await StoreRecordAsync(services, owner, catalogGoal, date, $"{note} {date:yyyy-MM-dd}");
            }

            var customGoal = await StoreGoalAsync(services, owner, new GoalHabit(custom, HabitKind.Custom), null, first);
            await StoreRecordAsync(services, owner, customGoal, first, $"{note} custom");
        }

        using var other = await host.SignedInBrowserAsync($"ui-cp-other-{suffix}@example.com", Role.RegisteredUser);
        using var administrator = await host.SignedInBrowserAsync($"ui-cp-admin-{suffix}@example.com", Role.Administrator);
        using var visitor = host.CreateBrowser();

        // The Profile form's posts: the participant takes part; another user tries the same name and a name too long.
        Assert.Contains("You take part in community comparison.", await SaveAsync(participant, publicName), StringComparison.Ordinal);
        Assert.Contains("This public display name is already taken.", await SaveAsync(other, publicName.ToUpperInvariant()), StringComparison.Ordinal);
        Assert.Contains("at most 30 characters", await SaveAsync(other, $"{publicName} {new string('x', 30)}"), StringComparison.Ordinal);

        // The participant is in a band on the Community page and on their own tab, by name only.
        var (ownCommunityStatus, ownCommunity) = await participant.GetPageAsync("/community");
        Assert.Equal(HttpStatusCode.OK, ownCommunityStatus);
        AssertNoMarker(ownCommunity);
        Assert.Contains(publicName, WebUtility.HtmlDecode(ownCommunity), StringComparison.Ordinal);
        var (ownTabStatus, ownTab) = await participant.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.OK, ownTabStatus);
        AssertNoMarker(ownTab);
        Assert.Contains("Your band now", ownTab, StringComparison.Ordinal);

        foreach (var browser in new[] { visitor, other, administrator })
        {
            foreach (var path in new[] { "/community", "/", $"/catalog/{habit.Value}" })
            {
                var (status, html) = await browser.GetPageAsync(path);

                Assert.Equal(HttpStatusCode.OK, status);
                AssertNoMarker(html);
            }

            var (notFoundStatus, notFound) = await browser.GetPageAsync($"/catalog/{custom.Value}");
            Assert.Equal(HttpStatusCode.NotFound, notFoundStatus);
            Assert.Contains("Page not found", notFound, StringComparison.Ordinal);
            AssertNoMarker(notFound);
        }

        // Another registered user's tab shows only their own (refused, so not taking part); nothing of the participant.
        var (otherTabStatus, otherTab) = await other.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.OK, otherTabStatus);
        AssertNoMarker(otherTab);
        Assert.DoesNotContain(publicName, WebUtility.HtmlDecode(otherTab), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("You do not take part.", otherTab, StringComparison.Ordinal);

        // An administrator's Profile ignores ?tab=community: no form, no "What others can see", no participation at all.
        var (adminTabStatus, adminTab) = await administrator.GetPageAsync(Profile);
        Assert.Equal(HttpStatusCode.OK, adminTabStatus);
        AssertNoMarker(adminTab);
        var adminText = WebUtility.HtmlDecode(adminTab);
        foreach (var absent in new[]
                 {
                     publicName, "Take part in community comparison", "Public display name", "What others can see", "Your band now",
                     "Not in a band yet", "You do not take part.", "community-takes-part", "community-name",
                 })
        {
            Assert.DoesNotContain(absent, adminText, StringComparison.OrdinalIgnoreCase);
        }

        // An anonymous visitor's Community tab goes to sign in.
        using var anonymous = await visitor.GetAsync(new Uri(Profile, UriKind.Relative));
        Assert.Equal(HttpStatusCode.Redirect, anonymous.StatusCode);

        Assert.DoesNotContain(host.Logs.Entries, entry =>
            textMarkers.Any(value =>
                entry.Message.Contains(value, StringComparison.OrdinalIgnoreCase)
                || (entry.Exception?.ToString().Contains(value, StringComparison.OrdinalIgnoreCase) ?? false))
            || AmountPattern().IsMatch(entry.Message)
            || (entry.Exception is { } exception && AmountPattern().IsMatch(exception.ToString())));

        void AssertNoMarker(string html)
        {
            var text = WebUtility.HtmlDecode(CommentPattern().Replace(html, string.Empty));
            foreach (var marker in textMarkers)
            {
                Assert.DoesNotContain(marker, text, StringComparison.OrdinalIgnoreCase);
            }

            Assert.DoesNotMatch(AmountPattern(), text);
        }
    }

    private static async Task<string> SaveAsync(HttpClient browser, string name)
    {
        var form = await browser.GetFormAsync(Profile, "community");
        using var response = await browser.PostFormAsync(Profile, form, [new("Input.TakesPart", "true"), new("Input.PublicDisplayName", name)]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var text = WebUtility.HtmlDecode(CommentPattern().Replace(html, string.Empty));
        Assert.DoesNotContain("Uicp", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotMatch(AmountPattern(), text);
        return text;
    }

    /// <summary>A goal of at least 5 every day of <paramref name="owner"/>, stored through the host's goal store from <paramref name="first"/> in UTC.</summary>
    private static async Task<GoalId> StoreGoalAsync(IServiceProvider services, AccountId owner, GoalHabit habit, string? name, DateOnly first)
    {
        Assert.True(GoalTarget.TryCreate(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.Count, Amount = 5, CountUnit = "pages",
            ScheduleKind = ScheduleKind.FixedDays, Days = Enum.GetValues<DayOfWeek>().ToHashSet(),
        }, out var target, out _));
        GoalName? goalName = null;
        if (name is not null)
        {
            Assert.True(GoalName.TryCreate(name, out var parsed, out _));
            goalName = parsed;
        }

        var created = await services.GetRequiredService<IGoalStore>().CreateAsync(
            owner, new NewGoal(habit, first, goalName, target), NamedTimeZone.Utc, NamedTimeZone.Utc, CancellationToken.None);
        Assert.Equal(GoalWriteOutcomeKind.Created, created.Kind);
        return created.Id!.Value;
    }

    /// <summary>The marked amount with <paramref name="text"/> as its note on <paramref name="date"/>.</summary>
    private static async Task StoreRecordAsync(IServiceProvider services, AccountId owner, GoalId goal, DateOnly date, string text)
    {
        Assert.True(NoteText.TryCreate(text, out var note, out _));
        var written = await services.GetRequiredService<IRecordStore>().AddAsync(
            owner, goal, new EntrySpan(date, date, date), true, date, RecordValue.FromAmount(Amount), NoteWrite.Replace(note!),
            RecordLimits.MaxRecordsPerPeriod, CancellationToken.None);
        Assert.Equal(RecordStoreWriteOutcome.Written, written.Outcome);
    }

    /// <summary>The amount as a number of its own, not part of a longer number, a token or an identifier.</summary>
    [GeneratedRegex(@"(?<![\w+/=.,-])9137(?![\w+/=.,-])")]
    private static partial Regex AmountPattern();

    [GeneratedRegex("<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex CommentPattern();

    /// <summary>Keeps <see cref="Amount"/> and <see cref="AmountPattern"/> in step.</summary>
    [Fact]
    public void The_amount_pattern_matches_the_amount()
    {
        Assert.Matches(AmountPattern(), $"<td>{Amount.ToString(CultureInfo.InvariantCulture)} pages</td>");
        Assert.DoesNotMatch(AmountPattern(), "39137 bytes");
    }
}
