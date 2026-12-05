using HT.Application.Administration;

namespace HT.UnitTests.Application.Administration;

/// <summary>
/// The built texts of <see cref="AdministrationTexts"/> (specs/012 T018; FR-021, HP-005; contracts/host.md "Shared
/// texts"): the line under a "Deactivated" Tag, the row actions' accessible names, the DeactivateDialog's sub line and
/// date line, and the same texts under a culture other than the invariant one.
/// </summary>
public sealed class AdministrationTextsTests
{
    private static readonly DateOnly December2 = new(2026, 12, 2);

    [Fact]
    public void TheDeactivationLineGivesTheDateThenTheReason() =>
        Assert.Equal(
            "2 Dec 2026 · Offensive community display name.",
            AdministrationTexts.DeactivationLine(December2, "Offensive community display name."));

    [Fact]
    public void TheRowActionsAccessibleNamesEndWithTheEmail()
    {
        Assert.Equal("Deactivate anna.k@example.com", AdministrationTexts.DeactivateActionName("anna.k@example.com"));
        Assert.Equal("Reactivate spam.bot@example.com", AdministrationTexts.ReactivateActionName("spam.bot@example.com"));
    }

    [Fact]
    public void TheDeactivateSubtitleAddsAShownPublicDisplayName() =>
        Assert.Equal("anna.k@example.com · Anna K.", AdministrationTexts.DeactivateSubtitle("anna.k@example.com", "Anna K."));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void TheDeactivateSubtitleIsTheEmailAloneWithoutAPublicDisplayName(string? publicDisplayName) =>
        Assert.Equal("chen.w@example.com", AdministrationTexts.DeactivateSubtitle("chen.w@example.com", publicDisplayName));

    [Fact]
    public void TheReactivateDateLineNamesTheDeactivationDate() =>
        Assert.Equal("Deactivated 4 Dec 2026", AdministrationTexts.DeactivatedOnText(new DateOnly(2026, 12, 4)));

    [Theory]
    [InlineData("ar-SA")]
    [InlineData("th-TH")]
    [InlineData("uk-UA")]
    public void TextsStayTheSameUnderAnotherCulture(string culture)
    {
        using var scope = new CultureScope(culture);

        Assert.Equal("2 Dec 2026 · Spam.", AdministrationTexts.DeactivationLine(December2, "Spam."));
        Assert.Equal("Deactivated 2 Dec 2026", AdministrationTexts.DeactivatedOnText(December2));
    }
}
