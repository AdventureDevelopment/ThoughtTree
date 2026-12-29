using System.Text;
using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed partial class DeepList
{
    private const string Bullet = "-";

    private const string Escape = "\\";

    private const int IndentPerLevel = 2;

    private readonly ReadableItem holder;
    private readonly IImportTexts texts;
    private readonly List<ReadableItem> parts = [];
    private readonly Stack<string> openTitles = [];
    private readonly StringBuilder note = new();
    private int characters;
    private OpenList? open;

    private DeepList(ReadableItem holder, IImportTexts texts)
    {
        this.holder = holder;
        this.texts = texts;
        this.openTitles.Push(holder.Title);
        this.Write(MarkdownFence.Closing(holder.Note.Split(NoteLines.Break)));
    }

    public static (IReadOnlyList<ReadableItem> Items, IReadOnlyList<ListedBranch> Listed) Below(int deepest, IReadOnlyList<ReadableItem> items, IImportTexts texts)
    {
        var kept = new List<ReadableItem>();
        var listed = new List<ListedBranch>();
        for (var index = 0; index < items.Count; index++)
        {
            var deeper = items.Skip(index + 1).TakeWhile(item => item.Depth > deepest).ToList();
            if (deeper.Count == 0)
            {
                kept.Add(items[index]);
                continue;
            }

            kept.AddRange(new DeepList(items[index], texts).PartsWith(deeper));
            listed.Add(new ListedBranch(ShortTitle.Of(items[index].Title), new ItemCount(deeper.Count)));
            index += deeper.Count;
        }

        return (kept, listed);
    }

    [GeneratedRegex(@"^(?:[-+*>#|_~`<]|\d{1,9}(?=[.)]))")]
    private static partial Regex StartOfStructure();

    private static string AsListed(string title)
    {
        var text = title.Trim();
        var start = StartOfStructure().Match(text);
        return !start.Success ? text : char.IsAsciiDigit(text[0]) ? text.Insert(start.Length, Escape) : Escape + text;
    }

    private static IEnumerable<string> WithSingleBlankLines(IEnumerable<string> lines)
    {
        var isAfterBlank = true;
        foreach (var line in lines)
        {
            var isBlank = MarkdownLines.IsBlank(line);
            if (!isBlank || !isAfterBlank)
            {
                yield return isBlank ? "" : line;
            }

            isAfterBlank = isBlank;
        }
    }

    private List<ReadableItem> PartsWith(IReadOnlyList<ReadableItem> deeper)
    {
        foreach (var item in deeper)
        {
            this.Add(item);
        }

        this.EndPart();
        return this.parts;
    }

    private void Add(ReadableItem item)
    {
        var levelBelowHolder = item.Depth - this.holder.Depth;
        while (this.openTitles.Count > levelBelowHolder)
        {
            this.openTitles.Pop();
        }

        var noteLines = WithSingleBlankLines(MarkdownFence.Closing(item.Note.TrimEnd(NoteLines.Break).Split(NoteLines.Break))).ToList();
        var nested = MarkdownReader.NestingOf(new NoteText(item.Note));
        if (this.open is { } tried && !this.Fits(item, Math.Max(0, item.Depth - tried.Depth), noteLines, nested))
        {
            this.EndPart();
        }

        var list = this.open is { } current && item.Depth >= current.Depth ? current : this.StartList(item);
        this.WriteItem(item, item.Depth - list.Depth, noteLines);
        this.openTitles.Push(item.Title);
    }

    private bool Fits(ReadableItem item, int level, List<string> noteLines, int nested)
    {
        var indent = IndentPerLevel * (level + 1);
        var length = TextLength.Of(item.Title).Characters + indent + noteLines.Sum(line => TextLength.Of(line).Characters + indent + 1) + this.texts.GoesOnInside(ShortTitle.Of(this.openTitles.Peek())).Text.Length;
        return level + 1 + nested <= BlockReader.MostNestedLevels && this.characters + length <= Note.Longest.Characters;
    }

    private OpenList StartList(ReadableItem item)
    {
        var isFirst = this.parts.Count == 0 && this.open is null;
        this.Write("", (isFirst ? this.texts.NestedDeeper : this.texts.GoesOnInside(ShortTitle.Of(this.openTitles.Peek()))).Text, "");
        this.open = new OpenList(item.Depth);
        return this.open;
    }

    private void WriteItem(ReadableItem item, int level, List<string> noteLines)
    {
        var title = AsListed(item.Title);
        var indent = new string(' ', IndentPerLevel * level);
        if (title.Length == 0)
        {
            this.Write("", indent + Bullet);
        }
        else
        {
            this.Write($"{indent}{Bullet} {title}");
        }

        if (noteLines.Any(line => line.Length > 0))
        {
            var noteIndent = new string(' ', IndentPerLevel * (level + 1));
            this.Write([.. noteLines.Select(line => line.Length > 0 ? noteIndent + line : line).Prepend("")]);
        }
    }

    private void Write(params IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            this.note.Append(line).Append(NoteLines.Break);
            this.characters += TextLength.Of(line).Characters + 1;
        }
    }

    private void EndPart()
    {
        var title = this.parts.Count == 0 ? this.holder.Title : TextDivider.Numbered(this.holder.Title, this.parts.Count + 1);
        this.parts.Add(new ReadableItem(this.holder.Depth, title, this.note.ToString().Trim(NoteLines.Break)));
        this.note.Clear();
        this.characters = 0;
        this.open = null;
    }

    private sealed record OpenList(int Depth);
}
