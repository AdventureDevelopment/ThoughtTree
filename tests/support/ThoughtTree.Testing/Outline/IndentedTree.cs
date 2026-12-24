using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing.Outline;

public static class IndentedTree
{
    private const string NoteMarker = "> ";

    public static Tutorial Parse(string text) => new(ItemsIn(text));

    public static IEnumerable<OutlineTextLine> LinesOf(string text) => ItemsIn(text).Select(item => new OutlineTextLine(item.Depth, item.Title, false));

    private static List<ReadableItem> ItemsIn(string text)
    {
        var items = new List<ReadableItem>();
        foreach (var line in text.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var depth = OutlineText.DepthOf(line);
            if (line.TrimStart().StartsWith(NoteMarker, StringComparison.Ordinal))
            {
                AddToTheNoteOfTheLast(items, depth, line);
            }
            else
            {
                items.Add(depth <= (items.Count > 0 ? items[^1].Depth + 1 : 0) ? new ReadableItem(depth, line.Trim(), "") : throw NotInPlace(line));
            }
        }

        return items;
    }

    private static void AddToTheNoteOfTheLast(List<ReadableItem> items, int depth, string line)
    {
        if (items.Count == 0 || items[^1].Depth != depth)
        {
            throw NotInPlace(line);
        }

        var noteLine = line.TrimStart()[NoteMarker.Length..];
        items[^1] = items[^1] with { Note = items[^1].Note.Length > 0 ? $"{items[^1].Note}\n{noteLine}" : noteLine };
    }

    private static FormatException NotInPlace(string line) => new($"The line '{line.Trim()}' is not at the level of its item.");
}
