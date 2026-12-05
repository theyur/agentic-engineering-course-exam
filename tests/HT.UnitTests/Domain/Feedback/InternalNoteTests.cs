using HT.Domain.Feedback;

namespace HT.UnitTests.Domain.Feedback;

/// <summary>
/// FR-013, US2-AS4: an internal note is trimmed at the ends and at most 500 UTF-16 code units; empty means no note;
/// line breaks inside it are kept.
/// </summary>
public class InternalNoteTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(" \t\r\n ")]
    public void Blank_is_no_note(string? text)
    {
        Assert.True(InternalNote.TryCreate(text, out var value, out var problem));
        Assert.Null(problem);
        Assert.Null(value);
    }

    [Fact]
    public void The_note_is_trimmed()
    {
        Assert.True(InternalNote.TryCreate("  No action needed.  ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal("No action needed.", value!.Value.Value);
        Assert.Equal("No action needed.", value.Value.ToString());
    }

    [Fact]
    public void Five_hundred_code_units_are_accepted()
    {
        var text = new string('m', InternalNote.MaxLength);

        Assert.True(InternalNote.TryCreate(text, out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value!.Value.Value);
        Assert.Equal(500, InternalNote.MaxLength);
    }

    [Fact]
    public void Five_hundred_and_one_code_units_are_too_long()
    {
        Assert.False(InternalNote.TryCreate(new string('m', 501), out var value, out var problem));
        Assert.Equal(FeedbackTextProblem.TooLong, problem);
        Assert.Null(value);
    }

    [Fact]
    public void Surrounding_spaces_do_not_count()
    {
        var text = new string('m', 500);

        Assert.True(InternalNote.TryCreate(" " + text + " ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value!.Value.Value);
    }

    [Fact]
    public void A_surrogate_pair_counts_as_two_units()
    {
        var accepted = new string('m', 498) + "\U0001F600";
        var refused = new string('m', 499) + "\U0001F600";

        Assert.True(InternalNote.TryCreate(accepted, out var value, out _));
        Assert.Equal(accepted, value!.Value.Value);
        Assert.False(InternalNote.TryCreate(refused, out _, out var problem));
        Assert.Equal(FeedbackTextProblem.TooLong, problem);
    }

    [Fact]
    public void Line_breaks_inside_are_kept()
    {
        Assert.True(InternalNote.TryCreate("\n First line.\r\nSecond line. \n", out var value, out _));
        Assert.Equal("First line.\r\nSecond line.", value!.Value.Value);
    }

    [Fact]
    public void A_default_note_prints_as_empty()
    {
        Assert.Equal(string.Empty, default(InternalNote).ToString());
    }
}
