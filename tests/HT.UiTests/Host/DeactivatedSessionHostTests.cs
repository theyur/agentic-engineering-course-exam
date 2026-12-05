using System.Net;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Domain.Accounts;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Host;

/// <summary>
/// HP-006, US3-AS17, SC-002, research R-05: deactivating an account renews its security stamp, so every session of it
/// is signed out at its next request and the page's authorization sends it to Sign in; signing in again with the
/// correct password shows the deactivated Notice and issues no session. Emails carry their own prefix in the shared
/// HT-UI database.
/// </summary>
[Collection(HostCollection.Name)]
public sealed class DeactivatedSessionHostTests(HostFixture host)
{
    private const string CookieName = ".AspNetCore.Identity.Application";
    private const string Password = "walking42";

    private static string Email(string who) => $"ui-ds-{who}-{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task HP_006_both_sessions_of_a_deactivated_account_are_sent_to_sign_in_at_their_next_request()
    {
        var email = Email("owner");
        var account = await host.CreateAccountAsync(email, Password);
        using var first = host.CreateBrowser();
        using var second = host.CreateBrowser();
        await first.SignInAsync(email, Password);
        await second.SignInAsync(email, Password);
        Assert.Equal(HttpStatusCode.OK, (await first.GetPageAsync("/goals")).Status);
        Assert.Equal(HttpStatusCode.OK, (await second.GetPageAsync("/goals")).Status);

        await DeactivateAsync(account.Id);

        foreach (var browser in new[] { first, second })
        {
            using var response = await browser.GetAsync(new Uri("/goals", UriKind.Relative));
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("https://localhost/sign-in?returnUrl=" + Uri.EscapeDataString("/goals"), response.RedirectTarget(browser));
        }
    }

    [Fact]
    public async Task HP_007_signing_in_with_the_correct_password_shows_the_deactivated_Notice_and_issues_no_session()
    {
        var email = Email("again");
        var account = await host.CreateAccountAsync(email, Password);
        await DeactivateAsync(account.Id);
        using var browser = host.CreateBrowser();

        var form = await browser.GetFormAsync("/sign-in", "sign-in");
        using var response = await browser.PostFormAsync("/sign-in", form, [new("Input.Email", email), new("Input.Password", Password)]);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(AccountTexts.SignInDeactivated, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Email or password is not correct.", html, StringComparison.Ordinal);
        Assert.Null(response.SetCookieAttributes(CookieName));
        using var goals = await browser.GetAsync(new Uri("/goals", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Redirect, goals.StatusCode);
    }

    private async Task DeactivateAsync(AccountId account)
    {
        var administrator = await host.CreateAccountAsync(Email("admin"), Password, Role.Administrator);
        await using var scope = host.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<AccountAdministrationService>().DeactivateAsync(
            ActingUser.ForAccount(administrator.Id, Role.Administrator), account, "Ui-Ds session test", CancellationToken.None);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, result.Outcome);
    }
}
