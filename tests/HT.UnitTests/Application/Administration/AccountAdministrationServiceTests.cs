using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace HT.UnitTests.Application.Administration;

/// <summary>
/// <see cref="AccountAdministrationService"/> (specs/012 FR-020 to FR-025, US3-AS1, AS7 to AS16, SC-005; research R-02,
/// R-09): FR-025's refusal order with no administration store call before its check passes, the reason's limits, lost
/// races, and the account list's filters, order, search and dates. Each test owns its world and its clock.
/// </summary>
public sealed class AccountAdministrationServiceTests
{
    private const string Password = "walking42";
    private const string Reason = "Spam display name x7";

    private static readonly DateTimeOffset Now = new(2026, 12, 4, 22, 30, 0, TimeSpan.Zero);

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeAccountAdministrationStore _administration;
    private readonly FakeTimeProvider _clock = new(Now);
    private readonly AccountAdministrationService _service;
    private readonly Account _admin;

    public AccountAdministrationServiceTests()
    {
        _administration = new FakeAccountAdministrationStore(_accounts);
        _service = new AccountAdministrationService(_administration, _accounts, _clock, InstallationTimeZone.From(null));
        _admin = _accounts.Add("adm-main@example.com", Password, Role.Administrator, timeZone: "Europe/Kyiv");
    }

    public enum Member
    {
        List,
        Deactivate,
        Reactivate,
    }

    public static TheoryData<Member> Members => new(Member.List, Member.Deactivate, Member.Reactivate);

    // FR-025 steps 1 to 3, each before any administration store call.

