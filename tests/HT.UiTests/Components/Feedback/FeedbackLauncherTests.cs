using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Domain.Accounts;
using HT.Domain.Feedback;
using HT.Ui.Components.Feedback;
using HT.UiTests.Components.Pages;
using HT.UnitTests.Fakes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace HT.UiTests.Components.Feedback;

/// <summary>
/// The Footer's FeedbackLauncher island (specs/012 HP-001, US1-AS8, SC-006; research R-13): "Send feedback" opens the
/// FeedbackDialog with the signed-in acting user, focus moves to Topic and comes back to the button on close, sending
/// takes four actions from the button to the stored item, and a deactivated acting user gets the forced navigation from
/// the dialog opened here (research R-17).
/// </summary>
public sealed class FeedbackLauncherTests : BunitContext
{
    private const string Question = "Could the week start on Sunday?";

    private readonly FakeFeedbackStore _feedback;
    private readonly FakeAccountStore _accounts;
    private readonly AccountId _user;

    public FeedbackLauncherTests()
    {
        var authorization = AddAuthorization();
        _feedback = this.AddFeedback();
        _accounts = (FakeAccountStore)Services.GetRequiredService<IAccountStore>();
        _user = new AccountId(this.SignInStored(authorization, "RegisteredUser", "anna.k@example.com"));
    }

    [Fact]
    public void HP_001_the_launcher_is_the_footer_link_button_and_no_dialog_shows_until_it_is_pressed()
    {
        var cut = Render<FeedbackLauncher>();

        var button = cut.Find("button.ht-footer__link");
        Assert.Equal("Send feedback", button.TextContent);
        Assert.Equal("dialog", button.GetAttribute("aria-haspopup"));
        Assert.Empty(cut.FindAll("[role=dialog]"));
    }

    [Fact]
    public void HP_001_pressing_it_opens_the_dialog_with_focus_on_Topic()
    {
        var cut = Render<FeedbackLauncher>();

        cut.Find("button.ht-footer__link").Click();

        Assert.Equal("Send feedback", cut.Find("[role=dialog] h2").TextContent);
        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("select").GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public void HP_001_closing_the_dialog_gives_the_focus_back_to_the_button(string way)
    {
        var cut = Render<FeedbackLauncher>();
        // bUnit writes the element reference into the markup of the first render only.
        var buttonReference = cut.Find("button.ht-footer__link").GetAttribute("blazor:elementReference");
        Assert.False(string.IsNullOrEmpty(buttonReference));
        cut.Find("button.ht-footer__link").Click();

        switch (way)
        {
            case "Escape":
                cut.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });
                break;
            case "Close":
                cut.Find(".ht-dialog__close").Click();
                break;
            default:
                cut.FindAll(".ht-dialog__foot .ht-btn")[1].Click();
                break;
        }

        Assert.Empty(cut.FindAll("[role=dialog]"));
        var focusCalls = JSInterop.Invocations.Where(i => i.Identifier == "Blazor._internal.domWrapper.focus").ToList();
        Assert.Equal(2, focusCalls.Count);
        Assert.Equal(buttonReference, Assert.IsType<ElementReference>(focusCalls[1].Arguments[0]).Id);
        Assert.Equal(0, _feedback.Calls);
    }

    [Fact]
    public void SC_006_four_actions_from_the_button_to_the_stored_item()
    {
        var cut = Render<FeedbackLauncher>();

        cut.Find("button.ht-footer__link").Click();                                           // 1. open
        cut.Find("select").Change(nameof(FeedbackTopic.IdeaForTheApp));                       // 2. pick a topic
        cut.Find("textarea").Input(Question);                                                 // 3. type
        cut.FindAll(".ht-dialog__foot .ht-btn")[0].Click();                                   // 4. send

        Assert.Equal("Thank you, your feedback was sent.", cut.Find(".ht-notice[role=status]").TextContent.Trim());
        var stored = Assert.Single(_feedback.Items);
        Assert.Equal(("anna.k@example.com", FeedbackTopic.IdeaForTheApp, Question, FeedbackState.Open),
            (stored.SenderEmail.Value, stored.Topic, stored.Message, stored.State));
        Assert.Equal(_user, Assert.Single(_feedback.Added).Sender);
    }

    [Fact]
    public void R_17_a_Deactivated_acting_user_gets_the_forced_navigation_from_the_dialog_opened_here()
    {
        var cut = Render<FeedbackLauncher>();
        cut.Find("button.ht-footer__link").Click();
        cut.Find("select").Change(nameof(FeedbackTopic.Other));
        cut.Find("textarea").Input(Question);
        _accounts.Deactivate(_user, new DateTimeOffset(2026, 12, 4, 9, 0, 0, TimeSpan.Zero), "Spam display name x7");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        var before = navigation.Uri;

        cut.FindAll(".ht-dialog__foot .ht-btn")[0].Click();

        var last = navigation.History.First();
        Assert.Equal(before, last.Uri);
        Assert.True(last.Options.ForceLoad);
        Assert.Empty(_feedback.Added);
    }
}
