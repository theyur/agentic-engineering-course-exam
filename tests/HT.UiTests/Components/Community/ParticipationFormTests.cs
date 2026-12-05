using Bunit;
using Bunit.TestDoubles;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Ui.Components.Community;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.UiTests.Components.Community;

/// <summary>
/// Slice 9 T045 (US1-AS14, HP-003, HP-007; design/pages/PageProfile, "Slice 9 state"): the Profile's Community form over
/// the real <see cref="CommunityService"/> and the fakes. The Toggle and the name field show the stored participation;
/// Save shows its success text as a Notice above the form and raises OnSaved; a name refusal goes under the field, after
/// its help, with <c>aria-invalid="true"</c> and the error's id in <c>aria-describedby</c>, and nothing changes; a
/// not-signed-in refusal goes to sign in.
/// </summary>
public sealed class ParticipationFormTests : BunitContext
{
    private const string NameId = "community-name";
    private const string ToggleId = "community-takes-part";

    private readonly FakeAccountStore _accounts = new();
    private readonly FakeCommunityStore _community = new();
    private int _saved;

    public ParticipationFormTests()
    {
        Services.AddSingleton(new CommunityService(
            _community, new FakeCatalogHabitStore(), _accounts, new FakeTimeProvider(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero))));
    }

    private ActingUser Add(string email, CommunityParticipation? participation = null)
    {
        var account = _accounts.Add(email, "walking42");
        _community.AddAccount(account.Id, Role.RegisteredUser, participation ?? CommunityParticipation.None);
        return ActingUser.ForAccount(account.Id, Role.RegisteredUser);
    }

    private static PublicDisplayName NameOf(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out _));
        return name;
    }

    private IRenderedComponent<ParticipationForm> RenderForm(ActingUser user, ParticipationView participation) =>
        Render<ParticipationForm>(p => p
            .Add(x => x.ActingUser, user)
            .Add(x => x.Participation, participation)
            .Add(x => x.OnSaved, () => _saved++));

    private static void Submit(IRenderedComponent<ParticipationForm> cut, bool takesPart, string name)
    {
        cut.Find($"#{ToggleId}").Change(takesPart);
        cut.Find($"#{NameId}").Change(name);
        cut.Find("form").Submit();
    }

    [Fact]
    public void A_new_account_sees_the_Toggle_off_and_the_field_empty_with_their_labels_helps_and_buttons()
    {
        var cut = RenderForm(Add("s9-form-new@example.com"), new ParticipationView(false, null, null, null));

        var form = cut.Find("section.ht-card > form.ht-stack");
        var toggle = form.QuerySelector($"input#{ToggleId}")!;
        Assert.Equal(("checkbox", "switch", false), (toggle.GetAttribute("type"), toggle.GetAttribute("role"), toggle.HasAttribute("checked")));
        Assert.Equal("Take part in community comparison", form.QuerySelector($"label[for={ToggleId}]")!.TextContent);
        Assert.Equal(
            "Off by default. When you stop, you are removed from bands and statistics; your private history stays.",
            form.QuerySelector($"#{toggle.GetAttribute("aria-describedby")}")!.TextContent);
        var name = form.QuerySelector($"input#{NameId}")!;
        Assert.True(string.IsNullOrEmpty(name.GetAttribute("value")));
        Assert.Equal("Public display name", form.QuerySelector("label.ht-field > .ht-field__label")!.TextContent);
        Assert.Equal("Shown in Consistency Bands. Your email is never shown.", form.QuerySelector($"#{name.GetAttribute("aria-describedby")}")!.TextContent);
        Assert.Null(name.GetAttribute("aria-invalid"));
        Assert.Equal("Save", form.QuerySelector("button.ht-btn--primary[type=submit]")!.TextContent);
        var cancel = form.QuerySelector("a.ht-btn--secondary")!;
        Assert.Equal(("Cancel", "/profile?tab=community"), (cancel.TextContent, cancel.GetAttribute("href")));
        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
    }

    [Fact]
    public void A_former_participant_sees_the_Toggle_off_and_the_kept_name()
    {
        var user = Add("s9-form-former@example.com", new CommunityParticipation(false, NameOf("Anna K.")));

        var cut = RenderForm(user, new ParticipationView(false, "Anna K.", null, null));

        Assert.False(cut.Find($"#{ToggleId}").HasAttribute("checked"));
        Assert.Equal("Anna K.", cut.Find($"#{NameId}").GetAttribute("value"));
    }

    [Fact]
    public void A_participant_sees_the_Toggle_on()
    {
        var user = Add("s9-form-on@example.com", new CommunityParticipation(true, NameOf("Anna K.")));

        var cut = RenderForm(user, new ParticipationView(true, "Anna K.", null, CommunityTexts.NotInABandYet));

        Assert.True(cut.Find($"#{ToggleId}").HasAttribute("checked"));
    }

    [Theory]
    [InlineData(true, "Anna K.", "You take part in community comparison.")]
    [InlineData(false, "", "You no longer take part. Your private history stays.")]
    public void Save_shows_its_text_as_a_Notice_above_the_form_and_raises_OnSaved(bool takesPart, string name, string message)
    {
        var user = Add("s9-form-save@example.com", new CommunityParticipation(!takesPart, takesPart ? null : NameOf("Anna K.")));
        var cut = RenderForm(user, new ParticipationView(!takesPart, takesPart ? null : "Anna K.", null, null));

        Submit(cut, takesPart, name);

        var notice = cut.Find("form > .ht-notice:first-child");
        Assert.Equal(message, notice.TextContent.Trim());
        Assert.Equal("status", notice.GetAttribute("role"));
        Assert.Empty(cut.FindAll(".ht-field__error"));
        Assert.Equal(1, _saved);
        Assert.Equal(new CommunityParticipation(takesPart, NameOf("Anna K.")), _community.ParticipationOf(user.AccountId!.Value));
    }

    [Theory]
    [InlineData("  ", "Enter a public display name.")]
    [InlineData("Anna Kovalenko of the Kyiv office", "The public display name can have at most 30 characters.")]
    [InlineData("anna@example.com", "The public display name cannot contain @.")]
    [InlineData("anna k.", "This public display name is already taken.")]
    public void A_name_refusal_goes_under_the_field_after_its_help_and_nothing_changes(string name, string message)
    {
        Add("s9-form-holder@example.com", new CommunityParticipation(true, NameOf("Anna K.")));
        var user = Add("s9-form-refused@example.com");
        var cut = RenderForm(user, new ParticipationView(false, null, null, null));

        Submit(cut, true, name);

        var input = cut.Find($"#{NameId}");
        Assert.Equal("true", input.GetAttribute("aria-invalid"));
        Assert.Equal($"{NameId}-help {NameId}-error", input.GetAttribute("aria-describedby"));
        Assert.Equal(
            [("ht-field__help", "Shown in Consistency Bands. Your email is never shown."), ("ht-field__error", message)],
            input.ParentElement!.QuerySelectorAll("span[id]").Select(s => (s.ClassName!, s.TextContent)));
        Assert.Equal(name, input.GetAttribute("value"));
        Assert.True(cut.Find($"#{ToggleId}").HasAttribute("checked"));
        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal(0, _saved);
        Assert.Equal(CommunityParticipation.None, _community.ParticipationOf(user.AccountId!.Value));
    }

    [Fact]
    public void A_refusal_after_a_save_removes_the_Notice()
    {
        var user = Add("s9-form-twice@example.com");
        var cut = RenderForm(user, new ParticipationView(false, null, null, null));
        Submit(cut, true, "Anna K.");

        Submit(cut, true, "anna@example.com");

        Assert.Empty(cut.FindAll(".ht-notice"));
        Assert.Equal("The public display name cannot contain @.", cut.Find($"#{NameId}-error").TextContent);
    }

    [Fact]
    public void A_not_signed_in_refusal_sends_the_user_to_sign_in()
    {
        var unknown = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);
        var cut = RenderForm(unknown, new ParticipationView(false, null, null, null));

        Submit(cut, true, "Anna K.");

        Assert.Equal(
            "http://localhost/sign-in?returnUrl=%2Fprofile%3Ftab%3Dcommunity",
            Services.GetRequiredService<BunitNavigationManager>().Uri);
        Assert.Equal(0, _community.ParticipationWrites);
        Assert.Equal(0, _saved);
    }

    [Fact]
    public void R_17_a_Deactivated_account_gets_the_forced_navigation_on_Save()
    {
        var user = Add("s11-form-deactivated@example.com");
        var cut = RenderForm(user, new ParticipationView(false, null, null, null));
        _accounts.Deactivate(user.AccountId!.Value, DeactivatedSessions.At, "Deactivated in a page test.");

        Submit(cut, true, "Anna K.");

        this.AssertSessionEnded();
        Assert.Equal(0, _saved);
    }
}