    [Theory]
    [MemberData(nameof(Members))]
    public async Task US3_AS10_an_anonymous_visitor_is_not_signed_in(Member member)
    {
        var target = _accounts.Add("acc-t1@example.com", Password);

        var (outcome, message) = await CallAsync(member, ActingUser.Anonymous, target.Id);

        Assert.Equal("NotSignedIn", outcome);
        Assert.Equal("You are not signed in.", message);
        Assert.Equal(0, _administration.Calls);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task An_acting_user_with_no_stored_account_is_not_signed_in(Member member)
    {
        var target = _accounts.Add("acc-t2@example.com", Password);

        var (outcome, message) = await CallAsync(member, ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator), target.Id);

        Assert.Equal("NotSignedIn", outcome);
        Assert.Equal("You are not signed in.", message);
        Assert.Equal(0, _administration.Calls);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task A_deactivated_acting_administrator_is_refused_before_the_role_check(Member member)
    {
        var target = _accounts.Add("acc-t3@example.com", Password);
        _accounts.Deactivate(_admin.Id, Now.AddDays(-1), Reason);

        var (outcome, message) = await CallAsync(member, Acting(_admin), target.Id);

        Assert.Equal("Deactivated", outcome);
        Assert.Equal("This account is deactivated.", message);
        Assert.Equal(0, _administration.Calls);
        Assert.Null(_accounts.Find("acc-t3@example.com")!.Deactivation);
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task US3_AS10_a_registered_user_cannot_manage_accounts(Member member)
    {
        var user = _accounts.Add("acc-user@example.com", Password);
        var target = _accounts.Add("acc-t4@example.com", Password);

        var (outcome, message) = await CallAsync(member, Acting(user), target.Id);

        Assert.Equal("NotAdministrator", outcome);
        Assert.Equal("Only administrators can manage accounts.", message);
        Assert.Equal(0, _administration.Calls);
    }

    [Fact]
    public async Task The_stored_role_counts_not_the_role_the_acting_user_claims()
    {
        var user = _accounts.Add("acc-claims@example.com", Password);

        var result = await _service.ListAsync(ActingUser.ForAccount(user.Id, Role.Administrator), AccountStateFilter.All, null, CancellationToken.None);

        Assert.Equal(AccountListOutcome.NotAdministrator, result.Outcome);
        Assert.Empty(result.Accounts);
        Assert.Equal(0, _administration.Calls);
    }

    // FR-025 step 4 and the own checks.

    [Theory]
    [InlineData(Member.Deactivate)]
    [InlineData(Member.Reactivate)]
    public async Task US3_AS10_an_unknown_account_does_not_exist(Member member)
    {
        var (outcome, message) = await CallAsync(member, Acting(_admin), new AccountId(Guid.NewGuid()));

        Assert.Equal("NotFound", outcome);
        Assert.Equal("This account does not exist.", message);
        Assert.Equal(1, _administration.FindTargetCalls);
        Assert.Equal(0, _administration.DeactivateCalls + _administration.ReactivateCalls);
    }

    [Fact]
    public async Task US3_AS9_an_administrator_account_cannot_be_deactivated_and_reactivating_it_is_already_active()
    {
        var other = _accounts.Add("adm-x1@example.com", Password, Role.Administrator);

        var deactivated = await _service.DeactivateAsync(Acting(_admin), other.Id, Reason, CancellationToken.None);
        var reactivated = await _service.ReactivateAsync(Acting(_admin), other.Id, CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AdministratorAccount, deactivated.Outcome);
        Assert.Equal("Administrator accounts cannot be deactivated.", deactivated.Message);
        Assert.Equal(AccountReactivateOutcome.AlreadyActive, reactivated.Outcome);
        Assert.Equal("This account is already active.", reactivated.Message);
        Assert.Equal(0, _administration.DeactivateCalls + _administration.ReactivateCalls);
        Assert.Null(_accounts.Find("adm-x1@example.com")!.Deactivation);
    }

    [Fact]
    public async Task An_administrator_target_wins_over_a_missing_reason()
    {
        var other = _accounts.Add("adm-x2@example.com", Password, Role.Administrator);

        var result = await _service.DeactivateAsync(Acting(_admin), other.Id, "  ", CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AdministratorAccount, result.Outcome);
    }

    [Fact]
    public async Task US3_AS8_deactivating_a_deactivated_account_is_refused_before_the_reason_and_changes_nothing()
    {
        var target = _accounts.Add("acc-again@example.com", Password);
        _accounts.Deactivate(target.Id, Now.AddDays(-2), "First reason");

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, null, CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AlreadyDeactivated, result.Outcome);
        Assert.Equal("This account is already deactivated.", result.Message);
        Assert.Equal(0, _administration.DeactivateCalls);
        var deactivation = _accounts.Find("acc-again@example.com")!.Deactivation!;
        Assert.Equal(Now.AddDays(-2), deactivation.At);
        Assert.Equal("First reason", deactivation.Reason.Value);
    }

    [Fact]
    public async Task US3_AS8_reactivating_an_active_account_is_refused_and_changes_nothing()
    {
        var target = _accounts.Add("acc-active@example.com", Password);

        var result = await _service.ReactivateAsync(Acting(_admin), target.Id, CancellationToken.None);

        Assert.Equal(AccountReactivateOutcome.AlreadyActive, result.Outcome);
        Assert.Equal("This account is already active.", result.Message);
        Assert.Equal(0, _administration.ReactivateCalls);
        Assert.Null(_accounts.Find("acc-active@example.com")!.Deactivation);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t \n")]
    public async Task US3_AS7_an_empty_reason_is_refused_and_changes_nothing(string? reason)
    {
        var target = _accounts.Add("acc-empty@example.com", Password);

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, reason, CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.ReasonMissing, result.Outcome);
        Assert.Equal("Enter a reason.", result.Message);
        Assert.Equal(0, _administration.DeactivateCalls);
        Assert.Null(_accounts.Find("acc-empty@example.com")!.Deactivation);
    }

    [Fact]
    public async Task US3_AS7_a_reason_of_501_characters_after_trimming_is_refused_and_changes_nothing()
    {
        var target = _accounts.Add("acc-long@example.com", Password);

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, new string('r', 501), CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.ReasonTooLong, result.Outcome);
        Assert.Equal("The reason can have at most 500 characters.", result.Message);
        Assert.Equal(0, _administration.DeactivateCalls);
        Assert.Null(_accounts.Find("acc-long@example.com")!.Deactivation);
    }

