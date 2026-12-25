namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class StandstillWatch
{
    private static readonly TimeSpan Beat = TimeSpan.FromMilliseconds(250);

    private static readonly TimeSpan LateEnoughToTell = TimeSpan.FromMilliseconds(500);

    private static readonly LogLine StoodStill = LogLine.Named(LogWord.Of("app.stood-still"));

    private readonly AppLog log;
    private readonly TimeProvider time;
    private readonly ITimer timer;
    private long lastBeat;

    public StandstillWatch(AppLog log, TimeProvider time)
    {
        this.log = log;
        this.time = time;
        this.timer = time.CreateTimer(_ => this.OnBeat(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    public void Start()
    {
        this.lastBeat = this.time.GetTimestamp();
        this.timer.Change(Beat, Timeout.InfiniteTimeSpan);
    }

    public void Stop() => this.timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

    private void OnBeat()
    {
        var late = this.time.GetElapsedTime(this.lastBeat) - Beat;
        if (late >= LateEnoughToTell)
        {
            this.log.Add(StoodStill.With(LogKeys.Lasted, late));
        }

        this.Start();
    }
}
