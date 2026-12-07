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

    public async Task GoBackAsync()
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return;
        }

        try
        {
            await loaded.InvokeVoidAsync(GoBack);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(GoBack, failure.Message);
        }
    }

    public async Task FocusWithoutRingAsync(ElementReference element)
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return;
        }

        try
        {
            await loaded.InvokeVoidAsync(FocusWithoutRing, element);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(FocusWithoutRing, failure.Message);
        }
    }

    public async Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element)
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return ScrollOffset.Top;
        }

        try
        {
            return new(await loaded.InvokeAsync<double>(ScrollOffsetOf, element));
        }
        catch (JSException failure)
        {
            this.LogFailedCall(ScrollOffsetOf, failure.Message);
            return ScrollOffset.Top;
        }
    }

    public async Task ScrollToAsync(ElementReference element, ScrollOffset offset)
    {
        if (await this.ModuleAsync() is not { } loaded)
        {
            return;
        }

        try
        {
            await loaded.InvokeVoidAsync(ScrollTo, element, offset.Pixels);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(ScrollTo, failure.Message);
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
