using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class NoteTool
{
    [Parameter]
    [EditorRequired]
    public FormattingCommand Command { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<FormattingCommand> OnApply { get; set; }

    [Parameter]
    [EditorRequired]
    public NoteToolbarState Toolbar { get; set; } = NoteToolbarState.NotWriting;

    [Inject]
    private IStringLocalizer<NoteToolbarTexts> Texts { get; set; } = default!;

    private string TestId => TestIds.NoteTool(this.Command);

    private string Label => this.Texts[NoteToolbarTexts.KeyOf(this.Command)];

    private string? Pressed => this.Toolbar.PressOf(this.Command) switch
    {
        ToolPress.Pressed => Aria.True,
        ToolPress.NotPressed => Aria.False,
        ToolPress.NotAToggle => null,
    };

    private string? Unavailable => this.Toolbar.IsAvailable(this.Command) ? null : Aria.True;

    private Task Apply() => this.OnApply.InvokeAsync(this.Command);
}
