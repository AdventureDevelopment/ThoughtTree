using Contributions.App.Core.Writing;
using Microsoft.JSInterop;

namespace Contributions.Shell.Adapters;

/// Tells the line, through its port, that the browser put the page into the background.
public sealed class PageVisibility : IPageVisibility, IDisposable
{
    private readonly DotNetObjectReference<PageVisibility> self;

    public PageVisibility(IJSRuntime js)
    {
        this.self = DotNetObjectReference.Create(this);
        ((IJSInProcessRuntime)js).InvokeVoid("frame.hidden", this.self);
    }

    public event Action? Hidden;

    [JSInvokable]
    public void Hide() => this.Hidden?.Invoke();

    public void Dispose() => this.self.Dispose();
}
