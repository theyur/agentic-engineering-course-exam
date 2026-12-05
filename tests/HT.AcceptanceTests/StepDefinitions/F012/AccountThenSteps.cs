using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F012;
using HT.Application.Administration;

namespace HT.AcceptanceTests.StepDefinitions.F012;

/// <summary>The Then steps of F012 about the account list and its rows.</summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class AccountThenSteps(F012Context context, F012Arrange arrange)
{
    private const string T = F012Text.T;
    private const string A = F012Text.Actor;

    /// <summary>
    /// The use case properties that give the fields "its account identifier, the email, the registration month, the
    /// state, the public display name and the community state".
    /// </summary>
    private static readonly HashSet<string> RowFields =
    [
        nameof(AccountListEntry.Id),
        nameof(AccountListEntry.Email),
        nameof(AccountListEntry.RegisteredMonth),
        nameof(AccountListEntry.RegisteredMonthText),
        nameof(AccountListEntry.State),
        nameof(AccountListEntry.StateText),
        nameof(AccountListEntry.PublicDisplayName),
        nameof(AccountListEntry.CommunityStateText),
    ];

    private IReadOnlyList<AccountListEntry> WhenList =>
        context.AccountList ?? throw new InvalidOperationException($"The item's When step gave no account list: \"{context.Result?.Message}\".");

    // ------------------------------------------------------------ the list the When step read

    [Then("^the account row of `([^`]+)` gives (.+)$")]
    public void ThenTheAccountRowGives(string email, string rest)
    {
        arrange.AtThenTime();
        var row = F012Arrange.RowOf(WhenList, email);
        var exactly = Regex.Match(rest, "^exactly its account identifier, (.+), and nothing else$");
        if (exactly.Success)
        {
            var user = context.Accounts.TryGetValue(email, out var known)
                ? known
                : throw new InvalidOperationException($"`{email}` did not sign in in this item.");
            Assert.Equal(user.AccountId, row.Id);
            F012Checks.AccountRow(row, F012Text.AccountFields(exactly.Groups[1].Value));
            F012Checks.NothingElse(row, RowFields);
            return;
        }

        F012Checks.AccountRow(row, F012Text.AccountFields(rest));
    }

    [Then("^the account rows of (.+) each give (.+)$")]
    public void ThenTheAccountRowsEachGive(string emails, string rest)
    {
        arrange.AtThenTime();
        var fields = F012Text.AccountFields(rest);
        foreach (var email in F012Text.Names(emails))
        {
            F012Checks.AccountRow(F012Arrange.RowOf(WhenList, email), fields);
        }
    }

    [Then("^it lists (`[^`]+`(?:(?:, | and )`[^`]+`)*)((?:, and `[^`]+` comes before `[^`]+`)?)$")]
    public void ThenItLists(string emails, string order)
    {
        arrange.AtThenTime();
        var rows = WhenList.ToList();
        foreach (var email in F012Text.Names(emails))
        {
            Assert.True(F012Arrange.ListsAccount(rows, email), $"The account list does not list `{email}`.");
        }

        var before = Regex.Match(order, "^, and `([^`]+)` comes before `([^`]+)`$");
        if (before.Success)
        {
            var first = before.Groups[1].Value;
            var second = before.Groups[2].Value;
            var firstIndex = rows.IndexOf(F012Arrange.RowOf(rows, first));
            var secondIndex = rows.IndexOf(F012Arrange.RowOf(rows, second));
            Assert.True(firstIndex < secondIndex, $"`{first}` is at {firstIndex}, `{second}` at {secondIndex}.");
        }
    }

    [Then("^it does not list `([^`]+)`$")]
    public void ThenItDoesNotList(string email)
    {
        arrange.AtThenTime();
        Assert.False(F012Arrange.ListsAccount(WhenList, email), $"The account list lists `{email}`.");
    }

    [Then("^the list is empty$")]
    public void ThenTheListIsEmpty()
    {
        arrange.AtThenTime();
        Assert.Empty(WhenList);
    }

    [Then("^no row contains (.+?)(?: \\(.+\\))?$")]
    public void ThenNoRowContains(string texts)
    {
        arrange.AtThenTime();
        var list = F012Text.Quoted(texts);
        Assert.NotEmpty(list);
        foreach (var row in WhenList)
        {
            F012Checks.ContainsNone(row, list);
        }
    }

    // ------------------------------------------------------------ a list read by a Then step

    [Then("^((?:at " + T + " )?)(" + A + ") lists accounts: the account row of `([^`]+)` gives (.+)$")]
    public async Task ThenListsAccountsTheRowGives(string at, string actor, string email, string rest)
    {
        arrange.AtThenTime(F012Text.TimeIn(at));
        var rows = await arrange.AccountListAsync(AccountStateFilter.All, null, await arrange.ActorAsync(actor));
        F012Checks.AccountRow(F012Arrange.RowOf(rows, email), F012Text.AccountFields(rest));
    }

    [Then("^listing accounts((?: with the filter (?:All|Active|Deactivated)| with the search \"[^\"]*\"| with no filter and no search)?) (.+)$")]
    public async Task ThenListingAccounts(string how, string rest)
    {
        arrange.AtThenTime();
        // "with no filter": the use case's filter parameter left at its default; "lists accounts" alone is the filter All.
        var filter = F012Text.FilterIn(how);
        var stateFilter = filter is not null
            ? F012Text.AccountFilterOf(filter)
            : how == " with no filter and no search" ? default : AccountStateFilter.All;
        var rows = await arrange.AccountListAsync(stateFilter, F012Text.QuotedIn(how));
        Match match;
        if ((match = Regex.Match(rest, "^lists `([^`]+)` and does not list `([^`]+)`$")).Success)
        {
            Assert.True(F012Arrange.ListsAccount(rows, match.Groups[1].Value), $"The account list does not list `{match.Groups[1].Value}`.");
            Assert.False(F012Arrange.ListsAccount(rows, match.Groups[2].Value), $"The account list lists `{match.Groups[2].Value}`.");
        }
        else if ((match = Regex.Match(rest, "^lists `([^`]+)` with (.+)$")).Success)
        {
            F012Checks.AccountRow(F012Arrange.RowOf(rows, match.Groups[1].Value), F012Text.AccountFields(match.Groups[2].Value));
        }
        else if ((match = Regex.Match(rest, "^gives the account row of `([^`]+)` with (.+)$")).Success)
        {
            F012Checks.AccountRow(F012Arrange.RowOf(rows, match.Groups[1].Value), F012Text.AccountFields(match.Groups[2].Value));
        }
        else if ((match = Regex.Match(rest, "^lists (" + F012Text.NameList + ")$")).Success)
        {
            foreach (var email in F012Text.Names(match.Groups[1].Value))
            {
                Assert.True(F012Arrange.ListsAccount(rows, email), $"The account list does not list `{email}`.");
            }
        }
        else
        {
            throw new InvalidOperationException($"Cannot read \"{rest}\".");
        }
    }
}
