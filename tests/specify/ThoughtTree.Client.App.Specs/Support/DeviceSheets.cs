using ThoughtTree.Client.App.Parts.Sheets;
using ThoughtTree.Testing.General;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private static readonly CommandName Export = CommandName.Of("export.open");

    private static readonly SheetName ExportSheetName = SheetName.Of("export");

    private readonly FakeReadableFiles files = new();

    public Device OpenExport(string title)
    {
        this.SelectItem(title).OpenItemMenu();
        return this.OpenExportOfTheSelection();
    }

    public Device OpenExportOfTheSelection() => this.Do(() => OfferedInTheItemMenu.Choose(this.screen, Export));

    public Device CloseTheSheet() => this.Do(() =>
    {
        if (this.app.Get<SheetsDisplay>().FromBottomToTop is [.., var top])
        {
            this.app.Give(new CloseSheet(top));
        }
        else
        {
            this.screen.CloseSheet();
        }
    });

    static partial void TakeTheRealExport(ref IAppPart export);

    private static IAppPart ExportOrItsStandIn()
    {
        IAppPart export = new PlantedSheet(Export, ExportSheetName);
        TakeTheRealExport(ref export);
        return export;
    }
}
