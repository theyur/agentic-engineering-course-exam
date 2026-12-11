using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Domain.Accounts;

namespace HT.Application.Mcp;

internal static class McpReadAccess
{
    internal static async Task<(AccountId Owner, McpReadOutcome Failure, string? Message)> CheckAsync(
        IAccountStore accounts, ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        var acting = await ActingAccountCheck.CheckAsync(accounts, actingUser, cancellationToken).ConfigureAwait(false);
        if (acting.State == ActingAccountState.Deactivated)
        {
            return (default, McpReadOutcome.Deactivated, AccountTexts.Deactivated);
        }

        if (actingUser.AccountId is null)
        {
            return (default, McpReadOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        if (actingUser.Role != Role.RegisteredUser || acting.Account is { Role: not Role.RegisteredUser })
        {
            return (default, McpReadOutcome.NotForAdministrators, GoalTexts.NotForAdministrators);
        }

        return acting.Account is null
            ? (default, McpReadOutcome.NotSignedIn, AccountTexts.NotSignedIn)
            : (acting.Account.Id, McpReadOutcome.Found, null);
    }
}
