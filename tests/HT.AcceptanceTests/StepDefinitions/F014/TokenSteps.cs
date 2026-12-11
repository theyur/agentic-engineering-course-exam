using System.Text.RegularExpressions;
using HT.AcceptanceTests.Support.F014;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.StepDefinitions.F014;

/// <summary>The steps of MCP access token management and validation (FR-001 to FR-011, FR-024).</summary>
[Binding]
[Scope(Tag = "F014")]
public sealed class TokenSteps(F014Arrange arrange, F014Context context, F014Driver driver, F014Reads reads)
{
    private static readonly McpCredentialOutcome[] Refusals =
    [
        McpCredentialOutcome.NotSignedIn,
        McpCredentialOutcome.NotForAdministrators,
        McpCredentialOutcome.Deactivated,
    ];

    // ------------------------------------------------------------ Given

    [Given(@"^the active registered user `([^`]+)` has never generated an MCP access token$")]
    [Given(@"^`([^`]+)` has never generated a token$")]
    public void GivenNeverGenerated(string user) => arrange.RegisteredUser(user);

    [Given(@"^the registered user `([^`]+)` in `([^`]+)`$")]
    public void GivenRegisteredUserIn(string user, string zone) => arrange.RegisteredUser(user, zone);

    [Given(@"^`([^`]+)` generated a token with secret (S\d+) at (" + T + ")$")]
    public void GivenGenerated(string user, string secret, string at) => arrange.TokenGenerated(user, secret, Instant(at));

    /// <summary>Regeneration is the generation use case run while a token is valid (FR-005).</summary>
    [Given(@"^`([^`]+)` regenerated it at (" + T + "), which returned (S\\d+)$")]
    public void GivenRegenerated(string user, string at, string secret) => arrange.TokenGenerated(user, secret, Instant(at));

    [Given(@"^the administrator `([^`]+)` deactivated `([^`]+)` at (" + T + ")$")]
    public void GivenAdministratorDeactivated(string administrator, string user, string at)
    {
        arrange.Administrator(administrator);
        arrange.Deactivated(user, Instant(at), administrator);
    }

    [Given(@"^`([^`]+)` is an active registered user with a token whose secret is (S\d+), generated at (" + T + ")$")]
    public void GivenUserWithToken(string user, string secret, string at)
    {
        arrange.RegisteredUser(user);
        arrange.TokenGenerated(user, secret, Instant(at));
    }

    [Given(@"^`([^`]+)` is a registered user who was deactivated at (" + T + ")$")]
    public void GivenDeactivatedUser(string user, string at)
    {
        arrange.RegisteredUser(user);
        arrange.Deactivated(user, Instant(at));
    }

    [Given(@"^`([^`]+)` is an administrator$")]
    public void GivenAdministrator(string administrator) => arrange.Administrator(administrator);

    // ------------------------------------------------------------ When

    [When(@"^`([^`]+)` generates a token at (" + T + ")$")]
    [When(@"^`([^`]+)` regenerates the token at (" + T + ")$")]
    public async Task WhenGenerates(string user, string at)
    {
        await arrange.FlushAsync();
        context.WhenActor = user;
        context.Validated = false;
        await reads.TokenOperationAsync(arrange.Account(user).ActingUser, "generation", Instant(at));
    }

    [When(@"^`([^`]+)` generates a token at (" + T + "), which returns (S\\d+)$")]
    [When(@"^`([^`]+)` regenerates their token at (" + T + "), which returns (S\\d+)$")]
    public async Task WhenGeneratesWhichReturns(string user, string at, string secret)
    {
        await WhenGenerates(user, at);
        var issued = context.Issue!;
        Assert.True(issued.Outcome == McpCredentialOutcome.Issued, $"Generating {secret} gave {issued.Outcome}: \"{issued.Message}\".");
        Assert.False(string.IsNullOrEmpty(issued.Secret), $"Generating {secret} gave no secret.");
        context.Secrets[secret] = issued.Secret!;
    }

    [When(@"^`([^`]+)` revokes (?:the|their) token(?: again)? at (" + T + ")$")]
    public async Task WhenRevokes(string user, string at)
    {
        await arrange.FlushAsync();
        context.WhenActor = user;
        context.Validated = false;
        await reads.TokenOperationAsync(arrange.Account(user).ActingUser, "revocation", Instant(at));
    }

