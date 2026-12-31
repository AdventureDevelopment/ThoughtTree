using System.Collections.Immutable;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Export;

public sealed record ExportPoint
{
    private readonly ImmutableSortedDictionary<string, EventClock> highestClocks;

    private ExportPoint(ImmutableSortedDictionary<string, EventClock> highestClocks)
    {
        this.highestClocks = highestClocks;
    }

    public EventClock? HighestClockOf(DeviceId device) => this.highestClocks.TryGetValue(device.Value, out var clock) ? clock : null;

    public bool Equals(ExportPoint? other) => other is not null && this.highestClocks.SequenceEqual(other.highestClocks);

    public override int GetHashCode() =>
        this.highestClocks.Aggregate(new HashCode(), (hash, highest) =>
        {
            hash.Add(highest);
            return hash;
        }).ToHashCode();

    public override string ToString() => $"Export point of {this.highestClocks.Count} devices";

    internal static ExportPoint After(IEnumerable<DomainEvent> eventsInAgreedOrder)
    {
        var highestClocks = ImmutableSortedDictionary.CreateBuilder<string, EventClock>(StringComparer.Ordinal);
        foreach (var domainEvent in eventsInAgreedOrder)
        {
            highestClocks[domainEvent.DeviceId.Value] = domainEvent.Clock;
        }

        return new(highestClocks.ToImmutable());
    }
}
