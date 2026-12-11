using System.Text.RegularExpressions;

namespace HT.AcceptanceTests.Support.F014;

/// <summary>
/// ADR 0003: an AC run starts with an empty HT-AC database. Test-run hooks are not allowed per feature, so this feature
/// resets the schema through the public reset entry point before its first scenario. Every scenario then gets the
/// email prefix of acceptance.md ("Names in the database"): `f14.acNNN` and, in an Examples row, `.r` and the row's
/// number, so rows never share data.
/// </summary>
[Binding]
[Scope(Tag = "F014")]
public sealed class F014Hooks(F014Context context, ScenarioContext scenario)
{
    /// <summary>The Examples rows of each item run so far in this feature run (rows are numbered from 1).</summary>
    private static readonly Dictionary<string, int> RowsRun = new(StringComparer.Ordinal);

    [BeforeFeature]
    public static async Task ResetAcDatabaseBeforeFeature()
    {
        lock (RowsRun)
        {
            RowsRun.Clear();
        }

        await F014Driver.ResetDatabaseAsync();
    }

    [BeforeScenario]
    public void NameTheScenario()
    {
        var info = scenario.ScenarioInfo;
        var tag = info.Tags.Select(t => Regex.Match(t, @"^AC-(\d{3})$")).FirstOrDefault(m => m.Success)
            ?? throw new InvalidOperationException($"The scenario \"{info.Title}\" has no AC tag.");
        var prefix = "f14.ac" + tag.Groups[1].Value;
        if (info.Arguments is { Count: > 0 })
        {
            int row;
            lock (RowsRun)
            {
                RowsRun.TryGetValue(tag.Value, out var run);
                row = run + 1;
                RowsRun[tag.Value] = row;
            }

            prefix += ".r" + row.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        context.Prefix = prefix;
    }
}
