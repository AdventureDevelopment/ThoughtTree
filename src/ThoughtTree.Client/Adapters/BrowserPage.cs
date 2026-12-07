using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.Adapters;

public sealed class BrowserPage(IJSRuntime javaScript) : IBrowserPage
{
    private const string Import = "import";

    private const string Module = "./js/browser-page.js";

    private const string GoBack = "goBack";

    private const string ScrollOffsetOf = "scrollOffsetOf";

    private const string ScrollTo = "scrollTo";

    private const string LeaveField = "leaveField";

    private readonly IJSRuntime javaScript = javaScript;

    public async Task GoBackAsync()
    {
        try
        {
            var module = await this.javaScript.InvokeAsync<IJSObjectReference>(Import, Module);
            await module.InvokeVoidAsync(GoBack);
        }
        catch (JSException)
        {
            return;
        }
    }

    public async Task LeaveFieldAsync(ElementReference field)
    {
        try
        {
            var module = await this.javaScript.InvokeAsync<IJSObjectReference>(Import, Module);
            await module.InvokeVoidAsync(LeaveField, field);
        }
        catch (JSException)
        {
            return;
        }
    }

    public async Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element)
    {
        try
        {
            var module = await this.javaScript.InvokeAsync<IJSObjectReference>(Import, Module);
            return new(await module.InvokeAsync<double>(ScrollOffsetOf, element));
        }
        catch (JSException)
        {
            return ScrollOffset.Top;
        }
    }

    public async Task ScrollToAsync(ElementReference element, ScrollOffset offset)
    {
        try
        {
            var module = await this.javaScript.InvokeAsync<IJSObjectReference>(Import, Module);
            await module.InvokeVoidAsync(ScrollTo, element, offset.Pixels);
        }
        catch (JSException)
        {
            return;
        }
    }
}
