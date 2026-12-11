using System.Text.RegularExpressions;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Domain.Evaluation;
using HT.Domain.Goals;
using static HT.AcceptanceTests.Support.F014.F014Text;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>
/// Runs what an F014 When step names: token management (FR-001 to FR-011) and the personal reads of FR-012 to FR-023.
/// acceptance.md ("Results reads"): "the commitments of X", "the evaluation periods of X" and "the commitments and
/// evaluation periods of X" all name the one results read of FR-014 for the scope X.
/// </summary>
public sealed class F014Reads(F014Arrange arrange, F014Context context, F014Driver driver)
{
    /// <summary>A state filter the read does not support ("Overdue"): a value outside the evaluation states.</summary>
    public const EvaluationState UnsupportedState = (EvaluationState)99;

    /// <summary>"&lt;actor&gt; reads|requests &lt;phrase&gt;".</summary>
    public async Task ActAsync(string actorToken, string phrase)
    {
        await arrange.FlushAsync();
        var (actor, user) = arrange.Actor(actorToken);
        context.WhenActor = actor;
        context.Validated = false;

        var token = Regex.Match(phrase.Trim(), "^(?:their )?token (status|generation|regeneration|revocation) at (" + T + ")$");
        if (token.Success)
        {
            await TokenOperationAsync(user, token.Groups[1].Value, Instant(token.Groups[2].Value));
            return;
        }

        var text = phrase.Trim();
        var at = context.ReadTime ?? DefaultWhen;
        var timed = Regex.Match(text, "^(.+) at (" + T + ")$");
        if (timed.Success)
        {
            text = timed.Groups[1].Value;
            at = Instant(timed.Groups[2].Value);
        }

        context.WhenTime = at;
        context.Read = await ReadAsync(actor, user, text, at);
    }

    public async Task TokenOperationAsync(ActingUser user, string operation, DateTimeOffset at)
    {
        context.WhenTime = at;
        context.TokenOperation = operation;
        driver.SetNow(at);
        switch (operation)
        {
            case "generation":
            case "regeneration":
                context.Issue = await driver.IssueTokenAsync(user, at);
                break;
            case "status":
                context.Status = await driver.GetTokenStatusAsync(user, at);
                break;
            case "revocation":
                context.Revocations.Add(await driver.RevokeTokenAsync(user, at));
                break;
            default:
                throw new InvalidOperationException($"\"{operation}\" is not a token operation.");
        }
    }

    public static EvaluationState? Filter(string text) => text.Trim() switch
    {
        "none" => null,
        var name when Enum.TryParse<EvaluationState>(name, ignoreCase: false, out var state) && Enum.IsDefined(state) => state,
        _ => UnsupportedState,
    };

    /// <summary>A personal read by the acting user at the instant given; what it gave is also kept by kind.</summary>
    public async Task<F014Read> ReadAsync(string? actor, ActingUser user, string phrase, DateTimeOffset at)
    {
        driver.SetNow(at);
        var text = phrase.Trim();
        EvaluationState? filter = null;
        var filtered = Regex.Match(text, "^(.+) with the state filter (\\S+)$");
        if (filtered.Success)
        {
            text = filtered.Groups[1].Value;
            filter = Filter(filtered.Groups[2].Value);
        }

        text = Regex.Replace(text, ", before the goal starts$", string.Empty);

        if (text == "the same range")
        {
            var (scope, from, through) = context.LastResultsQuery
                ?? throw new InvalidOperationException("\"the same range\" follows no results read.");
            return await ResultsAsync(phrase, user, scope, from, through, filter, at);
        }

        if (Regex.IsMatch(text, "^(?:their|the) current goals$"))
        {
            var result = await driver.CurrentGoalsAsync(user, at);
            return new F014Read(phrase, result.Outcome, result.Message, result.Value);
        }

        if (Regex.IsMatch(text, "^(?:their|the) goal history$"))
        {
            var result = await driver.GoalHistoryAsync(user, at);
            return new F014Read(phrase, result.Outcome, result.Message, result.Value);
        }

        Match match;
        if ((match = Regex.Match(text, "^the attempts of (.+)$")).Success)
        {
            var goal = GoalScope(actor, match.Groups[1].Value);
            var result = await driver.AttemptsAsync(user, goal.Goal!.Value, at);
            return new F014Read(phrase, result.Outcome, result.Message, result.Value);
        }

        if ((match = Regex.Match(text, "^the report of (.+)$")).Success)
        {
            var scope = Scope(actor, match.Groups[1].Value);
            var result = await driver.ReportAsync(user, scope.Goal!.Value, scope.Attempt, at);
            return new F014Read(phrase, result.Outcome, result.Message, result.Value);
        }

        if ((match = Regex.Match(text, "^the range consistency from (" + D + ") to (" + D + ") of (.+)$")).Success
            || (match = Regex.Match(text, "^the range consistency of (?<target>.+) from (?<a>" + D + ") to (?<b>" + D + ")$")).Success)
        {
            var (target, from, through) = match.Groups["target"].Success
                ? (match.Groups["target"].Value, Date(match.Groups["a"].Value), Date(match.Groups["b"].Value))
                : (match.Groups[3].Value, Date(match.Groups[1].Value), Date(match.Groups[2].Value));
            return await RangeConsistencyAsync(phrase, user, Scope(actor, target), from, through, at);
        }

        if ((match = Regex.Match(text, "^the commitments and the range consistency of (.+) from (" + D + ") to (" + D + ")$")).Success)
        {
            var scope = Scope(actor, match.Groups[1].Value);
            var from = Date(match.Groups[2].Value);
            var through = Date(match.Groups[3].Value);
            await ResultsAsync(phrase, user, scope, from, through, filter, at);
            return await RangeConsistencyAsync(phrase, user, scope, from, through, at);
        }

        if ((match = Regex.Match(text, "^the existing web history of (.+) from (" + D + ") to (" + D + ")$")).Success)
        {
            var goal = GoalScope(actor, match.Groups[1].Value);
            context.WebHistory = await driver.GetHistoryAsync(user, goal.Goal!.Value, Date(match.Groups[2].Value), Date(match.Groups[3].Value));
            return new F014Read(phrase, McpReadOutcome.Found, null, context.WebHistory);
        }

        if ((match = Regex.Match(text, "^the commitments from (" + D + ") to (" + D + ") of (.+)$")).Success)
        {
            return await ResultsAsync(
                phrase, user, Scope(actor, match.Groups[3].Value), Date(match.Groups[1].Value), Date(match.Groups[2].Value), filter, at);
        }

        if ((match = Regex.Match(
                text,
                "^(?<goals>the goal's |the )(?:commitments and evaluation periods|commitments|evaluation periods)(?: of (?<target>.+))? from (?<a>" + D + ") to (?<b>" + D + ")$")).Success)
        {
            F014Scope scope;
            if (match.Groups["target"].Success)
            {
                scope = Scope(actor, match.Groups["target"].Value);
            }
            else if (match.Groups["goals"].Value == "the goal's ")
            {
                scope = GoalScope(actor, "the goal");
            }
            else
            {
                throw new InvalidOperationException($"\"{phrase}\" names no scope.");
            }

            return await ResultsAsync(phrase, user, scope, Date(match.Groups["a"].Value), Date(match.Groups["b"].Value), filter, at);
        }

        throw new InvalidOperationException($"Cannot read the read \"{phrase}\".");
    }

