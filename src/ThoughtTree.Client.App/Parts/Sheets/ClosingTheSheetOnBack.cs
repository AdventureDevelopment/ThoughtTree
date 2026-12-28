using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed class ClosingTheSheetOnBack : Listener<BackFor>
{
    private readonly SheetsDisplay sheets;

    public ClosingTheSheetOnBack(SheetsDisplay sheets, ListenerErrors errors)
        : base(errors) => this.sheets = sheets;

    protected override void Hear(BackFor heard, IDispatcher appStore)
    {
        foreach (var sheet in this.sheets.FromBottomToTop.Where(sheet => SheetsDisplay.AsOpenThing(sheet) == heard.Thing))
        {
            appStore.Dispatch(new SheetClosed(sheet));
        }
    }
}
