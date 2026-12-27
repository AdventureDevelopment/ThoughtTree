using Contributions.App.General;
using Microsoft.JSInterop;

namespace Contributions.Shell.Adapters;

/// Hears from the browser where the keyboard went when no component says so, and when it fell on nothing because its place is gone.
public sealed class BrowserKeyboard(IJSRuntime js) : IDisposable
{
    private readonly IJSInProcessRuntime js = (IJSInProcessRuntime)js;
    private DotNetObjectReference<BrowserKeyboard>? self;
    private Action<PaneId?> went = _ => { };
    private Action lost = () => { };
    private Action hidden = () => { };

    public void Begin(Action<PaneId?> went, Action lost, Action hidden)
    {
        (this.went, this.lost, this.hidden) = (went, lost, hidden);
        this.self = DotNetObjectReference.Create(this);
        this.js.InvokeVoid("frame.keyboard", this.self);
    }

    [JSInvokable]
    public void Went(string? pane) => this.went(pane is null ? null : Enum.Parse<PaneId>(pane));

    [JSInvokable]
    public void Lost() => this.lost();

    [JSInvokable]
    public void Hidden() => this.hidden();

    public void Dispose() => this.self?.Dispose();
}
