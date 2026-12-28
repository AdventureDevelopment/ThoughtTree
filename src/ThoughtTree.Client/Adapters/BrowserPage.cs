using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Adapters;

public sealed class BrowserPage : IBrowserPage, IBrowserHistory
{
    private const string ModulePath = "./js/browser-page.js";

    private const string GoBack = "goBack";

    private const string FocusWithoutRing = "focusWithoutRing";

    private const string FocusUnlessInside = "focusUnlessInside";

    private const string FocusFirstInside = "focusFirstInside";

    private const string FocusLastInside = "focusLastInside";

    private const string MoveFocusOnto = "moveFocusOnto";

    private const string ScrollOffsetOf = "scrollOffsetOf";

    private const string ScrollTo = "scrollTo";

    private const string ScrollToTheEnd = "scrollToTheEnd";

    private const string ReplaceText = "replaceText";

    private const string BlazorEntryState = "blazorEntryState";

    private const string CaptureSheetEntryState = "capture-sheet";

    private const string PageSheetEntryState = "page-sheet";

    private readonly NavigationManager navigation;
    private readonly JavaScriptModule module;
    private HistoryStepping stepping = HistoryStepping.Arrived;

    public BrowserPage(IJSRuntime javaScript, NavigationManager navigation, ILogger<BrowserPage> log)
    {
        this.navigation = navigation;
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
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

    public Task AddCaptureSheetEntryAsync() => this.AddEntryAsync(CaptureSheetEntryState);

    public Task AddPageSheetEntryAsync() => this.AddEntryAsync(PageSheetEntryState);

    public async Task LeaveReloadedSheetEntryAsync()
    {
        switch (EntryOf(await this.module.ResultOfAsync<string?>(BlazorEntryState, null)))
        {
            case HistoryEntry.CaptureSheet:
            case HistoryEntry.PageSheet:
                await this.GoBackAsync();
                break;
            case HistoryEntry.Page:
                break;
        }
    }

    public Task GoBackAsync()
    {
        this.stepping = HistoryStepping.SteppingBack;
        return this.module.CallAsync(GoBack);
    }

    public Task FocusWithoutRingAsync(ElementReference element) => this.module.CallAsync(FocusWithoutRing, element);

    public Task FocusUnlessInsideAsync(ElementReference element) => this.module.CallAsync(FocusUnlessInside, element);

    public Task FocusFirstInsideAsync(ElementReference element) => this.module.CallAsync(FocusFirstInside, element);

    public Task FocusLastInsideAsync(ElementReference element) => this.module.CallAsync(FocusLastInside, element);

    public Task MoveFocusOntoAsync(ElementReference onto, IReadOnlyList<ElementReference> from) => this.module.CallAsync(MoveFocusOnto, onto, from);

    public Task ReplaceTextAsync(ElementReference field, EditorChange change) =>
        this.module.CallAsync(ReplaceText, field, new { From = change.From.Offset, To = change.To.Offset, Inserted = change.Inserted.Text, Anchor = change.Selection.Anchor.Offset, Head = change.Selection.Head.Offset });

    public async Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element) =>
        new(await this.module.ResultOfAsync(ScrollOffsetOf, ScrollOffset.Top.Pixels, element));

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset) => this.module.CallAsync(ScrollTo, element, offset.Pixels);

    public Task ScrollToTheEndAsync(ElementReference element) => this.module.CallAsync(ScrollToTheEnd, element);

    private static HistoryEntry EntryOf(string? state) => state switch
    {
        CaptureSheetEntryState => HistoryEntry.CaptureSheet,
        PageSheetEntryState => HistoryEntry.PageSheet,
        _ => HistoryEntry.Page,
    };

    private Task AddEntryAsync(string state)
    {
        this.navigation.NavigateTo(this.navigation.Uri, new NavigationOptions { HistoryEntryState = state });
        return Task.CompletedTask;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs changed) => this.stepping = HistoryStepping.Arrived;
}
