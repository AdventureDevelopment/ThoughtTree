using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Diagnostics;

public sealed partial class AppLogSheetView
{
    private ElementReference text;

    [Parameter]
    [EditorRequired]
    public AppLogSheet Sheet { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public EventCallback OnSwitch { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnCopy { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<CopyOutcome> OnCopied { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnClear { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnUndo { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnClose { get; set; }

    [Inject]
    private IClipboard Clipboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<AppLogTexts> Texts { get; set; } = default!;

    private bool IsAlwaysOn => this.Sheet.Keeping is LogKeeping.Always;

    private bool IsOn => this.Sheet.Keeping is LogKeeping.On;

    private bool IsOff => this.Sheet.Keeping is LogKeeping.Off;

    private bool IsNotKept => this.Sheet.Storage is LogStorage.NotKept;

    private bool WasCleared => this.Sheet.Clearing is LogClearing.CanBeTakenBack;

    private bool WasRefused => this.Sheet.LastCopy is CopyOutcome.Refused;

    private bool HasText => this.Sheet.HasLines() || !this.IsOff;

    private string OffKey => this.Sheet.HasLines() ? AppLogTexts.OffWithLines : AppLogTexts.Off;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && this.HasText)
        {
            await this.Clipboard.ShowTheEndOfAsync(this.text);
        }
    }

    private async Task CopyAsync()
    {
        await this.OnCopy.InvokeAsync();
        await this.OnCopied.InvokeAsync(await this.Clipboard.CopyTextOfAsync(this.text));
    }
}
