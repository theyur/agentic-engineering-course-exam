using Bunit;
using HT.Ui.Components.Pages;

namespace HT.UiTests.Components.Pages;

public sealed class McpPrivacyTests : BunitContext
{
    [Fact]
    public void HP_027_the_MCP_exception_preserves_the_catalog_exception_and_explains_data_handling()
    {
        var page = Render<Privacy>();
        var privacy = page.FindAll("section.ht-card").Single(card => card.QuerySelector("h2")?.TextContent == "What stays private");
        var paragraphs = privacy.QuerySelectorAll("p.ht-card__text");
        Assert.Collection(paragraphs,
            existing => Assert.Contains("unless you suggest a custom habit for the catalog", existing.TextContent, StringComparison.Ordinal),
            assistant =>
            {
                var text = assistant.TextContent;
                Assert.Contains("If you connect an external assistant", text, StringComparison.Ordinal);
                Assert.Contains("goal and habit names, including custom habit names", text, StringComparison.Ordinal);
                Assert.Contains("units, results, amounts and figures", text, StringComparison.Ordinal);
                Assert.Contains("Notes and reasons stay private.", text, StringComparison.Ordinal);
                Assert.Contains("read-only access", text, StringComparison.Ordinal);
                Assert.Contains("Cloud-based assistants may send the data to their providers.", text, StringComparison.Ordinal);
                Assert.Contains("Local inference does not rule out client logging or sending data elsewhere.", text, StringComparison.Ordinal);
            });
    }
}
