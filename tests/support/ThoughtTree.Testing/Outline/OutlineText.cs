namespace ThoughtTree.Testing.Outline;

/// <summary>One shown line of the outline: its depth, its title, and whether its title is being edited.</summary>
public sealed record OutlineTextLine(int Depth, string Title, bool IsEdited);

/// <summary>Renders shown lines as the indented text the specs compare: two spaces per level, "- " before each title, a caret "|" after the edited one, "(untitled)" for an empty title.</summary>
public static class OutlineText
{
    private const string LevelIndent = "  ";

    public static string Of(IEnumerable<OutlineTextLine> lines) => string.Join('\n', lines.Select(Line));

    private static string Line(OutlineTextLine line)
    {
        var title = line.IsEdited ? line.Title + "|" : line.Title.Length == 0 ? "(untitled)" : line.Title;
        return string.Concat(Enumerable.Repeat(LevelIndent, line.Depth)) + "- " + title;
    }
}
