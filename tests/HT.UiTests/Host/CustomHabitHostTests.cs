using System.Net;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

/// <summary>US4-AS15, HP-007, HP-015: who reaches My custom habits and the custom habit page, through the real host.</summary>
[Collection(HostCollection.Name)]
public sealed class CustomHabitHostTests(HostFixture host)
{
    private const string HabitName = "Ui-Ch Cold shower";

    public static TheoryData<string> Addresses => new("/custom-habits", "/custom-habits/new", "/custom-habits/{id}");

    private static string Email(string who) => $"ui-ch-{who}-{Guid.NewGuid():N}@example.com";

    /// <summary>The address, with the identifier of a habit of a new owner for the edit address.</summary>
    private async Task<string> AddressAsync(string template)
    {
        if (!template.Contains("{id}", StringComparison.Ordinal))
        {
            return template;
        }

        var owner = await host.CreateAccountAsync(Email("owner"), "walking42");
        var id = await host.ArrangeCustomHabitAsync(owner.Id, Definition(HabitName, Category.Body));
        return template.Replace("{id}", id.Value.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Addresses))]
    public async Task US4_AS15_an_anonymous_visitor_is_sent_to_sign_in(string template)
    {
        var address = await AddressAsync(template);
        using var browser = host.CreateBrowser();

        using var response = await browser.GetAsync(new Uri(address, UriKind.Relative));
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://localhost/sign-in?returnUrl=" + Uri.EscapeDataString(address), response.RedirectTarget(browser));
        Assert.DoesNotContain(HabitName, html, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Addresses))]
    public async Task US4_AS15_an_administrator_gets_the_Not_found_page(string template)
    {
        var address = await AddressAsync(template);
        using var browser = await host.SignedInBrowserAsync(Email("admin"), Role.Administrator);

        var (status, html) = await browser.GetPageAsync(address);

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.DoesNotContain(HabitName, html, StringComparison.Ordinal);
        Assert.DoesNotContain("custom habit</h1>", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("another user's")]
    [InlineData("deleted")]
    [InlineData("unknown")]
    public async Task US4_AS15_a_habit_that_is_not_the_owners_gives_the_Not_found_page(string which)
    {
        var signedIn = await host.SignedInAccountAsync(Email("user"), Role.RegisteredUser);
        using var browser = signedIn.Browser;
        var owner = signedIn.Account;
        HabitId id;
        switch (which)
        {
            case "another user's":
                var other = await host.CreateAccountAsync(Email("other"), "walking42");
                id = await host.ArrangeCustomHabitAsync(other.Id, Definition(HabitName, Category.Body));
                break;
            case "deleted":
                id = await host.ArrangeCustomHabitAsync(owner, Definition(HabitName, Category.Body));
                await host.DeleteCustomHabitAsync(owner, id);
                break;
            default:
                id = new HabitId(Guid.NewGuid());
                break;
        }

        var (status, html) = await browser.GetPageAsync($"/custom-habits/{id.Value}");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("Page not found", html, StringComparison.Ordinal);
        Assert.DoesNotContain(HabitName, html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_owner_gets_their_habit_the_list_and_the_new_form()
    {
        var signedIn = await host.SignedInAccountAsync(Email("owner"), Role.RegisteredUser);
        using var browser = signedIn.Browser;
        var owner = signedIn.Account;
        var id = await host.ArrangeCustomHabitAsync(owner, Definition(HabitName, Category.Body, icon: "droplet"));

        var (editStatus, edit) = await browser.GetPageAsync($"/custom-habits/{id.Value}");
        var (listStatus, list) = await browser.GetPageAsync("/custom-habits");
        var (newStatus, created) = await browser.GetPageAsync("/custom-habits/new");

        Assert.Equal(HttpStatusCode.OK, editStatus);
        Assert.Contains("<h1>Edit custom habit</h1>", edit, StringComparison.Ordinal);
        Assert.Contains($"value=\"{HabitName}\"", edit, StringComparison.Ordinal);
        Assert.Contains(">Delete</button>", edit, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, listStatus);
        Assert.Contains("<h1>Habit catalog</h1>", list, StringComparison.Ordinal);
        Assert.Contains($"<h3 class=\"ht-habit__name\">{HabitName}</h3>", list, StringComparison.Ordinal);
        Assert.Contains($"href=\"/custom-habits/{id.Value}\"", list, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, newStatus);
        Assert.Contains("<h1>New custom habit</h1>", created, StringComparison.Ordinal);
        Assert.DoesNotContain(">Delete</button>", created, StringComparison.Ordinal);
    }

    private const string PrivacyLine =
        "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or email. "
        + "An administrator may publish an independent copy; your habit and goals stay private.";

    private static string SuggestButton(string name) =>
        $"aria-haspopup=\"dialog\" aria-label=\"Suggest {name} for catalog\">Suggest for catalog</button>";

    /// <summary>The prerendered card of the habit named <paramref name="name"/> on My custom habits.</summary>
    private static string Card(string html, string name)
    {
        var at = html.IndexOf($"<h3 class=\"ht-habit__name\">{name}</h3>", StringComparison.Ordinal);
        Assert.True(at >= 0, $"No card for {name}.");
        var start = html.LastIndexOf("<article", at, StringComparison.Ordinal);
        var end = html.IndexOf("</article>", at, StringComparison.Ordinal);
        return html[start..end];
    }

    [Fact]
    public async Task Slice_10_HP_001_a_suggested_habit_shows_Suggested_and_no_action_and_a_never_suggested_one_shows_the_action()
    {
        const string suggestedName = "Ui-Ch Suggested shower";
        const string neverName = "Ui-Ch Never suggested bath";
        var signedIn = await host.SignedInAccountAsync(Email("suggest"), Role.RegisteredUser);
        using var browser = signedIn.Browser;
        var owner = signedIn.Account;
        var suggested = await host.ArrangeCustomHabitAsync(owner, Definition(suggestedName, Category.Body, icon: "droplet"));
        var never = await host.ArrangeCustomHabitAsync(owner, Definition(neverName, Category.Body));
        await host.SuggestCustomHabitAsync(owner, suggested, "Many of my friends try this.");

        var (listStatus, list) = await browser.GetPageAsync("/custom-habits");
        var (suggestedStatus, suggestedPage) = await browser.GetPageAsync($"/custom-habits/{suggested.Value}");
        var (neverStatus, neverPage) = await browser.GetPageAsync($"/custom-habits/{never.Value}");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (listStatus, suggestedStatus, neverStatus));
        var suggestedCard = Card(list, suggestedName);
        Assert.Contains(
            "<span class=\"ht-chip ht-chip--strong\">Private</span><span class=\"ht-chip\" tabindex=\"-1\">Suggested</span></div>",
            suggestedCard, StringComparison.Ordinal);
        Assert.DoesNotContain("Suggest for catalog", suggestedCard, StringComparison.Ordinal);
        var neverCard = Card(list, neverName);
        Assert.Contains(SuggestButton(neverName), neverCard, StringComparison.Ordinal);
        Assert.Contains("<span class=\"ht-chip ht-chip--strong\">Private</span></div>", neverCard, StringComparison.Ordinal);

        Assert.Contains("<div class=\"ht-inline ht-head-tags\"><span class=\"ht-chip\" tabindex=\"-1\">Suggested</span></div>", suggestedPage, StringComparison.Ordinal);
        Assert.DoesNotContain("Suggest for catalog</button>", suggestedPage, StringComparison.Ordinal);
        Assert.Contains(PrivacyLine, suggestedPage, StringComparison.Ordinal);
        Assert.Contains(SuggestButton(neverName), neverPage, StringComparison.Ordinal);
        Assert.DoesNotContain("ht-head-tags", neverPage, StringComparison.Ordinal);
        Assert.Contains(PrivacyLine, neverPage, StringComparison.Ordinal);
        // The suggestion leaves the custom habit as it is (FR-004).
        Assert.Contains($"value=\"{suggestedName}\"", suggestedPage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Slice_10_HP_003_the_New_page_has_the_privacy_line_and_no_Suggest_for_catalog()
    {
        using var browser = await host.SignedInBrowserAsync(Email("new"), Role.RegisteredUser);

        var (status, html) = await browser.GetPageAsync("/custom-habits/new");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains(PrivacyLine, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Suggest for catalog", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Slice_10_HP_006_an_anonymous_visitor_on_suggest_1_is_sent_to_sign_in()
    {
        var address = await AddressAsync("/custom-habits/{id}") + "?suggest=1";
        using var browser = host.CreateBrowser();

        using var response = await browser.GetAsync(new Uri(address, UriKind.Relative));
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://localhost/sign-in?returnUrl=" + Uri.EscapeDataString(address), response.RedirectTarget(browser));
        Assert.DoesNotContain(HabitName, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Suggest for catalog", html, StringComparison.Ordinal);
    }
}