    [When(@"^(S\d+) is validated at (" + T + ")$")]
    public async Task WhenSecretValidated(string secret, string at)
    {
        await arrange.FlushAsync();
        await ValidateAsync(SecretOf(secret), Instant(at));
    }

    [When(@"^the token (.+) is validated at (" + T + ")$")]
    public async Task WhenTokenValidated(string token, string at)
    {
        await arrange.FlushAsync();
        await ValidateAsync(TokenText(token), Instant(at));
    }

    [When(@"^(S\d+) and (S\d+) are validated at (" + T + ")$")]
    public async Task WhenBothValidated(string first, string second, string at)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        context.WhenTime = instant;
        driver.SetNow(instant);
        context.Validations[first] = await driver.ValidateTokenAsync(SecretOf(first), instant);
        context.Validations[second] = await driver.ValidateTokenAsync(SecretOf(second), instant);
    }

    [When(@"^`([^`]+)` reactivates `([^`]+)` at (" + T + ")$")]
    public async Task WhenReactivates(string administrator, string user, string at)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        context.WhenTime = instant;
        driver.SetNow(instant);
        var result = await driver.ReactivateAsync(arrange.Account(administrator).ActingUser, arrange.Account(user).Id);
        Assert.True(result.Outcome == AccountReactivateOutcome.Reactivated, $"Reactivating `{user}` gave {result.Outcome}: \"{result.Message}\".");
    }

    [When(@"^`([^`]+)` changes their password from `([^`]+)` to `([^`]+)` at (" + T + ")$")]
    public async Task WhenChangesPassword(string user, string current, string next, string at)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        context.WhenTime = instant;
        context.WhenActor = user;
        driver.SetNow(instant);
        var account = arrange.Account(user);
        var result = await driver.ChangePasswordAsync(account.ActingUser, current, next);
        Assert.True(result.Outcome == PasswordChangeOutcome.Changed, $"Changing the password gave {result.Outcome}: \"{result.Message}\".");
        account.Password = next;
    }

    // ------------------------------------------------------------ Then: generation, status, revocation

    [Then(@"^the operation succeeds and returns the secret (S\d+)$")]
    public async Task ThenIssuedSecret(string secret)
    {
        await arrange.FlushAsync();
        var issued = context.Issue ?? throw new InvalidOperationException("No token was generated.");
        Assert.Equal(McpCredentialOutcome.Issued, issued.Outcome);
        Assert.False(string.IsNullOrEmpty(issued.Secret), "Generation returned no secret.");
        context.Secrets[secret] = issued.Secret!;
    }

    [Then(@"^the operation succeeds and returns a secret (S\d+) that differs from (S\d+)$")]
    public async Task ThenIssuedDifferentSecret(string secret, string previous)
    {
        await ThenIssuedSecret(secret);
        Assert.NotEqual(SecretOf(previous), SecretOf(secret));
    }

    [Then(@"^the operation succeeds$")]
    public void ThenOperationSucceeds()
    {
        switch (context.TokenOperation)
        {
            case "revocation":
                Assert.Equal(McpCredentialOutcome.Revoked, context.Revocations[^1].Outcome);
                break;
            case "generation":
            case "regeneration":
                Assert.Equal(McpCredentialOutcome.Issued, context.Issue!.Outcome);
                break;
            case "status":
                Assert.Equal(McpCredentialOutcome.Read, context.Status!.Outcome);
                break;
            default:
                throw new InvalidOperationException("No token operation ran.");
        }
    }

    [Then(@"^the revocation succeeds$")]
    public void ThenRevocationSucceeds()
    {
        Assert.NotEmpty(context.Revocations);
        Assert.Equal(McpCredentialOutcome.Revoked, context.Revocations[^1].Outcome);
    }

    [Then(@"^both revocations succeed$")]
    public void ThenBothRevocationsSucceed()
    {
        Assert.Equal(2, context.Revocations.Count);
        Assert.All(context.Revocations, revocation => Assert.Equal(McpCredentialOutcome.Revoked, revocation.Outcome));
    }

    [Then(@"^the status is a valid token issued at (" + T + ") that expires at (" + T + ")$")]
    public void ThenStatusValid(string issuedAt, string expiresAt) =>
        AssertValid(context.Status ?? throw new InvalidOperationException("No status was read."), issuedAt, expiresAt);

    [Then(@"^the status is no valid token$")]
    public void ThenStatusNone() => AssertNoValidToken(context.Status ?? throw new InvalidOperationException("No status was read."));

    [Then(@"^the status does not contain the secret (S\d+)$")]
    public void ThenStatusWithoutSecret(string secret) => AssertWithout(context.Status!, secret);

    // Each step form has its own binding: Reqnroll passes no argument for an optional capture group that does not match.

    /// <summary>The status read at the instant of the item's When step.</summary>
    [Then(@"^`([^`]+)`'s token status is a valid token issued at (" + T + ") that expires at (" + T + ")$")]
    public async Task ThenAccountStatusValid(string user, string issuedAt, string expiresAt) =>
        AssertValid(await StatusAsync(user, null), issuedAt, expiresAt);

    [Then(@"^`([^`]+)`'s token status at (" + T + ") is a valid token issued at (" + T + ") that expires at (" + T + ")$")]
    public async Task ThenAccountStatusAtValid(string user, string at, string issuedAt, string expiresAt) =>
        AssertValid(await StatusAsync(user, at), issuedAt, expiresAt);

    [Then(@"^`([^`]+)`'s token status is a valid token issued at (" + T + ") that expires at (" + T + "), without (S\\d+)$")]
    public async Task ThenAccountStatusValidWithout(string user, string issuedAt, string expiresAt, string without)
    {
        var status = await StatusAsync(user, null);
        AssertValid(status, issuedAt, expiresAt);
        AssertWithout(status, without);
    }

    [Then(@"^`([^`]+)`'s token status at (" + T + ") is a valid token issued at (" + T + ") that expires at (" + T + "), without (S\\d+)$")]
    public async Task ThenAccountStatusAtValidWithout(string user, string at, string issuedAt, string expiresAt, string without)
    {
        var status = await StatusAsync(user, at);
        AssertValid(status, issuedAt, expiresAt);
        AssertWithout(status, without);
    }

    /// <summary>The status read at the instant of the item's When step.</summary>
    [Then(@"^`([^`]+)`'s token status is no valid token$")]
    public async Task ThenAccountStatusNone(string user) => AssertNoValidToken(await StatusAsync(user, null));

    [Then(@"^`([^`]+)`'s token status at (" + T + ") is no valid token$")]
    public async Task ThenAccountStatusAtNone(string user, string at) => AssertNoValidToken(await StatusAsync(user, at));

    [Then(@"^`([^`]+)`'s token status at (" + T + ") shows the expiry (" + T + ")$")]
    public async Task ThenAccountStatusExpiry(string user, string at, string expiresAt)
    {
        var status = await StatusAsync(user, at);
        Assert.Equal(McpCredentialOutcome.Read, status.Outcome);
        Assert.True(status.HasValidToken, "The status shows no valid token.");
        Assert.Equal(Instant(expiresAt), status.ExpiresAt);
    }

    [Then(@"^the request is refused and no secret or token status is returned$")]
    public void ThenTokenRequestRefused()
    {
        switch (context.TokenOperation)
        {
            case "generation":
            case "regeneration":
                var issued = context.Issue!;
                Assert.Contains(issued.Outcome, Refusals);
                Assert.Null(issued.Secret);
                Assert.Null(issued.IssuedAt);
                Assert.Null(issued.ExpiresAt);
                break;
            case "status":
                var status = context.Status!;
                Assert.Contains(status.Outcome, Refusals);
                Assert.False(status.HasValidToken, "A refused status read shows a valid token.");
                Assert.Null(status.IssuedAt);
                Assert.Null(status.ExpiresAt);
                break;
            case "revocation":
                Assert.Contains(context.Revocations[^1].Outcome, Refusals);
                break;
            default:
                throw new InvalidOperationException("No token operation ran.");
        }
    }

    // ------------------------------------------------------------ Then: validation

    [Then(@"^validating (S\d+) at (" + T + ") (?:still )?returns the account `([^`]+)`$")]
    public async Task ThenValidatingReturnsAccount(string secret, string at, string user)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        driver.SetNow(instant);
        AssertAccount(await driver.ValidateTokenAsync(SecretOf(secret), instant), user);
    }

    [Then(@"^validating (S\d+) at (" + T + ") returns no authenticated identity$")]
    public async Task ThenValidatingReturnsNobody(string secret, string at)
    {
        await arrange.FlushAsync();
        var instant = Instant(at);
        driver.SetNow(instant);
        var identity = await driver.ValidateTokenAsync(SecretOf(secret), instant);
        Assert.True(identity is null, $"Validating {secret} returned the account {identity?.AccountId}.");
    }

    [Then(@"^no authenticated identity is returned$")]
    public void ThenNobody()
    {
        Assert.True(context.Validated, "No validation ran.");
        Assert.True(context.Validation is null, $"Validation returned the account {context.Validation?.AccountId}.");
    }

    [Then(@"^(S\d+) returns the account `([^`]+)`$")]
    public void ThenSecretReturnsAccount(string secret, string user) =>
        AssertAccount(context.Validations[secret], user);

    // ------------------------------------------------------------ helpers

    private async Task ValidateAsync(string? secret, DateTimeOffset at)
    {
        context.WhenTime = at;
        driver.SetNow(at);
        context.Validation = await driver.ValidateTokenAsync(secret, at);
        context.Validated = true;
    }

    private string SecretOf(string name) =>
        context.Secrets.TryGetValue(name, out var secret) ? secret : throw new InvalidOperationException($"No secret {name} was returned.");

    /// <summary>The token texts of AC-007.</summary>
    private string TokenText(string token)
    {
        var text = token.Trim();
        var quoted = Regex.Match(text, "^the (?:empty )?text \"([^\"]*)\"$");
        if (quoted.Success)
        {
            return quoted.Groups[1].Value;
        }

        var replaced = Regex.Match(text, "^(S\\d+) with its last character replaced by a different character$");
        if (replaced.Success)
        {
            var secret = SecretOf(replaced.Groups[1].Value);
            var last = secret[^1];
            return secret[..^1] + (last == 'A' ? 'B' : 'A');
        }

        var followed = Regex.Match(text, "^(S\\d+) followed by the character \"(.)\"$");
        if (followed.Success)
        {
            return SecretOf(followed.Groups[1].Value) + followed.Groups[2].Value;
        }

        throw new InvalidOperationException($"\"{token}\" names no token.");
    }

    private async Task<McpTokenStatusResult> StatusAsync(string user, string? at)
    {
        await arrange.FlushAsync();
        var instant = string.IsNullOrEmpty(at)
            ? context.WhenTime ?? throw new InvalidOperationException("The item's When step has not run.")
            : Instant(at);
        driver.SetNow(instant);
        return await driver.GetTokenStatusAsync(arrange.Account(user).ActingUser, instant);
    }

    private void AssertAccount(ActingUser? identity, string user)
    {
        Assert.True(identity is not null, $"Validation returned no authenticated identity, expected `{user}`.");
        Assert.Equal(arrange.Account(user).Id, identity!.AccountId);
    }

    private static void AssertValid(McpTokenStatusResult status, string issuedAt, string expiresAt)
    {
        Assert.Equal(McpCredentialOutcome.Read, status.Outcome);
        Assert.True(status.HasValidToken, "The status shows no valid token.");
        Assert.Equal(Instant(issuedAt), status.IssuedAt);
        Assert.Equal(Instant(expiresAt), status.ExpiresAt);
    }

    private static void AssertNoValidToken(McpTokenStatusResult status)
    {
        Assert.Equal(McpCredentialOutcome.Read, status.Outcome);
        Assert.False(status.HasValidToken, $"The status shows a valid token issued at {status.IssuedAt}.");
    }

    private void AssertWithout(McpTokenStatusResult status, string secret)
    {
        var value = SecretOf(secret);
        F014Checks.ContainsNone(status, "The token status", [value]);
        Assert.DoesNotContain(value, status.ToString(), StringComparison.Ordinal);
    }
}
