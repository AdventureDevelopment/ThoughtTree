using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class NoteCut
{
    private const char Space = ' ';

    private const char CellBorder = '|';

    public static (int Cut, int Next) Before(string note, int end)
    {
        var breaks = BreaksBefore(note, end);
        if (breaks.Paragraph > 0)
        {
            return (breaks.Paragraph, SkippingLineBreaks(note, breaks.Paragraph));
        }

        if ((breaks.OutsideABlock > 0 ? breaks.OutsideABlock : breaks.Line) is > 0 and var line)
        {
            return (line, line + 1);
        }

        var space = note.LastIndexOf(Space, end - 1);
        return space > 0 ? (space, space + 1) : (end, end);
    }

    private static (int Paragraph, int OutsideABlock, int Line) BreaksBefore(string note, int end)
    {
        var (paragraph, outsideABlock, lastLine) = (0, 0, 0);
        var fence = MarkdownFence.None;
        var isTable = false;
        var start = 0;
        while (note.IndexOf(NoteLines.Break, start) is >= 0 and var lineEnd && lineEnd <= end)
        {
            var line = note[start..lineEnd];
            fence = fence.After(line);
            isTable = !fence.IsOpen() && line.Contains(CellBorder, StringComparison.Ordinal) && (isTable || MarkdownLines.TableDelimiter().IsMatch(LineAt(note, lineEnd + 1)));
            var goesOn = isTable && LineAt(note, lineEnd + 1).Contains(CellBorder, StringComparison.Ordinal);
            lastLine = lineEnd;
            if (!fence.IsOpen() && !goesOn)
            {
                outsideABlock = lineEnd;
                paragraph = MarkdownLines.IsBlank(LineAt(note, lineEnd + 1)) && !MarkdownLines.IsBlank(line) ? lineEnd : paragraph;
            }

            start = lineEnd + 1;
        }

        return (paragraph, outsideABlock, lastLine);
    }

    private static string LineAt(string note, int start)
    {
        var end = note.IndexOf(NoteLines.Break, start);
        return end < 0 ? note[start..] : note[start..end];
    }

    private static int SkippingLineBreaks(string note, int from)
    {
        while (from < note.Length && note[from] == NoteLines.Break)
        {
            from++;
        }

        return from;
    }
}
