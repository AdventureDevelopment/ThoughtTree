using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.Adapters;

public sealed class BrowserPage(IJSRuntime javaScript) : IBrowserPage
{
    private const string HistoryBack = "history.back";

    private const string ReadProperty = "Reflect.get";

    private const string WriteProperty = "Reflect.set";

    private const string ScrollTop = "scrollTop";

    private readonly IJSRuntime javaScript = javaScript;

    public async Task GoBackAsync()
    {
        try
        {
            await this.javaScript.InvokeVoidAsync(HistoryBack);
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
            return new(await this.javaScript.InvokeAsync<double>(ReadProperty, element, ScrollTop));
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
            await this.javaScript.InvokeVoidAsync(WriteProperty, element, ScrollTop, offset.Pixels);
        }
        catch (JSException)
        {
            return;
        }
    }
}
