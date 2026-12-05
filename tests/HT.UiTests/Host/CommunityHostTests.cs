using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// Slice 9 T065 (HP-001, HP-002, HP-004, HP-007, FR-011, SC-001; contracts/host.md "Navigation", "Community page" and
/// "Visitor Home"): the Community page, its navigation link and the visitor Home's Community section through the real
/// host on <c>HT-UI</c>. Nine participants in "90%+" are arranged once, past-dated, through the host's
/// <see cref="IDemoHistoryStore"/> (a goal's start date cannot be in the past through the use cases) and opted in through
/// <see cref="CommunityService.SaveParticipationAsync"/>: each has one daily yes/no goal on a Published catalog habit from
/// 20 days before the host clock's date, with "Yes" on every day up to the day before it, so at least 17 results are
/// final. The host clock is read, never set. The database is shared: emails start with "ui-co-", public display names
/// with "Zz-Co" and habit names with "Ui-Co", and the tests check inclusion, exclusion and the relative order of their
/// own names, never totals. The BandList's "+ N more" is checked as prerendered; pressing it is BandListTests' (host
/// tests drive no circuit, ADR 0006). Slice 11 T049 (specs/012 FR-032, FR-033) deactivates and reactivates its own
/// qualified participant through the host's <see cref="AccountAdministrationService"/>.
/// </summary>
[Collection(HostCollection.Name)]
public sealed partial class CommunityHostTests(HostFixture host)
{
    private const string Password = "walking42";
    private const int Participants = 9;

    private static readonly SemaphoreSlim Arranged = new(1, 1);
    private static (string Habit, IReadOnlyList<string> Names)? _arranged;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private async Task<(string Habit, IReadOnlyList<string> Names)> ArrangedAsync()
    {
        await Arranged.WaitAsync();
        try
        {
            _arranged ??= await ArrangeAsync();
            return _arranged.Value;
        }
        finally
        {
            Arranged.Release();
        }
    }

    private async Task<(string Habit, IReadOnlyList<string> Names)> ArrangeAsync()
    {
        var suffix = Suffix();
        var habitName = $"Ui-Co Yoga {suffix}";
        var goal = await QualifyingGoalAsync(habitName);

        var names = new List<string>();
        for (var i = 1; i <= Participants; i++)
        {
            var name = string.Create(CultureInfo.InvariantCulture, $"Zz-Co {suffix} {i}");
            await QualifiedParticipantAsync($"ui-co-{i}-{suffix}@example.com", name, goal);
            names.Add(name);
        }

        return (habitName, names);
    }

    /// <summary>Creates a past-dated account with <paramref name="goal"/> and opts it in under <paramref name="name"/>.</summary>
    private async Task<AccountId> QualifiedParticipantAsync(string emailText, string name, DemoHistoryGoal goal)
    {
        Assert.True(Email.TryParse(emailText, out var email));
        await using var scope = host.Services.CreateAsyncScope();
        var created = await scope.ServiceProvider.GetRequiredService<IDemoHistoryStore>().CreateDemoHistoryAccountAsync(
            email, Password, new DemoAccountProfile(null, NamedTimeZone.Utc, host.Clock.GetUtcNow()), [goal], CancellationToken.None);
        Assert.Equal(CreateDemoAccountOutcome.Created, created);
        var account = await scope.ServiceProvider.GetRequiredService<Application.Accounts.IAccountStore>().FindByEmailAsync(email, CancellationToken.None);
        Assert.NotNull(account);
        var saved = await scope.ServiceProvider.GetRequiredService<CommunityService>().SaveParticipationAsync(
            ActingUser.ForAccount(account.Id, Role.RegisteredUser), true, name, CancellationToken.None);
        Assert.Equal(ParticipationSaveOutcome.Saved, saved.Outcome);
        return account.Id;
    }

