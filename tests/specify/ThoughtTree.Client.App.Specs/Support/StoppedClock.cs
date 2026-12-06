namespace ThoughtTree.Client.App.Specs.Support;

/// <summary>A time that never moves, so a spec is repeatable (ADR-034).</summary>
public sealed class StoppedClock : TimeProvider
{
    private static readonly DateTimeOffset Moment = new(2026, 12, 5, 9, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Moment;
}
