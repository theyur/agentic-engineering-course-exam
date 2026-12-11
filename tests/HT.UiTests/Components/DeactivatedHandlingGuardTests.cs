using System.Reflection;
using System.Text.RegularExpressions;
using HT.UiTests.Components.Account;
using HT.UiTests.Components.Administration;
using HT.UiTests.Components.Community;
using HT.UiTests.Components.Exemptions;
using HT.UiTests.Components.Feedback;
using HT.UiTests.Components.GoalForms;
using HT.UiTests.Components.Pages;
using HT.UiTests.Components.Records;
using HT.UiTests.Components.Reports;
using HT.UiTests.Components.Suggestions;

namespace HT.UiTests.Components;

/// <summary>
/// Slice 11 (HP-006, research R-17, T046): every page and dialog that calls a use case with an acting user handles its
/// <c>Deactivated</c> outcome by ending the session, and has a bUnit test that proves it. This guard lists the
/// <c>.razor</c> files under <c>src/HT.Ui/Components</c> that inject <c>UseCaseScope</c>, <c>ActingUserAccessor</c> or an
/// Application service, and fails for a listed file without an entry in <see cref="TestClasses"/>, and for an entry whose
/// test class has no test method whose name contains <c>Deactivated</c>. Test class names do not follow the component
/// names, and one class may serve several files (a page and the component it hosts), so the map is explicit.
/// </summary>
public sealed partial class DeactivatedHandlingGuardTests
{
    /// <summary>The listed files that call no use case with an acting user, with the reason.</summary>
    private static readonly Dictionary<string, string> Exempt = new(StringComparer.Ordinal)
    {
        ["Account/RegisterForm.razor"] = "Registration has no acting user: the account does not exist yet.",
        ["Account/SignInForm.razor"] = "Sign-in has no acting user; its Deactivated outcome is the sign-in Notice (HP-007).",
    };

    /// <summary>Each listed file, relative to <c>src/HT.Ui/Components</c>, and the test class that holds its <c>Deactivated</c> test.</summary>
    private static readonly Dictionary<string, Type> TestClasses = new(StringComparer.Ordinal)
    {
        ["Account/ChangePasswordForm.razor"] = typeof(ChangePasswordFormTests),
        ["Account/McpAccess.razor"] = typeof(McpAccessTests),
        ["Account/NameForm.razor"] = typeof(NameFormTests),
        ["Account/TimeZoneForm.razor"] = typeof(TimeZoneFormTests),
        ["Administration/DeactivateDialog.razor"] = typeof(DeactivateDialogTests),
        ["Community/ParticipationForm.razor"] = typeof(ParticipationFormTests),
        ["Exemptions/ExcuseDialog.razor"] = typeof(ExcuseDialogTests),
        ["Exemptions/PauseDialog.razor"] = typeof(PauseDialogTests),
        ["Feedback/FeedbackDialog.razor"] = typeof(FeedbackDialogTests),

        // The launcher reads the acting user and opens the dialog; its test covers the dialog opened from it.
        ["Feedback/FeedbackLauncher.razor"] = typeof(FeedbackLauncherTests),
        ["Goals/EndGoalDialog.razor"] = typeof(EndGoalDialogTests),

        // The habit chooser opens from the New goal page; its test is there.
        ["Goals/HabitChooser.razor"] = typeof(NewGoalPageTests),
        ["Pages/Admin.razor"] = typeof(AdminPageTests),
        ["Pages/AdminAccounts.razor"] = typeof(AdminAccountsPageTests),
        ["Pages/AdminFeedback.razor"] = typeof(AdminFeedbackPageTests),
        ["Pages/AdminCatalogHabit.razor"] = typeof(AdminCatalogHabitPageTests),
        ["Pages/AdminSuggestions.razor"] = typeof(AdminSuggestionsPageTests),
        ["Pages/AttemptDetail.razor"] = typeof(AttemptDetailPageTests),
        ["Pages/Catalog.razor"] = typeof(CatalogPageTests),
        ["Pages/CatalogHabitDetail.razor"] = typeof(CatalogHabitDetailTests),
        ["Pages/Community.razor"] = typeof(CommunityPageTests),
        ["Pages/CustomHabit.razor"] = typeof(CustomHabitPageTests),
        ["Pages/CustomHabits.razor"] = typeof(CustomHabitsPageTests),
        ["Pages/EditGoalSettings.razor"] = typeof(EditGoalSettingsPageTests),
        ["Pages/GoalDetail.razor"] = typeof(GoalDetailPageTests),
        ["Pages/Goals.razor"] = typeof(GoalsPageTests),
        ["Pages/Home.razor"] = typeof(HomeSignedInTests),
        ["Pages/NewAttempt.razor"] = typeof(NewAttemptPageTests),
        ["Pages/NewGoal.razor"] = typeof(NewGoalPageTests),
        ["Pages/Profile.razor"] = typeof(ProfilePageCommunityTests),

        // The two bodies are hosted by their pages; each has its own Deactivated test in the page's class.
        ["Records/AttemptDetailBody.razor"] = typeof(AttemptDetailPageTests),
        ["Records/GoalDetailBody.razor"] = typeof(GoalDetailPageTests),
        ["Records/NoteDialog.razor"] = typeof(NoteDialogTests),
        ["Records/RecordDialog.razor"] = typeof(RecordDialogTests),
        ["Reports/GoalsList.razor"] = typeof(GoalsListTests),
        ["Reports/TodayPanel.razor"] = typeof(TodayPanelTests),
        ["Suggestions/RejectDialog.razor"] = typeof(RejectDialogTests),
        ["Suggestions/SuggestDialog.razor"] = typeof(SuggestDialogTests),
    };

