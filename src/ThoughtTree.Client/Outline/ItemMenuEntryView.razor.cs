using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Focus;

namespace ThoughtTree.Client.Outline;

public sealed partial class ItemMenuEntryView
{
    private ElementReference entryElement;

    [Parameter]
    [EditorRequired]
    public ItemMenuEntry Entry { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public KeyboardHold Hold { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnChoose { get; set; }

    [Inject]
    private OfferedLooks Offered { get; set; } = default!;

    [Inject]
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private ItemMenuEntryLook Look => ItemMenuEntryLook.Of(this.Entry, this.Offered);

    private LinkAnchor? Anchor => this.Look.Link is { } link ? LinkAnchor.To(link, this.Navigation) : null;

    private bool OpensLink => this.Anchor is not null;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        switch (this.Hold)
        {
            case KeyboardHold.Held:
                await this.Keyboard.KeepOnAsync(this.entryElement);
                break;
            case KeyboardHold.Free:
                this.Keyboard.Release();
                break;
        }
    }
}
