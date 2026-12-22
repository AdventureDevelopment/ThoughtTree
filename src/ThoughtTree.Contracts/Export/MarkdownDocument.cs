using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Contracts.Export;

public static class MarkdownDocument
{
    internal const char LineBreak = '\n';

    internal const string ListMarker = "<!-- thoughts -->";

    internal const string ListItemMark = "-";

    internal const char HeadingMark = '#';

    internal const int HeadingLevels = 6;

    private const int SpacesPerLevel = 2;

    private const string BlockSeparator = "\n\n";

    public static string Write(IReadOnlyList<ReadableItem> items)
    {
        var blocks = new List<string> { MarkdownProperties.Written };
        var depthAbove = -1;
        foreach (var item in items)
        {
            blocks.AddRange(BlocksOf(item, depthAbove));
            depthAbove = item.Depth;
        }

        return string.Join(BlockSeparator, blocks) + LineBreak;
    }

    public static ReadDocument Read(string text)
    {
        var lines = text.TrimStart('\uFEFF').ReplaceLineEndings(LineBreak.ToString()).Split(LineBreak);
        var properties = MarkdownProperties.In(lines);
        return DocumentVersion.Read(properties.Version, () => new ReadDocument.Own(MarkdownItemReader.Read(lines[properties.LineCount..])));
    }

    internal static string IndentOf(int depth) => new(' ', SpacesPerLevel * (depth - HeadingLevels));

    private static IEnumerable<string> BlocksOf(ReadableItem item, int depthAbove)
    {
        var isListed = item.Depth >= HeadingLevels;
        var indent = isListed ? IndentOf(item.Depth) : "";
        if (isListed && item.Depth > depthAbove)
        {
            yield return indent + ListMarker;
        }

        yield return indent + (isListed ? TitleLine(ListItemMark, item.Title) : TitleLine(new string(HeadingMark, item.Depth + 1), MarkdownEscapes.OfTitle(item.Title)));
        if (item.Note.Length > 0)
        {
            yield return Indented(MarkdownEscapes.OfNote(item.Note.Split(LineBreak)), isListed ? IndentOf(item.Depth + 1) : "");
        }
    }

    private static string TitleLine(string mark, string title) => title.Length > 0 ? $"{mark} {title}" : mark;

    private static string Indented(IEnumerable<string> lines, string indent) =>
        string.Join(LineBreak, lines.Select(line => line.Length > 0 ? indent + line : line));
}
