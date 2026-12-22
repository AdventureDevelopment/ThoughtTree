using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Client.App.Formatting;

internal sealed class BlockReader
{
    private const int MostNestedLevels = 100;

    private const string FirstNumber = "1";

    private readonly IReadOnlyList<string> lines;
    private readonly int level;
    private readonly List<NoteBlock> blocks = [];
    private int index;

    private BlockReader(IReadOnlyList<string> lines, int level)
    {
        this.lines = lines;
        this.level = level;
    }

    public static IReadOnlyList<NoteBlock> Read(IReadOnlyList<string> lines) => ReadLevel(lines, 0);

    private static List<NoteBlock> ReadLevel(IReadOnlyList<string> lines, int level)
    {
        var reader = new BlockReader(lines, level);
        reader.ReadAll();
        return reader.blocks;
    }

    private static bool StartsBlock(string line) =>
        MarkdownLines.Heading().IsMatch(line) || MarkdownLines.Divider().IsMatch(line) || MarkdownLines.Quote().IsMatch(line) || StartsListInParagraph(line);

    private static bool StartsListInParagraph(string line) =>
        MarkdownLines.ListItem().Match(line) is { Success: true } item
        && item.Length < line.Length
        && (!item.Groups[MarkdownLines.Number].Success || item.Groups[MarkdownLines.Number].Value == FirstNumber);

    private static TableRow Row(string line) => new(MarkdownLines.Cells(line).Select(InlineReader.ReadNote).ToList());

    private string Line => this.lines[this.index];

    private void ReadAll()
    {
        while (this.index < this.lines.Count)
        {
            if (MarkdownLines.IsBlank(this.Line))
            {
                this.index++;
            }
            else if (MarkdownLines.Divider().IsMatch(this.Line))
            {
                this.blocks.Add(new NoteBlock.Divider());
                this.index++;
            }
            else if (MarkdownLines.Heading().Match(this.Line) is { Success: true } heading)
            {
                var level = new HeadingLevel(heading.Groups[MarkdownLines.Marker].Length);
                this.blocks.Add(new NoteBlock.Heading(level, InlineReader.ReadNote(heading.Groups[MarkdownLines.Content].Value)));
                this.index++;
            }
            else if (this.MayNest() && MarkdownLines.Quote().IsMatch(this.Line))
            {
                this.ReadQuote();
            }
            else if (this.MayNest() && MarkdownLines.ListItem().IsMatch(this.Line))
            {
                this.ReadList();
            }
            else if (this.index + 1 < this.lines.Count && this.Line.Contains('|', StringComparison.Ordinal) && this.IsTableStart())
            {
                this.ReadTable();
            }
            else
            {
                this.ReadParagraph();
            }
        }
    }

    private bool MayNest() => this.level < MostNestedLevels;

    private List<NoteBlock> ReadInside(IReadOnlyList<string> nested) => ReadLevel(nested, this.level + 1);

    private bool IsTableStart() =>
        MarkdownLines.TableDelimiter().IsMatch(this.lines[this.index + 1])
        && MarkdownLines.Cells(this.lines[this.index + 1]).Count == MarkdownLines.Cells(this.Line).Count;

    private void ReadParagraph()
    {
        var paragraph = new List<string> { this.Line.Trim() };
        this.index++;
        while (this.index < this.lines.Count && !MarkdownLines.IsBlank(this.Line) && !StartsBlock(this.Line))
        {
            paragraph.Add(this.Line.Trim());
            this.index++;
        }

        this.blocks.Add(new NoteBlock.Paragraph(InlineReader.ReadNote(string.Join(NoteLines.Break, paragraph))));
    }

    private void ReadQuote()
    {
        var quoted = new List<string>();
        while (this.index < this.lines.Count && MarkdownLines.Quote().Match(this.Line) is { Success: true } marker)
        {
            quoted.Add(this.Line[marker.Length..]);
            this.index++;
        }

        this.blocks.Add(new NoteBlock.Quote(this.ReadInside(quoted)));
    }

    private void ReadList()
    {
        var first = MarkdownLines.ListItem().Match(this.Line);
        var numbered = first.Groups[MarkdownLines.Number].Success;
        var items = new List<ListItem>();
        while (this.index < this.lines.Count && MarkdownLines.ListItem().Match(this.Line) is { Success: true } item && item.Groups[MarkdownLines.Number].Success == numbered)
        {
            items.Add(new ListItem(this.ReadInside(this.ItemLines(item))));
        }

        this.blocks.Add(numbered ? new NoteBlock.NumberedList(items) : new NoteBlock.BulletList(items));
    }

    private List<string> ItemLines(Match item)
    {
        var contentIndent = item.Length;
        var itemLines = new List<string> { this.Line[item.Length..] };
        this.index++;
        while (this.index < this.lines.Count)
        {
            var line = this.Line;
            var indent = MarkdownLines.IndentOf(line);
            if (MarkdownLines.IsBlank(line))
            {
                var next = this.index + 1 < this.lines.Count ? this.lines[this.index + 1] : "";
                if (MarkdownLines.IndentOf(next) < contentIndent || MarkdownLines.IsBlank(next))
                {
                    break;
                }

                itemLines.Add("");
            }
            else if (indent >= contentIndent)
            {
                itemLines.Add(line[contentIndent..]);
            }
            else if (MarkdownLines.ListItem().IsMatch(line) || StartsBlock(line) || MarkdownLines.IsBlank(itemLines[^1]))
            {
                break;
            }
            else
            {
                itemLines.Add(line.TrimStart(' '));
            }

            this.index++;
        }

        return itemLines;
    }

    private void ReadTable()
    {
        var rows = new List<TableRow> { Row(this.Line) };
        var columns = MarkdownLines.Cells(this.Line).Count;
        this.index += 2;
        while (this.index < this.lines.Count && !MarkdownLines.IsBlank(this.Line) && this.Line.Contains('|', StringComparison.Ordinal) && !StartsBlock(this.Line))
        {
            var cells = MarkdownLines.Cells(this.Line).Concat(Enumerable.Repeat("", columns)).Take(columns);
            rows.Add(new TableRow(cells.Select(InlineReader.ReadNote).ToList()));
            this.index++;
        }

        this.blocks.Add(new NoteBlock.Table(rows));
    }
}
