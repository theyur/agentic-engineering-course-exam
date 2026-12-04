namespace HT.Application.Operator;

/// <summary>The texts of administrator creation, demo loading and demo history loading, worded as in the specs (ADR 0005).</summary>
public static class OperatorTexts
{
    public const string AdministratorNotConfigured = "no administrator configured";
    public const string AdministratorEmailInvalid = "configured email is not valid";
    public const string AdministratorAlreadyExists = "administrator already exists";
    public const string EmailBelongsToRegisteredUser = "email belongs to a registered user";
    public const string AdministratorPasswordRule = "configured password does not meet the password rule";
    public const string AdministratorCreated = "administrator created";
    public const string DemoPasswordNotConfigured = "no demo password configured";
    public const string DemoPasswordRule = "demo password does not meet the password rule";
    public const string DemoAccountCreated = "created";
    public const string DemoAccountAlreadyExists = "already exists";
    public const string SeedCatalogLoaded = "seed catalog loaded";
    public const string CatalogNotEmpty = "catalog not empty";
    public const string DemoCustomHabitsAdded = "demo custom habits added";
    public const string DemoGoalsAdded = "demo goals added";
    public const string DemoRecordsAdded = "demo records added";

    /// <summary>Slice 9 (FR-031): the result of a demo community account whose public display name another account holds.</summary>
    public const string DemoDisplayNameTaken = "public display name already taken";

    /// <summary>Slice 10 (FR-030): the suggestion result of a demo suggester account created with its suggestions.</summary>
    public const string DemoSuggestionsAdded = "demo suggestions added";

    /// <summary>Slice 10 (FR-030): the result of a demo suggester account one of whose catalog habit names is already taken.</summary>
    public const string DemoCatalogHabitNameTaken = "catalog habit name already taken";
}
