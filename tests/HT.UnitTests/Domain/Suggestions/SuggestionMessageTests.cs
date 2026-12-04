using HT.Domain.Suggestions;

namespace HT.UnitTests.Domain.Suggestions;

/// <summary>
/// FR-002, US1-AS2, AS3, Edge Cases: a suggestion's message is trimmed at the ends, at most 500 UTF-16 code units, and
/// empty means none; line breaks inside it are kept.
/// </summary>
public class SuggestionMessageTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(" \t\r\n ")]
    public void Blank_is_no_message(string? text)
    {
        Assert.True(SuggestionMessage.TryCreate(text, out var value, out var tooLong));
        Assert.False(tooLong);
        Assert.Null(value);
    }

    [Fact]
    public void The_message_is_trimmed()
    {
        Assert.True(SuggestionMessage.TryCreate("  Many of my friends try this.  ", out var value, out var tooLong));
        Assert.False(tooLong);
        Assert.Equal("Many of my friends try this.", value!.Value.Value);
        Assert.Equal("Many of my friends try this.", value.Value.ToString());
    }

    [Fact]
    public void Five_hundred_code_units_are_accepted()
    {
        var text = new string('m', SuggestionMessage.MaxLength);

        Assert.True(SuggestionMessage.TryCreate(text, out var value, out var tooLong));
        Assert.False(tooLong);
        Assert.Equal(text, value!.Value.Value);
        Assert.Equal(500, SuggestionMessage.MaxLength);
    }

    [Fact]
    public void Five_hundred_and_one_code_units_are_too_long()
    {
        Assert.False(SuggestionMessage.TryCreate(new string('m', 501), out var value, out var tooLong));
        Assert.True(tooLong);
        Assert.Null(value);
    }

    [Fact]
    public void Surrounding_spaces_do_not_count()
    {
        var text = new string('m', 500);

        Assert.True(SuggestionMessage.TryCreate(" " + text, out var value, out var tooLong));
        Assert.False(tooLong);
        Assert.Equal(text, value!.Value.Value);
    }

    [Fact]
    public void A_surrogate_pair_counts_as_two_units()
    {
        var accepted = new string('m', 498) + "\U0001F600";
        var refused = new string('m', 499) + "\U0001F600";

        Assert.True(SuggestionMessage.TryCreate(accepted, out var value, out _));
        Assert.Equal(accepted, value!.Value.Value);
        Assert.False(SuggestionMessage.TryCreate(refused, out _, out var tooLong));
        Assert.True(tooLong);
    }

    [Fact]
    public void Line_breaks_inside_are_kept()
    {
        Assert.True(SuggestionMessage.TryCreate("\n First line.\r\nSecond line. \n", out var value, out _));
        Assert.Equal("First line.\r\nSecond line.", value!.Value.Value);
    }

    [Fact]
    public void A_default_message_prints_as_empty()
    {
        Assert.Equal(string.Empty, default(SuggestionMessage).ToString());
    }
}
