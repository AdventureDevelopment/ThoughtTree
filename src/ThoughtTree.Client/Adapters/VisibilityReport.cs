using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class VisibilityReport
{
    private readonly Func<Task> left;
    private readonly Func<KeyboardReturn, Task> returned;

    public VisibilityReport(Func<Task> left, Func<KeyboardReturn, Task> returned)
    {
        this.left = left;
        this.returned = returned;
    }

    [JSInvokable]
    public Task Left() => this.left();

    [JSInvokable]
    public Task Returned(bool keyboardCameBack) => this.returned(keyboardCameBack ? KeyboardReturn.Usable : KeyboardReturn.Closed);
}