    /// <summary>A daily yes/no goal on a new Published catalog habit from 20 days before the host clock's date, Yes every day.</summary>
    private async Task<DemoHistoryGoal> QualifyingGoalAsync(string habitName)
    {
        await host.ArrangeCatalogHabitAsync(Definition(habitName));
        var start = DateOnly.FromDateTime(host.Clock.GetUtcNow().UtcDateTime).AddDays(-20);
        Assert.True(GoalTarget.TryCreate(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        }, out var target, out _));
        Assert.True(RecordValue.TryCreate(Measurement.YesNo, YesNoAnswer.Yes, null, out var yes, out _));
        return new DemoHistoryGoal(
            DemoGoal.OnCatalogHabit(habitName, [CatalogHabitState.Published], target, null, start),
            Enumerable.Range(0, 20).Select(day => new DemoRecord(start.AddDays(day), yes)),
            []);
    }

    private async Task<HttpClient> BrowserAsync(string audience) => audience switch
    {
        "visitor" => host.CreateBrowser(),
        "user" => await host.SignedInBrowserAsync($"ui-co-user-{Suffix()}@example.com", Role.RegisteredUser),
        _ => await host.SignedInBrowserAsync($"ui-co-admin-{Suffix()}@example.com", Role.Administrator),
    };

    private static async Task<string> CommunityPageAsync(HttpClient browser)
    {
        var (status, html) = await browser.GetPageAsync("/community");
        Assert.Equal(HttpStatusCode.OK, status);
        return BetweenTagsPattern().Replace(WebUtility.HtmlDecode(html), "><");
    }

    /// <summary>The bands card and the performance section, without Blazor's component markers, which differ per render.</summary>
    private static (string Bands, string Table) Parts(string html)
    {
        var text = MarkerPattern().Replace(html, string.Empty);
        var bands = BandsCardPattern().Match(text);
        Assert.True(bands.Success, "The Consistency Bands card is on the page.");
        var table = TablePattern().Match(text);
        Assert.True(table.Success, "The catalog habit performance table is on the page.");
        return (bands.Value, table.Value);
    }

    /// <summary>The 90%+ row of the BandList, without Blazor's component markers.</summary>
    private static string NinetyPlusRow(string html)
    {
        var row = NinetyPlusRowPattern().Match(MarkerPattern().Replace(html, string.Empty));
        Assert.True(row.Success, "The 90%+ row is on the page.");
        return row.Value;
    }

    [Fact]
    public async Task FR_011_every_audience_gets_200_with_the_same_bands_and_the_same_table()
    {
        var (habit, names) = await ArrangedAsync();
        var pages = new List<(string Bands, string Table)>();
        foreach (var audience in new[] { "visitor", "user", "admin" })
        {
            using var browser = await BrowserAsync(audience);
            var html = await CommunityPageAsync(browser);
            Assert.Contains("<h1>Community</h1>", html, StringComparison.Ordinal);
            pages.Add(Parts(html));
        }

        Assert.Equal(pages[0], pages[1]);
        Assert.Equal(pages[0], pages[2]);
        Assert.All(names, name => Assert.Contains(name, pages[0].Bands, StringComparison.Ordinal));
        Assert.Matches(
            $"""<tr><td><b>{Regex.Escape(habit)}</b></td><td><span class="ht-num">90%\+</span></td><td>{Participants} contributors</td></tr>""",
            pages[0].Table);
        Assert.Contains("<th scope=\"col\">Catalog habit</th><th scope=\"col\">Band</th><th scope=\"col\">Contributors</th>", pages[0].Table, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("visitor")]
    [InlineData("user")]
    [InlineData("admin")]
    public async Task HP_001_the_Community_link_is_marked_current_on_the_Community_page_for_every_audience(string audience)
    {
        using var browser = await BrowserAsync(audience);

        var html = await CommunityPageAsync(browser);

        Assert.Contains("<a href=\"/community\" aria-current=\"page\">Community</a>", html, StringComparison.Ordinal);
        var (_, catalog) = await browser.GetPageAsync("/catalog");
        Assert.Contains("<a href=\"/community\">Community</a>", WebUtility.HtmlDecode(catalog), StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_002_HP_007_the_prerendered_BandList_holds_every_name_the_rest_hidden_and_a_collapsed_more_button()
    {
        var (_, names) = await ArrangedAsync();
        using var browser = host.CreateBrowser();

        var row = NinetyPlusRow(await CommunityPageAsync(browser));

        Assert.All(names, name => Assert.Contains(name, row, StringComparison.Ordinal));
        var button = MoreButtonPattern().Match(row);
        Assert.True(button.Success, "The 90%+ row has a \"+ N more\" button.");
        Assert.Equal("false", button.Groups["expanded"].Value);
        var rest = Regex.Match(row, $"""<span id="{Regex.Escape(button.Groups["controls"].Value)}" hidden>(?<names>[^<]*)</span>""");
        Assert.True(rest.Success, "The element that aria-controls names is in the markup with the hidden attribute.");

        // Each of the 9 names has the others before it or after it; the last of them has at least 8 names before it,
        // so it is after the first 6 and inside the hidden element.
        Assert.Contains(names[^1], rest.Groups["names"].Value, StringComparison.Ordinal);
        var hidden = rest.Groups["names"].Value.Split(", ", StringSplitOptions.RemoveEmptyEntries).Length;
        Assert.Equal($"+ {hidden} more", button.Groups["text"].Value);
        var shown = row[..rest.Index];
        Assert.Equal(names.Where(name => !rest.Groups["names"].Value.Contains(name, StringComparison.Ordinal)),
            names.Where(name => shown.Contains(name, StringComparison.Ordinal)));
    }

    [Fact]
    public async Task SC_001_a_registered_user_who_takes_part_on_the_Profile_sees_it_on_the_next_GET_and_after_stopping_You_do_not_take_part()
    {
        var suffix = Suffix();
        var name = $"Zz-Co {suffix} Self";
        using var browser = await host.SignedInBrowserAsync($"ui-co-self-{suffix}@example.com", Role.RegisteredUser);

        Assert.Contains("<span>You do not take part.</span>", await CommunityPageAsync(browser), StringComparison.Ordinal);

        await SaveParticipationAsync(browser, [new("Input.TakesPart", "true"), new("Input.PublicDisplayName", name)]);
        var taking = await CommunityPageAsync(browser);
        Assert.Contains(
            $"<span>You take part as {name} · not in a band yet: you need at least 10 finalized results in the last 30 days.</span>",
            taking,
            StringComparison.Ordinal);
        Assert.Contains("<a href=\"/profile?tab=community\" class=\"ht-btn ht-btn--secondary ht-btn--sm\">Change in Profile</a>", taking, StringComparison.Ordinal);
        Assert.DoesNotContain(name, Parts(taking).Bands, StringComparison.Ordinal);

        await SaveParticipationAsync(browser, [new("Input.PublicDisplayName", name)]);
        var stopped = await CommunityPageAsync(browser);
        Assert.Contains("<span>You do not take part.</span>", stopped, StringComparison.Ordinal);
        Assert.Contains("<a href=\"/profile?tab=community\" class=\"ht-btn ht-btn--primary ht-btn--sm\">Take part</a>", stopped, StringComparison.Ordinal);
        Assert.DoesNotContain(name, stopped, StringComparison.Ordinal);
    }

    [Fact]
    public async Task US4_AS5_a_visitor_sees_Register_and_an_administrator_no_Notice()
    {
        using var visitor = host.CreateBrowser();
        var visitorPage = await CommunityPageAsync(visitor);
        Assert.Contains("<span>Register and opt in to appear here.</span>", visitorPage, StringComparison.Ordinal);
        Assert.Contains("<a href=\"/register\" class=\"ht-btn ht-btn--primary ht-btn--sm\">Register</a>", visitorPage, StringComparison.Ordinal);

        using var administrator = await BrowserAsync("admin");
        Assert.DoesNotContain("class=\"ht-notice", await CommunityPageAsync(administrator), StringComparison.Ordinal);
    }

    [Fact]
    public async Task HP_004_the_visitor_Home_shows_the_Community_section_with_the_band_summary()
    {
        await ArrangedAsync();
        using var browser = host.CreateBrowser();

        var (status, html) = await browser.GetPageAsync("/");

        Assert.Equal(HttpStatusCode.OK, status);
        var text = BetweenTagsPattern().Replace(WebUtility.HtmlDecode(html), "><");
        Assert.Contains("<div class=\"ht-section__head\"><h2>Community</h2><a href=\"/community\">Open Consistency Bands →</a></div>", text, StringComparison.Ordinal);
        Assert.Matches("""<div class="ht-band"><span class="ht-band__name">90%\+</span><span class="ht-band__count">\d+ participants</span></div>""", text);
        Assert.Contains("<p class=\"ht-card__sub\">Last 30 days · people who opted in · names listed alphabetically, never ranked.</p>", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Zz-Co", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task US4_a_deactivated_participant_is_absent_from_the_prerendered_Community_page_and_back_after_reactivation()
    {
        var suffix = Suffix();
        var name = $"Zz-Co {suffix} Suspended";
        var participant = await QualifiedParticipantAsync($"ui-co-suspended-{suffix}@example.com", name, await QualifyingGoalAsync($"Ui-Co Pilates {suffix}"));
        var administrator = await host.CreateAccountAsync($"ui-co-suspender-{suffix}@example.com", Password, Role.Administrator);
        var acting = ActingUser.ForAccount(administrator.Id, Role.Administrator);
        using var browser = host.CreateBrowser();

        var before = Parts(await CommunityPageAsync(browser)).Bands;
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var deactivated = await scope.ServiceProvider.GetRequiredService<AccountAdministrationService>()
                .DeactivateAsync(acting, participant, "Ui-Co suspension test", CancellationToken.None);
            Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        }

        var whileDeactivated = await CommunityPageAsync(browser);
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var reactivated = await scope.ServiceProvider.GetRequiredService<AccountAdministrationService>()
                .ReactivateAsync(acting, participant, CancellationToken.None);
            Assert.Equal(AccountReactivateOutcome.Reactivated, reactivated.Outcome);
        }

        var after = Parts(await CommunityPageAsync(browser)).Bands;

        Assert.Contains(name, before, StringComparison.Ordinal);
        Assert.DoesNotContain(name, whileDeactivated, StringComparison.Ordinal);
        Assert.Contains(name, after, StringComparison.Ordinal);
    }

    private static async Task SaveParticipationAsync(HttpClient browser, KeyValuePair<string, string>[] fields)
    {
        var form = await browser.GetFormAsync("/profile?tab=community", "community");
        using var response = await browser.PostFormAsync("/profile?tab=community", form, fields);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [GeneratedRegex(@">\s+<")]
    private static partial Regex BetweenTagsPattern();

    [GeneratedRegex("<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex MarkerPattern();

    [GeneratedRegex("""<section class="ht-card"><h2 class="ht-card__title">Consistency Bands</h2>.*?</section>""", RegexOptions.Singleline)]
    private static partial Regex BandsCardPattern();

    [GeneratedRegex("""<table class="ht-table" aria-label="Catalog habit performance">.*?</table>""", RegexOptions.Singleline)]
    private static partial Regex TablePattern();

    [GeneratedRegex("""<div class="ht-bandlist__row"><b>90%\+</b>.*?</div></div>""", RegexOptions.Singleline)]
    private static partial Regex NinetyPlusRowPattern();

    [GeneratedRegex("""<button type="button" class="ht-btn ht-btn--ghost ht-btn--sm" aria-expanded="(?<expanded>[^"]*)" aria-controls="(?<controls>[^"]*)">(?<text>[^<]*)</button>""")]
    private static partial Regex MoreButtonPattern();
}
