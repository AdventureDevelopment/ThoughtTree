using Fluxor;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Parts.Sheets;

namespace ThoughtTree.Client.Parts.Sheets;

public sealed partial class SheetsView
{
    [Inject]
    private SheetsDisplay Sheets { get; set; } = default!;

    [Inject]
    private IDispatcher AppStore { get; set; } = default!;

    private void Close(SheetName sheet) => this.AppStore.Dispatch(new CloseSheet(sheet));
}
