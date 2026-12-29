using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed record ExportOpened(ExportChoice Choice) : ISheetWanted
{
    public SheetName Sheet => ExportParts.Sheet;
}
