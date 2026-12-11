using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using HT.Ui.Account;
using HT.Ui.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// Slice 9 T045 (US1-AS14, HP-003, HP-007; design/pages/PageProfile, "Slice 9 state"): the Profile's Community tab over
/// the real use cases and the fakes, read at Monday 30 November 2026, 12:00 UTC. The tabs read Account · Community · Goal
/// history · Custom habits; the left card is the participation form; the right card "What others can see" has its three
/// lines, then "Your band now" with the band in a <c>.ht-num</c> element, "Your band now" with the whole "Not in a band
/// yet: …" sentence, or "You do not take part." alone. An administrator's Profile has no Tabs and ignores the tab. The
/// page's session service is never called on this tab, so it is registered without its Identity services.
/// </summary>
public sealed class ProfilePageCommunityTests : BunitContext
{
    private const string NotInABandYet = "Not in a band yet: you need at least 10 finalized results in the last 30 days.";

    private static readonly HabitId Reading = new(Guid.Parse("5d2c3b4a-0000-4000-8000-0000000000c1"));

    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeCommunityStore _community;

    public ProfilePageCommunityTests()
    {
        _authorization = AddAuthorization();
        this.AddMcpAccess();
        this.AddCatalog();
        this.AddCustomHabits();
        _community = this.AddCommunity();
        Services.AddSingleton(provider => new AccountService(
            provider.GetRequiredService<IAccountStore>(), provider.GetRequiredService<TimeProvider>(), InstallationTimeZone.From(null)));
        Services.AddSingleton(new AccountSession(null!, null!));
        ((FakeTimeProvider)Services.GetRequiredService<TimeProvider>()).SetUtcNow(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero));
    }

    private AccountId SignInUser(CommunityParticipation? participation = null)
    {
        var id = new AccountId(_authorization.SignIn("RegisteredUser"));
        _community.AddAccount(id, Role.RegisteredUser, participation ?? CommunityParticipation.None);
        return id;
    }

    private static PublicDisplayName NameOf(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out _));
        return name;
    }

    /// <summary>A daily yes/no goal on a catalog habit (UTC) from <paramref name="start"/>, with Yes on each date of the range.</summary>
    private void AddDailyGoal(AccountId owner, DateOnly start, DateOnly firstYes, DateOnly lastYes)
    {
        var fields = new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        };
        Assert.True(GoalTarget.TryCreate(fields, out var target, out _));
        var goal = new Goal(new GoalId(Guid.NewGuid()), owner, new GoalHabit(Reading, HabitKind.Catalog), start, null,
            new GoalAttempt(1, start), [new GoalSettingsVersion(new GoalSettings(target, NamedTimeZone.Utc), start)]);
        var yes = RecordValue.FromAnswer(YesNoAnswer.Yes);
        var records = Enumerable.Range(0, lastYes.DayNumber - firstYes.DayNumber + 1)
            .Select(i => new GoalRecord(new RecordId(Guid.NewGuid()), firstYes.AddDays(i), yes))
            .ToList();
        _community.AddGoal(owner, goal, records, GoalExemptions.None);
    }

    private IRenderedComponent<Profile> RenderAt(string address)
    {
        Services.GetRequiredService<BunitNavigationManager>().NavigateTo(address);
        return Render<Profile>();
    }

    private static (string Text, string? Href, string? Current)[] TabsOf(IRenderedComponent<Profile> cut)
    {
        var nav = cut.Find("nav.ht-tabs");
        Assert.Equal("Profile sections", nav.GetAttribute("aria-label"));
        return nav.QuerySelectorAll("a.ht-tab").Select(a => (a.TextContent, a.GetAttribute("href"), a.GetAttribute("aria-current"))).ToArray();
    }

    /// <summary>The right card's lines after its title.</summary>
    private static string[] OthersSee(IRenderedComponent<Profile> cut)
    {
        var card = cut.Find(".ht-tabs + .ht-grid-2 > section.ht-card:last-child");
        Assert.Equal("What others can see", card.QuerySelector("h2.ht-card__title")!.TextContent);
        return card.QuerySelectorAll("div.ht-goal").Select(d => d.TextContent.Trim()).ToArray();
    }

    private static readonly string[] Lines =
    [
        "Your public name in one Consistency Band",
        "An anonymous share in catalog habit statistics",
        "Never: your goals, records, notes or custom habits",
    ];

    [Fact]
    public void HP_003_the_tabs_read_Account_Community_Goal_history_Custom_habits_with_Community_current()
    {
        SignInUser();

        var cut = RenderAt("/profile?tab=community");

        Assert.Equal(
            [
                ("Account", "/profile", null), ("Community", "/profile?tab=community", "page"),
                ("Goal history", "/profile?tab=history", null), ("Custom habits", "/profile?tab=custom-habits", null),
            ],
            TabsOf(cut));
        Assert.Single(cut.FindAll(".ht-tabs + .ht-grid-2 > section.ht-card:first-child > form"));
        Assert.DoesNotContain("Change password", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void A_new_account_sees_the_Toggle_off_the_field_empty_and_You_do_not_take_part()
    {
        SignInUser();

        var cut = RenderAt("/profile?tab=community");

        Assert.False(cut.Find("#community-takes-part").HasAttribute("checked"));
        Assert.True(string.IsNullOrEmpty(cut.Find("#community-name").GetAttribute("value")));
        Assert.Equal([.. Lines, "You do not take part."], OthersSee(cut));
        Assert.DoesNotContain("Your band now", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll(".ht-num"));
    }

    [Fact]
    public void A_former_participant_sees_the_kept_name_and_You_do_not_take_part()
    {
        SignInUser(new CommunityParticipation(false, NameOf("Anna K.")));

        var cut = RenderAt("/profile?tab=community");

        Assert.Equal("Anna K.", cut.Find("#community-name").GetAttribute("value"));
        Assert.Equal([.. Lines, "You do not take part."], OthersSee(cut));
    }

    [Fact]
    public void A_participant_in_a_band_sees_Your_band_now_with_the_band_in_a_number_element()
    {
        var owner = SignInUser(new CommunityParticipation(true, NameOf("Anna K.")));
        AddDailyGoal(owner, new DateOnly(2026, 11, 18), new DateOnly(2026, 11, 18), new DateOnly(2026, 11, 26));

        var cut = RenderAt("/profile?tab=community");

        Assert.True(cut.Find("#community-takes-part").HasAttribute("checked"));
        var line = cut.Find(".ht-tabs + .ht-grid-2 > section.ht-card:last-child > div.ht-goal:last-child");
        Assert.Equal("Your band now", line.QuerySelector(".ht-muted")!.TextContent);
        Assert.Equal("90%+", line.QuerySelector(".ht-num")!.TextContent);
        Assert.Equal(Lines, OthersSee(cut)[..3]);
        Assert.DoesNotContain("You do not take part.", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void A_participant_in_no_band_sees_Your_band_now_with_the_whole_sentence_and_no_number_element()
    {
        var owner = SignInUser(new CommunityParticipation(true, NameOf("Bohdan")));
        AddDailyGoal(owner, new DateOnly(2026, 11, 19), new DateOnly(2026, 11, 19), new DateOnly(2026, 11, 27));

        var cut = RenderAt("/profile?tab=community");

        var line = cut.Find(".ht-tabs + .ht-grid-2 > section.ht-card:last-child > div.ht-goal:last-child");
        Assert.Equal("Your band now", line.QuerySelector(".ht-muted")!.TextContent);
        Assert.Equal(NotInABandYet, line.QuerySelector("p.ht-card__sub")!.TextContent);
        Assert.Empty(cut.FindAll(".ht-num"));
    }

    [Fact]
    public void After_taking_part_the_page_shows_the_Notice_the_stored_values_and_Your_band_now()
    {
        var owner = SignInUser();
        var cut = RenderAt("/profile?tab=community");

        cut.Find("#community-takes-part").Change(true);
        cut.Find("#community-name").Change("  Anna K.  ");
        cut.Find("form").Submit();

        Assert.Equal("You take part in community comparison.", cut.Find("form > .ht-notice").TextContent.Trim());
        Assert.Equal("Anna K.", cut.Find("#community-name").GetAttribute("value"));
        Assert.True(cut.Find("#community-takes-part").HasAttribute("checked"));
        var line = cut.Find(".ht-tabs + .ht-grid-2 > section.ht-card:last-child > div.ht-goal:last-child");
        Assert.Equal("Your band now", line.QuerySelector(".ht-muted")!.TextContent);
        Assert.Equal(NotInABandYet, line.QuerySelector("p.ht-card__sub")!.TextContent);
        Assert.Equal(new CommunityParticipation(true, NameOf("Anna K.")), _community.ParticipationOf(owner));
    }

    [Fact]
    public void After_turning_off_the_page_shows_the_Notice_the_kept_name_and_You_do_not_take_part()
    {
        var owner = SignInUser(new CommunityParticipation(true, NameOf("Anna K.")));
        var cut = RenderAt("/profile?tab=community");

        cut.Find("#community-takes-part").Change(false);
        cut.Find("form").Submit();

        Assert.Equal("You no longer take part. Your private history stays.", cut.Find("form > .ht-notice").TextContent.Trim());
        Assert.Equal("Anna K.", cut.Find("#community-name").GetAttribute("value"));
        Assert.False(cut.Find("#community-takes-part").HasAttribute("checked"));
        Assert.Equal([.. Lines, "You do not take part."], OthersSee(cut));
        Assert.Equal(new CommunityParticipation(false, NameOf("Anna K.")), _community.ParticipationOf(owner));
    }

    [Fact]
    public void The_Account_tab_shows_no_Community_content()
    {
        SignInUser();

        var cut = RenderAt("/profile");

        Assert.Equal("page", TabsOf(cut)[0].Current);
        Assert.Equal("Account", cut.Find("h2.ht-card__title").TextContent);
        Assert.DoesNotContain("What others can see", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(0, _community.ParticipationReads);
    }

    [Fact]
    public void An_administrators_Profile_ignores_the_tab_and_keeps_its_Account_content_without_Tabs()
    {
        var id = new AccountId(_authorization.SignIn("Administrator", "admin@example.com"));
        _community.AddAccount(id, Role.Administrator, CommunityParticipation.None);

        var cut = RenderAt("/profile?tab=community");

        Assert.Empty(cut.FindAll(".ht-tabs"));
        Assert.Equal("Account", cut.Find("h2.ht-card__title").TextContent);
        Assert.DoesNotContain("Community", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Take part in community comparison", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(0, _community.ParticipationReads);
    }

    [Fact]
    public void R_17_a_Deactivated_registered_user_gets_the_forced_navigation()
    {
        var id = SignInUser();
        this.DeactivateAccount(id.Value);

        var cut = RenderAt("/profile?tab=community");

        this.AssertSessionEnded("http://localhost/profile?tab=community");
        Assert.Empty(cut.FindAll("form"));
    }

    /// <summary>
    /// The account is deactivated after the profile read (1), before the custom habits (2), or after those, before the
    /// goal history or the participation (3): each of those reads ends the session too, and the page renders nothing,
    /// so the Account card's forms read nothing more.
    /// </summary>
    [Theory]
    [InlineData("/profile?tab=custom-habits", 2)]
    [InlineData("/profile?tab=history", 3)]
    [InlineData("/profile?tab=community", 3)]
    public void R_17_a_Deactivated_registered_user_gets_the_forced_navigation_on_a_later_read(string address, int find)
    {
        var id = SignInUser();
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateBeforeFind(id, find);

        var cut = RenderAt(address);

        this.AssertSessionEnded("http://localhost" + address);
        Assert.Empty(cut.FindAll("form"));
        Assert.Empty(cut.FindAll("table"));
        Assert.DoesNotContain("What others can see", cut.Markup, StringComparison.Ordinal);
    }

    /// <summary>
    /// The account is deactivated after the save (1), before the participation is read again (2): the session ends and the
    /// page keeps the participation last read, so the Community tab does not fall back to the Account card.
    /// </summary>
    [Fact]
    public void R_17_a_Deactivated_registered_user_gets_the_forced_navigation_when_the_participation_is_read_after_a_save()
    {
        var owner = SignInUser();
        var cut = RenderAt("/profile?tab=community");
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateBeforeFind(owner, 2);

        cut.Find("#community-takes-part").Change(true);
        cut.Find("#community-name").Change("Anna K.");
        cut.Find("form").Submit();

        this.AssertSessionEnded("http://localhost/profile?tab=community");
        Assert.Contains("What others can see", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Change password", cut.Markup, StringComparison.Ordinal);
    }

    /// <summary>
    /// The account is deactivated after the name change (1), before the profile is read again (2): the session ends and
    /// no cookie is re-issued (the page's session service has no Identity services here, so a call would throw).
    /// </summary>
    [Fact]
    public void R_17_a_Deactivated_registered_user_gets_the_forced_navigation_when_the_profile_is_read_after_a_name_change()
    {
        var owner = SignInUser();
        var cut = RenderAt("/profile");
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateBeforeFind(owner, 2);

        cut.Find("#profile-name").Change("Ana Lee");
        cut.FindAll("form").Single(f => f.QuerySelector("#profile-name") is not null).Submit();

        this.AssertSessionEnded("http://localhost/profile");
    }
}
