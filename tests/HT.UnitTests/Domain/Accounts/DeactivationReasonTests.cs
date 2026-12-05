using HT.Domain.Accounts;

namespace HT.UnitTests.Domain.Accounts;

/// <summary>
/// FR-023, US3-AS7: a deactivation's reason is required, trimmed at the ends and at most 500 UTF-16 code units; line
/// breaks inside it are kept.
/// </summary>
public class DeactivationReasonTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(" \t\r\n ")]
    public void Blank_is_missing(string? text)
    {
        Assert.False(DeactivationReason.TryCreate(text, out var value, out var problem));
        Assert.Equal(DeactivationReasonProblem.Missing, problem);
        Assert.Equal(default, value);
    }

    [Fact]
    public void The_reason_is_trimmed()
    {
        Assert.True(DeactivationReason.TryCreate("  Spam in the community display name.  ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal("Spam in the community display name.", value.Value);
        Assert.Equal("Spam in the community display name.", value.ToString());
    }

    [Fact]
    public void One_code_unit_is_accepted()
    {
        Assert.True(DeactivationReason.TryCreate("x", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal("x", value.Value);
    }

    [Fact]
    public void Five_hundred_code_units_are_accepted()
    {
        var text = new string('m', DeactivationReason.MaxLength);

        Assert.True(DeactivationReason.TryCreate(text, out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value.Value);
        Assert.Equal(500, DeactivationReason.MaxLength);
    }

    [Fact]
    public void Five_hundred_and_one_code_units_are_too_long()
    {
        Assert.False(DeactivationReason.TryCreate(new string('m', 501), out var value, out var problem));
        Assert.Equal(DeactivationReasonProblem.TooLong, problem);
        Assert.Equal(default, value);
    }

    [Fact]
    public void Surrounding_spaces_do_not_count()
    {
        var text = new string('m', 500);

        Assert.True(DeactivationReason.TryCreate("  " + text + " ", out var value, out var problem));
        Assert.Null(problem);
        Assert.Equal(text, value.Value);
    }

    [Fact]
    public void A_surrogate_pair_counts_as_two_units()
    {
        var accepted = new string('m', 498) + "\U0001F600";
        var refused = new string('m', 499) + "\U0001F600";

        Assert.True(DeactivationReason.TryCreate(accepted, out var value, out _));
        Assert.Equal(accepted, value.Value);
        Assert.False(DeactivationReason.TryCreate(refused, out _, out var problem));
        Assert.Equal(DeactivationReasonProblem.TooLong, problem);
    }

    [Fact]
    public void Line_breaks_inside_are_kept()
    {
        Assert.True(DeactivationReason.TryCreate("\n First line.\r\nSecond line. \n", out var value, out _));
        Assert.Equal("First line.\r\nSecond line.", value.Value);
    }

    [Fact]
    public void A_default_reason_prints_as_empty()
    {
        Assert.Equal(string.Empty, default(DeactivationReason).ToString());
    }
}
