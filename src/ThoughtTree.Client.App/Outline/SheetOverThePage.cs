using Fluxor;
using ThoughtTree.Client.App.Parts.History;
using ThoughtTree.Client.App.Parts.Sheets;

namespace ThoughtTree.Client.App.Outline;

internal sealed class SheetOverThePage : ISheetOverThePage
{
    private readonly SheetsDisplay sheets;
    private readonly IDispatcher appStore;

    public SheetOverThePage(SheetsDisplay sheets, IDispatcher appStore)
    {
        this.sheets = sheets;
        this.appStore = appStore;
    }

    public bool IsOpen() => this.sheets.FromBottomToTop.Count > 0;

    public void Close()
    {
        foreach (var sheet in this.sheets.FromBottomToTop)
        {
            this.appStore.Dispatch(new SheetClosed(sheet));
        }
    }

    public void GoBack() => this.appStore.Dispatch(new Back());
}
