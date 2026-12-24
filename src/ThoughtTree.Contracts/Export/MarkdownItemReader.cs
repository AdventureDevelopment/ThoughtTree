using System.Text.RegularExpressions;
using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Contracts.Export;

internal sealed partial class MarkdownItemReader
{
    private const int NoList = MarkdownDocument.HeadingLevels - 1;

    private const string Marks = "marks";

    private const string Title = "title";

    private readonly List<ReadableItem> items = [];
    private readonly List<string> textBelowTitle = [];
    private MarkdownFence fence = MarkdownFence.None;
    private int depth = -1;
    private int deepestList = NoList;
    private string title = "";
    private string lead = "";

    public int Count => this.items.Count;

    private string TextIndent => this.depth < MarkdownDocument.HeadingLevels ? "" : MarkdownDocument.IndentOf(this.depth + 1);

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
        else if (this.depth >= NoList && line == this.TextIndent + MarkdownDocument.ListMarker)
        {
            this.deepestList = this.depth + 1;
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

    private bool WaitsForAListItem() => this.deepestList > Math.Max(NoList, this.depth);

    private int? ListedDepthOf(string line)
    {
        for (var listed = this.deepestList; listed > NoList; listed--)
        {
            var item = MarkdownDocument.IndentOf(listed) + MarkdownDocument.ListItemMark;
            if (line == item || line.StartsWith(item + " ", StringComparison.Ordinal))
            {
                return listed;
            }
        }

        return null;
    }

    private void ReadText(string line)
    {
        if (this.WaitsForAListItem())
        {
            return;
        }

        var text = line.StartsWith(this.TextIndent, StringComparison.Ordinal) ? line[this.TextIndent.Length..] : line.TrimStart(' ');
        this.textBelowTitle.Add(this.fence.IsOpen() ? text : MarkdownEscapes.NoteLineFrom(text));
        this.fence = this.fence.After(text);
    }

    private void StartItem(int newDepth, string newTitle)
    {
        this.EndItem();
        this.depth = Math.Min(newDepth, this.depth + 1);
        this.deepestList = Math.Max(NoList, this.depth);
        this.title = newTitle;
    }

    private void EndItem()
    {
        if (this.depth >= 0)
        {
            var note = string.Join(MarkdownDocument.LineBreak, this.textBelowTitle.Skip(1).SkipLast(1));
            this.items.Add(new ReadableItem(this.depth, this.title, note));
        }
        else
        {
            this.lead = string.Join(MarkdownDocument.LineBreak, this.textBelowTitle).Trim(MarkdownDocument.LineBreak);
        }

        this.textBelowTitle.Clear();
        this.fence = MarkdownFence.None;
    }
}
