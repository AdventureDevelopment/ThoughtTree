namespace ThoughtTree.Client.App.Formatting;

internal static class HeadingLines
{
    private const string BoldMarker = "**";

    public static string AsBold(string line) => MarkdownLines.TitledHeading(line) is { } heading ? BoldMarker + heading.Title + BoldMarker : line;

    public static IEnumerable<string> AllAsBold(IEnumerable<string> lines)
    {
        var fence = MarkdownFence.None;
        foreach (var line in lines)
        {
            yield return fence.IsOpen() ? line : AsBold(line);
            fence = fence.After(line);
        }
    }
}
