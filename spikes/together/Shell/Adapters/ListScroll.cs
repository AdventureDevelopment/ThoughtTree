using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Contributions.Shell.Adapters;

public sealed class ListScroll(IJSRuntime js)
{
    private readonly IJSInProcessRuntime js = (IJSInProcessRuntime)js;

    public double Of(ElementReference list) => this.js.Invoke<double>("frame.scroll.of", list);

    public void To(ElementReference list, double position) => this.js.InvokeVoid("frame.scroll.to", list, position);

    /// The browser scrolls no further than needed.
    public void ShowTheKeyboard() => this.js.InvokeVoid("frame.scroll.showTheKeyboard");
}
