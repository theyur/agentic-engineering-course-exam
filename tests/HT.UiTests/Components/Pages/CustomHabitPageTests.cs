using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Domain.Time;
using CustomHabitPage = HT.Ui.Components.Pages.CustomHabit;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// HP-007, US4-AS13, US4-AS15 and slice 4's US5-AS6: the custom habit page over the real CustomHabitService and the
/// fakes. The page is Interactive Server, so a save never reaches the host as an HTTP redirect; where it goes is read
/// from bUnit's NavigationManager.
/// </summary>
public sealed class CustomHabitPageTests : BunitContext
{
    private readonly BunitAuthorizationContext _authorization;
    private readonly FakeCustomHabitStore _store;
    private readonly FakeGoalStore _goals;
    private readonly FakeHabitSuggestionStore _suggestions;
    private int _notFound;

    /// <summary>The privacy card's third line (HP-003, spec "Design changes").</summary>
    private const string PrivacyLine =
        "If you suggest it for the catalog, administrators see only what the suggestion sends, with your account name or email. "
        + "An administrator may publish an independent copy; your habit and goals stay private.";

    public CustomHabitPageTests()
    {
        _authorization = AddAuthorization();
        this.AddCatalog();
        _store = this.AddCustomHabits();
        _goals = this.AddGoals();
        _suggestions = this.AddSuggestions();
        Navigation.OnNotFound += (_, _) => _notFound++;
    }

    /// <summary>Stores a yes/no daily goal of <paramref name="owner"/> on <paramref name="habit"/> directly.</summary>
    private void GoalOn(AccountId owner, CustomHabit habit)
    {
        var start = new DateOnly(2026, 11, 18);
        Assert.True(GoalTarget.TryCreate(new GoalTargetFields
        {
            BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo, ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
        }, out var target, out _));
        Assert.True(NamedTimeZone.TryParse("UTC", out var zone));
        var goal = new Goal(new GoalId(Guid.NewGuid()), owner, new GoalHabit(habit.Id, HabitKind.Custom), start, null, new GoalAttempt(GoalAttempt.First, start),
            [new GoalSettingsVersion(new GoalSettings(target, zone), start)]);
        _goals.Add(owner, goal, new GoalHabitView(habit.Id, HabitKind.Custom, habit.Definition.Name.Value, habit.Definition.Category, null));
    }

    private static string NewGoalAddress(HabitId habit) => $"/goals/new?habit={habit.Value:D}&kind=custom";

    private BunitNavigationManager Navigation => Services.GetRequiredService<BunitNavigationManager>();

    private AccountId SignInOwner() => new(_authorization.SignIn("RegisteredUser"));

    private IRenderedComponent<CustomHabitPage> RenderNew()
    {
        Navigation.NavigateTo("/custom-habits/new");
        return Render<CustomHabitPage>();
    }

    private IRenderedComponent<CustomHabitPage> RenderEdit(HabitId id)
    {
        Navigation.NavigateTo($"/custom-habits/{id.Value}");
        return Render<CustomHabitPage>(p => p.Add(x => x.Id, id.Value));
    }

    private static string Text(AngleSharp.Dom.IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<CustomHabitPage> cut, string text) =>
        cut.FindAll("button").First(b => b.TextContent.Trim() == text);

    private static void Fill(IRenderedComponent<CustomHabitPage> cut, string name, string category = "Body", string intent = "Build", string icon = "droplet")
    {
        cut.Find("#custom-habit-name").Change(name);
        cut.Find("#custom-habit-category").Change(category);
        cut.FindAll(".ht-seg button").First(b => b.TextContent == intent).Click();
        cut.Find($"button[aria-label={icon}]").Click();
    }

    private static List<string> Errors(IRenderedComponent<CustomHabitPage> cut) =>
        cut.FindAll(".ht-field__error").Select(e => e.TextContent).ToList();

