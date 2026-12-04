namespace HT.AcceptanceTests.Support.F011;

/// <summary>
/// ADR 0003: an AC run starts with an empty HT-AC database. Test-run hooks are not allowed per feature, so this
/// feature resets the schema through the public reset entry point before its first scenario. Every scenario uses
/// names of its own; the scenarios marked "reset database" (User Story 5) reset it again themselves.
/// </summary>
[Binding]
[Scope(Tag = "F011")]
public sealed class F011Hooks
{
    [BeforeFeature]
    public static async Task ResetAcDatabaseBeforeFeature()
    {
        await F011Driver.ResetDatabaseAsync();
    }
}
