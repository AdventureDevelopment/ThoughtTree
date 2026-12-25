using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Diagnostics;

public sealed partial class AppLogSheetView : IAsyncDisposable
{
    private ElementReference text;

    [Parameter]
    [EditorRequired]
    public AppLogSheet Sheet { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public EventCallback OnClose { get; set; }

    [Inject]
    private AppLogControls Controls { get; set; } = default!;

    [Inject]
    private IBrowserPage Browser { get; set; } = default!;

    [Inject]
    private IClipboard Clipboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<AppLogTexts> Texts { get; set; } = default!;

    private bool IsAlwaysOn => this.Sheet.Keeping is LogKeeping.Always;

    private bool IsOn => this.Sheet.Keeping is LogKeeping.On;

    private bool IsOff => this.Sheet.Keeping is LogKeeping.Off;

    private bool IsNotKept => this.Sheet.Storage is LogStorage.NotKept;

    private bool WasCleared => this.Sheet.Answer is SheetAnswer.Cleared;

    private bool WasRefused => this.Sheet.Answer is SheetAnswer.CopyRefused;

    private bool HasText => this.Sheet.HasLines() || !this.IsOff;

    private string OffKey => this.Sheet.HasLines() ? AppLogTexts.OffWithLines : AppLogTexts.Off;

    public async ValueTask DisposeAsync() => await this.Controls.ClosedSheetAsync();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await this.Controls.OpenedSheetAsync();
        }

        if (firstRender && this.HasText)
        {
            await this.Browser.ScrollToTheEndAsync(this.text);
        }
    }

    private Task CopyAsync() => this.Controls.CopyAsync(() => this.Clipboard.CopyTextOfAsync(this.text));
}
