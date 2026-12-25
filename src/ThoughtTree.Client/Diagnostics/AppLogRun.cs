using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Diagnostics;

public sealed class AppLogRun : ComponentBase, IAsyncDisposable
{
    [Parameter]
    [EditorRequired]
    public Task PageIsReady { get; set; } = Task.CompletedTask;

    [Inject]
    private AppLogControls Controls { get; set; } = default!;

    public async ValueTask DisposeAsync() => await this.Controls.StopAsync();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await this.Controls.StartAsync(this.PageIsReady);
        }
    }
}
