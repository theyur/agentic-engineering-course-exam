using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Administration;
using HT.Domain.Accounts;
using HT.Ui.Components.Administration;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Administration;

/// <summary>
/// The DeactivateDialog (HP-005, D-7; design/components/DeactivateDialog.md, "Slice 11 state") over the real
/// AccountAdministrationService and the page services' fakes: both variants' texts, the field errors, the other refusals
/// as a Notice, focus at open and on close, Esc and ×, the success, and the forced navigation for a deactivated acting
/// administrator (research R-17).
/// </summary>
public sealed class DeactivateDialogTests : BunitContext
{
    private static readonly DateTimeOffset Dec4 = new(2026, 12, 4, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeAccountAdministrationStore _administration;
    private readonly FakeAccountStore _accounts;
    private readonly ActingUser _administrator;
    private readonly List<string> _succeeded = [];
    private int _closed;

    public DeactivateDialogTests()
    {
        this.AddCatalog();
        _administration = this.AddAccountAdministration();
        _accounts = _administration.Accounts;
        var id = new AccountId(Guid.NewGuid());
        _accounts.AddAt(id, "admin@example.com", Role.Administrator);
        _administrator = ActingUser.ForAccount(id, Role.Administrator);
    }

    private static string Text(IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static AccountListEntry Active(HT.Domain.Accounts.Account account, string? publicName = null) =>
        new(account.Id, account.Email.Value, new DateOnly(2026, 11, 1), "November 2026", AccountState.Active,
            AdministrationTexts.ActiveState, null, null, publicName, AdministrationTexts.CommunityStateText(publicName is not null));

    private static AccountListEntry Deactivated(HT.Domain.Accounts.Account account) =>
        new(account.Id, account.Email.Value, new DateOnly(2026, 11, 1), "November 2026", AccountState.Deactivated,
            AdministrationTexts.DeactivatedState, new DateOnly(2026, 12, 4), "Spam in the community display name.", null, null);

    private HT.Domain.Accounts.Account Anna() => _accounts.Add("anna.k@example.com", "walking42");

    private HT.Domain.Accounts.Account SpamBot()
    {
        var account = _accounts.Add("spam.bot@example.com", "walking42");
        _accounts.Deactivate(account.Id, Dec4, "Spam in the community display name.");
        return account;
    }

    private IRenderedComponent<DeactivateDialog> Open(AccountListEntry entry, Func<ValueTask>? focusOnClose = null, ActingUser? actingUser = null) =>
        Render<DeactivateDialog>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.Account, entry)
            .Add(x => x.ActingUser, actingUser ?? _administrator)
            .Add(x => x.FocusOnClose, focusOnClose)
            .Add(x => x.OnClose, () => _closed++)
            .Add(x => x.OnSucceeded, message => _succeeded.Add(message)));

    private static Task PrimaryAsync(IRenderedComponent<DeactivateDialog> cut) =>
        cut.FindAll(".ht-dialog__foot .ht-btn")[0].ClickAsync(new MouseEventArgs());

