namespace ThoughtTree.Testing.Outline;

public sealed record OutlineTextLine(int Depth, string Title, bool IsEdited);

public static class OutlineText
{
    private const string LevelIndent = "  ";

    public static string Of(IEnumerable<OutlineTextLine> lines) => string.Join('\n', lines.Select(Line));

    public static string Indented(int depth, string text) => string.Concat(Enumerable.Repeat(LevelIndent, depth)) + text;

    public static int DepthOf(string indentedLine) => (indentedLine.Length - indentedLine.TrimStart().Length) / LevelIndent.Length;

    private static string Line(OutlineTextLine line)
    {
        var title = line.IsEdited ? line.Title + "|" : line.Title.Length == 0 ? "(untitled)" : line.Title;
        return Indented(line.Depth, "- " + title);
    }
}
