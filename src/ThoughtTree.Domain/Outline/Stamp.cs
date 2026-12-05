using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Outline;

/// <summary>What every event of a user action carries: its id, the device, its clock and the action (ADR-014, ADR-067).</summary>
public sealed record Stamp(EventId EventId, DeviceId Device, EventClock Clock, ActionId Action)
{
    /// <summary>Stamps the next event of this device after the highest clock in its log (ADR-014, INV-8).</summary>
    public static Stamp Next(DeviceId device, DateTimeOffset now, EventClock? highestInLog, EventId eventId, ActionId action) =>
        new(eventId, device, HybridClock.Next(now, highestInLog), action);
}
