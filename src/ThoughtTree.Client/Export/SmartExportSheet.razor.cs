using Fluxor;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Export;

public sealed partial class SmartExportSheet
{
    [Parameter]
    [EditorRequired]
    public EventCallback OnClose { get; set; }

    [Inject]
    private IState<ChosenExport> Chosen { get; set; } = default!;

    [Inject]
    private ExportDisplay Display { get; set; } = default!;

    [Inject]
    private BranchFiles Files { get; set; } = default!;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    private ExportSheet? Sheet => this.Display.SheetOf(this.Chosen.Value);

    protected override void OnInitialized()
    {
        base.OnInitialized();
        this.Screen.ChangedByItself += this.DrawAgain;
    }

    protected override ValueTask DisposeAsyncCore(bool disposing)
    {
        this.Screen.ChangedByItself -= this.DrawAgain;
        return base.DisposeAsyncCore(disposing);
    }

    private void DrawAgain() => _ = this.InvokeAsync(this.StateHasChanged);
}
