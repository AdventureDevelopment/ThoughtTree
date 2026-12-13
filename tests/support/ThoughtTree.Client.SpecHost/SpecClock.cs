namespace ThoughtTree.Client.SpecHost;

public sealed class SpecClock : TimeProvider
{
    private static readonly DateTimeOffset Start = new(2026, 1, 5, 9, 0, 0, TimeSpan.Zero);

    private DateTimeOffset now = Start;

    public override DateTimeOffset GetUtcNow() => this.now;

    public void Advance(TimeSpan time) => this.now += time;
}
