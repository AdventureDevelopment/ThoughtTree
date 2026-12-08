using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class MoreMenuEntry
{
    private ElementReference entryElement;

    [Parameter]
    [EditorRequired]
    public MoreEntry Entry { get; set; }

    [Parameter]
    public EventCallback OnChoose { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string Text => this.Entry switch
    {
        MoreEntry.CollapseAll => OutlineTexts.CollapseAll,
        MoreEntry.ExpandAll => OutlineTexts.ExpandAll,
    };

    private Mark Mark => this.Entry switch
    {
        MoreEntry.CollapseAll => Mark.Collapsed,
        MoreEntry.ExpandAll => Mark.Expanded,
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.HighlightedMoreEntry == this.Entry)
        {
            await this.Keyboard.KeepOnAsync(this.entryElement);
        }
        else
        {
            this.Keyboard.Release();
        }
    }
}
