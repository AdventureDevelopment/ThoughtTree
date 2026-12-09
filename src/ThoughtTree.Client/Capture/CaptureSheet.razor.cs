using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Capture;

public sealed partial class CaptureSheet
{
    private const string TargetSeparator = " · ";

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

    private string Target => this.Screen.TreeName.Text.Length == 0
        ? this.View.Inbox.Text
        : this.View.Inbox.Text + TargetSeparator + this.Screen.TreeName.Text;

    private Task Close() => this.OnAction.InvokeAsync(this.Screen.CloseCapture);

    private Task Outdent() => this.OnAction.InvokeAsync(this.Screen.Outdent);

    private Task Indent() => this.OnAction.InvokeAsync(this.Screen.Indent);

    private Task Done() => this.OnAction.InvokeAsync(this.Screen.Done);
}
