using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Outline;

public sealed record FutureEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId)
    : TreeEvent(EventId, DeviceId, Clock, ActionId);