    [Fact]
    public void US4_AS13_HP_007_the_new_page_has_the_form_the_slice_4_actions_and_the_privacy_card()
    {
        SignInOwner();

        var cut = RenderNew();

        var back = cut.Find("a.ht-back");
        Assert.Equal("← My custom habits", back.TextContent);
        Assert.Equal("/custom-habits", back.GetAttribute("href"));
        Assert.Equal("New custom habit", cut.Find("h1").TextContent);
        Assert.Equal("A private habit for your own goals.", cut.Find(".ht-page-head .ht-muted").TextContent);
        Assert.Equal(["Name", "Description (optional)", "Category", "Usually you want to", "Icon"], cut.FindAll(".ht-field__label").Select(Text));
        Assert.Equal("Short and clear, for example \"Cold shower\" or \"No phone in bed\".", cut.Find(".ht-field__help").TextContent);
        Assert.Equal(["Choose a category", "Body", "Mind", "Health", "Money", "Home", "Other"], cut.FindAll("select option").Select(o => o.TextContent));
        Assert.True(cut.Find("select option").HasAttribute("selected"));
        Assert.Equal(["Build", "Reduce"], cut.FindAll(".ht-seg button").Select(b => b.TextContent));
        Assert.All(cut.FindAll(".ht-seg button"), b => Assert.Equal("false", b.GetAttribute("aria-pressed")));
        Assert.Equal(HabitIcon.All.Select(i => i.Name), cut.FindAll("button.ht-icon-choice").Select(b => b.GetAttribute("aria-label")));
        Assert.All(cut.FindAll("button.ht-icon-choice"), b => Assert.Equal("false", b.GetAttribute("aria-pressed")));
        Assert.Equal(["Save and create goal", "Save habit", "Cancel"], cut.FindAll(".ht-form-actions .ht-btn").Select(b => b.TextContent));
        Assert.All(cut.FindAll(".ht-form-actions button"), b => Assert.Equal("submit", b.GetAttribute("type")));
        Assert.Contains("ht-btn--primary", Button(cut, "Save and create goal").ClassList);
        Assert.Contains("ht-btn--secondary", Button(cut, "Save habit").ClassList);
        Assert.Equal("/custom-habits", cut.Find(".ht-form-actions a").GetAttribute("href"));
        Assert.Contains("ht-btn--ghost", cut.Find(".ht-form-actions a").ClassList);
        Assert.DoesNotContain("Delete", cut.Markup, StringComparison.Ordinal);
        // Slice 10, changes on purpose: a habit that is not saved has no "Suggest for catalog" and no suggestion Tag, and
        // the privacy card gains its third line on the New page too (HP-003, T005).
        Assert.DoesNotContain("Suggest for catalog", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll(".ht-page-head button"));
        Assert.Empty(cut.FindAll(".ht-head-tags"));
        var privacy = cut.Find("aside.ht-card");
        Assert.Equal("Private", privacy.QuerySelector("h2")!.TextContent);
        Assert.Equal(["Only you can see custom habits. Admins cannot see them.", "They never appear in the catalog or in community statistics.", PrivacyLine],
            privacy.QuerySelectorAll(".ht-goal").Select(g => g.TextContent));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(0, _notFound);
    }

