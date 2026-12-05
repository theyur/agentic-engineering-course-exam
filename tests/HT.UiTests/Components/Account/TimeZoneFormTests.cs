using Bunit;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Ui.Components.Account;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Account;

/// <summary>Slice 11 (HP-006, research R-17): the Profile's Time zone form ends the session of a deactivated account.</summary>
public sealed class TimeZoneFormTests : BunitContext
{
    [Fact]
    public void R_17_a_Deactivated_account_gets_the_forced_navigation_when_the_form_reads_the_time_zone()
    {
        this.AddGoals();
        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        var account = accounts.Add("time-zone-form@example.com", "walking42", timeZone: "Europe/Kyiv");
        accounts.Deactivate(account.Id, DeactivatedSessions.At, "Deactivated in a page test.");

        Render<TimeZoneForm>(p => p.Add(x => x.ActingUser, ActingUser.ForAccount(account.Id, Role.RegisteredUser)));

        this.AssertSessionEnded();
    }

    [Fact]
    public void R_17_a_Deactivated_account_gets_the_forced_navigation_on_Save_and_its_time_zone_is_unchanged()
    {
        this.AddGoals();
        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        var account = accounts.Add("time-zone-save@example.com", "walking42", timeZone: "Europe/Kyiv");
        var cut = Render<TimeZoneForm>(p => p.Add(x => x.ActingUser, ActingUser.ForAccount(account.Id, Role.RegisteredUser)));
        accounts.Deactivate(account.Id, DeactivatedSessions.At, "Deactivated in a page test.");

        cut.Find("form").Submit();

        this.AssertSessionEnded();
        Assert.Equal("Europe/Kyiv", accounts.FindById(account.Id)!.StoredTimeZone);
    }
}
