using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Client.App.Formatting;

internal static class MarkdownReader
{
    public static IReadOnlyList<NoteBlock> Blocks(NoteText note) => BlockReader.Read(NoteLines.Of(note.Text).ToList());

    public static int NestingOf(NoteText note) => BlockNesting.Of(Blocks(note));

    public static LinkTarget? FirstLink(NoteText note) => FirstLinkFinder.In(Blocks(note));

    public static IReadOnlyList<InlineText> TitleParts(TitleText title) => InlineReader.ReadTitle(title.Text);

    public static TitleText WithoutMarkers(TitleText title) => new(InlinePlainText.Of(TitleParts(title)));

    public static IReadOnlyList<NoteBlock> RowLine(NoteText note)
    {
        var linesWithText = NoteLine.Of(note.Text).Where(line => !line.HoldsOnlyMarkers()).ToList();
        if (linesWithText.Count == 0)
        {
            return [];
        }

        var firstLine = InlineReader.ReadNote(linesWithText[0].Content());
        IReadOnlyList<InlineText> shown = linesWithText.Count > 1 ? [.. firstLine, new InlineText.Plain(NoteLines.MoreFollows)] : firstLine;
        return [new NoteBlock.Paragraph(shown)];
    }

    public static IReadOnlySet<FormattingCommand> FormatsAt(string text, TextRange selection)
    {
        var line = NoteLine.At(text, selection.From);
        var active = new HashSet<FormattingCommand>();
        foreach (var span in line.Spans().Where(span => span.Encloses(selection.From, selection.To)))
        {
            active.Add(CommandFor(span.Style));
        }

        if (line.QuoteMark.Success)
        {
            active.Add(FormattingCommand.Quote);
        }

        if (line.HeadingMark.Success)
        {
            active.Add(FormattingCommand.Heading);
        }

        if (line.ListMark is { Success: true } item)
        {
            active.Add(item.Groups[MarkdownLines.Number].Success ? FormattingCommand.NumberedList : FormattingCommand.BulletList);
        }

        return active;
    }

    private static FormattingCommand CommandFor(SpanStyle style) => style switch
    {
        SpanStyle.Strong => FormattingCommand.Bold,
        SpanStyle.Emphasis => FormattingCommand.Italic,
        SpanStyle.Strikethrough => FormattingCommand.Strikethrough,
        SpanStyle.Code => FormattingCommand.Code,
        SpanStyle.Link => FormattingCommand.WebLink,
    };
}
