using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Export;

public static class ExportsInTheLog
{
    public static ItemExported? LatestExportOf(this Projector log, ItemId item) => ExportsIn(log).LatestExportOf(item);

    public static bool HasExportFrom(this Projector log, DeviceId device) => ExportsIn(log).HasExportFrom(device);

    private static PastExports ExportsIn(Projector log) => PastExports.Empty.After(log.StoredSince(Projector.Empty));
}
