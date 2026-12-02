using HT.Domain.Community;

namespace HT.UnitTests.Domain.Community;

/// <summary>
/// FR-002 steps 3 to 5 and research R-01 (US1-AS3 to AS7): the name is trimmed, then checked for Missing, TooLong (more
/// than 30 UTF-16 code units, as the account name counts them) and ContainsAt, in that order; the key is the invariant
/// upper-cased text compared ordinally. Every test runs under tr-TR, where a culture-sensitive call would give a
/// different result.
/// </summary>
public class PublicDisplayNameTests
{
    private const string SurrogatePair = "\U0001F642";

    private static readonly string[] UnorderedNames = ["Chen W.", "Bohdan", "anna K."];

    private static PublicDisplayName Name(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out var problem));
        Assert.Equal(PublicDisplayNameProblem.None, problem);
        return name;
    }

    private static PublicDisplayNameProblem Refusal(string? text)
    {
        Assert.False(PublicDisplayName.TryCreate(text, out var name, out var problem));
        Assert.Equal(default, name);
        return problem;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t \n")]
    public void US1_AS4_a_missing_empty_or_blank_name_is_missing(string? text)
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal(PublicDisplayNameProblem.Missing, Refusal(text));
    }

    [Fact]
    public void US1_AS3_the_name_is_trimmed()
    {
        using var culture = new CultureScope("tr-TR");

        var name = Name("  Anna K.  ");

        Assert.Equal("Anna K.", name.Value);
        Assert.Equal("Anna K.", name.ToString());
    }

    [Fact]
    public void US1_AS5_30_code_units_after_trimming_are_accepted_and_31_refused()
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal(30, Name(new string('x', 30)).Value.Length);
        Assert.Equal(PublicDisplayNameProblem.TooLong, Refusal(new string('x', 31)));
    }

    [Fact]
    public void A_name_of_31_with_surrounding_spaces_that_trims_to_30_is_accepted()
    {
        using var culture = new CultureScope("tr-TR");

        var name = Name(" " + new string('x', 30));

        Assert.Equal(new string('x', 30), name.Value);
        Assert.Equal(30, Name("  " + new string('y', 30) + "  ").Value.Length);
    }

    [Fact]
    public void A_surrogate_pair_counts_as_two_code_units()
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal(30, Name(new string('x', 28) + SurrogatePair).Value.Length);
        Assert.Equal(PublicDisplayNameProblem.TooLong, Refusal(new string('x', 29) + SurrogatePair));
    }

    [Theory]
    [InlineData("@Anna")]
    [InlineData("An@na")]
    [InlineData("Anna@")]
    [InlineData("anna@example.com")]
    [InlineData("Anna @ home")]
    [InlineData("  @  ")]
    public void US1_AS6_an_at_sign_anywhere_is_refused(string text)
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal(PublicDisplayNameProblem.ContainsAt, Refusal(text));
    }

    [Fact]
    public void A_name_too_long_that_also_contains_an_at_sign_is_too_long()
    {
        using var culture = new CultureScope("tr-TR");

        var text = new string('x', 15) + "@" + new string('x', 15);

        Assert.Equal(31, text.Length);
        Assert.Equal(PublicDisplayNameProblem.TooLong, Refusal(text));
    }

    [Fact]
    public void US1_AS7_two_spellings_that_differ_only_in_case_share_one_key_and_are_equal()
    {
        using var culture = new CultureScope("tr-TR");
        var upper = Name("Anna K.");
        var lower = Name("anna k.");

        Assert.Equal("ANNA K.", upper.Key);
        Assert.Equal(upper.Key, lower.Key);
        Assert.Equal(upper, lower);
        Assert.Equal(upper.GetHashCode(), lower.GetHashCode());
        Assert.Equal("anna k.", lower.Value);
        Assert.NotEqual(Name("Anna Kovalenko"), upper);
    }

    [Fact]
    public void The_key_uses_the_invariant_culture_not_the_current_one()
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal("IRINA", Name("irina").Key);
        Assert.Equal(Name("Irina"), Name("irina"));
    }

    [Fact]
    public void US2_AS13_order_compares_the_keys_ordinally_ignoring_case()
    {
        using var culture = new CultureScope("tr-TR");

        var ordered = UnorderedNames.Select(Name).Order(PublicDisplayName.Order).Select(n => n.Value);

        Assert.Equal(["anna K.", "Bohdan", "Chen W."], ordered);
    }

    [Fact]
    public void KeyOf_trims_and_upper_cases_with_the_invariant_culture()
    {
        using var culture = new CultureScope("tr-TR");

        Assert.Equal("ANNA K.", PublicDisplayName.KeyOf("  anna k.  "));
        Assert.Equal("IRINA", PublicDisplayName.KeyOf("irina"));
        Assert.Equal(Name("Anna K.").Key, PublicDisplayName.KeyOf(" ANNA k. "));
    }

    [Fact]
    public void KeyOf_refuses_null()
    {
        Assert.Throws<ArgumentNullException>(() => PublicDisplayName.KeyOf(null!));
    }

    [Fact]
    public void The_maximum_length_is_30()
    {
        Assert.Equal(30, PublicDisplayName.MaxLength);
    }

    [Fact]
    public void US1_AS1_None_does_not_take_part_and_has_no_name()
    {
        Assert.False(CommunityParticipation.None.TakesPart);
        Assert.Null(CommunityParticipation.None.Name);
        Assert.Equal(new CommunityParticipation(false, null), CommunityParticipation.None);
    }

    [Fact]
    public void The_hash_code_is_the_ordinal_hash_code_of_the_key()
    {
        var name = Name("Anna K.");

        Assert.Equal(StringComparer.Ordinal.GetHashCode("ANNA K."), name.GetHashCode());
    }

    [Fact]
    public void The_default_name_has_hash_code_0_and_an_empty_text()
    {
        var name = default(PublicDisplayName);

        Assert.Equal(0, name.GetHashCode());
        Assert.Equal(string.Empty, name.ToString());
    }
}