    private async Task<F014Read> ResultsAsync(
        string phrase, ActingUser user, F014Scope scope, DateOnly from, DateOnly through, EvaluationState? filter, DateTimeOffset at)
    {
        context.LastResultsQuery = (scope, from, through);
        context.LastFilter = filter;
        var result = await driver.EvaluationsAsync(user, scope.ToScope(), from, through, filter, at);
        context.Evaluations = result;
        return new F014Read(phrase, result.Outcome, result.Message, result.Value);
    }

    private async Task<F014Read> RangeConsistencyAsync(
        string phrase, ActingUser user, F014Scope scope, DateOnly from, DateOnly through, DateTimeOffset at)
    {
        if (scope.Kind == McpScopeKind.OwnGoals)
        {
            throw new InvalidOperationException("A range consistency names a goal or an attempt.");
        }

        var result = await driver.RangeConsistencyAsync(user, scope.Goal!.Value, scope.Attempt, from, through, at);
        context.RangeConsistency = result;
        return new F014Read(phrase, result.Outcome, result.Message, result.Value);
    }

    // ------------------------------------------------------------ scopes

    /// <summary>
    /// "their own goals" / "`x`'s own goals", "attempt N of G", "the attempt identifier of attempt N of "A", given with
    /// the goal "B"" (attempt N named with the goal B), or a goal G.
    /// </summary>
    public F014Scope Scope(string? actor, string text)
    {
        var trimmed = text.Trim();
        if (Regex.IsMatch(trimmed, "^(?:their|`[^`]+`'s) own goals$"))
        {
            return new F014Scope(McpScopeKind.OwnGoals, null, null);
        }

        var identifier = Regex.Match(trimmed, "^the attempt identifier of attempt (\\d+) of \"([^\"]+)\", given with the goal \"([^\"]+)\"$");
        if (identifier.Success)
        {
            arrange.GoalNamed(actor, identifier.Groups[2].Value);
            var with = arrange.GoalNamed(actor, identifier.Groups[3].Value);
            return new F014Scope(McpScopeKind.Attempt, with.Id, Int(identifier.Groups[1].Value));
        }

        var attempt = Regex.Match(trimmed, "^attempt (\\d+) of (.+)$");
        if (attempt.Success)
        {
            var goal = GoalScope(actor, attempt.Groups[2].Value);
            return new F014Scope(McpScopeKind.Attempt, goal.Goal, Int(attempt.Groups[1].Value));
        }

        return GoalScope(actor, trimmed);
    }

    /// <summary>"\"G\"", "`x`'s goal \"G\"", "the goal" or "a goal identifier that belongs to no goal".</summary>
    public F014Scope GoalScope(string? actor, string text)
    {
        var trimmed = text.Trim();
        GoalId id;
        Match match;
        if (trimmed == "a goal identifier that belongs to no goal")
        {
            id = new GoalId(Guid.NewGuid());
        }
        else if (trimmed == "the goal")
        {
            id = arrange.OnlyGoalOf(actor ?? throw new InvalidOperationException("\"the goal\" needs an acting user.")).Id;
        }
        else if ((match = Regex.Match(trimmed, "^`([^`]+)`'s goal \"([^\"]+)\"$")).Success)
        {
            id = arrange.GoalOf(match.Groups[1].Value, match.Groups[2].Value).Id;
        }
        else if ((match = Regex.Match(trimmed, "^\"([^\"]+)\"$")).Success)
        {
            id = arrange.GoalNamed(actor, match.Groups[1].Value).Id;
        }
        else
        {
            throw new InvalidOperationException($"\"{text}\" names no goal.");
        }

        return new F014Scope(McpScopeKind.Goal, id, null);
    }
}
