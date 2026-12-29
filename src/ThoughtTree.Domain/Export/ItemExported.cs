using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Export;

public sealed record ItemExported(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ExportFormat Format, ExportPoint Seen)
    : RecordedFact(EventId, DeviceId, Clock, ActionId, ItemId);
