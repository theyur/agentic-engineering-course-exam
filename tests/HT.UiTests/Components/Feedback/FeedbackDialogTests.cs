using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Feedback;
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
/// The FeedbackDialog (specs/012 HP-001, US1-AS8; design/components/FeedbackDialog.md, "Slice 11 state";
/// contracts/host.md "Send feedback") over the real FeedbackService and the page services' fakes: the texts, the topic
/// select with no topic preselected, focus at open and on close, Esc, × and Cancel, each field error under its field
/// with aria-invalid and aria-describedby, the other refusals as a Notice, the thank-you Notice with a cleared form, and
/// the forced navigation for a deactivated acting user (research R-17).
/// </summary>
public sealed class FeedbackDialogTests : BunitContext
{
    private const string Question = "Could the week start on Sunday?";

    private readonly FakeFeedbackStore _feedback;
    private readonly FakeAccountStore _accounts;
    private readonly ActingUser _user;
    private int _closed;

    public FeedbackDialogTests()
    {
        _feedback = this.AddFeedback();
        _accounts = (FakeAccountStore)Services.GetRequiredService<HT.Application.Accounts.IAccountStore>();
        var id = new AccountId(Guid.NewGuid());
        _accounts.AddAt(id, "anna.k@example.com", Role.RegisteredUser);
        _user = ActingUser.ForAccount(id, Role.RegisteredUser);
    }

