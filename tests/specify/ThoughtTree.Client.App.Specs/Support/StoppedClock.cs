namespace ThoughtTree.Client.App.Specs.Support;

public sealed class StoppedClock : TimeProvider
{
    private static readonly DateTimeOffset Moment = new(2026, 12, 5, 9, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Moment;
}
