using Microsoft.Extensions.Time.Testing;

namespace ThoughtTree.Testing;

public sealed class SpecClock() : FakeTimeProvider(StartOfEveryRun)
{
    public static readonly DateTimeOffset StartOfEveryRun = new(2026, 1, 5, 9, 0, 0, TimeSpan.Zero);
}
