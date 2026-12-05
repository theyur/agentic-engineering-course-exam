using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;
using CommunityPage = HT.Ui.Components.Pages.Community;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// Slice 9 T064 (HP-002, HP-007, HP-008, US4-AS4, US4-AS5; design/pages/PageCommunity, "Slice 9 state";
/// contracts/host.md "Community page"): the Community page over the real <c>CommunityService</c> and
/// <see cref="FakeCommunityStore"/>, read at Monday 30 November 2026, 12:00 UTC. Each participant has one daily yes/no goal
/// on a Published catalog habit from Wednesday 18 November with "Yes" on its first dates, so 18 to 27 November give 10
/// counted results. The texts are the spec's literals.
/// </summary>
public sealed class CommunityPageTests : BunitContext
{
    private static readonly DateTimeOffset ReadTime = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Wed18 = new(2026, 11, 18);

    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeCatalogHabitStore _catalog;
    private readonly FakeCommunityStore _community;

    public CommunityPageTests()
    {
        _authorization = AddAuthorization();
        _catalog = this.AddCatalog();
        _community = this.AddCommunity();
        ((FakeTimeProvider)Services.GetRequiredService<TimeProvider>()).SetUtcNow(ReadTime);
    }

    private IRenderedComponent<CommunityPage> RenderPage() => Render<CommunityPage>();

    /// <summary>A participant named <paramref name="name"/> with 10 counted results on <paramref name="habit"/>, <paramref name="met"/> of them Met.</summary>
    private AccountId Participant(string name, int met, HabitId habit, AccountId? owner = null)
    {
        var account = owner ?? new AccountId(Guid.NewGuid());
        Assert.True(PublicDisplayName.TryCreate(name, out var publicName, out _));
        _community.AddAccount(account, Role.RegisteredUser, new CommunityParticipation(true, publicName));
        Daily(account, habit, met);
        return account;
    }

