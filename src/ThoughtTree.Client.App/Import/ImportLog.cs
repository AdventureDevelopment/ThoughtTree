using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class ImportLog
{
    private static readonly TimeSpan BetweenProgressLines = TimeSpan.FromSeconds(1);

    private readonly FeatureLog log;
    private readonly TimeProvider time;
    private ImportStep? open;
    private long lastProgress;

    public ImportLog(FeatureLog log, TimeProvider time)
    {
        this.log = log;
        this.time = time;
    }

    public void StartChoosing() => this.Start(ImportStep.Choose, ImportLines.Choosing);

    public void ClosePicker() => this.End(ImportStep.Choose, ImportLines.PickerClosed);

    public void Choose(ByteCount size)
    {
        if (this.open is ImportStep.Choose)
        {
            this.End(ImportStep.Choose, ImportLines.FileChosen);
            this.Start(ImportStep.Fetch, ImportLines.Fetching(size));
        }
    }

    public void Refuse(Refusal refusal)
    {
        this.End(ImportStep.Fetch, ImportLines.NotFetched(refusal));
        this.log.TellWhenDrawn();
    }

    public void StartReading()
    {
        this.End(ImportStep.Fetch, ImportLines.Fetched);
        this.Start(ImportStep.Read, ImportLines.Reading);
    }

    public void EndReading(ImportSheet sheet, RecognisedFormat format)
    {
        this.End(ImportStep.Read, ImportLines.HasRead(sheet, format));
        this.log.TellWhenDrawn();
    }

    public void StartAdding(ItemCount items, Mark target)
    {
        this.lastProgress = this.time.GetTimestamp();
        this.Start(ImportStep.Add, this.WithMemory(ImportLines.Adding(items, target)));
    }

    public void Progress(ItemCount done)
    {
        if (this.time.GetElapsedTime(this.lastProgress) >= BetweenProgressLines)
        {
            this.lastProgress = this.time.GetTimestamp();
            this.Tell(ImportLines.Progress(done));
        }
    }

    public void EndAdding(AddOutcome outcome)
    {
        this.End(ImportStep.Add, this.WithMemory(ImportLines.HasAdded(outcome)));
        this.log.TellWhenDrawn();
    }

    public void Cancel()
    {
        switch (this.open)
        {
            case ImportStep.Add:
                this.EndAdding(AddOutcome.Cancelled);
                break;
            case { } step:
                this.End(step, ImportLines.CancelledIn(step));
                break;
            case null:
                break;
        }
    }

    private void Start(ImportStep step, LogLine line)
    {
        this.open = step;
        this.Tell(line);
    }

    private void End(ImportStep step, LogLine line)
    {
        if (this.open == step)
        {
            this.open = null;
            this.Tell(line);
        }
    }

    private LogLine WithMemory(LogLine line) => this.log.Memory() is { } used ? line.With(LogKeys.Memory, used) : line;

    private void Tell(LogLine line) => this.log.TellNow(line);
}
