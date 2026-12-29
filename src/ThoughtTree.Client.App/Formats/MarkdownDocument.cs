using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Formats;

internal static class MarkdownDocument
{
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

        return string.Join(BlockSeparator, blocks) + MarkdownLines.Break;
    }

    public static ReadDocument Read(string text) => Reading(text).ReadToTheEnd();

    internal static DocumentReading Reading(string text)
    {
        var lines = text.ReplaceLineEndings(MarkdownLines.Break.ToString()).Split(MarkdownLines.Break);
        var properties = MarkdownProperties.In(lines);
        var content = new ArraySegment<string>(lines)[properties.LineCount..];
        if (properties.Version is not { } version)
        {
            return new LineReading(content, new MarkdownTextReader(content, properties.Others));
        }

        return DocumentVersion.IsNewer(version)
            ? DocumentReading.Finished(new ReadDocument.NewerVersion())
            : new LineReading(content, new MarkdownItemReader(properties.Others));
    }

    internal static string IndentOf(int depth) => new(' ', SpacesPerLevel * (depth - HeadingLevels));

    internal static int? DepthAt(int indent) => indent % SpacesPerLevel == 0 ? HeadingLevels + (indent / SpacesPerLevel) : null;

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
            yield return Indented(MarkdownEscapes.OfNote(item.Note.Split(MarkdownLines.Break)), isListed ? IndentOf(item.Depth + 1) : "");
        }
    }

    private static string TitleLine(string mark, string title) => title.Length > 0 ? $"{mark} {title}" : mark;

    private static string Indented(IEnumerable<string> lines, string indent) =>
        string.Join(MarkdownLines.Break, lines.Select(line => line.Length > 0 ? indent + line : line));
}
