using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Core;

public sealed partial class ActiveLine : FluxorComponent
{
    [Inject]
    private LineDisplay Display { get; set; } = default!;

    [Inject]
    private IDispatcher Dispatcher { get; set; } = default!;

    [Inject]
    private IKeyboardFocus KeyboardFocus { get; set; } = default!;

    private LineShown Line => this.Display.Shown;

    protected override Task OnAfterRenderAsync(bool firstRender) =>
        firstRender ? this.KeyboardFocus.MoveTo(this.Line.Element) : Task.CompletedTask;

    private void Type(string text) => this.Dispatcher.Dispatch(this.Line.WhenTyped(new DraftText(text)));

    private void Cancel() => this.Dispatcher.Dispatch(this.Line.WhenCancelled());

    private async Task LeaveAsync()
    {
        var line = this.Line;
        if (!await this.KeyboardFocus.IsIn(line.Element).ConfigureAwait(true))
        {
            this.Dispatcher.Dispatch(line.WhenLeft());
        }
    }
}
