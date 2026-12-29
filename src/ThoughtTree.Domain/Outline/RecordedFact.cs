using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Outline;

public abstract record RecordedFact(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);
