using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.Adapters;

public sealed partial class BrowserPage(IJSRuntime javaScript, ILogger<BrowserPage> log) : IBrowserPage
{
    private const string Import = "import";

    private const string ModulePath = "./js/browser-page.js";

    private const string GoBack = "goBack";

    private const string FocusWithoutRing = "focusWithoutRing";

    private const string ScrollOffsetOf = "scrollOffsetOf";

    private const string ScrollTo = "scrollTo";

    private readonly IJSRuntime javaScript = javaScript;
    private readonly ILogger<BrowserPage> log = log;
    private IJSObjectReference? module;

    public Task GoBackAsync() => this.CallAsync(GoBack);

    public Task FocusWithoutRingAsync(ElementReference element) => this.CallAsync(FocusWithoutRing, element);

    public async Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element) =>
        new(await this.ResultOfAsync(ScrollOffsetOf, ScrollOffset.Top.Pixels, element));

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset) => this.CallAsync(ScrollTo, element, offset.Pixels);

    private async Task CallAsync(string function, params object[] arguments)
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return;
        }

        try
        {
            await loaded.InvokeVoidAsync(function, arguments);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(function, failure.Message);
        }
    }

    private async Task<TResult> ResultOfAsync<TResult>(string function, TResult fallback, params object[] arguments)
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return fallback;
        }

        try
        {
            return await loaded.InvokeAsync<TResult>(function, arguments);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(function, failure.Message);
            return fallback;
        }
    }

    private async Task<IJSObjectReference?> ModuleAsync()
    {
        if (this.module is not null)
        {
            return this.module;
        }

        try
        {
            this.module = await this.javaScript.InvokeAsync<IJSObjectReference>(Import, ModulePath);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(Import, failure.Message);
        }

        return this.module;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The browser call {Call} failed: {Reason}")]
    private partial void LogFailedCall(string call, string reason);
}
