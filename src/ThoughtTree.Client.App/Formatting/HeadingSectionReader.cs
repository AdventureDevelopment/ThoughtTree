namespace ThoughtTree.Client.App.Formatting;

internal sealed class HeadingSectionReader
{
    private const char LineBreak = '\n';

    private readonly List<HeadingSection> sections = [];
    private readonly List<string> lines = [];
    private MarkdownFence fence = MarkdownFence.None;
    private (int Level, string Title)? heading;
    private string lead = "";

    public int Count => this.sections.Count;

    public void Read(string line)
    {
        if (!this.fence.IsOpen() && MarkdownLines.TitledHeading(line) is { } next)
        {
            this.EndSection();
            this.heading = next;
            return;
        }

        this.fence = this.fence.After(line);
        this.lines.Add(line);
    }

    public HeadingSections Finished()
    {
        this.EndSection();
        return new(this.lead, this.sections);
    }

    private void EndSection()
    {
        var text = string.Join(LineBreak, this.lines).Trim(LineBreak);
        this.lines.Clear();
        if (this.heading is { } ended)
        {
            this.sections.Add(new HeadingSection(ended.Level, ended.Title, text));
        }
        else
        {
            this.lead = text;
        }
    }
}
