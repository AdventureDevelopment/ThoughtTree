using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed partial class PageVisibilityEvents : IPageVisibility
{
    private const string Import = "import";

    private const string ModulePath = "./js/page-visibility.js";

    private const string Watch = "watch";

    private const string Unwatch = "unwatch";

    private readonly IJSRuntime javaScript;
    private readonly ILogger<PageVisibilityEvents> log;
    private IJSObjectReference? module;
    private DotNetObjectReference<VisibilityReport>? report;

    public PageVisibilityEvents(IJSRuntime javaScript, ILogger<PageVisibilityEvents> log)
    {
        this.javaScript = javaScript;
        this.log = log;
    }

    public async Task WatchAsync(Func<Task> left, Func<KeyboardReturn, Task> returned)
    {
        this.report?.Dispose();
        this.report = DotNetObjectReference.Create(new VisibilityReport(left, returned));
        await this.CallAsync(Watch, this.report);
    }

    public async Task UnwatchAsync()
    {
        await this.CallAsync(Unwatch);
        this.report?.Dispose();
        this.report = null;
    }

    private async Task CallAsync(string function, params object[] arguments)
    {
        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, ModulePath);
            await this.module.InvokeVoidAsync(function, arguments);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(function, failure.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The page visibility call {Call} failed: {Reason}")]
    private partial void LogFailedCall(string call, string reason);
}
