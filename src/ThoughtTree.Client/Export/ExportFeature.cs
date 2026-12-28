using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.Export;

public sealed class ExportFeature : IAppPart
{
    public void Register(PartsRegistry parts)
    {
        new ExportParts().Register(parts);
        parts.Fills(PlaceName.InTheSheet(ExportParts.Sheet), typeof(ExportSheetView));
    }
}
