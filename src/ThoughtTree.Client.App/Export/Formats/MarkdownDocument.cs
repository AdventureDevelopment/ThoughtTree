using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Export.Formats;

internal static class MarkdownDocument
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

    public static ReadDocument Read(string text) => ReadableDocument.Result(Reading(text));

    internal static IEnumerable<ReadDocument?> Reading(string text)
    {
        var lines = text.TrimStart('\uFEFF').ReplaceLineEndings(LineBreak.ToString()).Split(LineBreak);
        var properties = MarkdownProperties.In(lines);
        var content = new ArraySegment<string>(lines)[properties.LineCount..];
        return DocumentVersion.Reading(properties.Version, () => ReadingItems(content, properties), () => ReadingText(content, properties));
    }

    internal static string IndentOf(int depth) => new(' ', SpacesPerLevel * (depth - HeadingLevels));

    internal static int? DepthAt(int indent) => indent % SpacesPerLevel == 0 ? HeadingLevels + (indent / SpacesPerLevel) : null;

    private static IEnumerable<ReadDocument?> ReadingItems(ArraySegment<string> lines, MarkdownProperties properties)
    {
        var reader = new MarkdownItemReader();
        foreach (var step in lines.Chunk(ReadableDocument.PartsPerStep))
        {
            Array.ForEach(step, reader.ReadLine);
            if (reader.Count > DocumentBounds.MostItems)
            {
                yield return new ReadDocument.BeyondDevice(DocumentBound.Items);
                yield break;
            }

            yield return null;
        }

        var (items, lead) = reader.Finished();
        yield return items.Count == 0 && lead.Length == 0 ? new ReadDocument.Empty() : new ReadDocument.Outline(items, lead, properties.Others);
    }

    private static IEnumerable<ReadDocument?> ReadingText(ArraySegment<string> lines, MarkdownProperties properties)
    {
        var reader = new HeadingSectionReader();
        foreach (var step in lines.Chunk(ReadableDocument.PartsPerStep))
        {
            Array.ForEach(step, reader.Read);
            if (reader.Count > DocumentBounds.MostItems)
            {
                yield return new ReadDocument.BeyondDevice(DocumentBound.Items);
                yield break;
            }

            yield return null;
        }

        var content = string.Join(LineBreak, lines.AsSpan());
        yield return string.IsNullOrWhiteSpace(content) ? new ReadDocument.Empty() : new ReadDocument.Text(content, reader.Finished(), properties.Others);
    }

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
