using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.Adapters;

public sealed partial class BrowserPage : IBrowserPage, IBrowserHistory
{
    private const string Import = "import";

    private const string ModulePath = "./js/browser-page.js";

    private const string GoBack = "goBack";

    private const string FocusWithoutRing = "focusWithoutRing";

    private const string FocusUnlessInside = "focusUnlessInside";

    private const string MoveFocusOnto = "moveFocusOnto";

    private const string ScrollOffsetOf = "scrollOffsetOf";

    private const string ScrollTo = "scrollTo";

    private const string BlazorEntryState = "blazorEntryState";

    private const string SheetEntryState = "capture-sheet";

    private readonly IJSRuntime javaScript;
    private readonly NavigationManager navigation;
    private readonly ILogger<BrowserPage> log;
    private IJSObjectReference? module;
    private HistoryStepping stepping = HistoryStepping.Arrived;

    public BrowserPage(IJSRuntime javaScript, NavigationManager navigation, ILogger<BrowserPage> log)
    {
        this.javaScript = javaScript;
        this.navigation = navigation;
        this.log = log;
        this.navigation.LocationChanged += this.OnLocationChanged;
    }

    private enum HistoryStepping
    {
        Arrived,
        SteppingBack,
    }

    public HistoryEntry CurrentEntry => this.stepping switch
    {
        HistoryStepping.SteppingBack => HistoryEntry.Page,
        HistoryStepping.Arrived => EntryOf(this.navigation.HistoryEntryState),
    };

    public Task AddSheetEntryAsync()
    {
        this.navigation.NavigateTo(this.navigation.Uri, new NavigationOptions { HistoryEntryState = SheetEntryState });
        return Task.CompletedTask;
    }

    public async Task LeaveReloadedSheetEntryAsync()
    {
        switch (EntryOf(await this.ResultOfAsync<string?>(BlazorEntryState, null)))
        {
            case HistoryEntry.Sheet:
                await this.GoBackAsync();
                break;
            case HistoryEntry.Page:
                break;
        }
    }

    public Task GoBackAsync()
    {
        this.stepping = HistoryStepping.SteppingBack;
        return this.CallAsync(GoBack);
    }

    public Task FocusWithoutRingAsync(ElementReference element) => this.CallAsync(FocusWithoutRing, element);

    public Task FocusUnlessInsideAsync(ElementReference element) => this.CallAsync(FocusUnlessInside, element);

    public Task MoveFocusOntoAsync(ElementReference onto, IReadOnlyList<ElementReference> left) => this.CallAsync(MoveFocusOnto, onto, left);

    public async Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element) =>
        new(await this.ResultOfAsync(ScrollOffsetOf, ScrollOffset.Top.Pixels, element));

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset) => this.CallAsync(ScrollTo, element, offset.Pixels);

    private static HistoryEntry EntryOf(string? state) => state == SheetEntryState ? HistoryEntry.Sheet : HistoryEntry.Page;

    private void OnLocationChanged(object? sender, LocationChangedEventArgs changed) => this.stepping = HistoryStepping.Arrived;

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
