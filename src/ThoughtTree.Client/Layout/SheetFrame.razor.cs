using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Layout;

public sealed partial class SheetFrame
{
    public const string HeadingSection = "sheet-heading";

    private const string TitleId = "sheet-title";

    private ElementReference sheet;

    [Parameter]
    public string Title { get; set; } = "";

    [Parameter]
    public RenderFragment? Heading { get; set; }

    [Parameter]
    [EditorRequired]
    public string TestId { get; set; } = "";

    [Parameter]
    [EditorRequired]
    public EventCallback OnClose { get; set; }

    [Parameter]
    [EditorRequired]
    public RenderFragment ChildContent { get; set; } = default!;

    [Inject]
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SheetTexts> Texts { get; set; } = default!;

    protected override Task OnAfterRenderAsync(bool firstRender) => this.Keyboard.KeepOnAsync(this.sheet);

    private Task OnKey(KeyboardEventArgs pressed) => PressedKeys.Focus(pressed) switch
    {
        FocusKey.Escape => this.OnClose.InvokeAsync(),
        FocusKey.Other => Task.CompletedTask,
    };
}
