using Bunit;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Ui.Components.Account;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Account;

/// <summary>Slice 11 (HP-006, research R-17): the Profile's Name form ends the session of a deactivated account.</summary>
public sealed class NameFormTests : BunitContext
{
    [Fact]
    public void R_17_a_Deactivated_account_gets_the_forced_navigation_on_Save_and_its_name_is_unchanged()
    {
        this.AddGoals();
        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        var account = accounts.Add("name-form@example.com", "walking42", name: "Ana");
        var changed = 0;
        var cut = Render<NameForm>(p => p
            .Add(x => x.ActingUser, ActingUser.ForAccount(account.Id, Role.RegisteredUser))
            .Add(x => x.CurrentName, "Ana")
            .Add(x => x.OnChanged, () => changed++));
        accounts.Deactivate(account.Id, DeactivatedSessions.At, "Deactivated in a page test.");

        cut.Find("#profile-name").Change("Ana Lee");
        cut.Find("form").Submit();

        this.AssertSessionEnded();
        Assert.Equal(0, changed);
        Assert.Equal("Ana", accounts.FindById(account.Id)!.Name);
    }
}
