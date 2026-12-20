using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Specs.Support;

public static partial class NoteMarkup
{
    private const string LineBreak = "<br>";

    public static string Of(IReadOnlyList<NoteBlock> blocks) => string.Concat(blocks.Select(block => block.Accept(BlockMarkup.Instance)));

    public static string OfLine(IReadOnlyList<InlineText> parts) => Line(parts);

    public static string TextOf(IReadOnlyList<NoteBlock> blocks) => WebUtility.HtmlDecode(Tags().Replace(Of(blocks).Replace(LineBreak, "\n", StringComparison.Ordinal), ""));

    private static string Line(IReadOnlyList<InlineText> parts) => string.Concat(parts.Select(part => part.Accept(InlineMarkup.Instance)));

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tags();

    private sealed class BlockMarkup : IBlockVisitor<string>
    {
        public static BlockMarkup Instance { get; } = new();

        public string Visit(NoteBlock.Paragraph paragraph) => $"<p>{Line(paragraph.Line)}</p>";

        public string Visit(NoteBlock.Heading heading)
        {
            var level = heading.Level.Value.ToString(CultureInfo.InvariantCulture);
            return $"<h{level}>{Line(heading.Line)}</h{level}>";
        }

        public string Visit(NoteBlock.BulletList list) => $"<ul>{Items(list.Items)}</ul>";

        public string Visit(NoteBlock.NumberedList list) => $"<ol>{Items(list.Items)}</ol>";

        public string Visit(NoteBlock.Quote quote) => $"<blockquote>{Of(quote.Blocks)}</blockquote>";

        public string Visit(NoteBlock.Table table) =>
            $"<table>{string.Concat(table.Rows.Select((row, index) => Row(row, index == 0 ? "th" : "td")))}</table>";

        public string Visit(NoteBlock.Divider divider) => "<hr>";

        private static string Items(IReadOnlyList<ListItem> items) => string.Concat(items.Select(item => $"<li>{Of(item.Blocks)}</li>"));

        private static string Row(TableRow row, string cell) =>
            $"<tr>{string.Concat(row.Cells.Select(content => $"<{cell}>{Line(content)}</{cell}>"))}</tr>";
    }

    private sealed class InlineMarkup : IInlineVisitor<string>
    {
        private const string FocusScheme = "focus:";

        public static InlineMarkup Instance { get; } = new();

        public string Visit(InlineText.Plain plain) => WebUtility.HtmlEncode(plain.Text);

        public string Visit(InlineText.Code code) => $"<code>{WebUtility.HtmlEncode(code.Text)}</code>";

        public string Visit(InlineText.Strong strong) => $"<strong>{Line(strong.Parts)}</strong>";

        public string Visit(InlineText.Emphasis emphasis) => $"<em>{Line(emphasis.Parts)}</em>";

        public string Visit(InlineText.Strikethrough strikethrough) => $"<s>{Line(strikethrough.Parts)}</s>";

        public string Visit(InlineText.Link link)
        {
            var href = WebUtility.HtmlEncode(link.Target.Href(key => FocusScheme + key.Value));
            var newTab = link.Target.Opening is LinkOpening.NewTab ? " new-tab" : "";
            return $"<a href=\"{href}\"{newTab}>{Line(link.Parts)}</a>";
        }

        public string Visit(InlineText.Picture picture) =>
            $"<picture-placeholder address=\"{WebUtility.HtmlEncode(picture.Address)}\">{Line(picture.Description)}</picture-placeholder>";

        public string Visit(InlineText.LineBreak lineBreak) => LineBreak;
    }
}
