using AngleSharp.Dom;
using Bunit;
using HT.Application.Accounts;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.Ui.Components.Suggestions;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Components.Suggestions;

/// <summary>
/// The Reject dialog (HP-005; design/pages/PageAdminSuggestions.md, "Slice 10 state") over the real
/// SuggestionReviewService and the fakes, for Hana's waiting "Cold shower" sent on 29 Oct.
/// </summary>
public sealed class RejectDialogTests : BunitContext
{
    private static readonly DateTimeOffset Oct29 = new(2026, 10, 29, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly ActingUser _administrator = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);
    private readonly AccountId _hana = new(Guid.NewGuid());
    private readonly List<SuggestionRejectResult> _results = [];
    private int _closed;

    public RejectDialogTests()
    {
        this.AddCatalog();
        _suggestions = this.AddSuggestions();
        _suggestions.SetSender(_hana, "Hana");
    }

    private static string Text(IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private HabitSuggestionId ColdShower() =>
        _suggestions.SeedWaiting(_hana, null, Definition("Cold shower", Category.Body, icon: "droplet"), Oct29);

    private IRenderedComponent<RejectDialog> Open(HabitSuggestionId suggestion, Func<ValueTask>? focusOnClose = null) =>
        Render<RejectDialog>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.Suggestion, suggestion)
            .Add(x => x.Name, "Cold shower")
            .Add(x => x.Sender, "Hana")
            .Add(x => x.SentOn, new DateOnly(2026, 10, 29))
            .Add(x => x.ActingUser, _administrator)
            .Add(x => x.FocusOnClose, focusOnClose)
            .Add(x => x.OnClose, () => _closed++)
            .Add(x => x.OnResult, r => _results.Add(r)));

    private static Task RejectAsync(IRenderedComponent<RejectDialog> cut) =>
        cut.Find(".ht-dialog__foot .ht-btn--danger").ClickAsync(new MouseEventArgs());

    private static Task TypeAsync(IRenderedComponent<RejectDialog> cut, string reason) =>
        cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = reason });

    [Fact]
    public void HP_005_the_dialog_has_its_title_sub_line_optional_reason_with_its_help_and_buttons()
    {
        var cut = Open(ColdShower());

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("true", dialog.GetAttribute("aria-modal"));
        Assert.Equal("Reject this suggestion?", dialog.QuerySelector(".ht-dialog__head h2")!.TextContent);
        Assert.Equal(dialog.QuerySelector(".ht-dialog__head h2")!.Id, dialog.GetAttribute("aria-labelledby"));
        Assert.Equal("Cold shower · from Hana · 29 Oct", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        var field = cut.Find(".ht-dialog__body label.ht-field");
        Assert.Equal("Reason (optional)", Text(field.QuerySelector(".ht-field__label")!));
        Assert.Equal("(optional)", field.QuerySelector(".ht-field__label .ht-muted")!.TextContent);
        var help = field.QuerySelector(".ht-field__help")!;
        Assert.Equal("The person sees it with \"Not accepted\".", help.TextContent);
        var textarea = field.QuerySelector("textarea.ht-input.ht-textarea")!;
        Assert.True(string.IsNullOrEmpty(textarea.GetAttribute("value")));
        Assert.Null(textarea.GetAttribute("maxlength"));
        Assert.Null(textarea.GetAttribute("aria-invalid"));
        Assert.Equal(help.Id, textarea.GetAttribute("aria-describedby"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        var buttons = cut.FindAll(".ht-dialog__foot .ht-btn");
        Assert.Equal(["Reject", "Cancel"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--danger", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
        Assert.Equal("Close", cut.Find(".ht-dialog__close").GetAttribute("aria-label"));
    }

    [Fact]
    public void HP_005_focus_moves_to_the_reason_on_open()
    {
        var cut = Open(ColdShower());

        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("textarea").GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public async Task HP_005_Esc_the_close_button_and_Cancel_ask_to_close_without_deciding(string way)
    {
        var suggestion = ColdShower();
        var cut = Open(suggestion);
        await TypeAsync(cut, "Too close to Swimming.");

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

        Assert.Equal(1, _closed);
        Assert.Empty(_results);
        Assert.Equal(0, _suggestions.DecideCalls);
        Assert.Equal(HabitSuggestionState.Waiting, _suggestions.Suggestions.Single(s => s.Id == suggestion).State);
    }

    [Fact]
    public void HP_005_closing_gives_the_focus_back_to_the_opener()
    {
        // The page's test checks the real "Reject"; here the dialog only has to call the opener's focus function once,
        // after the closing render.
        var givenBack = 0;
        var cut = Open(ColdShower(), () =>
        {
            givenBack++;
            return ValueTask.CompletedTask;
        });
        Assert.Equal(0, givenBack);

        cut.Render(p => p.Add(x => x.Open, false));

        Assert.Empty(cut.FindAll("[role=dialog]"));
        Assert.Equal(1, givenBack);
    }

    [Fact]
    public async Task HP_005_Reject_rejects_with_the_trimmed_reason_and_gives_the_result_to_the_page()
    {
        var suggestion = ColdShower();
        var cut = Open(suggestion);

        await TypeAsync(cut, "  Too close to Swimming.  ");
        await RejectAsync(cut);

        var result = Assert.Single(_results);
        Assert.Equal(SuggestionRejectOutcome.Rejected, result.Outcome);
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal((suggestion, HabitSuggestionDecision.Rejected, "Too close to Swimming."), (decision.Suggestion, decision.Command.Decision, decision.Command.Reason?.Value));
        Assert.Equal(0, _closed);
    }

    [Fact]
    public async Task HP_005_Reject_without_a_reason_rejects_with_none()
    {
        var cut = Open(ColdShower());

        await RejectAsync(cut);

        Assert.Equal(SuggestionRejectOutcome.Rejected, Assert.Single(_results).Outcome);
        Assert.Null(Assert.Single(_suggestions.Decisions).Command.Reason);
    }

    [Fact]
    public async Task HP_005_a_reason_of_more_than_500_characters_is_refused_under_the_field_after_the_help_and_kept()
    {
        var suggestion = ColdShower();
        var cut = Open(suggestion);
        var reason = new string('a', 501);

        await TypeAsync(cut, reason);
        await RejectAsync(cut);

        var help = cut.Find(".ht-field__help");
        var error = cut.Find(".ht-field__error");
        Assert.Equal("The reason can have at most 500 characters.", error.TextContent);
        Assert.Equal(help.Id, error.PreviousElementSibling!.Id);
        var textarea = cut.Find("textarea");
        Assert.Equal("true", textarea.GetAttribute("aria-invalid"));
        Assert.False(string.IsNullOrEmpty(error.Id));
        Assert.Equal($"{help.Id} {error.Id}", textarea.GetAttribute("aria-describedby"));
        Assert.Equal(reason, textarea.GetAttribute("value"));
        Assert.Empty(_results);
        Assert.Equal(0, _closed);
        Assert.Empty(_suggestions.Decisions);
        Assert.Equal(HabitSuggestionState.Waiting, _suggestions.Suggestions.Single(s => s.Id == suggestion).State);
    }

    [Fact]
    public async Task HP_005_a_suggestion_decided_in_the_meantime_gives_NotWaiting_to_the_page()
    {
        var cut = Open(new HabitSuggestionId(Guid.NewGuid()));

        await RejectAsync(cut);

        var result = Assert.Single(_results);
        Assert.Equal((SuggestionRejectOutcome.NotWaiting, "This suggestion is not waiting for review."), (result.Outcome, result.Message));
        Assert.Empty(cut.FindAll(".ht-field__error"));
    }

    [Fact]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_and_nothing_is_decided()
    {
        var suggestion = ColdShower();
        var cut = Open(suggestion);
        ((FakeAccountStore)Services.GetRequiredService<IAccountStore>()).DeactivateStored(_administrator.AccountId!.Value, Role.Administrator, "admin@example.com");

        await RejectAsync(cut);

        this.AssertSessionEnded();
        Assert.Empty(_results);
        Assert.Equal(0, _suggestions.DecideCalls);
    }
}
