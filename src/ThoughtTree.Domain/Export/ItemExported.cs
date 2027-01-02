using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Export;

public sealed record ItemExported(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ExportFormat Format, ExportPoint Seen)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static ItemExported Of(Stamp stamp, ItemId item, ExportFormat format, ExportPoint seen) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, format, seen);
}
