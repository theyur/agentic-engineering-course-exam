namespace HT.AcceptanceTests.Support.F012;

/// <summary>
/// ADR 0003: an AC run starts with an empty HT-AC database. Test-run hooks are not allowed per feature, so this
/// feature resets the schema through the public reset entry point before its first scenario. Every scenario uses
/// names of its own; the scenarios of User Story 5 reset it again themselves ("the earlier demo tasks run at T").
/// </summary>
[Binding]
[Scope(Tag = "F012")]
public sealed class F012Hooks
{
    [BeforeFeature]
    public static async Task ResetAcDatabaseBeforeFeature()
    {
        await F012Driver.ResetDatabaseAsync();
    }
}
