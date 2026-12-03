using Bunit;
using Bunit.TestDoubles;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// Slice 1 US5-AS8, AS9, HP-011, amended by slice 2 HP-012 (US5-AS2): the visitor Home shows the hero with
/// "Register free" and "Browse the catalog", "How it works" and "Popular in the catalog", and, since slice 6 HP-004, the
/// hero's example GoalStats card, and, since slice 9 HP-004 (US4-AS6), the last section "Community" with the band summary,
/// and nothing else.
/// </summary>
public sealed class HomeVisitorTests : BunitContext
{
    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeCatalogHabitStore _store;

    public HomeVisitorTests()
    {
        _authorization = AddAuthorization();
        _store = this.AddCatalog();
    }

    [Fact]
    public void US5_AS8_the_hero_has_the_headline_its_sentence_register_free_and_the_privacy_line()
    {
        var cut = Render<Home>();

        Assert.Equal("Keep the habits you choose", cut.Find(".ht-hero h1").TextContent);
        Assert.Equal(
            "Set a goal to build or reduce a habit, record what really happened, and see how consistent you are over time.",
            cut.Find(".ht-hero__text").TextContent);
        Assert.Equal("Your goals and notes stay private. Community comparison is opt-in.", cut.Find(".ht-hero__fine").TextContent);
    }