    private static string Text(IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private IRenderedComponent<FeedbackDialog> Open(ActingUser? actingUser = null, Func<ValueTask>? focusOnClose = null) =>
        Render<FeedbackDialog>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.ActingUser, actingUser ?? _user)
            .Add(x => x.FocusOnClose, focusOnClose)
            .Add(x => x.OnClose, () => _closed++));

    private static Task ChooseAsync(IRenderedComponent<FeedbackDialog> cut, FeedbackTopic topic) =>
        cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = topic.ToString() });

    private static Task TypeAsync(IRenderedComponent<FeedbackDialog> cut, string message) =>
        cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = message });

    private static Task SendAsync(IRenderedComponent<FeedbackDialog> cut) =>
        cut.FindAll(".ht-dialog__foot .ht-btn")[0].ClickAsync(new MouseEventArgs());

    [Fact]
    public void HP_001_the_dialog_has_its_title_sub_line_fields_and_buttons()
    {
        var cut = Open();

        var dialog = cut.Find("[role=dialog]");
        Assert.Equal("true", dialog.GetAttribute("aria-modal"));
        Assert.Equal("Send feedback", dialog.QuerySelector(".ht-dialog__head h2")!.TextContent);
        Assert.Equal("Admins read every message", dialog.QuerySelector(".ht-dialog__sub")!.TextContent);
        Assert.Equal("Close", cut.Find(".ht-dialog__close").GetAttribute("aria-label"));
        var fields = cut.FindAll(".ht-dialog__body label.ht-field");
        Assert.Equal(["Topic", "Message"], fields.Select(f => Text(f.QuerySelector(".ht-field__label")!)));
        var textarea = cut.Find("textarea.ht-input.ht-textarea");
        Assert.Equal("What happened, or what would help you?", textarea.GetAttribute("placeholder"));
        Assert.Null(textarea.GetAttribute("maxlength"));
        var help = cut.Find(".ht-field__help");
        Assert.Equal("Do not paste private notes. Admins see your account email with the message.", help.TextContent);
        Assert.Equal(help.Id, textarea.GetAttribute("aria-describedby"));
        var buttons = cut.FindAll(".ht-dialog__foot .ht-btn");
        Assert.Equal(["Send", "Cancel"], buttons.Select(b => b.TextContent));
        Assert.Contains("ht-btn--primary", buttons[0].ClassList);
        Assert.Contains("ht-btn--secondary", buttons[1].ClassList);
        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
    }

    [Fact]
    public void HP_001_the_topic_select_starts_on_the_disabled_Choose_a_topic_then_the_four_topics_in_order()
    {
        var cut = Open();

        var select = cut.Find("select.ht-input");
        var options = select.QuerySelectorAll("option");
        Assert.Equal(["Choose a topic", "Something does not work", "Idea for the app", "Catalog content", "Other"], options.Select(o => o.TextContent));
        Assert.Equal(string.Empty, options[0].GetAttribute("value"));
        Assert.True(options[0].HasAttribute("disabled"));
        Assert.Equal(string.Empty, select.GetAttribute("value"));
        Assert.Null(select.GetAttribute("aria-invalid"));
    }

    [Fact]
    public void HP_001_focus_moves_to_Topic_at_open()
    {
        var cut = Open();

        var focused = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("select").GetAttribute("blazor:elementReference"), focused.Id);
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("Close")]
    [InlineData("Cancel")]
    public async Task HP_001_Esc_the_close_button_and_Cancel_ask_to_close_and_send_nothing(string way)
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.Other);
        await TypeAsync(cut, Question);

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
        Assert.Equal(0, _feedback.Calls);
    }

    [Fact]
    public void HP_001_closing_gives_the_focus_back_to_the_opener()
    {
        var givenBack = 0;
        var cut = Open(focusOnClose: () =>
        {
            givenBack++;
            return ValueTask.CompletedTask;
        });
        Assert.Equal(0, givenBack);

        cut.Render(p => p.Add(x => x.Open, false));

        Assert.Equal(1, givenBack);
    }

    [Fact]
    public async Task US1_AS2_no_topic_shows_Choose_a_topic_under_Topic_and_keeps_the_message()
    {
        var cut = Open();
        await TypeAsync(cut, Question);

        await SendAsync(cut);

        var select = cut.Find("select");
        var error = cut.Find(".ht-field__error");
        Assert.Equal("Choose a topic.", error.TextContent);
        Assert.Equal("true", select.GetAttribute("aria-invalid"));
        Assert.Equal(error.Id, select.GetAttribute("aria-describedby"));
        Assert.Same(select.ParentElement, error.ParentElement);
        Assert.Null(cut.Find("textarea").GetAttribute("aria-invalid"));
        Assert.Equal(Question, cut.Find("textarea").GetAttribute("value") ?? cut.Find("textarea").TextContent);
        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Empty(_feedback.Added);
    }

    [Theory]
    [InlineData("   ", "Enter a message.")]
    [InlineData(null, "The message can have at most 1000 characters.")]
    public async Task US1_AS3_AS7_a_message_refusal_shows_under_Message_after_the_help(string? message, string expected)
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.IdeaForTheApp);
        await TypeAsync(cut, message ?? new string('a', 1001));

        await SendAsync(cut);

        var textarea = cut.Find("textarea");
        var help = cut.Find(".ht-field__help");
        var error = cut.Find(".ht-field__error");
        Assert.Equal(expected, error.TextContent);
        Assert.Equal("true", textarea.GetAttribute("aria-invalid"));
        Assert.Equal($"{help.Id} {error.Id}", textarea.GetAttribute("aria-describedby"));
        Assert.Null(cut.Find("select").GetAttribute("aria-invalid"));
        Assert.Equal(nameof(FeedbackTopic.IdeaForTheApp), cut.Find("select").GetAttribute("value"));
        Assert.Empty(_feedback.Added);
    }

    [Fact]
    public async Task US1_AS1_Sent_shows_the_thank_you_Notice_keeps_the_dialog_open_and_clears_the_form()
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.IdeaForTheApp);
        await TypeAsync(cut, Question);

        await SendAsync(cut);

        var notice = cut.Find(".ht-notice");
        Assert.Equal("Thank you, your feedback was sent.", notice.TextContent.Trim());
        Assert.Equal("status", notice.GetAttribute("role"));
        Assert.Contains("ht-notice--neutral", notice.ClassList);
        Assert.Single(cut.FindAll("[role=dialog]"));
        Assert.Equal(0, _closed);
        Assert.Equal(string.Empty, cut.Find("select").GetAttribute("value"));
        Assert.True(string.IsNullOrEmpty(cut.Find("textarea").GetAttribute("value")));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        var added = Assert.Single(_feedback.Added);
        Assert.Equal((_user.AccountId!.Value, FeedbackTopic.IdeaForTheApp, Question), (added.Sender, added.Topic, added.Message));
    }

    [Fact]
    public async Task A_refusal_after_a_send_replaces_the_thank_you_Notice()
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.Other);
        await TypeAsync(cut, Question);
        await SendAsync(cut);

        await SendAsync(cut);

        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal("Choose a topic.", cut.Find(".ht-field__error").TextContent);
        Assert.Single(_feedback.Added);
    }

    [Theory]
    [InlineData(false, "You are not signed in.")]
    [InlineData(true, "Feedback is for registered users.")]
    public async Task US1_AS4_AS5_the_other_refusals_show_as_a_Notice(bool administrator, string expected)
    {
        var actingUser = ActingUser.Anonymous;
        if (administrator)
        {
            var id = new AccountId(Guid.NewGuid());
            _accounts.AddAt(id, "admin@example.com", Role.Administrator);
            actingUser = ActingUser.ForAccount(id, Role.Administrator);
        }

        var cut = Open(actingUser);
        await ChooseAsync(cut, FeedbackTopic.Other);
        await TypeAsync(cut, Question);

        await SendAsync(cut);

        var notice = cut.Find(".ht-notice");
        Assert.Equal(expected, notice.TextContent.Trim());
        Assert.Equal("alert", notice.GetAttribute("role"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Empty(_feedback.Added);
    }

    [Fact]
    public async Task R_17_a_Deactivated_acting_user_gets_the_forced_navigation_and_sends_nothing()
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.Other);
        await TypeAsync(cut, Question);
        _accounts.Deactivate(_user.AccountId!.Value, new DateTimeOffset(2026, 12, 4, 9, 0, 0, TimeSpan.Zero), "Spam display name x7");
        var navigation = Services.GetRequiredService<BunitNavigationManager>();
        var before = navigation.Uri;

        await SendAsync(cut);

        var last = navigation.History.First();
        Assert.Equal(before, last.Uri);
        Assert.True(last.Options.ForceLoad);
        Assert.Empty(_feedback.Added);
        Assert.Empty(cut.FindAll(".ht-notice"));
    }

    [Fact]
    public async Task Reopening_starts_with_an_empty_form_and_no_Notice()
    {
        var cut = Open();
        await ChooseAsync(cut, FeedbackTopic.Other);
        await TypeAsync(cut, Question);
        await SendAsync(cut);
        await TypeAsync(cut, "Half written");

        cut.Render(p => p.Add(x => x.Open, false));
        cut.Render(p => p.Add(x => x.Open, true));

        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal(string.Empty, cut.Find("select").GetAttribute("value"));
        Assert.True(string.IsNullOrEmpty(cut.Find("textarea").GetAttribute("value")));
    }
}