    private void Daily(AccountId owner, HabitId habit, int met)
    {
        Assert.True(GoalTarget.TryCreate(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        }, out var target, out _));
        var yes = RecordValue.FromAnswer(YesNoAnswer.Yes);
        var goal = new Goal(new GoalId(Guid.NewGuid()), owner, new GoalHabit(habit, HabitKind.Catalog), Wed18, null,
            new GoalAttempt(1, Wed18), [new GoalSettingsVersion(new GoalSettings(target, NamedTimeZone.Utc), Wed18)]);
        var records = Enumerable.Range(0, met).Select(day => new GoalRecord(new RecordId(Guid.NewGuid()), Wed18.AddDays(day), yes)).ToList();
        _community.AddGoal(owner, goal, records, GoalExemptions.None);
    }

    private static IReadOnlyList<IElement> Rows(IRenderedComponent<CommunityPage> cut) => cut.FindAll(".ht-bandlist__row");

    [Fact]
    public void HP_002_the_head_is_Community_with_its_subline()
    {
        var cut = RenderPage();

        var head = cut.Find(".ht-page-head");
        Assert.Equal("Community", head.QuerySelector("h1")!.TextContent);
        Assert.Equal("Last 30 days · only people who opted in", head.QuerySelector("span.ht-muted")!.TextContent);
    }

    [Fact]
    public void US4_AS5_an_anonymous_visitor_sees_register_and_opt_in()
    {
        var cut = RenderPage();

        var notice = cut.Find(".ht-notice");
        Assert.Equal("Register and opt in to appear here.", notice.QuerySelector("span")!.TextContent);
        Assert.Equal("/register", notice.QuerySelector("a")!.GetAttribute("href"));
    }

    [Fact]
    public void US4_AS5_a_participant_in_a_band_sees_their_name_and_band()
    {
        var yoga = _catalog.Add(Catalog("Yoga"));
        var id = _authorization.SignIn("RegisteredUser");
        Participant("Anna K.", 10, yoga.Id, new AccountId(id));

        var cut = RenderPage();

        var notice = cut.Find(".ht-notice");
        Assert.Equal("You take part as Anna K. · your band now: 90%+", notice.QuerySelector("span")!.TextContent);
        var action = notice.QuerySelector("a")!;
        Assert.Equal("Change in Profile", action.TextContent);
        Assert.Equal("/profile?tab=community", action.GetAttribute("href"));
    }

    [Fact]
    public void US4_AS5_a_participant_in_no_band_sees_the_minimum()
    {
        // Taking part with no goal: no counted result, so in no band.
        var id = _authorization.SignIn("RegisteredUser");
        Assert.True(PublicDisplayName.TryCreate("Bohdan", out var name, out _));
        _community.AddAccount(new AccountId(id), Role.RegisteredUser, new CommunityParticipation(true, name));

        var cut = RenderPage();

        Assert.Equal(
            "You take part as Bohdan · not in a band yet: you need at least 10 finalized results in the last 30 days.",
            cut.Find(".ht-notice span").TextContent);
        Assert.DoesNotContain("Bohdan", Rows(cut).Select(row => row.TextContent));
    }

    [Fact]
    public void US4_AS5_a_registered_user_who_does_not_take_part_sees_take_part()
    {
        var id = _authorization.SignIn("RegisteredUser");
        _community.AddAccount(new AccountId(id), Role.RegisteredUser, CommunityParticipation.None);

        var cut = RenderPage();

        var notice = cut.Find(".ht-notice");
        Assert.Equal("You do not take part.", notice.QuerySelector("span")!.TextContent);
        Assert.Equal("Take part", notice.QuerySelector("a")!.TextContent);
        Assert.Equal("/profile?tab=community", notice.QuerySelector("a")!.GetAttribute("href"));
    }

    [Fact]
    public void US4_AS5_an_administrator_gets_no_Notice_and_the_same_bands_and_table()
    {
        var yoga = _catalog.Add(Catalog("Yoga"));
        Participant("Anna K.", 10, yoga.Id);
        var visitorMarkup = RenderPage().Find(".ht-container").InnerHtml;

        _authorization.SignIn("Administrator");
        var cut = RenderPage();

        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal(["Anna K."], Rows(cut)[0].QuerySelector("div")!.TextContent.Split(", "));
        Assert.Equal(
            visitorMarkup.Replace(Notice(visitorMarkup), string.Empty, StringComparison.Ordinal),
            cut.Find(".ht-container").InnerHtml);
    }

    [Fact]
    public void HP_002_the_bands_card_has_its_count_text_and_four_rows_with_the_first_6_names_and_more()
    {
        var yoga = _catalog.Add(Catalog("Yoga"));
        foreach (var name in new[] { "Yuki", "Chen W.", "mila", "Dmytro", "Ewa", "Farid", "Marco R.", "Sara", "Tomás" })
        {
            Participant(name, 8, yoga.Id);
        }

        Participant("Anna K.", 10, yoga.Id);
        Participant("Kai", 4, yoga.Id);

        var cut = RenderPage();

        var card = cut.Find(".ht-grid-2 > section.ht-card");
        Assert.Equal("Consistency Bands", card.QuerySelector("h2.ht-card__title")!.TextContent);
        Assert.Equal("11 participants · names in alphabetical order", card.QuerySelector("p.ht-card__sub")!.TextContent);
        var rows = Rows(cut);
        Assert.Equal(["90%+", "70%+", "50%+", "Below 50%"], rows.Select(row => row.QuerySelector("b")!.TextContent));
        Assert.Equal("Anna K.", rows[0].QuerySelector("div")!.TextContent);
        var seventy = rows[1].QuerySelector("div")!;
        Assert.StartsWith("Chen W., Dmytro, Ewa, Farid, Marco R., mila", seventy.TextContent, StringComparison.Ordinal);
        var more = seventy.QuerySelector("button")!;
        Assert.Equal("+ 3 more", more.TextContent);
        Assert.Equal("false", more.GetAttribute("aria-expanded"));
        var rest = cut.Find("#" + more.GetAttribute("aria-controls"));
        Assert.True(rest.HasAttribute("hidden"));
        Assert.Equal(", Sara, Tomás, Yuki", rest.TextContent);
        Assert.Equal("No one in this band yet.", rows[2].QuerySelector("div.ht-muted")!.TextContent);
        Assert.Equal("Kai", rows[3].QuerySelector("div")!.TextContent);
    }

    [Fact]
    public void HP_002_with_no_participant_every_band_reads_no_one_in_this_band_yet()
    {
        var cut = RenderPage();

        Assert.Equal("0 participants · names in alphabetical order", cut.Find(".ht-grid-2 > section.ht-card p.ht-card__sub").TextContent);
        Assert.All(Rows(cut), row => Assert.Equal("No one in this band yet.", row.QuerySelector("div.ht-muted")!.TextContent));
    }

    [Fact]
    public void HP_002_how_bands_work_lists_the_four_rules_in_order()
    {
        var cut = RenderPage();

        var card = cut.Find(".ht-grid-2 > aside.ht-card");
        Assert.Equal("How bands work", card.QuerySelector("h2.ht-card__title")!.TextContent);
        var rules = card.QuerySelectorAll(".ht-goal").Select(rule => rule.TextContent).ToList();
        Assert.Equal(4, rules.Count);
        Assert.Equal(
            "Your band shows how many of your finalized results were met over the last 30 days, across your goals on catalog habits.",
            rules[0]);
        Assert.Equal(
            [
                "You need at least 10 finalized results in that time to appear.",
                "Bands show how well people keep their own commitments, not how hard those are.",
                "No ranks: names are listed alphabetically. Goals, records and notes are never shown.",
            ],
            rules.Skip(1));
    }

    [Fact]
    public void HP_002_the_performance_table_lists_every_Published_habit_in_name_order_with_an_insufficient_row()
    {
        var yoga = _catalog.Add(Catalog("Yoga"));
        _catalog.Add(Catalog("Walking"));
        _catalog.Add(Catalog("Rowing", CatalogHabitState.Draft));
        var reading = _catalog.Add(Catalog("Reading"));
        for (var i = 1; i <= 5; i++)
        {
            var owner = Participant($"Contributor {i}", 10, yoga.Id);
            Daily(owner, reading.Id, 5);
        }

        var cut = RenderPage();

        var section = cut.Find("section.ht-section");
        Assert.Equal("Catalog habit performance", section.QuerySelector(".ht-section__head h2")!.TextContent);
        Assert.Equal(
            "Combined results of participants with goals based on each catalog habit. Shown only with 5 or more contributors.",
            section.QuerySelector("p.ht-muted")!.TextContent);
        var table = section.QuerySelector("table.ht-table")!;
        Assert.Equal("Catalog habit performance", table.GetAttribute("aria-label"));
        var headers = table.QuerySelectorAll("thead th");
        Assert.Equal(["Catalog habit", "Band", "Contributors"], headers.Select(th => th.TextContent));
        Assert.All(headers, th => Assert.Equal("col", th.GetAttribute("scope")));
        var rows = table.QuerySelectorAll("tbody tr");
        Assert.Equal(["Reading", "Walking", "Yoga"], rows.Select(row => row.QuerySelector("td b")!.TextContent));
        Assert.Equal(
            [("50%+", "5 contributors"), ("Insufficient community data", "fewer than 5"), ("90%+", "5 contributors")],
            rows.Select(row => (row.Children[1].TextContent, row.Children[2].TextContent)));
        Assert.Equal("ht-num", rows[0].Children[1].QuerySelector("span")!.ClassName);
        Assert.Equal("ht-muted", rows[1].Children[1].QuerySelector("span")!.ClassName);
    }

    [Fact]
    public void HP_002_with_no_Published_habit_no_catalog_habits_yet_replaces_the_table()
    {
        _catalog.Add(Catalog("Rowing", CatalogHabitState.Draft));

        var cut = RenderPage();

        Assert.Empty(cut.FindAll("table"));
        Assert.Equal("No catalog habits yet.", cut.Find("section.ht-section .ht-card p.ht-card__sub").TextContent);
    }

    [Fact]
    public void HP_008_no_percentage_count_of_results_or_streak_of_a_participant_appears()
    {
        var yoga = _catalog.Add(Catalog("Yoga"));
        Participant("Anna K.", 9, yoga.Id);

        var cut = RenderPage();

        Assert.DoesNotContain("90% (", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("9 of 10", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("streak", cut.Markup, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The visitor's Notice markup inside the page container.</summary>
    private static string Notice(string containerMarkup)
    {
        var start = containerMarkup.IndexOf("<div class=\"ht-notice\"", StringComparison.Ordinal);
        var end = containerMarkup.IndexOf("</div>", start, StringComparison.Ordinal) + "</div>".Length;
        return containerMarkup[start..end];
    }

    [Fact]
    public void R_17_a_Deactivated_registered_user_gets_the_forced_navigation()
    {
        var id = _authorization.SignIn("RegisteredUser");
        this.DeactivateAccount(id);

        RenderPage();

        this.AssertSessionEnded();
    }
}