    [Fact]
    public void Refusals_sit_under_their_field_one_at_a_time_in_FR_005_order()
    {
        SignInOwner();
        var cut = RenderNew();

        Button(cut, "Save habit").Click();
        Assert.Equal(["Enter a name."], Errors(cut));
        Assert.Equal("true", cut.Find("#custom-habit-name").GetAttribute("aria-invalid"));

        cut.Find("#custom-habit-name").Change("Cold shower");
        Button(cut, "Save habit").Click();
        Assert.Equal(["Choose a category."], Errors(cut));
        Assert.Equal("custom-habit-category-error", cut.Find("#custom-habit-category").GetAttribute("aria-describedby"));
        Assert.Null(cut.Find("#custom-habit-name").GetAttribute("aria-invalid"));

        cut.Find("#custom-habit-category").Change("Body");
        Button(cut, "Save habit").Click();
        Assert.Equal(["Choose Build or Reduce."], Errors(cut));

        cut.FindAll(".ht-seg button")[0].Click();
        Button(cut, "Save habit").Click();
        Assert.Equal(["Choose an icon."], Errors(cut));
        Assert.Equal(0, _store.WriteCount);
        Assert.EndsWith("/custom-habits/new", Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void A_taken_name_is_refused_under_Name()
    {
        var owner = SignInOwner();
        _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderNew();

        Fill(cut, " cold SHOWER ");
        Button(cut, "Save habit").Click();

        Assert.Equal(["You already have a custom habit with this name."], Errors(cut));
        Assert.Equal("custom-habit-name-error", cut.Find("#custom-habit-name").GetAttribute("aria-describedby"));
        Assert.Single(_store.Habits);
    }

    [Fact]
    public void HP_007_Save_creates_the_habit_and_returns_to_My_custom_habits()
    {
        var owner = SignInOwner();
        var cut = RenderNew();

        Fill(cut, "Cold shower", intent: "Reduce");
        cut.Find("textarea").Input("At least 1 minute.");
        Button(cut, "Save habit").Click();

        var habit = Assert.Single(_store.Habits);
        Assert.Equal(owner, habit.Owner);
        Assert.Equal("Cold shower", habit.Definition.Name.Value);
        Assert.Equal("At least 1 minute.", habit.Definition.Description);
        Assert.Equal(Intent.Reduce, habit.Definition.Intent);
        Assert.Equal("droplet", habit.Definition.Icon.Name);
        Assert.EndsWith("/custom-habits", Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void Editing_shows_the_habit_with_Delete_and_Save_returns_to_My_custom_habits()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body, icon: "droplet", description: "Cold water."));
        var cut = RenderEdit(habit.Id);

        Assert.Equal("Edit custom habit", cut.Find("h1").TextContent);
        Assert.Equal("Cold shower", cut.Find("#custom-habit-name").GetAttribute("value"));
        Assert.Equal("Cold water.", cut.Find("textarea").GetAttribute("value") ?? cut.Find("textarea").TextContent);
        Assert.True(cut.FindAll("select option").First(o => o.TextContent == "Body").HasAttribute("selected"));
        Assert.Equal("true", cut.FindAll(".ht-seg button")[0].GetAttribute("aria-pressed"));
        Assert.Equal("true", cut.Find("button[aria-label=droplet]").GetAttribute("aria-pressed"));
        Assert.Empty(cut.FindAll(".ht-field__help"));
        Assert.Equal(["Save and create goal", "Save habit", "Cancel", "Delete"], cut.FindAll(".ht-form-actions .ht-btn").Select(b => b.TextContent));
        Assert.Contains("ht-btn--danger", Button(cut, "Delete").ClassList);
        Assert.NotNull(cut.Find(".ht-form-actions .ht-spacer"));

        cut.Find("#custom-habit-name").Change("Cold bath");
        Button(cut, "Save habit").Click();

        Assert.Equal("Cold bath", _store.Get(habit.Id)!.Definition.Name.Value);
        Assert.EndsWith("/custom-habits", Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_new_Id_on_the_open_page_loads_that_habit_and_no_Id_gives_an_empty_form()
    {
        var owner = SignInOwner();
        var first = _store.Add(owner, Definition("Cold shower", Category.Body));
        var second = _store.Add(owner, Definition("No phone in bed", Category.Mind));
        await _store.DeleteAsync(owner, first.Id, CancellationToken.None);
        var cut = RenderEdit(first.Id);
        Assert.Equal(1, _notFound);

        Navigation.NavigateTo($"/custom-habits/{second.Id.Value}");
        cut.Render(p => p.Add(x => x.Id, second.Id.Value));

        Assert.Equal("Edit custom habit", cut.Find("h1").TextContent);
        Assert.Equal("No phone in bed", cut.Find("#custom-habit-name").GetAttribute("value"));
        Button(cut, "Delete").Click();
        Assert.Equal("No phone in bed · Private", cut.Find("[role=dialog] .ht-dialog__sub").TextContent);
        cut.Find(".ht-dialog__foot .ht-btn--danger").Click();
        Assert.Null(_store.Get(second.Id));

        Navigation.NavigateTo("/custom-habits/new");
        cut.Render(p => p.Add(x => x.Id, (Guid?)null));

        Assert.Equal("New custom habit", cut.Find("h1").TextContent);
        Assert.True(string.IsNullOrEmpty(cut.Find("#custom-habit-name").GetAttribute("value")));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.DoesNotContain("Delete", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(1, _notFound);
    }

    [Fact]
    public void HP_007_Delete_asks_first_in_a_Dialog_and_Cancel_keeps_the_habit_and_returns_focus_to_Delete()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        var deleteButton = Button(cut, "Delete").GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(deleteButton));

        Button(cut, "Delete").Click();

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("Delete this custom habit?", dialog.QuerySelector("h2")!.TextContent);
        Assert.Equal(dialog.QuerySelector("h2")!.Id, dialog.GetAttribute("aria-labelledby"));
        Assert.Equal("Cold shower · Private", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        Assert.Equal("The habit is deleted for good. This cannot be undone.", dialog.QuerySelector(".ht-dialog__body p")!.TextContent);
        Assert.Equal(["Delete", "Cancel"], dialog.QuerySelectorAll(".ht-dialog__foot .ht-btn").Select(b => b.TextContent));
        Assert.Contains("ht-btn--danger", dialog.QuerySelector(".ht-dialog__foot .ht-btn")!.ClassList);
        Assert.Contains("ht-btn--secondary", dialog.QuerySelectorAll(".ht-dialog__foot .ht-btn")[1].ClassList);
        var dialogReference = dialog.GetAttribute("blazor:elementReference");
        Assert.Equal(0, _store.WriteCount);

        cut.Find(".ht-dialog__foot .ht-btn--secondary").Click();

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.NotNull(_store.Get(habit.Id));
        var focused = JSInterop.VerifyFocusAsyncInvoke(2).Select(i => Assert.IsType<ElementReference>(i.Arguments[0]).Id).ToList();
        Assert.False(string.IsNullOrEmpty(dialogReference));
        Assert.Equal([dialogReference, deleteButton], focused);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    public void Esc_and_the_close_button_close_the_Dialog_without_deleting(string way)
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        Button(cut, "Delete").Click();

        if (way == "Escape")
        {
            cut.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        }
        else
        {
            cut.Find("button.ht-dialog__close").Click();
        }

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.NotNull(_store.Get(habit.Id));
        JSInterop.VerifyFocusAsyncInvoke(2);
    }

    [Fact]
    public void HP_007_a_confirmed_Delete_deletes_the_habit_and_returns_to_My_custom_habits()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        Button(cut, "Delete").Click();

        cut.Find(".ht-dialog__foot .ht-btn--danger").Click();

        Assert.Null(_store.Get(habit.Id));
        Assert.EndsWith("/custom-habits", Navigation.Uri, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Save")]
    [InlineData("Delete")]
    public async Task HP_007_a_habit_deleted_elsewhere_shows_the_Notice_and_the_form_can_no_longer_be_saved(string action)
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        var address = Navigation.Uri;
        if (action == "Delete")
        {
            Button(cut, "Delete").Click();
        }

        await _store.DeleteAsync(owner, habit.Id, CancellationToken.None);
        var writes = _store.WriteCount;
        if (action == "Save")
        {
            Button(cut, "Save habit").Click();
        }
        else
        {
            cut.Find(".ht-dialog__foot .ht-btn--danger").Click();
        }

        var notice = cut.Find(".ht-notice");
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Equal("This custom habit does not exist.", notice.QuerySelector("span")!.TextContent);
        var link = notice.QuerySelector("a.ht-btn")!;
        Assert.Equal("My custom habits", link.TextContent);
        Assert.Equal("/custom-habits", link.GetAttribute("href"));
        Assert.True(cut.Find("form fieldset").HasAttribute("disabled"));
        Assert.Empty(Errors(cut));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(address, Navigation.Uri);

        cut.Find("form").Submit();
        Assert.Equal(writes, _store.WriteCount);
        Assert.Equal(address, Navigation.Uri);
        Assert.Equal(0, _notFound);
    }

    [Theory]
    [InlineData("another user's")]
    [InlineData("deleted")]
    [InlineData("unknown")]
    public async Task US4_AS15_a_habit_that_is_not_the_users_shows_the_Not_found_page(string which)
    {
        var owner = SignInOwner();
        var id = which switch
        {
            "another user's" => _store.Add(new AccountId(Guid.NewGuid()), Definition("Cold shower")).Id,
            "deleted" => await DeletedAsync(owner),
            _ => new HabitId(Guid.NewGuid()),
        };

        var cut = RenderEdit(id);

        Assert.Equal(1, _notFound);
        Assert.Empty(cut.FindAll("form"));
        Assert.DoesNotContain("Cold shower", cut.Markup, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void US4_AS15_an_administrator_gets_the_Not_found_page_on_either_address(bool edit)
    {
        var owner = new AccountId(Guid.NewGuid());
        var habit = _store.Add(owner, Definition("Cold shower"));
        _authorization.SignIn("Administrator", "admin@example.com");

        var cut = edit ? RenderEdit(habit.Id) : RenderNew();

        Assert.Equal(1, _notFound);
        Assert.Empty(cut.FindAll("form"));
        Assert.DoesNotContain("Cold shower", cut.Markup, StringComparison.Ordinal);
    }

    private async Task<HabitId> DeletedAsync(AccountId owner)
    {
        var habit = _store.Add(owner, Definition("Cold shower"));
        await _store.DeleteAsync(owner, habit.Id, CancellationToken.None);
        return habit.Id;
    }

    [Fact]
    public void US5_AS6_Save_and_create_goal_creates_the_habit_and_opens_the_New_goal_page_with_it()
    {
        var owner = SignInOwner();
        var cut = RenderNew();

        Fill(cut, "Cold shower");
        Button(cut, "Save and create goal").Click();

        var habit = Assert.Single(_store.Habits);
        Assert.Equal(owner, habit.Owner);
        Assert.Equal("Cold shower", habit.Definition.Name.Value);
        Assert.EndsWith(NewGoalAddress(habit.Id), Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void US5_AS6_Save_and_create_goal_saves_an_edited_habit_and_opens_the_New_goal_page_with_it()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);

        cut.Find("#custom-habit-name").Change("Cold water");
        Button(cut, "Save and create goal").Click();

        Assert.Equal("Cold water", _store.Get(habit.Id)!.Definition.Name.Value);
        Assert.EndsWith(NewGoalAddress(habit.Id), Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void US5_AS6_a_refused_Save_and_create_goal_stays_on_the_page_with_the_refusal_under_its_field()
    {
        SignInOwner();
        var cut = RenderNew();
        var address = Navigation.Uri;

        Button(cut, "Save and create goal").Click();

        Assert.Equal(["Enter a name."], Errors(cut));
        Assert.Empty(_store.Habits);
        Assert.Equal(address, Navigation.Uri);
    }

    [Fact]
    public void HP_007_editing_a_habit_that_a_goal_uses_has_no_Delete()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        GoalOn(owner, habit);

        var cut = RenderEdit(habit.Id);

        Assert.Equal("Edit custom habit", cut.Find("h1").TextContent);
        Assert.Equal(["Save and create goal", "Save habit", "Cancel"], cut.FindAll(".ht-form-actions .ht-btn").Select(b => b.TextContent));
        Assert.Empty(cut.FindAll(".ht-btn--danger"));
        Assert.Empty(cut.FindAll("[role=dialog]"));
    }

    [Fact]
    public void FR_035_a_delete_refused_because_a_goal_was_created_meanwhile_shows_the_text_and_removes_Delete()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        var address = Navigation.Uri;
        Button(cut, "Delete").Click();
        GoalOn(owner, habit);

        cut.Find(".ht-dialog__foot .ht-btn--danger").Click();

        Assert.NotNull(_store.Get(habit.Id));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        var notice = cut.Find(".ht-notice");
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Equal("Goals use this custom habit, so it cannot be deleted.", notice.QuerySelector("span")!.TextContent);
        Assert.Empty(cut.FindAll(".ht-btn--danger"));
        Assert.False(cut.Find("form fieldset").HasAttribute("disabled"));
        Assert.Equal(address, Navigation.Uri);
        Assert.Equal(0, _notFound);
    }

    private IRenderedComponent<CustomHabitPage> RenderEditSuggest(HabitId id)
    {
        Navigation.NavigateTo($"/custom-habits/{id.Value}?suggest=1");
        return Render<CustomHabitPage>(p => p.Add(x => x.Id, id.Value));
    }

    private List<string> FocusedIds(int count) =>
        JSInterop.VerifyFocusAsyncInvoke(count).Select(i => Assert.IsType<ElementReference>(i.Arguments[0]).Id).ToList();

    private static AngleSharp.Dom.IElement? SuggestAction(IRenderedComponent<CustomHabitPage> cut) =>
        cut.FindAll(".ht-page-head button").SingleOrDefault();

    [Fact]
    public void Slice_10_HP_001_editing_a_never_suggested_habit_has_Suggest_for_catalog_in_the_head_no_Tag_and_the_privacy_line()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));

        var cut = RenderEdit(habit.Id);

        var action = SuggestAction(cut)!;
        Assert.Equal("Suggest for catalog", action.TextContent);
        Assert.Equal("Suggest Cold shower for catalog", action.GetAttribute("aria-label"));
        Assert.Equal(("button", "dialog"), (action.GetAttribute("type"), action.GetAttribute("aria-haspopup")));
        Assert.Equal(["ht-btn", "ht-btn--ghost"], action.ClassList.ToArray());
        Assert.Equal("ht-spacer", action.PreviousElementSibling!.ClassName);
        Assert.Empty(cut.FindAll(".ht-head-tags"));
        Assert.Empty(cut.FindAll(".ht-page-head .ht-chip"));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(PrivacyLine, cut.FindAll("aside.ht-card .ht-goal")[2].TextContent);
        Assert.Equal(3, cut.FindAll("aside.ht-card .ht-goal").Count);
    }

    [Theory]
    [InlineData(null, "Suggested", null, false)]
    [InlineData(HabitSuggestionDecision.Published, "Published in catalog", null, true)]
    [InlineData(HabitSuggestionDecision.SavedAsDraft, "Accepted", null, true)]
    [InlineData(HabitSuggestionDecision.Rejected, "Not accepted", "Too close to Swimming.", true)]
    [InlineData(HabitSuggestionDecision.Rejected, "Not accepted", null, true)]
    public void Slice_10_HP_001_the_head_shows_the_suggestion_Tag_the_reason_and_the_action_except_while_Suggested(
        HabitSuggestionDecision? decision, string word, string? reason, bool action)
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var sent = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        if (decision is { } decided)
        {
            _suggestions.SeedDecided(owner, habit.Id, habit.Definition, sent, decided, new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero), reason);
        }
        else
        {
            _suggestions.SeedWaiting(owner, habit.Id, habit.Definition, sent);
        }

        var cut = RenderEdit(habit.Id);

        var tags = cut.Find(".ht-page-head .ht-inline.ht-head-tags");
        Assert.Equal([word], tags.QuerySelectorAll(".ht-chip").Select(t => t.TextContent));
        Assert.Equal(["ht-chip"], tags.QuerySelector(".ht-chip")!.ClassList.ToArray());
        Assert.DoesNotContain("Private", cut.Find(".ht-page-head").TextContent, StringComparison.Ordinal);
        Assert.Equal(reason is null ? [] : [reason], cut.FindAll(".ht-page-head p.ht-muted.ht-card__sub").Select(p => p.TextContent));
        Assert.Equal(action, SuggestAction(cut) is not null);
    }

