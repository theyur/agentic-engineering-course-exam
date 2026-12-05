using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HT.UiTests.Components;

/// <summary>
/// Slice 11 (HP-006, research R-17): the arrange and assert steps of the <c>Deactivated</c> tests of every page and
/// dialog. A deactivated acting user is an account deactivated in the page services' <see cref="FakeAccountStore"/>;
/// the page or dialog then ends the session through <c>DeactivatedSession.EndAsync</c>, a forced reload of the current
/// address.
/// </summary>
public static class DeactivatedSessions
{
    /// <summary>The time every <c>Deactivated</c> test deactivates its acting account at.</summary>
    public static readonly DateTimeOffset At = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Deactivates the account with this identifier in the registered <see cref="FakeAccountStore"/> (registering one
    /// that knows every signed-in user if none is yet), storing it first with this role and email when the store does
    /// not hold it (a context signed in with <c>PageServices.SignIn</c>). Call it before the first render.
    /// </summary>
    public static void DeactivateAccount(
        this BunitContext context, Guid id, Role role = Role.RegisteredUser, string email = "ana@example.com")
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Services.TryAddSingleton<IAccountStore>(new FakeAccountStore { KnowsEverySignedInUser = true });
        var accounts = context.Services.LastOrDefault(d => d.ServiceType == typeof(IAccountStore))?.ImplementationInstance as FakeAccountStore
            ?? throw new InvalidOperationException("No FakeAccountStore is registered as IAccountStore.");
        accounts.DeactivateStored(new AccountId(id), role, email);
    }

    /// <summary>Stores the account under this identifier when the store does not hold it, then deactivates it.</summary>
    public static void DeactivateStored(this FakeAccountStore accounts, AccountId id, Role role = Role.RegisteredUser, string email = "ana@example.com")
    {
        ArgumentNullException.ThrowIfNull(accounts);
        if (accounts.Accounts.All(a => a.Id != id))
        {
            accounts.AddAt(id, email, role);
        }

        accounts.Deactivate(id, At, "Deactivated in a page test.");
    }

    /// <summary>Asserts that the last navigation is a forced reload of <paramref name="address"/>, the current address by default.</summary>
    public static void AssertSessionEnded(this BunitContext context, string? address = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        var navigation = context.Services.GetRequiredService<BunitNavigationManager>();
        var last = Assert.Single(navigation.History.Take(1));
        Assert.True(last.Options.ForceLoad, "The last navigation is not a forced reload.");
        Assert.Equal(address ?? navigation.Uri, last.Uri);
    }
}
