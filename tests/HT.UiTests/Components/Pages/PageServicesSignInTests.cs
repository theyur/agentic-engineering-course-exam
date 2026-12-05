using Bunit;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// Slice 11 (critic-tasks-pass-1 MAJOR-2): <see cref="PageServices.SignInStored"/> stores the signed-in account with its
/// role, so a service that checks the stored role sees an administrator; <see cref="PageServices.SignIn"/> is unchanged.
/// </summary>
public sealed class PageServicesSignInTests : BunitContext
{
    [Fact]
    public async Task SignInStored_stores_an_administrator_under_the_claims_identifier()
    {
        var authorization = AddAuthorization();

        var id = this.SignInStored(authorization, "Administrator", "admin@example.com");

        this.AddGoals();
        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        var stored = await accounts.FindByIdAsync(new AccountId(id), CancellationToken.None);
        Assert.NotNull(stored);
        Assert.Equal(Role.Administrator, stored.Role);
        Assert.Equal("admin@example.com", stored.Email.Value);
        Assert.Null(stored.Deactivation);
    }

    [Fact]
    public async Task SignInStored_stores_a_registered_user()
    {
        var authorization = AddAuthorization();

        var id = this.SignInStored(authorization, "RegisteredUser", "ana@example.com");

        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        var stored = await accounts.FindByIdAsync(new AccountId(id), CancellationToken.None);
        Assert.Equal(Role.RegisteredUser, stored!.Role);
    }

    [Fact]
    public async Task SignIn_stores_nothing_and_the_page_services_answer_a_registered_user()
    {
        var authorization = AddAuthorization();

        var id = authorization.SignIn("Administrator", "admin@example.com");

        this.AddGoals();
        var accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        Assert.Empty(accounts.Accounts);
        var synthesized = await accounts.FindByIdAsync(new AccountId(id), CancellationToken.None);
        Assert.Equal(Role.RegisteredUser, synthesized!.Role);
    }
}
