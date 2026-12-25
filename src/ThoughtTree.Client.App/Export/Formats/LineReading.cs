namespace ThoughtTree.Client.App.Export.Formats;

internal sealed class LineReading : DocumentReading
{
    private readonly ILineReader reader;
    private ArraySegment<string> waiting;

    public LineReading(ArraySegment<string> lines, ILineReader reader)
    {
        this.waiting = lines;
        this.reader = reader;
    }

    public override RecognisedFormat Format => RecognisedFormat.Markdown;

    protected override void ReadStep()
    {
        var step = this.waiting[..Math.Min(PartsPerStep, this.waiting.Count)];
        this.waiting = this.waiting[step.Count..];
        foreach (var line in step)
        {
            this.reader.ReadLine(line);
        }

        if (this.reader.ItemsSoFar > DocumentBounds.MostItems)
        {
            this.Finish(new ReadDocument.BeyondDevice(DocumentBound.Items));
        }
        else if (this.waiting.Count == 0)
        {
            this.Finish(this.reader.Document());
        }
    }
}
