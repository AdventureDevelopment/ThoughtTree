using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Export;

public static class ExportCommands
{
    extension(OutlineCommands)
    {
        public static ItemExported Export(Stamp stamp, ItemId item, ExportFormat format, ExportPoint seen) =>
            new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, format, seen);
    }
}
