using HT.Domain.Accounts;

namespace HT.Application.Accounts;

/// <summary>
/// Slice 11 (FR-031, research R-03): the one check of the acting user's own stored account that every use case with an
/// acting user makes at FR-031's position, from one <see cref="IAccountStore.FindByIdAsync"/> of the acting user's own
/// identifier. It gives the first two refusals of the refusal order ("You are not signed in.", then "This account is
/// deactivated.") and the stored account, whose role, zone and name the services read from the same call. Internal: it
/// is tested through the services, since HT.Application opens no internals to test assemblies (ADR 0010).
/// </summary>
internal static class ActingAccountCheck
{
    /// <summary>
    /// <see cref="ActingAccount.Anonymous"/> for an acting user with no account identifier, without a read;
    /// otherwise one read: <see cref="ActingAccount.Gone"/> when no account is stored under the identifier,
    /// <see cref="ActingAccount.Deactivated"/> when the stored account is deactivated, else
    /// <see cref="ActingAccount.Active"/> with the stored account.
    /// </summary>
    public static async Task<ActingAccount> CheckAsync(IAccountStore accounts, ActingUser actingUser, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(actingUser);
        if (actingUser.AccountId is not { } id)
        {
            return ActingAccount.Anonymous;
        }

        var account = await accounts.FindByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return account switch
        {
            null => ActingAccount.Gone,
            { Deactivation: not null } => ActingAccount.Deactivated,
            _ => ActingAccount.Active(account),
        };
    }
}

/// <summary>What <see cref="ActingAccountCheck.CheckAsync"/> found for the acting user.</summary>
internal enum ActingAccountState
{
    /// <summary>An anonymous visitor: no account identifier.</summary>
    Anonymous,

    /// <summary>No account is stored under the acting user's identifier.</summary>
    Gone,

    /// <summary>The stored account is deactivated (FR-031).</summary>
    Deactivated,

    /// <summary>The stored account is active; <see cref="ActingAccount.Account"/> holds it.</summary>
    Active,
}

/// <summary>The result of <see cref="ActingAccountCheck.CheckAsync"/>: the state and, only when Active, the stored account.</summary>
internal sealed class ActingAccount
{
    private ActingAccount(ActingAccountState state, Account? account)
    {
        State = state;
        Account = account;
    }

    public static ActingAccount Anonymous { get; } = new(ActingAccountState.Anonymous, null);

    public static ActingAccount Gone { get; } = new(ActingAccountState.Gone, null);

    public static ActingAccount Deactivated { get; } = new(ActingAccountState.Deactivated, null);

    public ActingAccountState State { get; }

    /// <summary>The stored active account; null in every other state.</summary>
    public Account? Account { get; }

    public static ActingAccount Active(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return new ActingAccount(ActingAccountState.Active, account);
    }
}
