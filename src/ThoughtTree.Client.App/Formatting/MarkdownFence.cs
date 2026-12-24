namespace ThoughtTree.Client.App.Formatting;

internal sealed record MarkdownFence
{
    private const int LargestIndent = 3;

    private readonly string marker;

    private MarkdownFence(string marker)
    {
        this.marker = marker;
    }

    public static MarkdownFence None { get; } = new("");

    public string ClosingLine => this.marker;

    public bool IsOpen() => this.marker.Length > 0;

    public MarkdownFence After(string line)
    {
        if (this.IsOpen())
        {
            return this.IsClosedBy(line) ? None : this;
        }

        return MarkdownLines.CodeFence().IsMatch(line) ? new(MarkerOf(line)) : None;
    }

    private static string MarkerOf(string line)
    {
        var start = line.TrimStart(' ');
        return start[..(start.Length - start.TrimStart(start[0]).Length)];
    }

    private bool IsClosedBy(string line)
    {
        var candidate = line.Trim();
        return MarkdownLines.IndentOf(line) <= LargestIndent && candidate.Length >= this.marker.Length && candidate.All(character => character == this.marker[0]);
    }
}