    [Fact]
    public void HP_012_the_hero_buttons_are_register_free_and_browse_the_catalog()
    {
        var cut = Render<Home>();

        var buttons = cut.FindAll(".ht-hero__cta a, .ht-hero__cta button");
        Assert.Equal(["Register free", "Browse the catalog"], buttons.Select(b => b.TextContent));
        Assert.Equal(["/register", "/catalog"], buttons.Select(b => b.GetAttribute("href")));
        Assert.Contains("ht-btn--primary", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
    }

    [Fact]
    public void US5_AS8_the_three_how_it_works_steps_follow_the_hero()
    {
        var cut = Render<Home>();

        // Slice 9 (T064, on purpose): the section "Community" is now the last one, also with no Published habit.
        Assert.Equal(["How it works", "Community"], cut.FindAll(".ht-section__head h2").Select(h => h.TextContent));
        var steps = cut.FindAll(".ht-step");
        Assert.Equal(["1", "2", "3"], steps.Select(s => s.QuerySelector(".ht-step__n")!.TextContent));
        Assert.Equal(["Pick a habit", "Record what happened", "See your consistency"], steps.Select(s => s.QuerySelector("h3")!.TextContent));
        Assert.Equal(
            [
                "Start from the catalog or write your own. Choose build or reduce.",
                "Yes/no, a count or minutes. Partial progress is kept. You have 48 hours to add late records.",
                "Streaks and a clear percentage, like 90% (18 of 20).",
            ],
            steps.Select(s => s.QuerySelector("p")!.TextContent));
    }

    /// <summary>
    /// Amended by slice 6 HP-004: the example card is part of the hero, not of the catalog preview, so only the
    /// catalog preview is absent. Slice 9 (T064, on purpose): the community parts are no longer absent; the section
    /// "Community" shows with or without Published habits (HP-004).
    /// </summary>
    [Theory]
    [InlineData("Popular in the catalog")]
    [InlineData("See all")]
    public void US5_AS8_HP_012_with_no_Published_habit_nothing_else_from_the_preview_is_shown(string absent)
    {
        _store.Add(Catalog("Hv Draft", CatalogHabitState.Draft));
        _store.Add(Catalog("Hv Unpublished", CatalogHabitState.Unpublished));

        var cut = Render<Home>();

        Assert.DoesNotContain(absent, cut.Markup.Replace("Community comparison is opt-in.", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.Empty(cut.FindAll(".ht-habit, .ht-grid-4"));
        Assert.Single(cut.FindAll(".ht-bands"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HP_004_the_hero_has_the_example_goal_card_with_its_texts_and_21_cells(bool withPublishedHabits)
    {
        if (withPublishedHabits)
        {
            _store.Add(Catalog("Hv Reading"));
        }

        var cut = Render<Home>();

        var card = cut.Find(".ht-hero .ht-hero__inner > section.ht-card");
        Assert.Equal("Example goal", card.QuerySelector(".ht-eyebrow")!.TextContent);
        Assert.Equal("Yoga, 3 days a week", card.QuerySelector("h2.ht-card__title")!.TextContent);
        Assert.Equal(
            ["90% (18 of 20)", "6", "11"],
            card.QuerySelectorAll(".ht-stat__value").Select(v => v.TextContent));
        Assert.Equal(
            ["Consistency", "Streak, commitments", "Longest, commitments"],
            card.QuerySelectorAll(".ht-stat__label").Select(l => l.TextContent));
        var strip = card.QuerySelector(".ht-strip")!;
        Assert.Equal("img", strip.GetAttribute("role"));
        var cells = strip.QuerySelectorAll(".ht-strip__cell");
        Assert.Equal(21, cells.Length);
        Assert.Equal(
            [.. Enumerable.Repeat("ht-cell--met", 11), "ht-cell--missed", "ht-cell--met", "ht-cell--failed", .. Enumerable.Repeat("ht-cell--met", 6), "ht-cell--pending"],
            cells.Select(c => c.ClassList.Single(name => name.StartsWith("ht-cell--", StringComparison.Ordinal))));
        Assert.Equal(
            ["Met", "Failed", "Missed", "Excused", "Paused", "Pending"],
            card.QuerySelectorAll(".ht-legend span").Select(s => s.TextContent));
    }

    [Fact]
    public void HP_012_popular_in_the_catalog_follows_how_it_works_with_four_visitor_cards_and_see_all()
    {
        _store.Add(Catalog("Hv Yoga", category: Category.Body, icon: "dumbbell"));
        var reading = _store.Add(Catalog("Hv Reading", description: "Books and articles.",
            goals: Goals(0, Count(20, "pages", 3, SchedulePeriod.Week))));
        _store.Add(Catalog("Hv Sweets", category: Category.Health, intent: Intent.Reduce, icon: "candy"));
        _store.Add(Catalog("Hv Journaling"));
        _store.Add(Catalog("Hv Walking"));
        _store.Add(Catalog("Hv Breathing", CatalogHabitState.Draft));

        var cut = Render<Home>();

        Assert.Equal(["How it works", "Popular in the catalog", "Community"], cut.FindAll(".ht-section__head h2").Select(h => h.TextContent));
        var seeAll = cut.Find(".ht-section__head a");
        Assert.Equal("See all 5 →", seeAll.TextContent);
        Assert.Equal("/catalog", seeAll.GetAttribute("href"));
        var cards = cut.FindAll(".ht-grid-4 .ht-habit");
        Assert.Equal(["Hv Journaling", "Hv Reading", "Hv Sweets", "Hv Walking"], cards.Select(c => c.QuerySelector(".ht-habit__name")!.TextContent));
        var card = cards[1];
        Assert.Equal(["Mind", "Build"], card.QuerySelectorAll(".ht-habit__tags .ht-chip").Select(t => t.TextContent));
        Assert.Equal("Suggested starting goal: 20 pages, 3 times a week", card.QuerySelector(".ht-habit__start")!.TextContent);
        var details = Assert.Single(card.QuerySelectorAll(".ht-habit__actions a"));
        Assert.Equal("See details", details.TextContent);
        Assert.Equal($"/catalog/{reading.Id.Value}", details.GetAttribute("href"));
        Assert.Null(cards[0].QuerySelector(".ht-habit__start"));
    }

    [Fact]
    public void HP_012_fewer_than_four_Published_habits_are_all_shown()
    {
        _store.Add(Catalog("Hv Reading"));
        _store.Add(Catalog("Hv Yoga"));

        var cut = Render<Home>();

        Assert.Equal(2, cut.FindAll(".ht-grid-4 .ht-habit").Count);
        Assert.Equal("See all 2 →", cut.Find(".ht-section__head a").TextContent);
    }

    [Fact]
    public void HP_009_a_signed_in_user_does_not_get_the_visitor_home()
    {
        _store.Add(Catalog("Hv Reading"));
        _authorization.SetAuthorized("ana@example.com");

        var cut = Render<Home>();

        Assert.Empty(cut.FindAll(".ht-hero"));
        Assert.DoesNotContain("Register free", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Popular in the catalog", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Open Consistency Bands", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll(".ht-bands"));
    }

    [Fact]
    public void US4_AS6_the_last_section_Community_links_to_the_bands_and_shows_the_band_summary_counts()
    {
        var yoga = _store.Add(Catalog("Hv Yoga"));
        var community = this.AddCommunity();
        // 10 counted results each, read at Monday 30 November 2026, 12:00 UTC: Met in 10, 8, 7 and 3 of them.
        foreach (var (name, met) in new[] { ("Hv Anna", 10), ("Hv Chen", 8), ("Hv Dmytro", 7), ("Hv Kai", 3) })
        {
            SeedParticipant(community, yoga.Id, name, met);
        }

        var cut = Render<Home>();

        var section = cut.FindAll("section.ht-section")[^1];
        Assert.Equal("Community", section.QuerySelector(".ht-section__head h2")!.TextContent);
        var open = section.QuerySelector(".ht-section__head a")!;
        Assert.Equal("Open Consistency Bands →", open.TextContent);
        Assert.Equal("/community", open.GetAttribute("href"));
        Assert.Equal(["90%+", "70%+", "50%+", "Below 50%"], section.QuerySelectorAll(".ht-band__name").Select(b => b.TextContent));
        Assert.Equal(
            ["1 participant", "2 participants", "0 participants", "1 participant"],
            section.QuerySelectorAll(".ht-band__count").Select(c => c.TextContent));
        Assert.Equal(
            "Last 30 days · people who opted in · names listed alphabetically, never ranked.",
            section.QuerySelector("p.ht-card__sub")!.TextContent);
        Assert.DoesNotContain("Hv Anna", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void HP_004_the_Community_section_shows_with_no_participant_with_0_participants_each()
    {
        var cut = Render<Home>();

        var section = cut.FindAll("section.ht-section")[^1];
        Assert.Equal("Community", section.QuerySelector(".ht-section__head h2")!.TextContent);
        Assert.Equal(4, section.QuerySelectorAll(".ht-band").Length);
        Assert.All(section.QuerySelectorAll(".ht-band__count"), count => Assert.Equal("0 participants", count.TextContent));
    }

    /// <summary>A participant with one daily yes/no goal on <paramref name="habit"/> from 18 November, Met on its first <paramref name="met"/> of 10 dates; sets the read time.</summary>
    private void SeedParticipant(FakeCommunityStore community, HabitId habit, string name, int met)
    {
        var start = new DateOnly(2026, 11, 18);
        Assert.True(GoalTarget.TryCreate(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        }, out var target, out _));
        Assert.True(PublicDisplayName.TryCreate(name, out var publicName, out _));
        var owner = new AccountId(Guid.NewGuid());
        community.AddAccount(owner, Role.RegisteredUser, new CommunityParticipation(true, publicName));
        var goal = new Goal(new GoalId(Guid.NewGuid()), owner, new GoalHabit(habit, HabitKind.Catalog), start, null,
            new GoalAttempt(1, start), [new GoalSettingsVersion(new GoalSettings(target, NamedTimeZone.Utc), start)]);
        var yes = RecordValue.FromAnswer(YesNoAnswer.Yes);
        community.AddGoal(owner, goal, [.. Enumerable.Range(0, met).Select(day => new GoalRecord(new RecordId(Guid.NewGuid()), start.AddDays(day), yes))], GoalExemptions.None);
        ((FakeTimeProvider)Services.GetRequiredService<TimeProvider>()).SetUtcNow(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero));
    }
}
