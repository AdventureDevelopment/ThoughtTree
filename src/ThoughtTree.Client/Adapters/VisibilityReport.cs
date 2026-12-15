using Microsoft.JSInterop;

namespace ThoughtTree.Client.Adapters;

public sealed class VisibilityReport
{
    private readonly Func<PageVisibility, Task> changed;

    public VisibilityReport(Func<PageVisibility, Task> changed) => this.changed = changed;

    [JSInvokable]
    public Task Changed(bool hidden) => this.changed(hidden ? PageVisibility.Hidden : PageVisibility.Visible);
}
