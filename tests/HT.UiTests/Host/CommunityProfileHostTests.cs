using System.Net;
using System.Text.RegularExpressions;
using HT.Domain.Accounts;
using Microsoft.Data.SqlClient;

namespace HT.UiTests.Host;

/// <summary>
/// Slice 9 T046 (HP-003, HP-010, SC-001; design/pages/PageProfile, "Slice 9 state"): the Profile's Community tab through
/// the real host on <c>HT-UI</c>. A registered user takes part in three actions (check the Toggle, enter the name, Save)
/// and stops in two (uncheck, Save); a taken name shows its refusal under the field and changes nothing; participation
/// survives sign-out and sign-in; an anonymous POST of the form goes to sign in. Emails start with "ui-cm-" and names with
/// "Ui-Cm" and a fresh suffix; the stored row is read by the account's id only.
/// </summary>
[Collection(HostCollection.Name)]
public sealed partial class CommunityProfileHostTests(HostFixture host)
{
    private const string Path = "/profile?tab=community";
    private const string Password = "walking42";
    private const string NotInABandYet = "Not in a band yet: you need at least 10 finalized results in the last 30 days.";

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static KeyValuePair<string, string> On => new("Input.TakesPart", "true");

    private static KeyValuePair<string, string> Name(string name) => new("Input.PublicDisplayName", name);

    private static bool ToggleIsOn(string html)
    {
        var toggle = TogglePattern().Match(html);
        Assert.True(toggle.Success, "The Toggle is on the page.");
        return CheckedPattern().IsMatch(toggle.Value);
    }

    private static string? NameValueOf(string html)
    {
        var input = NameInputPattern().Match(html);
        Assert.True(input.Success, "The name field is on the page.");
        var value = ValuePattern().Match(input.Value);
        return value.Success ? WebUtility.HtmlDecode(value.Groups["value"].Value) : null;
    }

