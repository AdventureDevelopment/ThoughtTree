namespace ThoughtTree.Client.App.Import;

internal sealed class ImportSlices
{
    private static readonly TimeSpan Longest = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan TimeToDraw = TimeSpan.FromMilliseconds(1);

    private readonly TimeProvider time;
    private long started;

    public ImportSlices(TimeProvider time)
    {
        this.time = time;
        this.started = time.GetTimestamp();
    }

    public bool IsOver() => this.time.GetElapsedTime(this.started) >= Longest;

    public async Task LetThePageDrawAsync()
    {
        await Task.Delay(TimeToDraw, this.time);
        this.started = this.time.GetTimestamp();
    }
}
