using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Formats;

internal sealed class MarkdownTextReader : ILineReader
{
    private readonly ArraySegment<string> lines;
    private readonly IReadOnlyList<LeftOutDetail> leftOut;
    private readonly HeadingSectionReader headings = new();

    public MarkdownTextReader(ArraySegment<string> lines, IReadOnlyList<LeftOutDetail> leftOut)
    {
        this.lines = lines;
        this.leftOut = leftOut;
    }

    public int ItemsSoFar => this.headings.Count;

    public void ReadLine(string line) => this.headings.Read(line);

    public ReadDocument Document()
    {
        var content = string.Join(MarkdownLines.Break, this.lines.AsSpan());
        return string.IsNullOrWhiteSpace(content) ? new ReadDocument.Empty() : new ReadDocument.Text(content, this.headings.Finished(), this.leftOut);
    }
}
