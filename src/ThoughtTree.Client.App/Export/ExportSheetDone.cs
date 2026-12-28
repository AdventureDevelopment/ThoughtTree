using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed record ExportSheetDone : ISheetDone
{
    public SheetName Sheet => ExportParts.Sheet;
}
