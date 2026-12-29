using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Markdown;

internal static class MarkdownReader
{
    public static IReadOnlyList<NoteBlock> Blocks(NoteText note) => BlockReader.Read(NoteLines.Of(note.Text).ToList());

    public static int NestingOf(NoteText note) => BlockNesting.Of(Blocks(note));

    public static LinkTarget? FirstLink(NoteText note) => FirstLinkFinder.In(Blocks(note));

    public static IReadOnlyList<InlineText> TitleParts(TitleText title) => InlineReader.ReadTitle(title.Text);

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
}
