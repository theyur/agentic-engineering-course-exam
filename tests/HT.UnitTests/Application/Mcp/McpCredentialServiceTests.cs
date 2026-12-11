using System.Buffers.Text;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.UnitTests.Fakes;

namespace HT.UnitTests.Application.Mcp;

public sealed class McpCredentialServiceTests
{
    private static readonly DateTimeOffset Issued = new(2026, 11, 13, 12, 0, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset Expired = Issued.AddDays(30);
    private readonly FakeAccountStore _accounts = new();
    private readonly CredentialStore _credentials = new();
    private readonly McpCredentialService _service;

    public McpCredentialServiceTests() => _service = new McpCredentialService(_accounts, _credentials);

    [Fact]
    public async Task Issue_status_and_validation_observe_the_exact_elapsed_lifetime()
    {
        var owner = Registered("mcp-owner@example.com");

        var issued = await _service.IssueAsync(owner, Issued, CancellationToken.None);
        Assert.Equal(McpCredentialOutcome.Issued, issued.Outcome);
        Assert.NotNull(issued.Secret);
        Assert.Equal(32, Base64Url.DecodeFromChars(issued.Secret).Length);
        Assert.Equal(Issued, issued.IssuedAt);
        Assert.Equal(Expired, issued.ExpiresAt);

        Assert.False((await StatusAsync(owner, Issued.AddTicks(-1))).HasValidToken);
        Assert.Null(await ValidateAsync(issued.Secret, Issued.AddTicks(-1)));
        Assert.Equal(owner.AccountId, (await ValidateAsync(issued.Secret, Issued))?.AccountId);
        Assert.Equal(owner.AccountId, (await ValidateAsync(issued.Secret, Expired.AddTicks(-1)))?.AccountId);
        var valid = await StatusAsync(owner, Expired.AddTicks(-1));
        Assert.True(valid.HasValidToken);
        Assert.Equal(Issued, valid.IssuedAt);
        Assert.Equal(Expired, valid.ExpiresAt);

        Assert.Null(await ValidateAsync(issued.Secret, Expired));
        var expired = await StatusAsync(owner, Expired);
        Assert.False(expired.HasValidToken);
        Assert.Null(expired.IssuedAt);
        Assert.Null(expired.ExpiresAt);
    }

    [Fact]
    public async Task Replacement_and_revoke_only_change_the_acting_accounts_slot()
    {
        var first = Registered("mcp-first@example.com");
        var second = Registered("mcp-second@example.com");
        var initial = await _service.IssueAsync(first, Issued, CancellationToken.None);
        var other = await _service.IssueAsync(second, Issued, CancellationToken.None);
        var now = Issued.AddMinutes(1);

        var replacement = await _service.IssueAsync(first, now, CancellationToken.None);
        Assert.NotEqual(initial.Secret, replacement.Secret);
        Assert.Null(await ValidateAsync(initial.Secret, now));
        Assert.Equal(first.AccountId, (await ValidateAsync(replacement.Secret, now))?.AccountId);
        Assert.Equal(Issued, (await StatusAsync(second, now)).IssuedAt);

        Assert.Equal(McpCredentialOutcome.Revoked, (await _service.RevokeAsync(first, now, CancellationToken.None)).Outcome);
        Assert.Equal(McpCredentialOutcome.Revoked, (await _service.RevokeAsync(first, now, CancellationToken.None)).Outcome);
        Assert.False((await StatusAsync(first, now)).HasValidToken);
        Assert.Null(await ValidateAsync(replacement.Secret, now));
        Assert.Equal(second.AccountId, (await ValidateAsync(other.Secret, now))?.AccountId);
    }

    [Fact]
    public async Task Malformed_or_missing_tokens_never_reach_the_store_but_unknown_canonical_ones_do()
    {
        var wellFormed = Base64Url.EncodeToString(new byte[32]);

        foreach (var malformed in new[] { null, "", wellFormed + "=", " " + wellFormed, wellFormed[..^1], wellFormed[..^1] + "+", wellFormed[..^1] + "B" })
        {
            Assert.Null(await ValidateAsync(malformed, Issued));
        }

        Assert.Equal(0, _credentials.ValidationCount);
        Assert.Null(await ValidateAsync(wellFormed, Issued));
        Assert.Equal(1, _credentials.ValidationCount);
    }

    [Fact]
    public async Task Token_management_refuses_anonymous_administrators_and_deactivated_accounts()
    {
        var administrator = _accounts.AddAt(new AccountId(Guid.NewGuid()), "mcp-admin@example.com", Role.Administrator);
        var deactivated = Registered("mcp-deactivated@example.com");
        _accounts.Deactivate(deactivated.AccountId!.Value, Issued, "Test deactivation");

        foreach (var (actor, outcome) in new[]
        {
            (ActingUser.Anonymous, McpCredentialOutcome.NotSignedIn),
            (ActingUser.ForAccount(administrator.Id, Role.Administrator), McpCredentialOutcome.NotForAdministrators),
            (deactivated, McpCredentialOutcome.Deactivated),
        })
        {
            var issued = await _service.IssueAsync(actor, Issued, CancellationToken.None);
            Assert.Equal(outcome, issued.Outcome);
            Assert.Null(issued.Secret);
            Assert.Equal(outcome, (await StatusAsync(actor, Issued)).Outcome);
            Assert.Equal(outcome, (await _service.RevokeAsync(actor, Issued, CancellationToken.None)).Outcome);
        }

        Assert.Equal(0, _credentials.ManagementCount);
    }

    private ActingUser Registered(string email)
    {
        var account = _accounts.Add(email, "walking42");
        return ActingUser.ForAccount(account.Id, account.Role);
    }

    private Task<McpTokenStatusResult> StatusAsync(ActingUser actor, DateTimeOffset now) =>
        _service.GetStatusAsync(actor, now, CancellationToken.None);

    private Task<ActingUser?> ValidateAsync(string? secret, DateTimeOffset now) =>
        _service.ValidateAsync(secret, now, CancellationToken.None);

    private sealed class CredentialStore : IMcpCredentialStore
    {
        private readonly Dictionary<AccountId, (byte[] Verifier, McpCredentialSlot Slot)> _slots = [];
        public int ValidationCount { get; private set; }
        public int ManagementCount { get; private set; }

        public Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken)
        {
            ManagementCount++;
            return Task.FromResult<McpCredentialSlot?>(_slots.TryGetValue(owner, out var value) ? value.Slot : new McpCredentialSlot(null, null));
        }

        public Task<bool> ReplaceAsync(AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt, CancellationToken cancellationToken)
        {
            ManagementCount++;
            _slots[owner] = (verifier, new McpCredentialSlot(issuedAt, expiresAt));
            return Task.FromResult(true);
        }

        public Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken)
        {
            ManagementCount++;
            _slots.Remove(owner);
            return Task.FromResult(true);
        }

        public Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken)
        {
            ValidationCount++;
            foreach (var (owner, stored) in _slots)
            {
                if (stored.Verifier.SequenceEqual(verifier) && stored.Slot.IssuedAt <= now && stored.Slot.ExpiresAt > now)
                {
                    return Task.FromResult<AccountId?>(owner);
                }
            }

            return Task.FromResult<AccountId?>(null);
        }
    }
}
