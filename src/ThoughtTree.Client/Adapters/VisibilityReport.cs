using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class VisibilityReport
{
    private readonly Func<Task> hidden;
    private readonly Func<KeyboardReturn, Task> returned;

    public VisibilityReport(Func<Task> hidden, Func<KeyboardReturn, Task> returned)
    {
        this.hidden = hidden;
        this.returned = returned;
    }

    [JSInvokable]
    public Task Left() => this.hidden();

    [JSInvokable]
    public Task Returned(bool keyboardCameBack) => this.returned(keyboardCameBack ? KeyboardReturn.Usable : KeyboardReturn.Closed);
}
