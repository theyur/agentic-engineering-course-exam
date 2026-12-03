namespace HT.AcceptanceTests.Support.F010;

/// <summary>
/// ADR 0003: an AC run starts with an empty HT-AC database. Test-run hooks are not allowed per feature, so this
/// feature resets the schema through the public reset entry point before its first scenario. Every scenario uses
/// names of its own; the scenarios marked "reset database" reset it again themselves.
/// </summary>
[Binding]
[Scope(Tag = "F010")]
public sealed class F010Hooks
{
    [BeforeFeature]
    public static async Task ResetAcDatabaseBeforeFeature()
    {
        await F010Driver.ResetDatabaseAsync();
    }
}
