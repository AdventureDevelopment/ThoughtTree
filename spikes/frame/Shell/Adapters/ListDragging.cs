using Contributions.App.General;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Contributions.Shell.Adapters;

/// The mechanics in the browser: press and hold lifts a row, letting go drops it. Which row is under the finger only the browser knows.
public sealed class ListDragging(IJSRuntime js)
{
    private readonly IJSInProcessRuntime js = (IJSInProcessRuntime)js;

    public IDisposable In(ElementReference list, Action<RowKey> lifted, Action<RowKey, RowKey?, RowHalf> released)
    {
        var drag = new Drag(lifted, released);
        drag.Running = this.js.Invoke<IJSInProcessObjectReference>("frame.dragging", list, drag.Self);
        return drag;
    }

    public sealed class Drag : IDisposable
    {
        private readonly Action<RowKey> lifted;
        private readonly Action<RowKey, RowKey?, RowHalf> released;

        internal Drag(Action<RowKey> lifted, Action<RowKey, RowKey?, RowHalf> released) =>
            (this.lifted, this.released, this.Self) = (lifted, released, DotNetObjectReference.Create(this));

        internal DotNetObjectReference<Drag> Self { get; }

        internal IJSInProcessObjectReference? Running { get; set; }

        [JSInvokable]
        public void Lifted(string row) => this.lifted(new RowKey(row));

        [JSInvokable]
        public void Released(string row, string? over, string half) => this.released(new RowKey(row), over is null ? null : new RowKey(over), Enum.Parse<RowHalf>(half));

        public void Dispose()
        {
            this.Running?.InvokeVoid("stop");
            this.Running?.Dispose();
            this.Self.Dispose();
        }
    }
}
