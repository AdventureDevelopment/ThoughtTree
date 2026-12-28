using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Export;

public static class ExportHistory
{
    public static ExportPoint Seen(this Projector projector) => ExportPoint.After(projector.AppliedInAgreedOrder);

    public static ItemExported? LatestExportOf(this Projector projector, ItemId item) =>
        projector.AppliedInAgreedOrder.OfType<ItemExported>().LastOrDefault(exported => exported.ItemId == item);

    public static bool HasExportFrom(this Projector projector, DeviceId device) =>
        projector.AppliedInAgreedOrder.OfType<ItemExported>().Any(exported => exported.DeviceId == device);
}
