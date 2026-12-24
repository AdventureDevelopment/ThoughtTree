using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Export.Formats;

internal sealed partial class MarkdownItemReader
{
    private const int NoList = MarkdownDocument.HeadingLevels - 1;

    private const string Marks = "marks";

    private const string Title = "title";

    private readonly List<ReadableItem> items = [];
    private readonly List<string> textBelowTitle = [];
    private OpenItem open = OpenItem.None;
    private MarkdownFence fence = MarkdownFence.None;
    private int deepestList = NoList;
    private string lead = "";

    public int Count => this.items.Count;

    public (IReadOnlyList<ReadableItem> Items, string Lead) Finished()
    {
        this.EndItem();
        return (this.items, this.lead);
    }

    public void ReadLine(string line)
    {
        if (this.fence.IsOpen())
        {
            this.ReadText(line);
        }
        else if (HeadingLine().Match(line) is { Success: true } heading)
        {
            this.StartItem(heading.Groups[Marks].Length - 1, MarkdownEscapes.TitleFrom(heading.Groups[Title].Value));
        }
        else if (this.open.Depth >= NoList && line == this.open.ListMarkerLine)
        {
            this.deepestList = this.open.Depth + 1;
        }
        else if (this.ListedDepthOf(line) is { } listed)
        {
            this.StartItem(listed, TitleOfListItem(line.TrimStart(' ')));
        }
        else
        {
            this.ReadText(line);
        }
    }

    [GeneratedRegex($"^(?<{Marks}>#{{1,6}})(?: (?<{Title}>.*))?$")]
    private static partial Regex HeadingLine();

    private static string TitleOfListItem(string item) => item == MarkdownDocument.ListItemMark ? "" : item[(MarkdownDocument.ListItemMark.Length + 1)..];

    private static bool IsListItem(ReadOnlySpan<char> text) =>
        text.StartsWith(MarkdownDocument.ListItemMark, StringComparison.Ordinal) && (text.Length == MarkdownDocument.ListItemMark.Length || text[MarkdownDocument.ListItemMark.Length] == ' ');

    private bool WaitsForAListItem() => this.deepestList > Math.Max(NoList, this.open.Depth);

    private int? ListedDepthOf(string line)
    {
        var indent = MarkdownLines.IndentOf(line);
        return MarkdownDocument.DepthAt(indent) is { } listed && listed <= this.deepestList && IsListItem(line.AsSpan(indent)) ? listed : null;
    }

    private void ReadText(string line)
    {
        if (this.WaitsForAListItem())
        {
            return;
        }

        var indent = this.open.TextIndent;
        var text = line.StartsWith(indent, StringComparison.Ordinal) ? line[indent.Length..] : line.TrimStart(' ');
        this.textBelowTitle.Add(this.fence.IsOpen() ? text : MarkdownEscapes.NoteLineFrom(text));
        this.fence = this.fence.After(text);
    }

    private void StartItem(int newDepth, string newTitle)
    {
        this.EndItem();
        this.open = OpenItem.At(Math.Min(newDepth, this.open.Depth + 1), newTitle);
        this.deepestList = Math.Max(NoList, this.open.Depth);
    }

    private void EndItem()
    {
        if (this.open.Depth >= 0)
        {
            var note = string.Join(MarkdownDocument.LineBreak, this.textBelowTitle.Skip(1).SkipLast(1));
            this.items.Add(new ReadableItem(this.open.Depth, this.open.Title, note));
        }
        else
        {
            this.lead = string.Join(MarkdownDocument.LineBreak, this.textBelowTitle).Trim(MarkdownDocument.LineBreak);
        }

        this.textBelowTitle.Clear();
        this.fence = MarkdownFence.None;
    }

    private sealed record OpenItem(int Depth, string Title, string TextIndent)
    {
        public static OpenItem None { get; } = new(-1, "", "");

        public string ListMarkerLine { get; } = TextIndent + MarkdownDocument.ListMarker;

        public static OpenItem At(int depth, string title) => new(depth, title, depth < MarkdownDocument.HeadingLevels ? "" : MarkdownDocument.IndentOf(depth + 1));
    }
}
