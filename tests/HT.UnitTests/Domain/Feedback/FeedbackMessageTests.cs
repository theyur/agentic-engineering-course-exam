using HT.Domain.Feedback;

namespace HT.UnitTests.Domain.Feedback;

/// <summary>
/// FR-001, US1-AS2, US1-AS3, US1-AS7: a feedback message is required, trimmed at the ends and at most 1000 UTF-16
/// code units; line breaks inside it are kept.
/// </summary>
public class FeedbackMessageTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(" \t\r\n ")]
    public void Blank_is_missing(string? text)
    {
        Assert.False(FeedbackMessage.TryCreate(text, out var value, out var problem));
        Assert.Equal(FeedbackTextProblem.Missing, problem);
        Assert.Equal(default, value);
    }

    [Fact]
    public void The_message_is_trimmed()
    {
        Assert.True(FeedbackMessage.TryCreate("  Please add Stretching.  ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal("Please add Stretching.", value.Value);
        Assert.Equal("Please add Stretching.", value.ToString());
    }

    [Fact]
    public void One_code_unit_is_accepted()
    {
        Assert.True(FeedbackMessage.TryCreate("x", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal("x", value.Value);
    }

    [Fact]
    public void A_thousand_code_units_are_accepted()
    {
        var text = new string('m', FeedbackMessage.MaxLength);

        Assert.True(FeedbackMessage.TryCreate(text, out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value.Value);
        Assert.Equal(1000, FeedbackMessage.MaxLength);
    }

    [Fact]
    public void A_thousand_and_one_code_units_are_too_long()
    {
        Assert.False(FeedbackMessage.TryCreate(new string('m', 1001), out var value, out var problem));
        Assert.Equal(FeedbackTextProblem.TooLong, problem);
        Assert.Equal(default, value);
    }

    [Fact]
    public void Surrounding_spaces_do_not_count()
    {
        var text = new string('m', 1000);

        Assert.True(FeedbackMessage.TryCreate(" " + text + "  ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value.Value);
    }

    [Fact]
    public void A_surrogate_pair_counts_as_two_units()
    {
        var accepted = new string('m', 998) + "\U0001F600";
        var refused = new string('m', 999) + "\U0001F600";

        Assert.True(FeedbackMessage.TryCreate(accepted, out var value, out _));
        Assert.Equal(accepted, value.Value);
        Assert.False(FeedbackMessage.TryCreate(refused, out _, out var problem));
        Assert.Equal(FeedbackTextProblem.TooLong, problem);
    }

    [Fact]
    public void Line_breaks_inside_are_kept()
    {
        Assert.True(FeedbackMessage.TryCreate("\n First line.\r\nSecond line. \n", out var value, out _));
        Assert.Equal("First line.\r\nSecond line.", value.Value);
    }

    [Fact]
    public void A_default_message_prints_as_empty()
    {
        Assert.Equal(string.Empty, default(FeedbackMessage).ToString());
    }
}
