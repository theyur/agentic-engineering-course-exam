using Bunit;
using Bunit.TestDoubles;
using HT.Ui.Account;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Account;

/// <summary>Slice 11 HP-006, research R-17: ending a deactivated session is a forced reload of the current address.</summary>
public sealed class DeactivatedSessionTests : BunitContext
{
    [Fact]
    public async Task EndAsync_forces_a_reload_of_the_current_address()
    {
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        navigation.NavigateTo("/goals/42?tab=history");

        await DeactivatedSession.EndAsync(Services.GetRequiredService<NavigationManager>());

        var last = navigation.History.First();
        Assert.Equal("http://localhost/goals/42?tab=history", navigation.Uri);
        Assert.Equal("http://localhost/goals/42?tab=history", last.Uri);
        Assert.True(last.Options.ForceLoad);
    }
}
