using Bunit;
using Bunit.TestDoubles;
using HT.Application.Feedback;
using HT.Ui.Components.Feedback;
using HT.Ui.Components.Layout;
using HT.UiTests.Components.Pages;

namespace HT.UiTests.Components.Layout;

/// <summary>
/// US5-AS6, HP-010: the footer of slice 1, amended by slice 11 HP-001 (D-1): "Send feedback" in the FeedbackLauncher
/// island for a signed-in registered user only; a visitor and an administrator get the project line and Privacy only.
/// </summary>
public sealed class FooterTests : BunitContext
{
    private readonly BunitAuthorizationContext _authorization;

    public FooterTests()
    {
        _authorization = AddAuthorization();
        this.AddFeedback();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Administrator")]
    public void US5_AS6_a_visitor_or_an_administrator_gets_the_project_line_and_privacy_and_no_send_feedback(string? role)
    {
        if (role is not null)
        {
            _authorization.SignIn(role);
        }

        var cut = Render<Footer>();

        Assert.Equal("Habit Tracker · Agentic Engineering course project", cut.Find(".ht-footer__inner > span").TextContent);
        var link = Assert.Single(cut.FindAll("a"));
        Assert.Equal("Privacy", link.TextContent);
        Assert.Equal("/privacy", link.GetAttribute("href"));
        Assert.DoesNotContain("Send feedback", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindComponents<FeedbackLauncher>());
    }

    [Fact]
    public void US5_AS6_a_registered_user_gets_send_feedback_after_privacy_as_a_dialog_button()
    {
        _authorization.SignIn("RegisteredUser");

        var cut = Render<Footer>();

        Assert.Equal("Privacy", Assert.Single(cut.FindAll("a")).TextContent);
        var button = cut.Find("button.ht-footer__link");
        Assert.Equal(FeedbackTexts.SendFeedback, button.TextContent);
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("dialog", button.GetAttribute("aria-haspopup"));
        Assert.Equal("/privacy", button.PreviousElementSibling?.GetAttribute("href"));
        Assert.Single(cut.FindComponents<FeedbackLauncher>());
        Assert.Empty(cut.FindAll(".ht-dialog"));
    }
}