    private static Task TypeAsync(IRenderedComponent<DeactivateDialog> cut, string reason) =>
        cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = reason });

    [Fact]
    public void HP_005_the_Deactivate_variant_has_its_title_sub_line_with_the_shown_name_explanation_reason_and_buttons()
    {
        var cut = Open(Active(Anna(), "Anna K."));

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("true", dialog.GetAttribute("aria-modal"));
        Assert.Equal("Deactivate account?", dialog.QuerySelector(".ht-dialog__head h2")!.TextContent);
        Assert.Equal("anna.k@example.com · Anna K.", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        Assert.Equal(
            "The person cannot sign in until you reactivate the account. Their data is kept, and they are removed from community views while deactivated.",
            cut.Find(".ht-dialog__body p").TextContent);
        var field = cut.Find(".ht-dialog__body label.ht-field");
        Assert.Equal("Reason", Text(field.QuerySelector(".ht-field__label")!));
        var textarea = field.QuerySelector("textarea.ht-input.ht-textarea")!;
        Assert.Equal("Required. Shown to administrators only.", textarea.GetAttribute("placeholder"));
        Assert.True(string.IsNullOrEmpty(textarea.GetAttribute("value")));
        Assert.Null(textarea.GetAttribute("maxlength"));
        Assert.Null(textarea.GetAttribute("aria-invalid"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Empty(cut.FindAll(".ht-notice"));
        var buttons = cut.FindAll(".ht-dialog__foot .ht-btn");
        Assert.Equal(["Deactivate", "Cancel"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--danger", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
        Assert.Equal("Close", cut.Find(".ht-dialog__close").GetAttribute("aria-label"));
    }

    [Fact]
    public void HP_005_without_a_shown_public_name_the_sub_line_is_the_email_alone()
    {
        var cut = Open(Active(Anna()));

        Assert.Equal("anna.k@example.com", cut.Find(".ht-dialog__sub").TextContent);
    }

    [Fact]
    public void HP_005_the_Reactivate_variant_has_its_title_email_date_reason_and_buttons()
    {
        var cut = Open(Deactivated(SpamBot()));

        Assert.Equal("Reactivate account?", cut.Find(".ht-dialog__head h2").TextContent);
        Assert.Equal("spam.bot@example.com", cut.Find(".ht-dialog__sub").TextContent);
        var lines = cut.FindAll(".ht-dialog__body p");
        Assert.Equal(["Deactivated 4 Dec 2026", "Spam in the community display name."], lines.Select(p => p.TextContent));
        Assert.Contains("ht-muted", lines[1].ClassList);
        Assert.Empty(cut.FindAll("textarea"));
        var buttons = cut.FindAll(".ht-dialog__foot .ht-btn");
        Assert.Equal(["Reactivate", "Cancel"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--primary", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
    }

    [Fact]
    public void HP_005_focus_moves_to_the_reason_on_open_of_Deactivate()
    {
        var cut = Open(Active(Anna()));

        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("textarea").GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Fact]
    public void HP_005_focus_moves_to_Reactivate_on_open_of_Reactivate()
    {
        var cut = Open(Deactivated(SpamBot()));

        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.FindAll(".ht-dialog__foot .ht-btn")[0].GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public async Task HP_005_Esc_the_close_button_and_Cancel_ask_to_close_without_a_change(string way)
    {
        var anna = Anna();
        var cut = Open(Active(anna));
        await TypeAsync(cut, "Spam.");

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
        Assert.Empty(_succeeded);
        Assert.Equal(0, _administration.DeactivateCalls);
        Assert.Null(_accounts.FindById(anna.Id)!.Deactivation);
    }

    [Fact]
    public void HP_005_closing_gives_the_focus_back_to_the_opener()
    {
        var givenBack = 0;
        var cut = Open(Active(Anna()), () =>
        {
            givenBack++;
            return ValueTask.CompletedTask;
        });
        Assert.Equal(0, givenBack);

        cut.Render(p => p.Add(x => x.Open, false));

        Assert.Equal(1, givenBack);
    }

    [Theory]
    [InlineData("", "Enter a reason.")]
    [InlineData("   ", "Enter a reason.")]
    public async Task HP_005_a_missing_reason_shows_under_the_field_and_changes_nothing(string reason, string message)
    {
        var anna = Anna();
        var cut = Open(Active(anna));
        await TypeAsync(cut, reason);

        await PrimaryAsync(cut);

        AssertFieldError(cut, message);
        Assert.Empty(_succeeded);
        Assert.Null(_accounts.FindById(anna.Id)!.Deactivation);
    }

    [Fact]
    public async Task HP_005_a_reason_of_501_characters_shows_under_the_field_and_the_field_keeps_it()
    {
        var anna = Anna();
        var cut = Open(Active(anna));
        var reason = new string('x', 501);
        await TypeAsync(cut, reason);

        await PrimaryAsync(cut);

        AssertFieldError(cut, "The reason can have at most 500 characters.");
        Assert.Equal(reason, cut.Find("textarea").GetAttribute("value"));
        Assert.Null(_accounts.FindById(anna.Id)!.Deactivation);
    }

    [Fact]
    public async Task HP_005_Deactivate_with_a_reason_deactivates_and_hands_the_result_text_to_the_page()
    {
        var anna = Anna();
        var cut = Open(Active(anna));
        await TypeAsync(cut, "  Spam in the community display name.  ");

        await PrimaryAsync(cut);

        Assert.Equal(["Account deactivated."], _succeeded);
        var deactivation = _accounts.FindById(anna.Id)!.Deactivation;
        Assert.NotNull(deactivation);
        Assert.Equal("Spam in the community display name.", deactivation.Reason.Value);
    }

    [Fact]
    public async Task HP_005_Reactivate_reactivates_and_hands_the_result_text_to_the_page()
    {
        var spam = SpamBot();
        var cut = Open(Deactivated(spam));

        await PrimaryAsync(cut);

        Assert.Equal(["Account reactivated."], _succeeded);
        Assert.Null(_accounts.FindById(spam.Id)!.Deactivation);
    }

    [Fact]
    public async Task HP_005_an_account_deactivated_in_the_meantime_shows_the_refusal_as_a_Notice()
    {
        var anna = Anna();
        var cut = Open(Active(anna));
        _accounts.Deactivate(anna.Id, Dec4, "By another administrator.");
        await TypeAsync(cut, "Spam in the community display name.");

        await PrimaryAsync(cut);

        var notice = cut.Find(".ht-dialog__body .ht-notice");
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Equal("This account is already deactivated.", notice.TextContent);
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Equal("Spam in the community display name.", cut.Find("textarea").GetAttribute("value"));
        Assert.Empty(_succeeded);
    }

    [Fact]
    public async Task HP_005_an_account_reactivated_in_the_meantime_shows_the_refusal_as_a_Notice()
    {
        var spam = SpamBot();
        var cut = Open(Deactivated(spam));
        _accounts.Reactivate(spam.Id);

        await PrimaryAsync(cut);

        Assert.Equal("This account is already active.", cut.Find(".ht-dialog__body .ht-notice").TextContent);
        Assert.Empty(_succeeded);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task R_17_a_Deactivated_acting_administrator_gets_the_forced_navigation_and_changes_nothing(bool reactivate)
    {
        var target = reactivate ? SpamBot() : Anna();
        var cut = Open(reactivate ? Deactivated(target) : Active(target));
        if (!reactivate)
        {
            await TypeAsync(cut, "Spam.");
        }

        _accounts.Deactivate(_administrator.AccountId!.Value, Dec4, "Another administrator.");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        var before = navigation.Uri;

        await PrimaryAsync(cut);

        var last = navigation.History.First();
        Assert.Equal(before, last.Uri);
        Assert.True(last.Options.ForceLoad);
        Assert.Empty(_succeeded);
        Assert.Equal(0, _administration.DeactivateCalls + _administration.ReactivateCalls);
    }

    private static void AssertFieldError(IRenderedComponent<DeactivateDialog> cut, string message)
    {
        var error = cut.Find(".ht-dialog__body label.ht-field .ht-field__error");
        Assert.Equal(message, error.TextContent);
        var textarea = cut.Find("textarea");
        Assert.Equal("true", textarea.GetAttribute("aria-invalid"));
        Assert.Equal(error.Id, textarea.GetAttribute("aria-describedby"));
        Assert.Empty(cut.FindAll(".ht-notice"));
    }
}
