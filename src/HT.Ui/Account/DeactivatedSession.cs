using Microsoft.AspNetCore.Components;

namespace HT.Ui.Account;

/// <summary>
/// The one way an open page or dialog ends the session of a deactivated account (slice 11 HP-006, research R-17): a
/// forced reload of the current address. Deactivation renewed the account's security stamp, so the cookie validator
/// signs that request out and the page's authorization sends it to Sign in, which says nothing about the reason.
/// Every page and dialog that gets <c>Deactivated</c> from a use case calls it before its other outcome handling.
/// </summary>
internal static class DeactivatedSession
{
    /// <summary>Reloads the current address with a full page load.</summary>
    public static Task EndAsync(NavigationManager navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        navigation.NavigateTo(navigation.Uri, forceLoad: true);
        return Task.CompletedTask;
    }
}
