using System.Net;
using System.Text;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Specs.Support;

public static class NoteMarkup
{
    private const string FocusScheme = "focus:";

    public static string Of(IReadOnlyList<NoteBlock> blocks)
    {
        var markup = new StringBuilder();
        foreach (var block in blocks)
        {
            Block(markup, block);
        }

        return markup.ToString();
    }

    private static void Block(StringBuilder markup, NoteBlock block)
    {
        switch (block.Element)
        {
            case BlockElement.Paragraph:
                markup.Append("<p>").Append(Line(block.Line)).Append("</p>");
                break;
            case BlockElement.Heading:
                markup.Append("<h").Append(Level(block)).Append('>').Append(Line(block.Line)).Append("</h").Append(Level(block)).Append('>');
                break;
            case BlockElement.BulletList:
                markup.Append("<ul>").Append(Of(block.Blocks)).Append("</ul>");
                break;
            case BlockElement.NumberedList:
                markup.Append("<ol>").Append(Of(block.Blocks)).Append("</ol>");
                break;
            case BlockElement.ListItem:
                markup.Append("<li>").Append(Of(block.Blocks)).Append("</li>");
                break;
            case BlockElement.Quote:
                markup.Append("<blockquote>").Append(Of(block.Blocks)).Append("</blockquote>");
                break;
            case BlockElement.Table:
                markup.Append("<table>");
                foreach (var (row, index) in block.Rows.Select((row, index) => (row, index)))
                {
                    var cell = index == 0 ? "th" : "td";
                    markup.Append("<tr>").Append(string.Concat(row.Cells.Select(content => $"<{cell}>{Line(content)}</{cell}>"))).Append("</tr>");
                }

                markup.Append("</table>");
                break;
            case BlockElement.Divider:
                markup.Append("<hr>");
                break;
        }
    }

    private static string Level(NoteBlock heading) => heading.Level.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string Line(IReadOnlyList<InlineText> parts) => string.Concat(parts.Select(Inline));

    private static string Inline(InlineText inline) => inline.Element switch
    {
        InlineElement.Text => WebUtility.HtmlEncode(inline.Text),
        InlineElement.Strong => $"<strong>{Line(inline.Parts)}</strong>",
        InlineElement.Emphasis => $"<em>{Line(inline.Parts)}</em>",
        InlineElement.Strikethrough => $"<s>{Line(inline.Parts)}</s>",
        InlineElement.Code => $"<code>{WebUtility.HtmlEncode(inline.Text)}</code>",
        InlineElement.Link => Link(inline),
        InlineElement.Picture => $"<picture-placeholder address=\"{WebUtility.HtmlEncode(inline.Text)}\">{Line(inline.Parts)}</picture-placeholder>",
        InlineElement.LineBreak => "<br>",
        _ => throw new ArgumentOutOfRangeException(nameof(inline)),
    };

    private static string Link(InlineText link)
    {
        var target = link.Target!;
        var href = WebUtility.HtmlEncode(target.Href(key => FocusScheme + key.Value));
        var newTab = target.Opening switch
        {
            LinkOpening.NewTab => " new-tab",
            LinkOpening.SameTab => "",
            _ => throw new ArgumentOutOfRangeException(nameof(link)),
        };
        return $"<a href=\"{href}\"{newTab}>{Line(link.Parts)}</a>";
    }
}
