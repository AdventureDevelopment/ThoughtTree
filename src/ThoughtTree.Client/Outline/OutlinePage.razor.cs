using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlinePage
{
    private const string AriaTrue = "true";
    private const string AriaFalse = "false";

    private ElementReference moreButton;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private bool IsMoreOpen => this.Screen.More switch
    {
        MoreMenu.Open => true,
        MoreMenu.Closed => false,
    };

    private string AriaMoreExpanded => this.IsMoreOpen ? AriaTrue : AriaFalse;

    private static void Act(Action action) => action();

    private async Task Choose(MoreEntry entry)
    {
        this.Screen.Choose(entry);
        await this.moreButton.FocusAsync();
    }

    private async Task OnMenuKey(KeyboardEventArgs pressed)
    {
        switch (PressedKeys.Menu(pressed))
        {
            case MenuKey.ArrowDown:
                this.Screen.FocusNextMoreEntry();
                break;
            case MenuKey.ArrowUp:
                this.Screen.FocusPreviousMoreEntry();
                break;
            case MenuKey.Escape:
                this.Screen.CloseMore();
                await this.moreButton.FocusAsync();
                break;
            case MenuKey.Tab:
                this.Screen.CloseMore();
                break;
            case MenuKey.Other:
                break;
        }
    }
}