    [Theory]
    [InlineData(500, 0)]
    [InlineData(500, 3)]
    [InlineData(1, 2)]
    public async Task A_reason_of_1_to_500_characters_after_trimming_deactivates(int length, int spaces)
    {
        var target = _accounts.Add("acc-ok@example.com", Password);
        var padding = new string(' ', spaces);

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, padding + new string('r', length) + padding, CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, result.Outcome);
        Assert.Equal(new string('r', length), _accounts.Find("acc-ok@example.com")!.Deactivation!.Reason.Value);
    }

    [Fact]
    public async Task US3_AS1_deactivating_stores_the_supplied_time_and_the_trimmed_reason()
    {
        var target = _accounts.Add("acc-deact@example.com", Password);

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, "  " + Reason + " ", CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, result.Outcome);
        Assert.Equal("Account deactivated.", result.Message);
        var deactivation = _accounts.Find("acc-deact@example.com")!.Deactivation!;
        Assert.Equal(Now, deactivation.At);
        Assert.Equal(Reason, deactivation.Reason.Value);
        Assert.Equal(1, _administration.DeactivateCalls);
    }

    [Fact]
    public async Task US3_AS1_reactivating_clears_the_deactivation()
    {
        var target = _accounts.Add("acc-react@example.com", Password);
        _accounts.Deactivate(target.Id, Now.AddDays(-1), Reason);

        var result = await _service.ReactivateAsync(Acting(_admin), target.Id, CancellationToken.None);

        Assert.Equal(AccountReactivateOutcome.Reactivated, result.Outcome);
        Assert.Equal("Account reactivated.", result.Message);
        Assert.Null(_accounts.Find("acc-react@example.com")!.Deactivation);
        Assert.Equal(1, _administration.ReactivateCalls);
    }

    [Fact]
    public async Task A_deactivation_that_loses_a_race_is_already_deactivated()
    {
        var target = _accounts.Add("acc-race1@example.com", Password);
        _administration.BeforeNextWrite = () => _accounts.Deactivate(target.Id, Now.AddMinutes(-1), "Other administrator");

        var result = await _service.DeactivateAsync(Acting(_admin), target.Id, Reason, CancellationToken.None);

        Assert.Equal(AccountDeactivateOutcome.AlreadyDeactivated, result.Outcome);
        Assert.Equal("This account is already deactivated.", result.Message);
        Assert.Equal("Other administrator", _accounts.Find("acc-race1@example.com")!.Deactivation!.Reason.Value);
    }

    [Fact]
    public async Task A_reactivation_that_loses_a_race_is_already_active()
    {
        var target = _accounts.Add("acc-race2@example.com", Password);
        _accounts.Deactivate(target.Id, Now.AddDays(-1), Reason);
        _administration.BeforeNextWrite = () => _accounts.Reactivate(target.Id);

        var result = await _service.ReactivateAsync(Acting(_admin), target.Id, CancellationToken.None);

        Assert.Equal(AccountReactivateOutcome.AlreadyActive, result.Outcome);
        Assert.Equal("This account is already active.", result.Message);
    }

    // The list (FR-020, FR-021).

    [Fact]
    public async Task US3_AS11_the_list_is_in_email_order_and_filters_by_state()
    {
        _accounts.Add("acc-b1@example.com", Password);
        var a1 = _accounts.Add("acc-a1@example.com", Password);
        _accounts.Deactivate(a1.Id, Now.AddDays(-1), Reason);

        var all = await ListAsync(AccountStateFilter.All);
        var active = await ListAsync(AccountStateFilter.Active);
        var deactivated = await ListAsync(AccountStateFilter.Deactivated);

        Assert.Equal(AccountListOutcome.Found, all.Outcome);
        Assert.Null(all.Message);
        Assert.Equal(["acc-a1@example.com", "acc-b1@example.com"], Emails(all));
        Assert.Equal(["acc-b1@example.com"], Emails(active));
        Assert.Equal(["acc-a1@example.com"], Emails(deactivated));
    }

    [Theory]
    [InlineData("a1")]
    [InlineData("A1")]
    [InlineData("  a1 ")]
    public async Task US3_AS11_the_search_finds_the_email_ignoring_case_and_surrounding_spaces(string search)
    {
        _accounts.Add("acc-b1@example.com", Password);
        _accounts.Add("acc-a1@example.com", Password);

        var result = await ListAsync(AccountStateFilter.All, search);

        Assert.Equal(["acc-a1@example.com"], Emails(result));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    public async Task A_search_of_only_spaces_is_ignored(string? search)
    {
        _accounts.Add("acc-b1@example.com", Password);
        _accounts.Add("acc-a1@example.com", Password);

        var result = await ListAsync(AccountStateFilter.All, search);

        Assert.Equal(["acc-a1@example.com", "acc-b1@example.com"], Emails(result));
    }

    [Fact]
    public async Task US3_AS13_an_administrator_is_never_listed()
    {
        _accounts.Add("adm-x1@example.com", Password, Role.Administrator);

        var searched = await ListAsync(AccountStateFilter.All, "adm-x1");
        var all = await ListAsync(AccountStateFilter.All);

        Assert.Empty(searched.Accounts);
        Assert.DoesNotContain(all.Accounts, e => e.Email.StartsWith("adm-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task US3_AS14_the_public_name_and_community_state_show_as_the_list_allows()
    {
        var anna = _accounts.Add("acc-anna@example.com", Password, name: "Anna Private");
        var quiet = _accounts.Add("acc-quiet@example.com", Password);
        var spammy = _accounts.Add("acc-spammy@example.com", Password);
        _administration.SetParticipation(anna.Id, true, "Anna K1");
        _administration.SetParticipation(quiet.Id, false, "Quiet Kept");
        _administration.SetParticipation(spammy.Id, true, "Spammy2");
        _accounts.Deactivate(spammy.Id, Now.AddDays(-1), Reason);

        var result = await ListAsync(AccountStateFilter.All);

        var first = Assert.Single(result.Accounts, e => e.Email == "acc-anna@example.com");
        Assert.Equal("Anna K1", first.PublicDisplayName);
        Assert.Equal("Taking part", first.CommunityStateText);
        var second = Assert.Single(result.Accounts, e => e.Email == "acc-quiet@example.com");
        Assert.Null(second.PublicDisplayName);
        Assert.Equal("Not taking part", second.CommunityStateText);
        var third = Assert.Single(result.Accounts, e => e.Email == "acc-spammy@example.com");
        Assert.Equal("Spammy2", third.PublicDisplayName);
        Assert.Null(third.CommunityStateText);
        Assert.Equal(AccountState.Deactivated, third.State);
        Assert.Equal("Deactivated", third.StateText);
        Assert.DoesNotContain(result.Accounts, e => e.ToString().Contains("Anna Private", StringComparison.Ordinal));
    }

    [Fact]
    public async Task US3_AS14_the_search_finds_a_shown_public_name_but_not_a_hidden_one()
    {
        var anna = _accounts.Add("acc-anna@example.com", Password);
        var quiet = _accounts.Add("acc-quiet@example.com", Password);
        _administration.SetParticipation(anna.Id, true, "Anna K1");
        _administration.SetParticipation(quiet.Id, false, "Quiet Kept");

        var shown = await ListAsync(AccountStateFilter.All, "anna k1");
        var hidden = await ListAsync(AccountStateFilter.All, "quiet kept");

        Assert.Equal(["acc-anna@example.com"], Emails(shown));
        Assert.Empty(hidden.Accounts);
    }

    [Fact]
    public async Task US3_AS15_the_registration_month_is_in_the_accounts_own_zone()
    {
        // 2026-10-31 12:30 UTC is 1 November 01:30 in Auckland (UTC+13); the administrator is in Kyiv.
        _accounts.Add("acc-nz@example.com", Password, timeZone: "Pacific/Auckland", createdAt: new DateTimeOffset(2026, 10, 31, 12, 30, 0, TimeSpan.Zero));

        var entry = Assert.Single((await ListAsync(AccountStateFilter.All)).Accounts);

        Assert.Equal(new DateOnly(2026, 11, 1), entry.RegisteredMonth);
        Assert.Equal("November 2026", entry.RegisteredMonthText);
    }

    [Fact]
    public async Task A_registration_month_without_a_stored_zone_uses_the_installations_default()
    {
        // The default is UTC here: 2026-10-31 23:30 UTC stays in October.
        _accounts.Add("acc-utc@example.com", Password, createdAt: new DateTimeOffset(2026, 10, 31, 23, 30, 0, TimeSpan.Zero));

        var entry = Assert.Single((await ListAsync(AccountStateFilter.All)).Accounts);

        Assert.Equal(new DateOnly(2026, 10, 1), entry.RegisteredMonth);
        Assert.Equal("October 2026", entry.RegisteredMonthText);
    }

    [Fact]
    public async Task FR_021_an_account_without_a_creation_time_has_no_registration_month()
    {
        _accounts.Add("acc-old@example.com", Password);

        var entry = Assert.Single((await ListAsync(AccountStateFilter.All)).Accounts);

        Assert.Null(entry.RegisteredMonth);
        Assert.Null(entry.RegisteredMonthText);
    }

    [Fact]
    public async Task US3_AS16_the_deactivation_date_is_in_the_administrators_zone_with_its_reason()
    {
        // 2026-12-04 22:30 UTC is 5 December 00:30 in Kyiv (UTC+2 in December).
        var target = _accounts.Add("acc-kyiv@example.com", Password);
        _accounts.Deactivate(target.Id, new DateTimeOffset(2026, 12, 4, 22, 30, 0, TimeSpan.Zero), Reason);

        var entry = Assert.Single((await ListAsync(AccountStateFilter.All)).Accounts);

        Assert.Equal(new DateOnly(2026, 12, 5), entry.DeactivatedOn);
        Assert.Equal(Reason, entry.DeactivationReason);
        Assert.Equal(target.Id, entry.Id);
    }

    [Fact]
    public async Task An_active_account_has_no_deactivation_date_or_reason()
    {
        _accounts.Add("acc-fine@example.com", Password);

        var entry = Assert.Single((await ListAsync(AccountStateFilter.All)).Accounts);

        Assert.Equal(AccountState.Active, entry.State);
        Assert.Equal("Active", entry.StateText);
        Assert.Null(entry.DeactivatedOn);
        Assert.Null(entry.DeactivationReason);
    }

    private static ActingUser Acting(Account account) => ActingUser.ForAccount(account.Id, account.Role);

    private static string[] Emails(AccountListResult result) => [.. result.Accounts.Select(e => e.Email)];

    private Task<AccountListResult> ListAsync(AccountStateFilter filter, string? search = null) =>
        _service.ListAsync(Acting(_admin), filter, search, CancellationToken.None);

    private async Task<(string Outcome, string? Message)> CallAsync(Member member, ActingUser actingUser, AccountId target)
    {
        switch (member)
        {
            case Member.List:
                var listed = await _service.ListAsync(actingUser, AccountStateFilter.All, null, CancellationToken.None);
                Assert.Empty(listed.Accounts);
                return (listed.Outcome.ToString(), listed.Message);
            case Member.Deactivate:
                var deactivated = await _service.DeactivateAsync(actingUser, target, Reason, CancellationToken.None);
                return (deactivated.Outcome.ToString(), deactivated.Message);
            default:
                var reactivated = await _service.ReactivateAsync(actingUser, target, CancellationToken.None);
                return (reactivated.Outcome.ToString(), reactivated.Message);
        }
    }
}
