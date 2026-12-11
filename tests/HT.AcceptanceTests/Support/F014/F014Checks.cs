using System.Collections;
using System.Reflection;
using HT.Application.Mcp;
using HT.Domain.Habits;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>The assertions of the F014 Then steps: each checks exactly what the item writes.</summary>
public static class F014Checks
{
    // ------------------------------------------------------------ texts in a result

    /// <summary>Every text a value holds: its strings and those of every public property, list item and dictionary entry.</summary>
    public static List<string> Strings(object? value)
    {
        var texts = new List<string>();
        Walk(value, texts, new HashSet<object>(ReferenceEqualityComparer.Instance), 0);
        return texts;
    }

    private static void Walk(object? value, List<string> texts, HashSet<object> seen, int depth)
    {
        if (value is null || depth > 20)
        {
            return;
        }

        if (value is string text)
        {
            texts.Add(text);
            return;
        }

        var type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || value is decimal or DateOnly or DateTime or DateTimeOffset or TimeSpan or Guid)
        {
            return;
        }

        if (!type.IsValueType && !seen.Add(value))
        {
            return;
        }

        if (value is IEnumerable items)
        {
            foreach (var item in items)
            {
                Walk(item, texts, seen, depth + 1);
            }

            return;
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length > 0)
            {
                continue;
            }

            Walk(property.GetValue(value), texts, seen, depth + 1);
        }
    }

    /// <summary>No text of the value contains any of the texts given.</summary>
    public static void ContainsNone(object? value, string label, IEnumerable<string> forbidden)
    {
        var texts = Strings(value);
        foreach (var text in forbidden)
        {
            var hit = texts.FirstOrDefault(candidate => candidate.Contains(text, StringComparison.Ordinal));
            Assert.True(hit is null, $"{label} contains \"{text}\" (in \"{hit}\").");
        }
    }

    // ------------------------------------------------------------ figures

    public static void Consistency(McpConsistency actual, F014Text.ConsistencySpec expected, string label)
    {
        Assert.True(
            actual.Percent == expected.Percent && actual.MetCount == expected.Met && actual.FinalCount == expected.Final,
            $"{label}: the consistency is {Describe(actual)}, expected {expected.Text}.");
    }

    public static string Describe(McpConsistency consistency) =>
        consistency.Percent is { } percent
            ? $"{percent}% ({consistency.MetCount} of {consistency.FinalCount})"
            : $"N/A ({consistency.MetCount} of {consistency.FinalCount})";

    // ------------------------------------------------------------ results (FR-014)

    public static string Describe(McpEvaluationResult result) =>
        $"\"{result.OwnGoalName ?? result.HabitName}\" {result.Kind} {result.FirstDate:yyyy-MM-dd}..{result.LastDate:yyyy-MM-dd} " +
        $"attempt {result.AttemptNumber} {result.State} progress {result.Progress.Value?.ToString() ?? "none"}/{result.Progress.Of} " +
        $"target {result.Target.Amount?.ToString() ?? "none"}";

    /// <summary>Whether a result is the one written (as far as written).</summary>
    public static bool Matches(McpEvaluationResult actual, F014Text.ResultSpec expected, F014Goal? goal)
    {
        if (goal is not null && actual.GoalId != goal.Id)
        {
            return false;
        }

        if (expected.IsPeriod is { } period
            && actual.Kind != (period ? McpEvaluationKind.EvaluationPeriod : McpEvaluationKind.Commitment))
        {
            return false;
        }

        if (actual.FirstDate != expected.First || actual.LastDate != expected.Last)
        {
            return false;
        }

        if (expected.Attempt is { } attempt && actual.AttemptNumber != attempt)
        {
            return false;
        }

        if (expected.State is { } state && actual.State != state)
        {
            return false;
        }

        // A commitment without a record has no recorded value (slice 5); a "done" commitment has a Yes record.
        if (expected.NoRecord && actual.Progress.Value is not null)
        {
            return false;
        }

        if (expected.Done && actual.Progress.Value is not >= 1)
        {
            return false;
        }

        if (expected.Amount is { } amount)
        {
            if (actual.Progress.Value != amount)
            {
                return false;
            }

            if (expected.AmountUnit is { } unit && !UnitIs(actual.Target, unit))
            {
                return false;
            }
        }

        if (expected.ProgressValue is { } value && (actual.Progress.Value != value || actual.Progress.Of != expected.ProgressOf))
        {
            return false;
        }

        return expected.Target is not { } target || actual.Target.Amount == target;
    }

    /// <summary>"5 minutes" is a duration goal in minutes; "12 laps" a count goal with the unit laps.</summary>
    public static bool UnitIs(McpTarget target, string unit) =>
        unit is "minutes"
            ? target.Measurement == Measurement.Duration && target.DurationUnit == DurationUnit.Minutes
            : target.Measurement == Measurement.Count && target.CountUnit == unit;

    /// <summary>Exactly the results written, in any order.</summary>
    public static void ExactlyInAnyOrder(
        IReadOnlyList<McpEvaluationResult> actual, IReadOnlyList<F014Text.ResultSpec> expected, Func<F014Text.ResultSpec, F014Goal?> goalOf)
    {
        var remaining = actual.ToList();
        foreach (var spec in expected)
        {
            var goal = goalOf(spec);
            var match = remaining.FirstOrDefault(result => Matches(result, spec, goal));
            Assert.True(match is not null, $"No result is \"{spec.Text}\". The results are: {string.Join("; ", actual.Select(Describe))}.");
            remaining.Remove(match!);
        }

        Assert.True(remaining.Count == 0, $"Results not written are returned: {string.Join("; ", remaining.Select(Describe))}.");
    }

    /// <summary>Exactly the results written, in the order written.</summary>
    public static void ExactlyInOrder(
        IReadOnlyList<McpEvaluationResult> actual, IReadOnlyList<F014Text.ResultSpec> expected, Func<F014Text.ResultSpec, F014Goal?> goalOf)
    {
        Assert.True(
            actual.Count == expected.Count,
            $"{actual.Count} results are returned, expected {expected.Count}: {string.Join("; ", actual.Select(Describe))}.");
        for (var index = 0; index < expected.Count; index++)
        {
            Assert.True(
                Matches(actual[index], expected[index], goalOf(expected[index])),
                $"Result {index + 1} is {Describe(actual[index])}, expected \"{expected[index].Text}\".");
        }
    }
}
