namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialTree(IReadOnlyList<TutorialItem> TopLevelItems)
{
    private const string LevelIndent = "  ";

    private const string NoteMarker = "> ";

    public static TutorialTree Parse(string outline)
    {
        var lines = outline.ReplaceLineEndings(NoteLines.Break.ToString()).Split(NoteLines.Break, StringSplitOptions.RemoveEmptyEntries);
        var index = 0;
        var topLevelItems = ItemsAt(0, lines, ref index);
        return index == lines.Length ? new TutorialTree(topLevelItems) : throw NotInPlace(lines[index]);
    }

    private static List<TutorialItem> ItemsAt(int level, string[] lines, ref int index)
    {
        var items = new List<TutorialItem>();
        while (index < lines.Length && LevelOf(lines[index]) == level)
        {
            var title = TitleOf(lines[index++]);
            var note = NoteAt(level, lines, ref index);
            items.Add(new TutorialItem(title, note, ItemsAt(level + 1, lines, ref index)));
        }

        return items;
    }

    private static TitleText TitleOf(string line) => NoteLineText(line) is null ? new TitleText(line.Trim()) : throw NotInPlace(line);

    private static NoteText NoteAt(int level, string[] lines, ref int index)
    {
        var noteLines = new List<string>();
        while (index < lines.Length && LevelOf(lines[index]) == level && NoteLineText(lines[index]) is { } text)
        {
            noteLines.Add(text);
            index++;
        }

        return new NoteText(NoteLines.Joined(noteLines));
    }

    private static string? NoteLineText(string line)
    {
        var text = line.TrimStart();
        return text.StartsWith(NoteMarker, StringComparison.Ordinal) ? text[NoteMarker.Length..] : null;
    }

    private static int LevelOf(string line) => (line.Length - line.TrimStart().Length) / LevelIndent.Length;

    private static FormatException NotInPlace(string line) => new($"The tutorial line '{line.Trim()}' is not at the level of its item.");
}
