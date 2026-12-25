using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Diagnostics;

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

    [Inject]
    private IStringLocalizer<AppLogTexts> AppLogWords { get; set; } = default!;

    private MoreEntryLook Look => MoreEntryLook.Of(this.Entry);

    private string Words => this.Entry switch
    {
        MoreEntry.CollapseAll => this.Texts[OutlineTexts.CollapseAll],
        MoreEntry.ExpandAll => this.Texts[OutlineTexts.ExpandAll],
        MoreEntry.AppLog => this.AppLogWords[AppLogTexts.AppLog],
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
