using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Focus;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlinePage : IAsyncDisposable
{
    private ElementReference moreButton;
    private ElementReference outline;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private PageKeyboard PageKeyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private BranchFiles Files { get; set; } = default!;

    [Inject]
    private FileImport FileImport { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IBrowserPage Browser { get; set; } = default!;

    [Inject]
    private IBrowserHistory History { get; set; } = default!;

    [Inject]
    private IDragGestures Gestures { get; set; } = default!;

    [Inject]
    private IPageVisibility Visibility { get; set; } = default!;

    [Inject]
    private AppLogControls AppLog { get; set; } = default!;

    [Inject]
    private ActionLog Actions { get; set; } = default!;

    [Inject]
    private PageLog Reports { get; set; } = default!;

    private string KeyboardMark => this.PageKeyboard.Keyboard switch
    {
        KeyboardInUse.None => "none",
        KeyboardInUse.OnScreen => "on-screen",
        KeyboardInUse.Hardware => "hardware",
    };

    private bool IsMoreOpen => this.Screen.More switch
    {
        MoreMenu.Open => true,
        MoreMenu.Closed => false,
    };

    private string AriaMoreExpanded => this.IsMoreOpen ? Aria.True : Aria.False;

    private bool ShowsCaptureButton => this.Screen.Mode is not (ScreenMode.Capturing or ScreenMode.Dragging);

    public async ValueTask DisposeAsync()
    {
        this.Navigation.LocationChanged -= this.OnLocationChanged;
        this.Screen.ChangedByItself -= this.DrawAgain;
        await Task.WhenAll(this.Visibility.UnwatchAsync(), this.AppLog.StopAsync());
    }

    protected override void OnInitialized()
    {
        this.Navigation.LocationChanged += this.OnLocationChanged;
        this.Screen.ChangedByItself += this.DrawAgain;
        this.Screen.Arrive(FocusAddress.In(this.Navigation.Uri), HistoryEntry.Page);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var logWatches = firstRender ? this.AppLog.WatchFromTheFirstPictureAsync() : Task.CompletedTask;
        if (firstRender)
        {
            await this.History.LeaveReloadedSheetEntryAsync();
            await this.Visibility.WatchAsync(this.LeavePage, this.ReturnToPage, this.KeyboardChanged);
        }

        await this.KeepTheSheetEntryInStepAsync();
        if (this.Screen.Focus is null)
        {
            await this.Gestures.AttachAsync(this.outline, this.Lift);
            await this.RestoreTheOutlineScrollAsync();
        }

        if (firstRender)
        {
            await logWatches;
            await this.AppLog.StartAsync();
        }
    }

    private static void Run(Action action) => action();

    private void DrawAgain() => _ = this.InvokeAsync(this.StateHasChanged);

    private void OnDragReport(DragReportEventArgs reported) => reported.ApplyTo(this.Screen);

    private LiftOutcome Lift(NodeKey row)
    {
        var outcome = this.Screen.Lift(row);
        this.StateHasChanged();
        return outcome;
    }

    private async Task FocusSelected()
    {
        this.Actions.Did();
        this.Screen.FocusSelected(await this.ShownOutlineScrollAsync());
        if (this.Screen.Focus is { } page)
        {
            this.Navigation.NavigateTo(FocusAddress.Of(this.Navigation, page.Key));
        }
    }

    private Task GoBack()
    {
        this.Actions.Did();
        return this.History.GoBackAsync();
    }

    private async Task RestoreTheOutlineScrollAsync()
    {
        if (this.Screen.ScrollToRestore is { } offset)
        {
            this.Screen.ScrollRestored();
            await this.Browser.ScrollToAsync(this.outline, offset);
        }
    }

    private Task KeepTheSheetEntryInStepAsync() => SheetHistory.Step(this.Screen.ShownEntry, this.History.CurrentEntry) switch
    {
        HistoryStep.AddSheetEntry => this.History.AddSheetEntryAsync(),
        HistoryStep.AddFileSheetEntry => this.History.AddFileSheetEntryAsync(),
        HistoryStep.StepBack => this.History.GoBackAsync(),
        HistoryStep.Stay => Task.CompletedTask,
    };

    private Task<ScrollOffset> ShownOutlineScrollAsync() =>
        this.Screen.Focus is null ? this.Browser.ScrollOffsetOfAsync(this.outline) : Task.FromResult(ScrollOffset.Top);

    private Task LeavePage()
    {
        this.Reports.Left();
        return this.ActAndRender(this.Screen.LeavePage);
    }

    private Task ReturnToPage(KeyboardReturn keyboard)
    {
        this.Reports.Returned();
        return this.ActAndRender(() => this.Screen.ReturnToPage(keyboard));
    }

    private Task KeyboardChanged(KeyboardInUse keyboard)
    {
        this.Reports.KeyboardChanged(keyboard);
        return this.ActAndRender(() => this.PageKeyboard.Report(keyboard));
    }

    private Task ActAndRender(Action action) => this.InvokeAsync(() =>
    {
        action();
        this.StateHasChanged();
    });

    private void OnLocationChanged(object? sender, LocationChangedEventArgs changed)
    {
        this.Screen.Arrive(FocusAddress.In(changed.Location), this.History.CurrentEntry);
        _ = this.InvokeAsync(this.StateHasChanged);
    }

    private async Task Choose(MoreEntry entry)
    {
        this.Screen.Choose(entry);
        if (this.Screen.AppLogSheet is null)
        {
            await this.Keyboard.MoveToAsync(this.moreButton);
        }
    }

    private async Task OnMenuKey(KeyboardEventArgs pressed)
    {
        switch (PressedKeys.Menu(pressed))
        {
            case MenuKey.ArrowDown:
                this.Screen.HighlightNextEntry();
                break;
            case MenuKey.ArrowUp:
                this.Screen.HighlightPreviousEntry();
                break;
            case MenuKey.Escape:
                this.Screen.CloseMore();
                await this.Keyboard.MoveToAsync(this.moreButton);
                break;
            case MenuKey.Tab:
                this.Screen.CloseMore();
                break;
            case MenuKey.Other:
                break;
        }
    }
}
