using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Components.Routing;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Focus;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlinePage : IDisposable
{
    private ElementReference moreButton;
    private ElementReference outline;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IBrowserPage Browser { get; set; } = default!;

    private bool IsMoreOpen => this.Screen.More switch
    {
        MoreMenu.Open => true,
        MoreMenu.Closed => false,
    };

    private bool IsFocused => this.Screen.Focus is not null;

    private FocusPage FocusedPage => this.Screen.Focus ?? throw new InvalidOperationException("No thought is focused.");

    private string AriaMoreExpanded => this.IsMoreOpen ? Aria.True : Aria.False;

    public void Dispose() => this.Navigation.LocationChanged -= this.OnLocationChanged;

    protected override void OnInitialized()
    {
        this.Navigation.LocationChanged += this.OnLocationChanged;
        this.Screen.ShowFocus(FocusAddress.In(this.Navigation.Uri));
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.Focus is null && this.Screen.ScrollToRestore is { } offset)
        {
            this.Screen.ScrollRestored();
            await this.Browser.ScrollToAsync(this.outline, offset);
        }
    }

    private static void Act(Action action) => action();

    private async Task FocusSelected()
    {
        var returnScroll = this.Screen.Focus is null ? await this.Browser.ScrollOffsetOfAsync(this.outline) : ScrollOffset.Top;
        this.Screen.FocusSelected(returnScroll);
        if (this.Screen.Focus is { } page)
        {
            this.Navigation.NavigateTo(FocusAddress.Of(this.Navigation, page.Key));
        }
    }

    private async Task GoBack() => await this.Browser.GoBackAsync();

    private void OnLocationChanged(object? sender, LocationChangedEventArgs changed)
    {
        this.Screen.ShowFocus(FocusAddress.In(changed.Location));
        _ = this.InvokeAsync(this.StateHasChanged);
    }

    private async Task Choose(MoreEntry entry)
    {
        this.Screen.Choose(entry);
        await KeyboardFocus.MoveToAsync(this.moreButton);
    }

    private async Task OnMenuKey(KeyboardEventArgs pressed)
    {
        switch (PressedKeys.Menu(pressed))
        {
            case MenuKey.ArrowDown:
                this.Screen.HighlightNextMoreEntry();
                break;
            case MenuKey.ArrowUp:
                this.Screen.HighlightPreviousMoreEntry();
                break;
            case MenuKey.Escape:
                this.Screen.CloseMore();
                await KeyboardFocus.MoveToAsync(this.moreButton);
                break;
            case MenuKey.Tab:
                this.Screen.CloseMore();
                break;
            case MenuKey.Other:
                break;
        }
    }
}
