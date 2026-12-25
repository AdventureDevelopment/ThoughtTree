namespace ThoughtTree.Client.App.Export.Formats;

internal abstract class DocumentReading
{
    protected const int PartsPerStep = 50;

    private ReadDocument? result;

    public ReadDocument Result => this.result ?? throw new InvalidOperationException("The document is not read to its end.");

    public abstract RecognisedFormat Format { get; }

    public static DocumentReading Finished(ReadDocument result) => new FinishedReading(result);

    public bool GoOn()
    {
        if (this.result is null)
        {
            this.ReadStep();
        }

        return this.result is null;
    }

    public ReadDocument ReadToTheEnd()
    {
        while (this.GoOn())
        {
        }

        return this.Result;
    }

    protected abstract void ReadStep();

    protected void Finish(ReadDocument document) => this.result = document;

    private sealed class FinishedReading : DocumentReading
    {
        public FinishedReading(ReadDocument result)
        {
            this.Finish(result);
        }

        public override RecognisedFormat Format => RecognisedFormat.Neither;

        protected override void ReadStep()
        {
        }
    }
}
