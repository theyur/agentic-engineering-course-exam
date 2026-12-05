using System.Net;
using System.Text.RegularExpressions;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;
using HT.Application.Suggestions;

namespace HT.SmokeCheck;

/// <summary>
/// Reads what the smoke check needs from a server-rendered page (contracts/smoke-check.md): the antiforgery token
/// and handler names of a form, the first heading, the names on habit cards and goal items, the goal items' links, the
/// text of a card, the stat labels, tile labels and status chips (slice 6), the goal items' meta texts (slice 7), the
/// attempt lines and the text of a labelled table (slice 8), the Community page's bands and catalog habit performance and
/// the Profile's band (slice 9), the custom habits' suggestion states and the suggestion queue (slice 10), the feedback and
/// account rows of the admin pages (slice 11), and the linked
/// stylesheets and scripts.
/// Every value is HTML-decoded. Names and texts are compared in memory and never printed.
/// </summary>
public static partial class PageReader
{
    /// <summary>"suggested " without its date: <see cref="SuggestionTexts.SuggestedOn"/>, so the word is not typed here.</summary>
    private static readonly string SuggestedPrefix =
        SuggestionTexts.SuggestedOn(new DateOnly(2026, 12, 3))[..^DateTexts.DayMonth(new DateOnly(2026, 12, 3)).Length];

    /// <summary>The antiforgery request token of the page's form.</summary>
    /// <exception cref="InvalidOperationException">The page has no token; the message names only the path.</exception>
    public static string ReadToken(string html, string path)
    {
        ArgumentNullException.ThrowIfNull(html);
        var token = TokenPattern().Match(html);
        if (!token.Success)
        {
            throw new InvalidOperationException($"No antiforgery token on {path}.");
        }

        return WebUtility.HtmlDecode(token.Groups["value"].Value);
    }

    /// <summary>The <c>_handler</c> value of every form on the page, in document order.</summary>
    public static IReadOnlyList<string> ReadHandlers(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        return [.. HandlerPattern().Matches(html).Select(m => WebUtility.HtmlDecode(m.Groups["value"].Value))];
    }

    /// <summary>The text of the first <c>h1</c>, without inner tags, or null when the page has none.</summary>
    public static string? ReadFirstHeading(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var heading = FirstHeadingPattern().Match(html);
        return heading.Success ? Text(heading.Groups["inner"].Value) : null;
    }

    /// <summary>
    /// The visible name of every habit card, in document order: <c>HabitCard</c> renders it as
    /// <c>&lt;h3 class="ht-habit__name"&gt;</c>.
    /// </summary>
    public static IReadOnlyList<string> ReadHabitNames(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        return [.. HabitNamePattern().Matches(html).Select(m => Text(m.Groups["inner"].Value))];
    }

    /// <summary>
    /// The visible name of every goal on the Goals page, in document order: <c>GoalItem</c> renders it as
    /// <c>&lt;a class="ht-goalitem__name" href="/goals/…"&gt;</c>.
    /// </summary>
    public static IReadOnlyList<string> ReadGoalNames(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        return [.. GoalNamePattern().Matches(html).Select(m => Text(m.Groups["inner"].Value))];
    }

    /// <summary>
    /// Every goal item on the Goals page with its link, in document order: the name of each
    /// <c>&lt;a class="ht-goalitem__name"&gt;</c>, as <see cref="ReadGoalNames"/> reads it, paired with its decoded
    /// <c>href</c>, or null when the anchor has none (smoke check 6, slice 5 research R-10).
    /// </summary>
    public static IReadOnlyList<GoalLink> ReadGoalLinks(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        return [.. GoalNamePattern().Matches(html).Select(m => new GoalLink(Text(m.Groups["inner"].Value), Attribute(m.Groups["attributes"].Value, "href")))];
    }

