using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class ListenerErrorReport : ComponentBase, IDisposable
{
    [Inject]
    private ListenerErrors Errors { get; set; } = default!;

    public void Dispose() => this.Errors.Happened -= this.HandToBlazor;

    protected override void OnInitialized() => this.Errors.Happened += this.HandToBlazor;

    private void HandToBlazor(Exception error) => _ = this.DispatchExceptionAsync(error);
}
