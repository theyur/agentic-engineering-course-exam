using Bunit;

namespace HT.UiTests.Components.Shared;

/// <summary>
/// Slice 9 T042 (design/components/Toggle, "Slice 9 state (form variant)", HP-007, research R-09): the Toggle's form
/// variant is a native checkbox with role="switch" and class="ht-toggle", named by its visible label, described by its
/// help, and posting its value with the form.
/// </summary>
public sealed class ToggleTests : BunitContext
{
    private const string Help = "Off by default.";

    [Fact]
    public void The_Toggle_is_a_native_checkbox_with_role_switch_in_its_toggle_field()
    {
        var cut = Render<ToggleHost>(p => p.Add(x => x.Help, Help));

        var field = cut.Find("div.ht-toggle-field");
        var input = field.QuerySelector("input#takes-part")!;
        Assert.Equal("checkbox", input.GetAttribute("type"));
        Assert.Equal("switch", input.GetAttribute("role"));
        Assert.Contains("ht-toggle", input.ClassList);
        Assert.Null(field.QuerySelector("button"));
    }

    [Fact]
    public void The_knob_is_a_hidden_span_right_after_the_input_in_the_switch()
    {
        // The knob shows the state without colour; it is its own element, since an input need not draw its ::after.
        var cut = Render<ToggleHost>(p => p.Add(x => x.Help, Help));

        var input = cut.Find("div.ht-toggle-field > span.ht-toggle-switch > input#takes-part");
        var knob = input.NextElementSibling!;
        Assert.Equal("SPAN", knob.TagName);
        Assert.Contains("ht-toggle-switch__knob", knob.ClassList);
        Assert.Equal("true", knob.GetAttribute("aria-hidden"));
        Assert.Empty(knob.TextContent);
    }

    [Fact]
    public void The_visible_label_names_the_input_and_the_help_describes_it()
    {
        var cut = Render<ToggleHost>(p => p.Add(x => x.Help, Help));

        var label = cut.Find("div.ht-toggle-field__text > label.ht-field__label");
        Assert.Equal("Take part", label.TextContent);
        Assert.Equal("takes-part", label.GetAttribute("for"));
        var help = cut.Find("div.ht-toggle-field__text > span.ht-field__help");
        Assert.Equal(Help, help.TextContent);
        Assert.Equal("takes-part-help", help.Id);
        Assert.Equal("takes-part-help", cut.Find("input#takes-part").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void Without_help_the_input_has_no_aria_describedby()
    {
        var cut = Render<ToggleHost>();

        Assert.Empty(cut.FindAll(".ht-field__help"));
        Assert.Null(cut.Find("input#takes-part").GetAttribute("aria-describedby"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_input_is_checked_exactly_when_the_value_is_on(bool value)
    {
        var cut = Render<ToggleHost>(p => p.Add(x => x.Value, value));

        Assert.Equal(value, cut.Find("input#takes-part").HasAttribute("checked"));
    }

    [Fact]
    public void Changing_the_input_changes_the_bound_value()
    {
        var cut = Render<ToggleHost>();

        cut.Find("input#takes-part").Change(true);

        Assert.True(cut.Instance.Current);
    }

    [Fact]
    public void The_input_posts_its_value_with_the_form()
    {
        var cut = Render<ToggleHost>(p => p.Add(x => x.Value, true));

        var input = cut.Find("form input#takes-part");
        Assert.Equal("Input.TakesPart", input.GetAttribute("name"));
        Assert.Equal("true", input.GetAttribute("value"));
    }
}