    /// <summary>
    /// Every goal item on the Goals page with its meta text, in document order (smoke check 8, slice 7 HP-011): the name
    /// of each <c>&lt;a class="ht-goalitem__name"&gt;</c>, as <see cref="ReadGoalNames"/> reads it, paired with the text of
    /// the first <c>&lt;div class="ht-goalitem__meta"&gt;</c> after it and before the next goal item's name, up to that
    /// div's <c>&lt;/div&gt;</c>, without its chips (every <c>&lt;span&gt;</c> whose class list holds <c>ht-chip</c>: the
    /// Build or Reduce Tag and a StatusChip): tags removed, entities decoded and every run of white space made one space, such as
    /// "Paused until Sun 22 Nov" or "Every day · next today". Null when the item has no meta line.
    /// </summary>
    public static IReadOnlyList<GoalMeta> ReadGoalMetas(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var names = GoalNamePattern().Matches(html);
        var metas = new List<GoalMeta>(names.Count);
        for (var i = 0; i < names.Count; i++)
        {
            var start = names[i].Index + names[i].Length;
            var end = i + 1 < names.Count ? names[i + 1].Index : html.Length;
            metas.Add(new GoalMeta(Text(names[i].Groups["inner"].Value), MetaText(html[start..end])));
        }

        return metas;
    }

    /// <summary>
    /// The text of the first card <c>&lt;section class="ht-card"&gt;</c> whose first
    /// <c>&lt;h2 class="ht-card__title"&gt;</c> is <paramref name="title"/> (ordinal), up to that section's
    /// <c>&lt;/section&gt;</c>: tags removed, entities decoded and every run of white space made one space. Null when no
    /// such card is on the page, or when a card has no <c>&lt;/section&gt;</c>. Another card's words are never part of it
    /// (smoke check 6, slice 5 research R-10).
    /// </summary>
    public static string? ReadCardText(string html, string title)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentNullException.ThrowIfNull(title);
        var body = CardBody(html, title);
        if (body is null)
        {
            return null;
        }

