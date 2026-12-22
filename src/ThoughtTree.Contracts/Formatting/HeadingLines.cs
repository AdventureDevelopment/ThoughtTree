namespace ThoughtTree.Contracts.Formatting;

public static class HeadingLines
{
    private const string BoldMarker = "**";

    public static string AsBold(string line) => MarkdownLines.TitledHeading(line) is { } heading ? BoldMarker + heading.Title + BoldMarker : line;
}
