using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class PageVisibilityEvents : IPageVisibility
{
    private const string ModulePath = "./js/page-visibility.js";

    private const string Watch = "watch";

    private const string Unwatch = "unwatch";

    private readonly PageLog reports;
    private readonly JavaScriptModule module;
    private DotNetObjectReference<VisibilityReport>? report;

    public PageVisibilityEvents(IJSRuntime javaScript, PageLog reports, ILogger<PageVisibilityEvents> log)
    {
        this.reports = reports;
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task WatchAsync(Func<Task> hidden, Func<KeyboardReturn, Task> returned, Func<KeyboardInUse, Task> keyboardChanged)
    {
        this.report?.Dispose();
        this.report = DotNetObjectReference.Create(new VisibilityReport(this.reports, hidden, returned, keyboardChanged));
        await this.module.CallAsync(Watch, this.report);
    }

    public async Task UnwatchAsync()
    {
        await this.module.CallAsync(Unwatch);
        this.report?.Dispose();
        this.report = null;
    }
}
