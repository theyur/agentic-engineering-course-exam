using System.Net;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>
/// US2-AS8, HP-006: the detail page and its Not found page through the real host, for every audience; slice 9 T056
/// (US3-AS12, HP-005): the community card on a Published habit's page, with and without suggestions, for every audience.
/// </summary>
[Collection(HostCollection.Name)]
public sealed class CatalogHabitDetailHostTests(HostFixture host)
{
    private static readonly SemaphoreSlim Arranged = new(1, 1);
    private static (HabitId Published, HabitId Draft, HabitId Unpublished)? _habits;
    private static HabitId? _walking;

    private async Task<(HabitId Published, HabitId Draft, HabitId Unpublished)> HabitsAsync()
    {
        await Arranged.WaitAsync();
        try
        {
            _habits ??= (
                await host.ArrangeCatalogHabitAsync(Definition("Ui-De Reading", description: "Books and articles."), CatalogHabitState.Published,
                    Goals(0, Count(20, "pages", 3, SchedulePeriod.Week))),
                await host.ArrangeCatalogHabitAsync(Definition("Ui-De Draft habit"), CatalogHabitState.Draft),
                await host.ArrangeCatalogHabitAsync(Definition("Ui-De Old habit"), CatalogHabitState.Unpublished));
            return _habits.Value;
        }
        finally
        {
            Arranged.Release();
        }
    }

    private async Task<HttpClient> BrowserAsync(string audience) => audience switch
    {
        "visitor" => host.CreateBrowser(),
        "user" => await host.SignedInBrowserAsync($"ui-de-user-{Guid.NewGuid():N}@example.com", Role.RegisteredUser),
        _ => await host.SignedInBrowserAsync($"ui-de-admin-{Guid.NewGuid():N}@example.com", Role.Administrator),
    };

    [Fact]
    public async Task A_Published_habit_answers_200_with_its_content()
    {
        var habits = await HabitsAsync();
        using var browser = host.CreateBrowser();

        var (status, html) = await browser.GetPageAsync($"/catalog/{habits.Published.Value}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("<h1>Ui-De Reading</h1>", html, StringComparison.Ordinal);
        Assert.Contains("Books and articles.", html, StringComparison.Ordinal);
        Assert.Contains("20 pages, 3 times a week", html, StringComparison.Ordinal);
        Assert.Contains("Register to use this habit", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("visitor")]
    [InlineData("user")]
    [InlineData("admin")]
    public async Task US2_AS8_a_Draft_an_Unpublished_and_an_unknown_habit_show_the_Not_found_page(string audience)
    {
        var habits = await HabitsAsync();
        using var browser = await BrowserAsync(audience);

        foreach (var id in new[] { habits.Draft.Value, habits.Unpublished.Value, Guid.NewGuid() })
        {
            var (status, html) = await browser.GetPageAsync($"/catalog/{id}");

            Assert.Equal(HttpStatusCode.NotFound, status);
            Assert.Contains("Page not found", html, StringComparison.Ordinal);
            Assert.DoesNotContain("Ui-De", html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("visitor")]
    [InlineData("user")]
    [InlineData("admin")]
    public async Task Slice9_US3_AS12_every_audience_sees_the_community_card_on_a_Published_habit_and_none_on_the_Not_found_page(string audience)
    {
        var habits = await HabitsAsync();
        var walking = await WalkingAsync();
        using var browser = await BrowserAsync(audience);

        // "Ui-De Reading" has suggestions; "Ui-De Walking" has none and the user no goals on it: both show the card.
        foreach (var id in new[] { habits.Published, walking })
        {
            var (status, raw) = await browser.GetPageAsync($"/catalog/{id.Value}");
            var html = WebUtility.HtmlDecode(raw);

            Assert.Equal(HttpStatusCode.OK, status);
            Assert.Contains("<div class=\"ht-grid-2\">", html, StringComparison.Ordinal);
            Assert.Contains("<div class=\"ht-eyebrow\">Community · last 30 days</div>", html, StringComparison.Ordinal);
            Assert.Contains("<h2 class=\"ht-card__title\">Catalog habit performance</h2>", html, StringComparison.Ordinal);
            // No participant has goals on these habits, so both are below 5 contributors.
            Assert.Contains("<span class=\"ht-muted\">Insufficient community data</span>", html, StringComparison.Ordinal);
            Assert.Contains(
                "<p class=\"ht-card__sub\">Combined results of people who opted in and have goals on this habit. Shown only with 5 or more contributors.</p>",
                html, StringComparison.Ordinal);
            Assert.DoesNotContain("fewer than 5", html, StringComparison.Ordinal);
        }

        foreach (var id in new[] { habits.Draft.Value, habits.Unpublished.Value, Guid.NewGuid() })
        {
            var (status, html) = await browser.GetPageAsync($"/catalog/{id}");

            Assert.Equal(HttpStatusCode.NotFound, status);
            Assert.DoesNotContain("Catalog habit performance", html, StringComparison.Ordinal);
            Assert.DoesNotContain("This catalog habit does not exist.", html, StringComparison.Ordinal);
        }
    }

    /// <summary>A Published habit without suggested starting goals, arranged once.</summary>
    private async Task<HabitId> WalkingAsync()
    {
        await Arranged.WaitAsync();
        try
        {
            return _walking ??= await host.ArrangeCatalogHabitAsync(Definition("Ui-De Walking"), CatalogHabitState.Published);
        }
        finally
        {
            Arranged.Release();
        }
    }

    [Fact]
    public async Task An_address_that_is_no_identifier_is_not_found()
    {
        using var browser = host.CreateBrowser();

        var (status, html) = await browser.GetPageAsync("/catalog/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
    }
}
