using Microsoft.JSInterop;

namespace Contributions.Shell.Adapters;

/// Keeps as many entries in the browser's history as there are things Back can close, and one before them. It knows how many, not what they are.
public sealed class BrowserHistory(IJSRuntime js) : IDisposable
{
    private readonly IJSInProcessRuntime js = (IJSInProcessRuntime)js;
    private DotNetObjectReference<BrowserHistory>? self;
    private Action back = () => { };
    private int count;

    public void Begin(Action back)
    {
        this.back = back;
        this.self = DotNetObjectReference.Create(this);
        this.js.InvokeVoid("frame.history.begin", this.self);
    }

    public void Follow(int count)
    {
        if (count != this.count)
        {
            this.count = count;
            this.js.InvokeVoid("frame.history.follow", count);
        }
    }

    [JSInvokable]
    public void Back() => this.back();

    public void Dispose() => this.self?.Dispose();
}
