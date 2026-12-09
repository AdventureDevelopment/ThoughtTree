using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class EditingToolbar
{
    [Parameter]
    [EditorRequired]
    public ToolbarPlace Place { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string ToolbarClass => this.Place switch
    {
        ToolbarPlace.Outline => "editing-toolbar",
        ToolbarPlace.CaptureSheet => "editing-toolbar capture-toolbar",
    };

    private string TestId => this.Place switch
    {
        ToolbarPlace.Outline => TestIds.EditingToolbar,
        ToolbarPlace.CaptureSheet => TestIds.CaptureToolbar,
    };

    private Task Outdent() => this.OnAction.InvokeAsync(this.Screen.Outdent);

    private Task Indent() => this.OnAction.InvokeAsync(this.Screen.Indent);

    private Task MoveUp() => this.OnAction.InvokeAsync(this.Screen.MoveUp);

    private Task MoveDown() => this.OnAction.InvokeAsync(this.Screen.MoveDown);

    private Task Done() => this.OnAction.InvokeAsync(this.Screen.Done);
}
