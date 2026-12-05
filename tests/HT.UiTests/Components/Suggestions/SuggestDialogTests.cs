using AngleSharp.Dom;
using Bunit;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Ui.Components.Suggestions;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Suggestions;

/// <summary>
/// The Suggest for catalog dialog (HP-002; design/components/SuggestDialog, slice 10 state) over the real
/// HabitSuggestionService and the fakes, for the registered user's own "Cold shower".
/// </summary>
public sealed class SuggestDialogTests : BunitContext
{
    private const string Privacy =
        "Administrators will see this habit's name, description, category, intent and icon, your message, and your account "
        + "name (or your email if you have no name). Your goals, records and notes stay private and unchanged.";

    private readonly FakeCustomHabitStore _store;
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly AccountId _owner = new(Guid.NewGuid());
    private readonly ActingUser _user;
    private int _closed;
    private int _sent;

    public SuggestDialogTests()
    {
        this.AddCatalog();
        _store = this.AddCustomHabits();
        _suggestions = this.AddSuggestions();
        _user = ActingUser.ForAccount(_owner, Role.RegisteredUser);
    }

    private static string Text(IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private IRenderedComponent<SuggestDialog> Open(HabitId habit) =>
        Render<SuggestDialog>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.HabitId, habit)
            .Add(x => x.HabitName, "Cold shower")
            .Add(x => x.ActingUser, _user)
            .Add(x => x.OnClose, () => _closed++)
            .Add(x => x.OnSent, () => _sent++));

    private HabitId ColdShower() => _store.Add(_owner, Definition("Cold shower", Category.Body, icon: "droplet")).Id;

    private static Task SendAsync(IRenderedComponent<SuggestDialog> cut) =>
        cut.Find(".ht-dialog__foot .ht-btn--primary").ClickAsync(new MouseEventArgs());

    private static Task TypeAsync(IRenderedComponent<SuggestDialog> cut, string message) =>
        cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = message });

    [Fact]
    public void HP_002_the_dialog_has_its_title_sub_line_privacy_text_field_and_buttons()
    {
        var cut = Open(ColdShower());

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("true", dialog.GetAttribute("aria-modal"));
        Assert.Equal("Suggest for catalog", dialog.QuerySelector(".ht-dialog__head h2")!.TextContent);
        Assert.Equal("Custom habit · Cold shower", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        Assert.Equal(Privacy, cut.Find(".ht-dialog__body > p").TextContent);
        var field = cut.Find(".ht-dialog__body label.ht-field");
        Assert.Equal("Why is it useful for others? (optional)", Text(field.QuerySelector(".ht-field__label")!));
        Assert.Equal("(optional)", field.QuerySelector(".ht-field__label .ht-muted")!.TextContent);
        var textarea = field.QuerySelector("textarea.ht-input.ht-textarea")!;
        Assert.True(string.IsNullOrEmpty(textarea.GetAttribute("value")));
        Assert.Null(textarea.GetAttribute("placeholder"));
        Assert.Null(textarea.GetAttribute("maxlength"));
        Assert.Null(textarea.GetAttribute("aria-invalid"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Empty(cut.FindAll(".ht-notice"));
        var buttons = cut.FindAll(".ht-dialog__foot .ht-btn");
        Assert.Equal(["Send suggestion", "Cancel"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--primary", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
        Assert.Equal("Close", cut.Find(".ht-dialog__close").GetAttribute("aria-label"));
    }

    [Fact]
    public void HP_002_focus_moves_to_the_field_on_open()
    {
        var cut = Open(ColdShower());

        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("textarea").GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public async Task HP_002_Esc_the_close_button_and_Cancel_ask_to_close_without_sending(string way)
    {
        var cut = Open(ColdShower());
        await TypeAsync(cut, "Many of my friends try this.");

        switch (way)
        {
            case "Escape":
                await cut.Find("[role=dialog]").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });
                break;
            case "Close":
                await cut.Find(".ht-dialog__close").ClickAsync(new MouseEventArgs());
                break;
            default:
                await cut.FindAll(".ht-dialog__foot .ht-btn")[1].ClickAsync(new MouseEventArgs());
                break;
        }

        Assert.Equal((1, 0), (_closed, _sent));
        Assert.Empty(_suggestions.Suggestions);
        Assert.Equal(0, _suggestions.SuggestCalls);
    }

    [Fact]
    public void HP_002_closing_gives_the_focus_back_to_the_opener()
    {
        // The pages' tests check the real opener ("Suggest for catalog", or the new Tag after "Sent"); here the dialog
        // only has to call the opener's focus function once, after the closing render.
        var givenBack = 0;
        var cut = Render<SuggestDialog>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.HabitId, ColdShower())
            .Add(x => x.HabitName, "Cold shower")
            .Add(x => x.ActingUser, _user)
            .Add(x => x.FocusOnClose, () =>
            {
                givenBack++;
                return ValueTask.CompletedTask;
            }));
        Assert.Equal(0, givenBack);

        cut.Render(p => p.Add(x => x.Open, false));

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(1, givenBack);
    }

    [Fact]
    public async Task HP_002_Send_suggestion_sends_the_trimmed_message_and_raises_OnSent()
    {
        var habit = ColdShower();
        var cut = Open(habit);

        await TypeAsync(cut, "  Many of my friends try this.  ");
        await SendAsync(cut);

        Assert.Equal((0, 1), (_closed, _sent));
        var stored = Assert.Single(_suggestions.Suggestions);
        Assert.Equal((_owner, habit, "Many of my friends try this."), (stored.Owner, stored.CustomHabit!.Value, stored.Message));
        Assert.Equal([_owner], _suggestions.SuggestOwners);
    }

    [Fact]
    public async Task HP_002_a_message_of_more_than_500_characters_is_refused_under_the_field_and_kept()
    {
        var cut = Open(ColdShower());
        var message = new string('a', 501);

        await TypeAsync(cut, message);
        await SendAsync(cut);

        var error = cut.Find(".ht-field__error");
        Assert.Equal("The message can have at most 500 characters.", error.TextContent);
        var textarea = cut.Find("textarea");
        Assert.Equal("true", textarea.GetAttribute("aria-invalid"));
        Assert.Equal(error.Id, textarea.GetAttribute("aria-describedby"));
        Assert.False(string.IsNullOrEmpty(error.Id));
        Assert.Equal(message, textarea.GetAttribute("value"));
        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal((0, 0), (_closed, _sent));
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task HP_002_a_habit_already_waiting_shows_the_Notice_at_the_top_of_the_body()
    {
        var habit = ColdShower();
        _suggestions.SeedWaiting(_owner, habit, _store.Get(habit)!.Definition, new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
        var cut = Open(habit);

        await TypeAsync(cut, "Many of my friends try this.");
        await SendAsync(cut);

        var notice = cut.Find(".ht-dialog__body > .ht-notice");
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Equal("This custom habit is already waiting for review.", notice.TextContent.Trim());
        Assert.Contains("ht-notice", cut.Find(".ht-dialog__body").FirstElementChild!.ClassList);
        Assert.Null(cut.Find("textarea").GetAttribute("aria-invalid"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Equal("Many of my friends try this.", cut.Find("textarea").GetAttribute("value"));
        Assert.Equal((0, 0), (_closed, _sent));
        Assert.Single(_suggestions.Suggestions);
    }

    [Fact]
    public async Task HP_002_a_habit_deleted_meanwhile_shows_the_Notice()
    {
        var habit = ColdShower();
        var cut = Open(habit);
        await _store.DeleteAsync(_owner, habit, CancellationToken.None);

        await SendAsync(cut);

        var notice = cut.Find(".ht-dialog__body > .ht-notice");
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Equal("This custom habit does not exist.", notice.TextContent.Trim());
        Assert.Equal((0, 0), (_closed, _sent));
        Assert.Empty(_suggestions.Suggestions);
    }

    [Fact]
    public async Task Reopening_starts_from_an_empty_field_without_a_refusal()
    {
        var cut = Open(ColdShower());
        await TypeAsync(cut, new string('a', 501));
        await SendAsync(cut);
        Assert.Single(cut.FindAll(".ht-field__error"));

        cut.Render(p => p.Add(x => x.Open, false));
        cut.Render(p => p.Add(x => x.Open, true));

        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.True(string.IsNullOrEmpty(cut.Find("textarea").GetAttribute("value")));
    }

    [Fact]
    public async Task R_17_a_Deactivated_owner_gets_the_forced_navigation_and_nothing_is_sent()
    {
        var habit = ColdShower();
        var cut = Open(habit);
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateStored(_owner);

        await SendAsync(cut);

        this.AssertSessionEnded();
        Assert.Equal(0, _sent);
        Assert.Empty(_suggestions.Suggestions);
    }
}
