using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed class ClosingASheet : Listener<CloseSheet>
{
    private readonly SheetsDisplay sheets;

    public ClosingASheet(SheetsDisplay sheets, ListenerErrors errors)
        : base(errors) => this.sheets = sheets;

    protected override void Hear(CloseSheet heard, IDispatcher appStore)
    {
        if (this.sheets.FromBottomToTop.Contains(heard.Sheet))
        {
            appStore.Dispatch(new SheetClosed(heard.Sheet));
        }
    }
}