    [Fact]
    public async Task Slice_10_SC_001_on_the_edit_page_Suggest_for_catalog_and_Send_suggestion_show_Suggested_without_the_action()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);

        // The two actions of SC-001: "Suggest for catalog", then "Send suggestion" (here with a message).
        await SuggestAction(cut)!.ClickAsync(new MouseEventArgs());
        Assert.Equal("Custom habit · Cold shower", cut.Find("[role=dialog] .ht-dialog__sub").TextContent);
        await cut.Find("[role=dialog] textarea").InputAsync(new ChangeEventArgs { Value = "  Many of my friends try this.  " });
        await cut.Find(".ht-dialog__foot .ht-btn--primary").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll("[role=dialog]"));
        var stored = Assert.Single(_suggestions.Suggestions);
        Assert.Equal((owner, habit.Id, "Many of my friends try this."), (stored.Owner, stored.CustomHabit!.Value, stored.Message));
        var tag = cut.Find(".ht-head-tags .ht-chip");
        Assert.Equal("Suggested", tag.TextContent);
        Assert.Null(SuggestAction(cut));
        Assert.Equal("Cold shower", _store.Get(habit.Id)!.Definition.Name.Value);
        Assert.Equal(tag.GetAttribute("blazor:elementReference"), FocusedIds(2)[^1]);
    }

    [Fact]
    public async Task Slice_10_HP_001_suggest_1_opens_the_dialog_once_after_the_habit_loads()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));

        var cut = RenderEditSuggest(habit.Id);

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("Suggest for catalog", dialog.QuerySelector("h2")!.TextContent);
        Assert.Equal("Custom habit · Cold shower", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        Assert.Equal(cut.Find("[role=dialog] textarea").GetAttribute("blazor:elementReference"), FocusedIds(1)[0]);
        var actionId = SuggestAction(cut)!.GetAttribute("blazor:elementReference");

        await cut.Find(".ht-dialog__close").ClickAsync(new MouseEventArgs());
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(actionId, FocusedIds(2)[^1]);

        // The page renders again with the same address and query: the dialog stays closed.
        cut.Render(p => p.Add(x => x.Id, habit.Id.Value));
        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public void Slice_10_HP_001_suggest_1_does_nothing_while_Suggested_or_on_the_New_page()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        _suggestions.SeedWaiting(owner, habit.Id, habit.Definition, new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

        var waiting = RenderEditSuggest(habit.Id);
        Assert.Empty(waiting.FindAll("[role=dialog]"));
        Assert.Equal("Suggested", waiting.Find(".ht-head-tags .ht-chip").TextContent);

        Navigation.NavigateTo("/custom-habits/new?suggest=1");
        var created = Render<CustomHabitPage>();
        Assert.Empty(created.FindAll("[role=dialog]"));
        Assert.Single(_suggestions.Suggestions);
    }

    [Fact]
    public void R_17_a_Deactivated_owner_gets_the_forced_navigation_on_the_new_habit_page()
    {
        var owner = SignInOwner();
        this.DeactivateAccount(owner.Value);

        var cut = RenderNew();

        this.AssertSessionEnded("http://localhost/custom-habits/new");
        Assert.Equal(0, _notFound);
        Assert.Empty(cut.FindAll("#custom-habit-name"));
    }

    [Fact]
    public void R_17_a_Deactivated_owner_gets_the_forced_navigation_on_the_edit_page()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        this.DeactivateAccount(owner.Value);

        RenderEdit(habit.Id);

        this.AssertSessionEnded($"http://localhost/custom-habits/{habit.Id.Value}");
        Assert.Equal(0, _notFound);
    }

    [Fact]
    public void R_17_a_Deactivated_owner_gets_the_forced_navigation_on_Delete()
    {
        var owner = SignInOwner();
        var habit = _store.Add(owner, Definition("Cold shower", Category.Body));
        var cut = RenderEdit(habit.Id);
        Button(cut, "Delete").Click();
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateStored(owner);

        cut.Find(".ht-dialog__foot .ht-btn--danger").Click();

        this.AssertSessionEnded($"http://localhost/custom-habits/{habit.Id.Value}");
        Assert.NotNull(_store.Get(habit.Id));
    }
}