        var text = WebUtility.HtmlDecode(InnerTagPattern().Replace(body, string.Empty));
        return WhiteSpacePattern().Replace(text, " ").Trim();
    }

    /// <summary>
    /// The text of every GoalStats stat label, in document order: each element whose class list holds
    /// <c>ht-stat__label</c>, such as "Consistency" or "Streak, commitments" (smoke checks 6 and 7, slice 6 research R-11).
    /// </summary>
    public static IReadOnlyList<string> ReadStatLabels(string html) => ReadLeafTexts(html, StatLabelPattern());

    /// <summary>
    /// The text of every StatTile label, in document order: each element whose class list holds <c>ht-tile__label</c>,
    /// such as "Due now" or "Missed this week" (smoke checks 6 and 7, slice 6 research R-11).
    /// </summary>
    public static IReadOnlyList<string> ReadTileLabels(string html) => ReadLeafTexts(html, TileLabelPattern());

    /// <summary>
    /// The text of every StatusChip, in document order: each element whose class list holds <c>ht-status</c> (not only a
    /// modifier such as <c>ht-status--missed</c>), such as "Missed" (smoke check 7, slice 6 research R-11).
    /// </summary>
    public static IReadOnlyList<string> ReadStatusChips(string html) => ReadLeafTexts(html, StatusChipPattern());

    /// <summary>
    /// The text of every attempt line, in document order: each <c>&lt;span&gt;</c> whose class list holds <c>ht-attempt</c>, such as
    /// "Attempt 2 · started 8 Nov" under the goal page's title (smoke check 9, slice 8 HP-012).
    /// </summary>
    public static IReadOnlyList<string> ReadAttemptLines(string html) => ReadLeafTexts(html, AttemptLinePattern());

    /// <summary>
    /// The text of the first table <c>&lt;table class="ht-table"&gt;</c> whose decoded <c>aria-label</c> is
    /// <paramref name="label"/> (ordinal), up to that table's <c>&lt;/table&gt;</c>: each tag made one space, entities
    /// decoded and every run of white space made one space, such as the Profile's "Goal history" DataTable (smoke check 9,
    /// slice 8 HP-012). Null when no such table is on the page, or when it has no <c>&lt;/table&gt;</c>. Another table's
    /// words are never part of it.
    /// </summary>
    public static string? ReadTableText(string html, string label)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentNullException.ThrowIfNull(label);
        var body = TableBody(html, label);
        return body is null ? null : CellText(body);
    }

    /// <summary>
    /// The Community page's Consistency Bands (smoke check 10, slice 9 HP-012): for each <c>&lt;div&gt;</c> whose class
    /// list holds <c>ht-bandlist__row</c>, in document order, the text of its first <c>&lt;b&gt;</c> (the band label in
    /// words, such as "90%+") mapped to the names of that row, up to the row's own <c>&lt;/div&gt;</c>: the text after the
    /// label without the "+ N more" button and the "No one in this band yet." line, split at ", ". The names hidden behind
    /// "+ N more" are in the markup from the first render and are included. A label found twice keeps its first row; a
    /// row without a label or without its closing tag is left out. Names are compared in memory and never printed.
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> ReadBands(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var bands = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (Match row in BandRowPattern().Matches(html))
        {
            var end = ElementEnd(html, row.Index + row.Length, "div");
            if (end < 0)
            {
                continue;
            }

            var body = html[(row.Index + row.Length)..end];
            var label = BoldPattern().Match(body);
            if (!label.Success)
            {
                continue;
            }

            var rest = body[(label.Index + label.Length)..];
            rest = MutedLinePattern().Replace(ButtonPattern().Replace(rest, " "), " ");
            var text = WhiteSpacePattern().Replace(WebUtility.HtmlDecode(InnerTagPattern().Replace(rest, string.Empty)), " ").Trim();
            IReadOnlyList<string> names = text.Length == 0
                ? []
                : [.. text.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
            bands.TryAdd(Text(label.Groups["inner"].Value), names);
        }

        return bands;
    }

    /// <summary>
    /// The Community page's catalog habit performance (smoke check 10, slice 9 HP-012): in the table that
    /// <see cref="ReadTableText"/> would find by the label <see cref="CommunityTexts.CatalogHabitPerformanceTitle"/>, each
    /// body row with at least three cells, its first cell's text (the catalog habit) mapped to its second (the band, or
    /// "Insufficient community data") and third (the contributors, or "fewer than 5"), each tag removed, entities decoded
    /// and white space made one space. A habit found twice keeps its first row. Empty when there is no such table.
    /// </summary>
    public static IReadOnlyDictionary<string, PerformanceRow> ReadPerformance(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var rows = new Dictionary<string, PerformanceRow>(StringComparer.Ordinal);
        var table = TableBody(html, CommunityTexts.CatalogHabitPerformanceTitle);
        if (table is null)
        {
            return rows;
        }

        foreach (Match row in RowPattern().Matches(table))
        {
            var cells = CellPattern().Matches(row.Groups["inner"].Value).Select(c => CellText(c.Groups["inner"].Value)).ToList();
            if (cells.Count >= 3)
            {
                rows.TryAdd(cells[0], new PerformanceRow(cells[1], cells[2]));
            }
        }

        return rows;
    }

    /// <summary>
    /// The band on the Profile's Community tab (smoke check 10, slice 9 HP-012): in the card titled
    /// <see cref="CommunityTexts.WhatOthersCanSeeTitle"/>, found as <see cref="ReadCardText"/> finds a card, the text of
    /// the first element whose class list holds <c>ht-num</c> after the element whose text is
    /// <see cref="CommunityTexts.YourBandNow"/> (design/pages/PageProfile). Null when there is no such card, no such
    /// element or no such band element after it, as for a participant in no band or one who does not take part.
    /// </summary>
    public static string? ReadBandNow(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var card = CardBody(html, CommunityTexts.WhatOthersCanSeeTitle);
        if (card is null)
        {
            return null;
        }

        var label = LeafElementPattern().Matches(card)
            .FirstOrDefault(m => string.Equals(Text(m.Groups["inner"].Value), CommunityTexts.YourBandNow, StringComparison.Ordinal));
        if (label is null)
        {
            return null;
        }

        var band = NumPattern().Match(card, label.Index + label.Length);
        return band.Success ? Text(band.Groups["inner"].Value) : null;
    }

    /// <summary>
    /// The suggestion state of every custom-habit card on "My custom habits", in document order (smoke check 11, slice 10
    /// HP-009): for each <c>&lt;article&gt;</c> whose class list holds <c>ht-habit</c>, up to its <c>&lt;/article&gt;</c>, the
    /// habit's name as <see cref="ReadHabitNames"/> reads it; its suggestion Tag, the text of the chip right after the
    /// strong "Private" chip (<c>ht-chip--strong</c>) in the card's <c>div.ht-habit__tags</c>, or null when no chip follows it
    /// (a habit never suggested); and the reason line, the text of the card's first <c>p</c> whose class list holds both
    /// <c>ht-muted</c> and <c>ht-card__sub</c>, which the card shows only under "Not accepted", or null. A card without a
    /// name or without its closing tag is left out. Names, words and reasons are compared in memory and never printed.
    /// </summary>
    public static IReadOnlyList<SuggestionTag> ReadSuggestionTags(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var cards = new List<SuggestionTag>();
        foreach (Match card in HabitCardPattern().Matches(html))
        {
            var start = card.Index + card.Length;
            var end = html.IndexOf("</article", start, StringComparison.OrdinalIgnoreCase);
            if (end < 0)
            {
                continue;
            }

            var body = html[start..end];
            var name = HabitNamePattern().Match(body);
            if (!name.Success)
            {
                continue;
            }

            var reason = ReasonLinePattern().Match(body);
            cards.Add(new SuggestionTag(Text(name.Groups["inner"].Value), SuggestionTagText(body), reason.Success ? Text(reason.Groups["inner"].Value) : null));
        }

        return cards;
    }

    /// <summary>
    /// The queue of <c>/admin/suggestions</c>, in document order (smoke check 11, slice 10 HP-009): for each
    /// <c>&lt;a&gt;</c> whose class list holds <c>ht-select-row</c>, the text of its <c>.ht-row__name</c>; the date part of its
    /// <c>.ht-row__meta</c> line, from the last "suggested " (<see cref="SuggestionTexts.SuggestedOn"/> without its date)
    /// to the line's end, such as "suggested 3 Dec", or null when the line has none; and its decoded <c>href</c> as written
    /// on the page, or null. A row without a name is left out.
    /// </summary>
    public static IReadOnlyList<SuggestionQueueRow> ReadSuggestionQueue(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var rows = new List<SuggestionQueueRow>();
        foreach (Match row in SelectRowPattern().Matches(html))
        {
            var inner = row.Groups["inner"].Value;
            var name = RowNamePattern().Match(inner);
            if (!name.Success)
            {
                continue;
            }

            var meta = RowMetaPattern().Match(inner);
            var text = meta.Success ? Text(meta.Groups["inner"].Value) : string.Empty;
            var at = text.LastIndexOf(SuggestedPrefix, StringComparison.Ordinal);
            rows.Add(new SuggestionQueueRow(
                Text(name.Groups["inner"].Value), at < 0 ? null : text[at..], Attribute(row.Groups["attributes"].Value, "href")));
        }

        return rows;
    }

    /// <summary>
    /// The rows of the "Feedback" DataTable on <c>/admin/feedback</c>, in document order (smoke check 12, slice 11 HP-008):
    /// for each <c>&lt;tr&gt;</c> with at least five <c>&lt;td&gt;</c> cells, the text of the Date, Topic, From, Message and
    /// Status cells, and the decoded <c>href</c> of the Topic cell's <c>a.ht-row-link</c> (the row's selection anchor), or
    /// null. The header row has no <c>&lt;td&gt;</c> and is left out; empty when the table is not on the page. Texts are
    /// compared in memory and never printed.
    /// </summary>
    public static IReadOnlyList<FeedbackListRow> ReadFeedbackRows(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var rows = new List<FeedbackListRow>();
        foreach (var cells in TableRows(html, FeedbackTexts.FeedbackTableLabel))
        {
            var link = RowLinkPattern().Match(cells[1]);
            rows.Add(new FeedbackListRow(
                CellText(cells[0]), CellText(cells[1]), CellText(cells[2]), CellText(cells[3]), CellText(cells[4]),
                link.Success ? Attribute(link.Groups["attributes"].Value, "href") : null));
        }

        return rows;
    }

    /// <summary>
    /// The rows of the "Registered accounts" DataTable on <c>/admin/accounts</c>, in document order (smoke check 12, slice
    /// 11 HP-008): for each <c>&lt;tr&gt;</c> with at least five <c>&lt;td&gt;</c> cells, the text of the Account, Public
    /// name, Joined and Community cells; the Status cell's Tag word (its first <c>ht-chip</c>); and the line under the Tag,
    /// the text of the cell's <c>div.ht-muted</c> (the deactivation date and reason), or null. Empty when the table is not
    /// on the page. Texts are compared in memory and never printed.
    /// </summary>
    public static IReadOnlyList<AccountListRow> ReadAccountRows(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var rows = new List<AccountListRow>();
        foreach (var cells in TableRows(html, AdministrationTexts.AccountsTableLabel))
        {
            var tag = ChipTextPattern().Match(cells[4]);
            var line = MutedTextPattern().Match(cells[4]);
            rows.Add(new AccountListRow(
                CellText(cells[0]), CellText(cells[1]), CellText(cells[2]), CellText(cells[3]),
                tag.Success ? Text(tag.Groups["inner"].Value) : null,
                line.Success ? CellText(line.Groups["inner"].Value) : null));
        }

        return rows;
    }

    /// <summary>The inner markup of the <c>&lt;td&gt;</c> cells of each row with at least five, of the labelled table.</summary>
    private static IEnumerable<List<string>> TableRows(string html, string label)
    {
        var body = TableBody(html, label);
        if (body is null)
        {
            yield break;
        }

        foreach (Match row in RowPattern().Matches(body))
        {
            var cells = CellPattern().Matches(row.Groups["inner"].Value).Select(cell => cell.Groups["inner"].Value).ToList();
            if (cells.Count >= 5)
            {
                yield return cells;
            }
        }
    }

    /// <summary>The text of the chip right after the last strong chip in the card's Tags, or null.</summary>
    private static string? SuggestionTagText(string card)
    {
        var tags = HabitTagsPattern().Match(card);
        if (!tags.Success)
        {
            return null;
        }

        var end = card.IndexOf("</div", tags.Index + tags.Length, StringComparison.OrdinalIgnoreCase);
        if (end < 0)
        {
            return null;
        }

        var chips = ChipTextPattern().Matches(card[(tags.Index + tags.Length)..end]);
        var strong = chips.ToList().FindLastIndex(chip => Attribute(chip.Groups["attributes"].Value, "class") is { } classes
            && classes.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains("ht-chip--strong", StringComparer.Ordinal));
        return strong >= 0 && strong + 1 < chips.Count ? Text(chips[strong + 1].Groups["inner"].Value) : null;
    }

    /// <summary>
    /// The <c>href</c> of every <c>&lt;link rel="stylesheet"&gt;</c> and the <c>src</c> of every
    /// <c>&lt;script src&gt;</c>, in document order, as written on the page; inline scripts have no <c>src</c> and are
    /// left out.
    /// </summary>
    public static IReadOnlyList<string> ReadAssetUrls(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var urls = new List<string>();
        foreach (Match tag in AssetTagPattern().Matches(html))
        {
            var attributes = tag.Groups["attributes"].Value;
            var isLink = tag.Groups["name"].Value.Equals("link", StringComparison.OrdinalIgnoreCase);
            if (isLink && !IsStylesheet(attributes))
            {
                continue;
            }

            var url = Attribute(attributes, isLink ? "href" : "src");
            if (!string.IsNullOrEmpty(url))
            {
                urls.Add(url);
            }
        }

        return urls;
    }

    /// <summary>True when every expected name is among the found ones (ordinal), whatever else is found.</summary>
    public static bool ContainsAll(IEnumerable<string> found, IEnumerable<string> expected)
    {
        ArgumentNullException.ThrowIfNull(found);
        ArgumentNullException.ThrowIfNull(expected);
        var present = found.ToHashSet(StringComparer.Ordinal);
        return expected.All(present.Contains);
    }

    private static bool IsStylesheet(string attributes) =>
        (Attribute(attributes, "rel") ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Contains("stylesheet", StringComparer.OrdinalIgnoreCase);

    private static string? Attribute(string attributes, string name)
    {
        foreach (Match attribute in AttributePattern().Matches(attributes))
        {
            if (attribute.Groups["name"].Value.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return WebUtility.HtmlDecode(attribute.Groups["value"].Value);
            }
        }

        return null;
    }

    private static string Text(string inner) => WebUtility.HtmlDecode(InnerTagPattern().Replace(inner, string.Empty)).Trim();

    /// <summary>Each tag made one space, entities decoded and every run of white space made one space.</summary>
    private static string CellText(string inner) =>
        WhiteSpacePattern().Replace(WebUtility.HtmlDecode(InnerTagPattern().Replace(inner, " ")), " ").Trim();

    /// <summary>
    /// The markup of the first card whose first title is <paramref name="title"/> (ordinal), up to its
    /// <c>&lt;/section&gt;</c>; null when there is none, or when a card before it has no <c>&lt;/section&gt;</c>.
    /// </summary>
    private static string? CardBody(string html, string title)
    {
        foreach (Match section in CardSectionPattern().Matches(html))
        {
            var start = section.Index + section.Length;
            var end = html.IndexOf("</section", start, StringComparison.OrdinalIgnoreCase);
            if (end < 0)
            {
                return null;
            }

            var body = html[start..end];
            var heading = CardTitlePattern().Match(body);
            if (heading.Success && string.Equals(Text(heading.Groups["inner"].Value), title, StringComparison.Ordinal))
            {
                return body;
            }
        }

        return null;
    }

    /// <summary>
    /// The markup of the first <c>ht-table</c> whose decoded <c>aria-label</c> is <paramref name="label"/> (ordinal), up
    /// to its <c>&lt;/table&gt;</c>; null when there is none or it has no <c>&lt;/table&gt;</c>.
    /// </summary>
    private static string? TableBody(string html, string label)
    {
        foreach (Match table in TablePattern().Matches(html))
        {
            if (!string.Equals(Attribute(table.Groups["attributes"].Value, "aria-label"), label, StringComparison.Ordinal))
            {
                continue;
            }

            var start = table.Index + table.Length;
            var end = html.IndexOf("</table", start, StringComparison.OrdinalIgnoreCase);
            return end < 0 ? null : html[start..end];
        }

        return null;
    }

    /// <summary>
    /// The index of the closing tag of the <paramref name="tag"/> element whose content starts at <paramref name="start"/>,
    /// counting the nested elements of the same name; -1 when it is not closed.
    /// </summary>
    private static int ElementEnd(string html, int start, string tag)
    {
        var depth = 1;
        foreach (Match boundary in TagBoundaryPattern().Matches(html[start..]))
        {
            if (!boundary.Groups["name"].Value.Equals(tag, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            depth += boundary.Groups["close"].Success ? -1 : 1;
            if (depth == 0)
            {
                return start + boundary.Index;
            }
        }

        return -1;
    }

    /// <summary>The text of the first meta line in <paramref name="item"/> without its chips, or null when it has none.</summary>
    private static string? MetaText(string item)
    {
        var meta = GoalMetaPattern().Match(item);
        if (!meta.Success)
        {
            return null;
        }

        var start = meta.Index + meta.Length;
        var end = item.IndexOf("</div", start, StringComparison.OrdinalIgnoreCase);
        if (end < 0)
        {
            return null;
        }

        var inner = ChipPattern().Replace(item[start..end], " ");
        return WhiteSpacePattern().Replace(WebUtility.HtmlDecode(InnerTagPattern().Replace(inner, " ")), " ").Trim();
    }

    /// <summary>The decoded text of every leaf element the pattern matches, in document order; inner tags are removed.</summary>
    private static List<string> ReadLeafTexts(string html, Regex pattern)
    {
        ArgumentNullException.ThrowIfNull(html);
        return [.. pattern.Matches(html).Select(m => Text(m.Groups["inner"].Value))];
    }

    [GeneratedRegex("""<(?<tag>[a-z][a-z0-9]*)\b[^>]*\bclass="(?:[^"]*\s)?ht-stat__label(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</\k<tag>\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex StatLabelPattern();

    [GeneratedRegex("""<(?<tag>[a-z][a-z0-9]*)\b[^>]*\bclass="(?:[^"]*\s)?ht-tile__label(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</\k<tag>\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex TileLabelPattern();

    [GeneratedRegex("""<(?<tag>[a-z][a-z0-9]*)\b[^>]*\bclass="(?:[^"]*\s)?ht-status(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</\k<tag>\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex StatusChipPattern();

    [GeneratedRegex("""<span\b[^>]*\bclass="(?:[^"]*\s)?ht-attempt(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</span\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex AttemptLinePattern();

    [GeneratedRegex("""<table\b(?<attributes>[^>]*\bclass="(?:[^"]*\s)?ht-table(?:\s[^"]*)?"[^>]*)>""", RegexOptions.IgnoreCase)]
    private static partial Regex TablePattern();

    [GeneratedRegex("""name="__RequestVerificationToken"[^>]*value="(?<value>[^"]*)"|value="(?<value>[^"]*)"[^>]*name="__RequestVerificationToken"(?=[\s/>])""")]
    private static partial Regex TokenPattern();

    [GeneratedRegex("""name="_handler"[^>]*value="(?<value>[^"]*)"|value="(?<value>[^"]*)"[^>]*name="_handler"(?=[\s/>])""")]
    private static partial Regex HandlerPattern();

    [GeneratedRegex("""<h1\b[^>]*>(?<inner>.*?)</h1\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex FirstHeadingPattern();

    [GeneratedRegex("""<h3\b[^>]*\bclass="(?:[^"]*\s)?ht-habit__name(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</h3\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex HabitNamePattern();

    [GeneratedRegex("""<a\b(?<attributes>[^>]*\bclass="(?:[^"]*\s)?ht-goalitem__name(?:\s[^"]*)?"[^>]*)>(?<inner>.*?)</a\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex GoalNamePattern();

    [GeneratedRegex("""<div\b[^>]*\bclass="(?:[^"]*\s)?ht-goalitem__meta(?:\s[^"]*)?"[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex GoalMetaPattern();

    [GeneratedRegex("""<span\b[^>]*\bclass="(?:[^"]*\s)?ht-chip(?:\s[^"]*)?"[^>]*>.*?</span\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ChipPattern();

    [GeneratedRegex("""<section\b[^>]*\bclass="(?:[^"]*\s)?ht-card(?:\s[^"]*)?"[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex CardSectionPattern();

    [GeneratedRegex("""<h2\b[^>]*\bclass="(?:[^"]*\s)?ht-card__title(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</h2\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex CardTitlePattern();

    [GeneratedRegex("""\s+""")]
    private static partial Regex WhiteSpacePattern();

    [GeneratedRegex("""<(?<name>link|script)\b(?<attributes>[^>]*)>""", RegexOptions.IgnoreCase)]
    private static partial Regex AssetTagPattern();

    [GeneratedRegex("""(?<name>[\w-]+)\s*=\s*(?:"(?<value>[^"]*)"|'(?<value>[^']*)'|(?<value>[^\s"'>]+))""")]
    private static partial Regex AttributePattern();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex InnerTagPattern();

    [GeneratedRegex("""<div\b[^>]*\bclass="(?:[^"]*\s)?ht-bandlist__row(?:\s[^"]*)?"[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex BandRowPattern();

    [GeneratedRegex("""<(?<close>/)?(?<name>[a-z][a-z0-9]*)\b[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex TagBoundaryPattern();

    [GeneratedRegex("""<b\b[^>]*>(?<inner>.*?)</b\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex BoldPattern();

    [GeneratedRegex("""<button\b[^>]*>.*?</button\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ButtonPattern();

    [GeneratedRegex("""<div\b[^>]*\bclass="(?:[^"]*\s)?ht-muted(?:\s[^"]*)?"[^>]*>.*?</div\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex MutedLinePattern();

    [GeneratedRegex("""<tr\b[^>]*>(?<inner>.*?)</tr\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex RowPattern();

    [GeneratedRegex("""<td\b[^>]*>(?<inner>.*?)</td\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex CellPattern();

    [GeneratedRegex("""<(?<tag>[a-z][a-z0-9]*)\b[^>]*>(?<inner>[^<]*)</\k<tag>\s*>""", RegexOptions.IgnoreCase)]
    private static partial Regex LeafElementPattern();

    [GeneratedRegex("""<(?<tag>[a-z][a-z0-9]*)\b[^>]*\bclass="(?:[^"]*\s)?ht-num(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</\k<tag>\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex NumPattern();

    [GeneratedRegex("""<article\b[^>]*\bclass="(?:[^"]*\s)?ht-habit(?:\s[^"]*)?"[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex HabitCardPattern();

    [GeneratedRegex("""<div\b[^>]*\bclass="(?:[^"]*\s)?ht-habit__tags(?:\s[^"]*)?"[^>]*>""", RegexOptions.IgnoreCase)]
    private static partial Regex HabitTagsPattern();

    [GeneratedRegex("""<span\b(?<attributes>[^>]*\bclass="(?:[^"]*\s)?ht-chip(?:\s[^"]*)?"[^>]*)>(?<inner>.*?)</span\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ChipTextPattern();

    [GeneratedRegex("""<p\b[^>]*\bclass="(?=(?:[^"]*\s)?ht-muted(?:\s|"))(?=(?:[^"]*\s)?ht-card__sub(?:\s|"))[^"]*"[^>]*>(?<inner>.*?)</p\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ReasonLinePattern();

    [GeneratedRegex("""<a\b(?<attributes>[^>]*\bclass="(?:[^"]*\s)?ht-select-row(?:\s[^"]*)?"[^>]*)>(?<inner>.*?)</a\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex SelectRowPattern();

    [GeneratedRegex("""<span\b[^>]*\bclass="(?:[^"]*\s)?ht-row__name(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</span\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex RowNamePattern();

    [GeneratedRegex("""<span\b[^>]*\bclass="(?:[^"]*\s)?ht-row__meta(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</span\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex RowMetaPattern();

    [GeneratedRegex("""<a\b(?<attributes>[^>]*\bclass="(?:[^"]*\s)?ht-row-link(?:\s[^"]*)?"[^>]*)>""", RegexOptions.IgnoreCase)]
    private static partial Regex RowLinkPattern();

    [GeneratedRegex("""<div\b[^>]*\bclass="(?:[^"]*\s)?ht-muted(?:\s[^"]*)?"[^>]*>(?<inner>.*?)</div\s*>""", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex MutedTextPattern();
}

/// <summary>A row of the "Feedback" DataTable on <c>/admin/feedback</c> (smoke check 12, slice 11 HP-008).</summary>
/// <param name="Date">The Date cell, such as "4 Dec".</param>
/// <param name="Topic">The Topic cell, such as "Something does not work".</param>
/// <param name="From">The From cell: the sender email.</param>
/// <param name="Message">The Message cell: the whole message, which the page cuts only by CSS.</param>
/// <param name="Status">The Status cell's Tag word, "Open" or "Resolved".</param>
/// <param name="Href">The Topic link's decoded <c>href</c> as written on the page, or null when it has none.</param>
public sealed record FeedbackListRow(string Date, string Topic, string From, string Message, string Status, string? Href);

/// <summary>A row of the "Registered accounts" DataTable on <c>/admin/accounts</c> (smoke check 12, slice 11 HP-008).</summary>
/// <param name="Email">The Account cell: the email.</param>
/// <param name="PublicName">The Public name cell, or "—".</param>
/// <param name="Joined">The Joined cell, such as "Nov 2026", or "—".</param>
/// <param name="Community">The Community cell, such as "Not taking part", or "—".</param>
/// <param name="Status">The Status cell's Tag word, "Active" or "Deactivated", or null when the cell has no Tag.</param>
/// <param name="StatusLine">The line under the Tag, such as "4 Dec 2026 · {reason}", or null when there is none.</param>
public sealed record AccountListRow(string Email, string PublicName, string Joined, string Community, string? Status, string? StatusLine);

/// <summary>A custom-habit card of "My custom habits": its name, its suggestion Tag and its reason line (smoke check 11, slice 10 HP-009).</summary>
/// <param name="Habit">The custom habit's visible name.</param>
/// <param name="Tag">The suggestion Tag's word, such as "Not accepted", or null for a habit never suggested.</param>
/// <param name="Reason">The reason line under the Tags, such as "Too close to Walking.", or null when the card has none.</param>
public sealed record SuggestionTag(string Habit, string? Tag, string? Reason);

/// <summary>A row of the suggestion queue on <c>/admin/suggestions</c> (smoke check 11, slice 10 HP-009).</summary>
/// <param name="Name">The suggested habit's name as sent.</param>
/// <param name="Suggested">The date part of its meta line, such as "suggested 3 Dec", or null when the line has none.</param>
/// <param name="Href">The row link's decoded <c>href</c> as written on the page, or null when it has none.</param>
public sealed record SuggestionQueueRow(string Name, string? Suggested, string? Href);

/// <summary>A row of the Community page's catalog habit performance table (smoke check 10, slice 9 HP-012).</summary>
/// <param name="Band">The band cell's text, such as "90%+", or "Insufficient community data".</param>
/// <param name="Contributors">The contributors cell's text, such as "5 contributors", or "fewer than 5".</param>
public sealed record PerformanceRow(string Band, string Contributors);

/// <summary>A goal item of the Goals page: its visible name and its link (smoke check 6).</summary>
/// <param name="Name">The goal's visible name.</param>
/// <param name="Href">The anchor's decoded <c>href</c> as written on the page, or null when it has none.</param>
public sealed record GoalLink(string Name, string? Href);

/// <summary>A goal item of the Goals page: its visible name and its meta text (smoke check 8, slice 7 HP-011).</summary>
/// <param name="Name">The goal's visible name.</param>
/// <param name="Meta">The meta line's text without its chips, such as "Paused until Sun 22 Nov", or null when the item has none.</param>
public sealed record GoalMeta(string Name, string? Meta);
