using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Outline;

public sealed record Stamp(EventId EventId, DeviceId Device, EventClock Clock, ActionId Action)
{
    public static Stamp Next(DeviceId device, DateTimeOffset now, EventClock? highestInLog, EventId eventId, ActionId action) =>
        new(eventId, device, HybridClock.Next(now, highestInLog), action);
}
