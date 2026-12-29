using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Formatting;

internal static class MarkerInsertion
{
    private const string QuoteMarker = "> ";
    private const string BulletMarker = "- ";
    private const string NumberEnd = ". ";
    private const string LinkAddress = "https://";
    private const string DividerLine = "---\n";
    private const string TableRows = "|  |  |\n| --- | --- |\n|  |  |";
    private const string EmptyLineBefore = "\n\n";
    private const int FirstCellOffset = 2;
    private const string LinkStart = "[";
    private const string AddressOpening = "](";
    private const string LinkEnd = ")";

    public static EditorChange For(MarkerCommand command, string text, TextRange selection) => command switch
    {
        MarkerCommand.Bold => ToggleInline(text, selection, SpanStyle.Strong, "**"),
        MarkerCommand.Italic => ToggleInline(text, selection, SpanStyle.Emphasis, "*"),
        MarkerCommand.Strikethrough => ToggleInline(text, selection, SpanStyle.Strikethrough, "~~"),
        MarkerCommand.Code => ToggleInline(text, selection, SpanStyle.Code, "`"),
        MarkerCommand.Heading => LineEdits.Apply(text, selection, [NoteLine.At(text, selection.From)], ToggleHeading),
        MarkerCommand.Quote => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), ToggleQuote),
        MarkerCommand.BulletList => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), line => ToggleList(line, ListKind.Bulleted, BulletMarker)),
        MarkerCommand.NumberedList => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), (line, number) => ToggleList(line, ListKind.Numbered, $"{number}{NumberEnd}")),
        MarkerCommand.Indent => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), line => ListIndent.Indent(text, line)),
        MarkerCommand.Outdent => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), line => ListIndent.Outdent(text, line)),
        MarkerCommand.WebLink => Link(text, selection),
        MarkerCommand.Divider => InsertBlock(text, selection, DividerLine, DividerLine.Length),
        MarkerCommand.Table => InsertBlock(text, selection, TableRows, FirstCellOffset),
    };

    private static EditorChange ToggleInline(string text, TextRange selection, SpanStyle style, string marker)
    {
        var line = NoteLine.At(text, selection.From);
        if (line.Spans().FirstOrDefault(span => span.Style == style && span.Encloses(selection.From, selection.To)) is { } span)
        {
            var closeStart = span.To - span.CloseLength;
            var unwrapped = text[..span.From] + text[(span.From + span.OpenLength)..closeStart] + text[span.To..];
            int Shift(int position) => position > span.To
                ? position - span.OpenLength - span.CloseLength
                : Math.Max(span.From, Math.Min(position, closeStart) - span.OpenLength);
            return EditorChange.Replacing(text, unwrapped, TextRange.Between(Shift(selection.Anchor.Offset), Shift(selection.Head.Offset)));
        }

        var wrapped = text[..selection.From] + marker + text[selection.From..selection.To] + marker + text[selection.To..];
        return EditorChange.Replacing(text, wrapped, TextRange.Between(selection.From + marker.Length, selection.To + marker.Length));
    }

    private static LineEdit ToggleHeading(NoteLine line) =>
        MarkdownLines.Heading().Match(line.Text) is { Success: true } heading
            ? new LineEdit(line.Start, heading.Groups[MarkdownLines.Content].Success ? heading.Groups[MarkdownLines.Content].Index : heading.Length, "")
            : new LineEdit(line.Start, 0, MarkdownHeading.TypedMarker);

    private static LineEdit ToggleQuote(NoteLine line) =>
        MarkdownLines.Quote().Match(line.Text) is { Success: true } quote
            ? new LineEdit(line.Start, quote.Length, "")
            : new LineEdit(line.Start, 0, QuoteMarker);

    private static LineEdit ToggleList(NoteLine line, ListKind kind, string marker)
    {
        var item = line.ListItem;
        if (!item.Success)
        {
            return new LineEdit(line.Start + line.Indent, 0, marker);
        }

        var markerStart = line.Start + item.Groups[MarkdownLines.Indent].Length;
        var markerLength = item.Length - item.Groups[MarkdownLines.Indent].Length;
        return new LineEdit(markerStart, markerLength, line.ListKind() == kind ? "" : marker);
    }

    private static EditorChange Link(string text, TextRange selection)
    {
        var words = text[selection.From..selection.To];
        var (description, address) = LinkTarget.IsWebAddress(words) ? ("", words) : (words, LinkAddress);
        var linked = text[..selection.From] + LinkStart + description + AddressOpening + address + LinkEnd + text[selection.To..];
        var descriptionStart = selection.From + 1;
        var addressStart = descriptionStart + description.Length + AddressOpening.Length;
        var after = description.Length == 0 ? TextRange.Between(descriptionStart, descriptionStart) : TextRange.Between(addressStart, addressStart + address.Length);
        return EditorChange.Replacing(text, linked, after);
    }

    private static EditorChange InsertBlock(string text, TextRange selection, string block, int cursorInBlock)
    {
        var line = NoteLine.At(text, selection.To);
        var lead = MarkdownLines.IsBlank(line.Text) ? "" : EmptyLineBefore;
        var at = MarkdownLines.IsBlank(line.Text) ? line.Start : line.End;
        var inserted = text[..at] + lead + block + text[at..];
        var cursor = at + lead.Length + cursorInBlock;
        return EditorChange.Replacing(text, inserted, TextRange.Between(cursor, cursor));
    }
}
