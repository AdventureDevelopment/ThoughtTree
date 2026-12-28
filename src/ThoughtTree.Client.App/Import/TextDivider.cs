using System.Globalization;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class TextDivider
{
    private const char Space = ' ';

    private readonly int deepest;
    private readonly List<ReadableItem> items = [];
    private readonly List<DividedText> divided = [];

    private TextDivider(int deepest)
    {
        this.deepest = deepest;
    }

    public static (IReadOnlyList<ReadableItem> Items, IReadOnlyList<DividedText> Divided) Divide(IEnumerable<ReadableItem> items, int deepest)
    {
        var divider = new TextDivider(deepest);
        foreach (var item in items)
        {
            divider.Add(item);
        }

        return (divider.items, divider.divided);
    }

    internal static string Numbered(string title, int number)
    {
        var addition = $" ({number.ToString(CultureInfo.InvariantCulture)})";
        var room = new TextLength(Title.Longest.Characters - addition.Length);
        if (!TextLength.Of(title).Exceeds(room))
        {
            return title + addition;
        }

        return title[..AtASpace(title, LastWholeCharacter(title, room)).Cut] + addition;
    }

    private static List<string> Parts(string text, TextLength longest, Func<string, int, (int Cut, int Next)> cutBefore)
    {
        var parts = new List<string>();
        var start = 0;
        while (NextLonger(text, start, longest) is { } next)
        {
            var (cut, goesOn) = cutBefore(next, LastWholeCharacter(next, longest));
            parts.Add(next[..cut]);
            start += goesOn;
        }

        parts.Add(text[start..]);
        return parts;
    }

    private static string? NextLonger(string text, int start, TextLength longest)
    {
        const int unitsPerCharacter = 2;
        var units = Math.Min(text.Length - start, (longest.Characters + 1) * unitsPerCharacter);
        if (units <= longest.Characters)
        {
            return null;
        }

        var next = text.Substring(start, units);
        return TextLength.Of(next).Exceeds(longest) ? next : null;
    }

    private static (int Cut, int Next) AtASpace(string title, int end)
    {
        var space = title.LastIndexOf(Space, end - 1);
        return space > 0 ? (space, space + 1) : (end, end);
    }

    private static int LastWholeCharacter(string text, TextLength longest)
    {
        const int window = 200;
        var limit = 0;
        foreach (var rune in text.EnumerateRunes().Take(longest.Characters))
        {
            limit += rune.Utf16SequenceLength;
        }

        var start = Math.Max(0, limit - window);
        var starts = StringInfo.ParseCombiningCharacters(text[start..Math.Min(text.Length, limit + window)]);
        var whole = starts.LastOrDefault(index => start + index <= limit);
        return whole > 0 ? start + whole : limit;
    }

    private void Add(ReadableItem item)
    {
        var titles = Parts(item.Title, Title.Longest, AtASpace);
        var notes = Parts(item.Note, Note.Longest, NoteCut.Before);
        var below = Math.Min(item.Depth + 1, this.deepest);
        this.items.Add(new ReadableItem(item.Depth, titles[0], notes[0]));
        this.items.AddRange(titles.Skip(1).Select(rest => new ReadableItem(below, rest, "")));
        this.items.AddRange(notes.Skip(1).Select((rest, index) => new ReadableItem(below, Numbered(titles[0], index + 2), rest)));
        this.Remember(LongText.Title, titles);
        this.Remember(LongText.Note, notes, titles[0]);
    }

    private void Remember(LongText text, List<string> parts, string? title = null)
    {
        if (parts.Count > 1)
        {
            this.divided.Add(new DividedText(text, ShortTitle.Of(title ?? parts[0]), new ItemCount(parts.Count)));
        }
    }
}
