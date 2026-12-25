namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class PageClock
{
    private readonly TimeProvider time;
    private readonly long startedAt;

    public PageClock(TimeProvider time)
    {
        this.time = time;
        this.startedAt = time.GetTimestamp();
    }

    public TimeSpan OpenedBeforeTheStart { get; private set; }

    public TimeSpan Now => this.OpenedBeforeTheStart + this.SinceTheStart;

    private TimeSpan SinceTheStart => this.time.GetElapsedTime(this.startedAt);

    public void CountFrom(PageOpening opening) => this.OpenedBeforeTheStart = opening.OpenedAgo - this.SinceTheStart;
}