    private async Task<(bool TakesPart, string? Name, string? Key)> RowAsync(AccountId account)
    {
        await using var connection = new SqlConnection(host.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "SELECT [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey] FROM [AspNetUsers] WHERE [Id] = @id", connection);
        command.Parameters.AddWithValue("@id", account.Value);
        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        return (reader.GetBoolean(0), reader.IsDBNull(1) ? null : reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2));
    }

    private static async Task<string> SaveAsync(HttpClient browser, params KeyValuePair<string, string>[] fields)
    {
        var form = await browser.GetFormAsync(Path, "community");
        using var response = await browser.PostFormAsync(Path, form, fields);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task SC_001_a_new_account_sees_the_Toggle_off_the_field_empty_and_You_do_not_take_part()
    {
        var (browser, _) = await host.SignedInAccountAsync($"ui-cm-new-{Suffix()}@example.com", Role.RegisteredUser);
        using (browser)
        {
            var (status, html) = await browser.GetPageAsync(Path);

            Assert.Equal(HttpStatusCode.OK, status);
            var text = WebUtility.HtmlDecode(html);
            Assert.Contains("<a class=\"ht-tab\" href=\"/profile?tab=community\" aria-current=\"page\">Community</a>", text, StringComparison.Ordinal);
            Assert.False(ToggleIsOn(text));
            Assert.True(string.IsNullOrEmpty(NameValueOf(text)));
            Assert.Contains("<h2 class=\"ht-card__title\">What others can see</h2>", text, StringComparison.Ordinal);
            Assert.Contains("<div class=\"ht-goal\"><span class=\"ht-muted\">You do not take part.</span></div>", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Your band now", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Change password", text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task SC_001_a_registered_user_takes_part_in_three_actions_and_the_next_page_shows_Not_in_a_band_yet_and_the_name()
    {
        var suffix = Suffix();
        var (browser, account) = await host.SignedInAccountAsync($"ui-cm-on-{suffix}@example.com", Role.RegisteredUser);
        using (browser)
        {
            var saved = await SaveAsync(browser, On, Name($"Ui-Cm {suffix} Anna"));

            Assert.Contains("<div class=\"ht-notice\" role=\"status\"><span>You take part in community comparison.</span></div>", saved, StringComparison.Ordinal);
            var (_, html) = await browser.GetPageAsync(Path);
            var text = WebUtility.HtmlDecode(html);
            Assert.True(ToggleIsOn(text));
            Assert.Equal($"Ui-Cm {suffix} Anna", NameValueOf(text));
            Assert.Matches(
                $"""<span class="ht-muted">Your band now</span>\s*<p class="ht-card__sub">{Regex.Escape(NotInABandYet)}</p>""", text);
            Assert.DoesNotContain("You take part in community comparison.", text, StringComparison.Ordinal);
            Assert.Equal((true, $"Ui-Cm {suffix} Anna", $"UI-CM {suffix.ToUpperInvariant()} ANNA"), await RowAsync(account));
        }
    }

    [Fact]
    public async Task SC_001_a_participant_stops_in_two_actions_and_the_name_is_kept()
    {
        var suffix = Suffix();
        var (browser, account) = await host.SignedInAccountAsync($"ui-cm-off-{suffix}@example.com", Role.RegisteredUser);
        using (browser)
        {
            await SaveAsync(browser, On, Name($"Ui-Cm {suffix} Off"));

            // Unchecked, the Toggle posts nothing; the name field still posts the kept name.
            var saved = await SaveAsync(browser, Name($"Ui-Cm {suffix} Off"));

            Assert.Contains("<div class=\"ht-notice\" role=\"status\"><span>You no longer take part. Your private history stays.</span></div>", saved, StringComparison.Ordinal);
            var (_, html) = await browser.GetPageAsync(Path);
            var text = WebUtility.HtmlDecode(html);
            Assert.False(ToggleIsOn(text));
            Assert.Equal($"Ui-Cm {suffix} Off", NameValueOf(text));
            Assert.Contains("<span class=\"ht-muted\">You do not take part.</span>", text, StringComparison.Ordinal);
            Assert.Equal((false, $"Ui-Cm {suffix} Off", $"UI-CM {suffix.ToUpperInvariant()} OFF"), await RowAsync(account));
        }
    }

    [Fact]
    public async Task HP_010_a_taken_name_shows_its_refusal_under_the_field_and_changes_nothing()
    {
        var suffix = Suffix();
        var (holder, _) = await host.SignedInAccountAsync($"ui-cm-holder-{suffix}@example.com", Role.RegisteredUser);
        using (holder)
        {
            await SaveAsync(holder, On, Name($"Ui-Cm {suffix} Taken"));
        }

        var (browser, account) = await host.SignedInAccountAsync($"ui-cm-taker-{suffix}@example.com", Role.RegisteredUser);
        using (browser)
        {
            var html = await SaveAsync(browser, On, Name($"ui-cm {suffix} taken"));

            Assert.Contains(
                "<span class=\"ht-field__help\" id=\"community-name-help\">Shown in Consistency Bands. Your email is never shown.</span>"
                + "<span class=\"ht-field__error\" id=\"community-name-error\">This public display name is already taken.</span>",
                BetweenTagsPattern().Replace(html, "><"), StringComparison.Ordinal);
            var input = NameInputPattern().Match(html).Value;
            Assert.Contains("aria-invalid=\"true\"", input, StringComparison.Ordinal);
            Assert.Contains("aria-describedby=\"community-name-help community-name-error\"", input, StringComparison.Ordinal);
            Assert.Equal($"ui-cm {suffix} taken", NameValueOf(html));
            Assert.DoesNotContain("role=\"status\"", html, StringComparison.Ordinal);
            Assert.Equal((false, null, null), await RowAsync(account));
        }
    }

    [Fact]
    public async Task HP_010_participation_survives_sign_out_and_sign_in()
    {
        var suffix = Suffix();
        var email = $"ui-cm-again-{suffix}@example.com";
        var (browser, _) = await host.SignedInAccountAsync(email, Role.RegisteredUser);
        using (browser)
        {
            await SaveAsync(browser, On, Name($"Ui-Cm {suffix} Again"));
            var page = await browser.GetFormAsync(Path, "community");
            using var content = new FormUrlEncodedContent([new KeyValuePair<string, string>("__RequestVerificationToken", page.Token)]);
            using var signedOut = await browser.PostAsync(new Uri("/account/sign-out", UriKind.Relative), content);
            Assert.Equal(HttpStatusCode.Redirect, signedOut.StatusCode);
        }

        using var again = host.CreateBrowser();
        await again.SignInAsync(email, Password);
        var (_, html) = await again.GetPageAsync(Path);
        var text = WebUtility.HtmlDecode(html);

        Assert.True(ToggleIsOn(text));
        Assert.Equal($"Ui-Cm {suffix} Again", NameValueOf(text));
        Assert.Contains("Your band now", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_anonymous_POST_of_the_form_goes_to_sign_in_and_changes_nothing()
    {
        using var browser = host.CreateBrowser();
        var anonymous = await browser.GetFormAsync("/sign-in", "sign-in");

        using var response = await browser.PostFormAsync(Path, anonymous with { Handler = "community" }, [On, Name($"Ui-Cm {Suffix()} Anon")]);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("https://localhost/sign-in?returnUrl=", response.RedirectTarget(browser), StringComparison.Ordinal);
    }

    [GeneratedRegex("""<input[^>]*id="community-takes-part"[^>]*>""")]
    private static partial Regex TogglePattern();

    [GeneratedRegex("""\schecked(\s|=|>|/)""")]
    private static partial Regex CheckedPattern();

    [GeneratedRegex("""<input[^>]*id="community-name"[^>]*>""")]
    private static partial Regex NameInputPattern();

    [GeneratedRegex(""""\svalue="(?<value>[^"]*)"""")]
    private static partial Regex ValuePattern();

    [GeneratedRegex(""">\s+<""")]
    private static partial Regex BetweenTagsPattern();
}
