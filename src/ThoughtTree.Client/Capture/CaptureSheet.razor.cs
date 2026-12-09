using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Capture;

public sealed partial class CaptureSheet
{
    [Parameter]
    [EditorRequired]
    public CaptureView View { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string Target => this.View.Tree.IsEmpty()
        ? this.View.Inbox.Text
        : this.Texts[OutlineTexts.CaptureTarget, this.View.Inbox.Text, this.View.Tree.Text];

    private Task Close() => this.OnAction.InvokeAsync(this.Screen.CloseCapture);

}