    [Fact]
    public void The_guard_finds_the_components_that_call_use_cases()
    {
        var listed = InjectingFiles();

        Assert.Contains("Pages/Admin.razor", listed);
        Assert.Contains("Records/RecordDialog.razor", listed);
        Assert.All(Exempt.Keys, file => Assert.Contains(file, listed));
    }

    [Fact]
    public void Every_component_that_calls_a_use_case_with_an_acting_user_maps_to_a_test_class()
    {
        var missing = InjectingFiles().Where(file => !Exempt.ContainsKey(file) && !TestClasses.ContainsKey(file)).ToList();

        Assert.True(missing.Count == 0, "No Deactivated test class is mapped for: " + string.Join(", ", missing));
    }

    [Fact]
    public void Every_mapped_file_still_calls_a_use_case()
    {
        var listed = InjectingFiles();

        var stale = TestClasses.Keys.Where(file => !listed.Contains(file)).ToList();

        Assert.True(stale.Count == 0, "Mapped files that inject no use case (or no longer exist): " + string.Join(", ", stale));
    }

    [Fact]
    public void Every_mapped_test_class_has_a_Deactivated_test()
    {
        var without = TestClasses
            .Where(entry => !entry.Value.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Any(m => m.Name.Contains("Deactivated", StringComparison.Ordinal)
                    && (m.IsDefined(typeof(FactAttribute)) || m.IsDefined(typeof(TheoryAttribute)))))
            .Select(entry => $"{entry.Key} ({entry.Value.Name})")
            .ToList();

        Assert.True(without.Count == 0, "Test classes without a Deactivated test: " + string.Join(", ", without));
    }

    /// <summary>The <c>.razor</c> files under <c>src/HT.Ui/Components</c> that inject a use-case entry point, relative and with "/".</summary>
    private static HashSet<string> InjectingFiles()
    {
        var components = Path.Combine(RepositoryRoot(), "src", "HT.Ui", "Components");
        return Directory.EnumerateFiles(components, "*.razor", SearchOption.AllDirectories)
            .Where(path => InjectPattern().IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(components, path).Replace('\\', '/'))
            .ToHashSet(StringComparer.Ordinal);
    }

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "HabitTracker.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("The repository root (the folder with HabitTracker.slnx) was not found.");
    }

    [GeneratedRegex(@"^@inject (UseCaseScope|ActingUserAccessor|[A-Za-z]+Service) ", RegexOptions.Multiline)]
    private static partial Regex InjectPattern();
}
