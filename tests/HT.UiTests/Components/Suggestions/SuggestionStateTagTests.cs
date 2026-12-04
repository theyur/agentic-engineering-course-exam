using Bunit;
using HT.Application.Habits;
using HT.Domain.Suggestions;
using HT.Ui.Components.Suggestions;
using static HT.Ui.Components.Suggestions.SuggestionStateTag;

namespace HT.UiTests.Components.Suggestions;

/// <summary>
/// The suggestion Tag (HP-001, D-3; design/components/HabitCard, "Slice 10 state"): the state's word as a neutral Tag,
/// the reason under "Not accepted" in its place, and nothing for a habit that was never suggested.
/// </summary>
public sealed class SuggestionStateTagTests : BunitContext
{
    private IRenderedComponent<SuggestionStateTag> RenderTag(
        HabitSuggestionStatusView? status, SuggestionStatePart part = SuggestionStatePart.Tag, SuggestionReasonPlace place = SuggestionReasonPlace.Card) =>
        Render<SuggestionStateTag>(p => p.Add(x => x.Status, status).Add(x => x.Part, part).Add(x => x.Place, place));

    [Theory]
    [InlineData(HabitSuggestionStatusKind.Suggested, "Suggested")]
    [InlineData(HabitSuggestionStatusKind.PublishedInCatalog, "Published in catalog")]
    [InlineData(HabitSuggestionStatusKind.Accepted, "Accepted")]
    [InlineData(HabitSuggestionStatusKind.NotAccepted, "Not accepted")]
    public void HP_001_each_state_is_a_neutral_Tag_with_its_word(HabitSuggestionStatusKind kind, string word)
    {
        var cut = RenderTag(new HabitSuggestionStatusView(kind, word, null));

        var tag = cut.Find("span");
        Assert.Equal(word, tag.TextContent);
        Assert.Equal(["ht-chip"], tag.ClassList.ToArray());
        Assert.Equal("-1", tag.GetAttribute("tabindex"));
        Assert.Single(cut.FindAll("*"));
        Assert.Empty(RenderTag(new HabitSuggestionStatusView(kind, word, null), SuggestionStatePart.Reason).Markup.Trim());
    }

    [Fact]
    public void HP_001_the_reason_under_Not_accepted_is_ht_muted_on_a_card_and_a_second_meta_line_on_a_row()
    {
        var status = new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", "Too close to Walking.");

        var card = RenderTag(status, SuggestionStatePart.Reason).Find("p");
        Assert.Equal("Too close to Walking.", card.TextContent);
        Assert.Equal(["ht-muted", "ht-card__sub"], card.ClassList.ToArray());

        var row = RenderTag(status, SuggestionStatePart.Reason, SuggestionReasonPlace.Row).Find("div");
        Assert.Equal("Too close to Walking.", row.TextContent);
        Assert.Equal(["ht-row__meta", "ht-muted"], row.ClassList.ToArray());

        // The Tag part never repeats the reason.
        Assert.Equal("Not accepted", RenderTag(status).Find("span.ht-chip").TextContent);
        Assert.DoesNotContain("Walking", RenderTag(status).Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Not_accepted_without_a_reason_has_no_reason_line()
    {
        var status = new HabitSuggestionStatusView(HabitSuggestionStatusKind.NotAccepted, "Not accepted", null);

        Assert.Empty(RenderTag(status, SuggestionStatePart.Reason).Markup.Trim());
        Assert.Empty(RenderTag(status, SuggestionStatePart.Reason, SuggestionReasonPlace.Row).Markup.Trim());
    }

    [Fact]
    public async Task A_habit_that_was_never_suggested_has_no_Tag_and_no_reason()
    {
        var cut = RenderTag(null);

        Assert.Empty(cut.Markup.Trim());
        Assert.Empty(RenderTag(null, SuggestionStatePart.Reason).Markup.Trim());
        await cut.InvokeAsync(() => cut.Instance.FocusAsync().AsTask());
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task FocusAsync_focuses_the_Tag()
    {
        var cut = RenderTag(new HabitSuggestionStatusView(HabitSuggestionStatusKind.Suggested, "Suggested", null));

        await cut.InvokeAsync(() => cut.Instance.FocusAsync().AsTask());

        var focused = Assert.IsType<Microsoft.AspNetCore.Components.ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        Assert.Equal(cut.Find("span.ht-chip").GetAttribute("blazor:elementReference"), focused.Id);
    }
}
