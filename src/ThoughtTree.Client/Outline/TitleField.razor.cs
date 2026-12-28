using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class TitleField
{
    private ElementReference input;

    [Parameter]
    [EditorRequired]
    public TitleText Text { get; set; }

    [Parameter]
    [EditorRequired]
    public TitlePlace Place { get; set; }

    [Parameter]
    [EditorRequired]
    public KeyboardHold Hold { get; set; }

    [Parameter]
    public string? WritingMark { get; set; }

    [Parameter]
    public EventCallback<ChangeEventArgs> OnTyped { get; set; }

    [Parameter]
    public EventCallback<KeyboardEventArgs> OnKey { get; set; }

    [Parameter]
    public EventCallback OnLeave { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? InputAttributes { get; set; }

    [Inject]
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private IBrowserPage Page { get; set; } = default!;

    private TitleFieldLook Look => TitleFieldLook.Of(this.Place);

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        switch (this.Hold)
        {
            case KeyboardHold.Held:
                await this.Keyboard.KeepOnAsync(this.input);
                break;
            case KeyboardHold.Free:
                this.Keyboard.Release();
                break;
        }
    }

    private Task OnTitleCommand(TitleCommandEventArgs pressed) => this.Page.ReplaceTextAsync(this.input, pressed.Change);
}
