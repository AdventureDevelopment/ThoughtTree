using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class ItemMenuButton
{
    [Parameter]
    [EditorRequired]
    public ItemMenu Menu { get; set; }

    [Parameter]
    [EditorRequired]
    public TapFocus Tap { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnOpen { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private Dictionary<string, object> Attributes => new()
    {
        ["class"] = "item-menu-button",
        ["data-testid"] = TestIds.ItemMenuButton,
        ["tabindex"] = "-1",
        ["aria-label"] = this.Texts[OutlineTexts.ItemMenu].Value,
        ["aria-haspopup"] = "menu",
        ["aria-expanded"] = this.AriaExpanded,
    };

    private string AriaExpanded => this.Menu switch
    {
        ItemMenu.Open => Aria.True,
        ItemMenu.Closed => Aria.False,
    };
}
