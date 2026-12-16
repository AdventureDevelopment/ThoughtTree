using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.App.Formatting;

internal static class MarkerInsertion
{
    private const string HeadingMarker = "## ";
    private const string QuoteMarker = "> ";
    private const string BulletMarker = "- ";
    private const string NumberEnd = ". ";
    private const string LinkAddress = "https://";
    private const string DividerLine = "---\n";
    private const string TableRows = "|  |  |\n| --- | --- |\n|  |  |";
    private const string EmptyLineBefore = "\n\n";

    public static EditorChange For(FormattingCommand command, string text, TextRange selection) => command switch
    {
        FormattingCommand.Bold => ToggleInline(text, selection, InlineElement.Strong, "**"),
        FormattingCommand.Italic => ToggleInline(text, selection, InlineElement.Emphasis, "*"),
        FormattingCommand.Strikethrough => ToggleInline(text, selection, InlineElement.Strikethrough, "~~"),
        FormattingCommand.Code => ToggleInline(text, selection, InlineElement.Code, "`"),
        FormattingCommand.Heading => LineEdits.Apply(text, selection, [NoteLine.At(text, selection.From)], ToggleHeading),
        FormattingCommand.Quote => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), ToggleQuote),
        FormattingCommand.BulletList => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), (line, _) => ToggleList(line, BulletMarker)),
        FormattingCommand.NumberedList => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), (line, number) => ToggleList(line, $"{number}{NumberEnd}")),
        FormattingCommand.Indent => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), (line, _) => ListIndent.Indent(text, line)),
        FormattingCommand.Outdent => LineEdits.Apply(text, selection, NoteLine.Touched(text, selection), (line, _) => ListIndent.Outdent(text, line)),
        FormattingCommand.WebLink => Link(text, selection),
        FormattingCommand.Divider => InsertBlock(text, selection, DividerLine, DividerLine.Length),
        FormattingCommand.Table => InsertBlock(text, selection, TableRows, 2),
        FormattingCommand.Undo or FormattingCommand.Redo => throw new ArgumentOutOfRangeException(nameof(command), command, "undo and redo of typing belong to the editor"),
    };

    private static EditorChange ToggleInline(string text, TextRange selection, InlineElement style, string marker)
    {
        var line = NoteLine.At(text, selection.From);
        if (line.Spans().FirstOrDefault(span => span.Style == style && span.Encloses(selection.From, selection.To)) is { } span)
        {
            var closeStart = span.To - span.CloseLength;
            var unwrapped = text[..span.From] + text[(span.From + span.OpenLength)..closeStart] + text[span.To..];
            int Shift(int position) => position > span.To
                ? position - span.OpenLength - span.CloseLength
                : Math.Max(span.From, Math.Min(position, closeStart) - span.OpenLength);
            return EditorChange.Of(text, TextChange.Between(text, unwrapped), TextRange.Between(Shift(selection.Anchor.Offset), Shift(selection.Head.Offset)));
        }

        var wrapped = text[..selection.From] + marker + text[selection.From..selection.To] + marker + text[selection.To..];
        return EditorChange.Of(text, TextChange.Between(text, wrapped), TextRange.Between(selection.From + marker.Length, selection.To + marker.Length));
    }

    private static LineEdit ToggleHeading(NoteLine line, int number) =>
        MarkdownLines.Heading().Match(line.Text) is { Success: true } heading
            ? new LineEdit(line.Start, heading.Groups[MarkdownLines.Content].Success ? heading.Groups[MarkdownLines.Content].Index : heading.Length, "")
            : new LineEdit(line.Start, 0, HeadingMarker);

    private static LineEdit ToggleQuote(NoteLine line, int number) =>
        MarkdownLines.Quote().Match(line.Text) is { Success: true } quote
            ? new LineEdit(line.Start, quote.Length, "")
            : new LineEdit(line.Start, 0, QuoteMarker);

    private static LineEdit ToggleList(NoteLine line, string marker)
    {
        var item = line.ListItem;
        if (!item.Success)
        {
            return new LineEdit(line.Start + line.Indent, 0, marker);
        }

        var markerStart = line.Start + item.Groups[MarkdownLines.Indent].Length;
        var markerLength = item.Length - item.Groups[MarkdownLines.Indent].Length;
        var sameKind = line.IsNumbered() == char.IsDigit(marker[0]);
        return new LineEdit(markerStart, markerLength, sameKind ? "" : marker);
    }

    private static EditorChange Link(string text, TextRange selection)
    {
        var words = text[selection.From..selection.To];
        var (description, address) = LinkTarget.IsWebAddress(words) ? ("", words) : (words, LinkAddress);
        var linked = text[..selection.From] + "[" + description + "](" + address + ")" + text[selection.To..];
        var descriptionStart = selection.From + 1;
        var addressStart = descriptionStart + description.Length + 2;
        var after = description.Length == 0 ? TextRange.Between(descriptionStart, descriptionStart) : TextRange.Between(addressStart, addressStart + address.Length);
        return EditorChange.Of(text, TextChange.Between(text, linked), after);
    }

    private static EditorChange InsertBlock(string text, TextRange selection, string block, int cursorInBlock)
    {
        var line = NoteLine.At(text, selection.To);
        var lead = MarkdownLines.IsBlank(line.Text) ? "" : EmptyLineBefore;
        var at = MarkdownLines.IsBlank(line.Text) ? line.Start : line.End;
        var inserted = text[..at] + lead + block + text[at..];
        var cursor = at + lead.Length + cursorInBlock;
        return EditorChange.Of(text, TextChange.Between(text, inserted), TextRange.Between(cursor, cursor));
    }
}
