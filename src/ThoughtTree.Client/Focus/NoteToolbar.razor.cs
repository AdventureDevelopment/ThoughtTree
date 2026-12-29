using ThoughtTree.Client.General;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class NoteToolbar
{
    [Parameter]
    [EditorRequired]
    public EventCallback OnDone { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<FormattingCommand> OnApply { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnToggleSecondRow { get; set; }

    [Parameter]
    [EditorRequired]
    public NoteToolbarState Toolbar { get; set; } = NoteToolbarState.NotWriting;

    [Inject]
    private IStringLocalizer<NoteToolbarTexts> Texts { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> PageTexts { get; set; } = default!;

    private string SecondRowMark => this.Toolbar.SecondRow switch
    {
        SecondRow.Open => "open",
        SecondRow.Closed => "closed",
    };

    private string Expanded => this.Toolbar.SecondRow switch
    {
        SecondRow.Open => Aria.True,
        SecondRow.Closed => Aria.False,
    };

    private string ExpandDrawing => this.Toolbar.SecondRow switch
    {
        SecondRow.Open => Drawings.ExpandedMark,
        SecondRow.Closed => Drawings.CollapsedMark,
    };

    private Task Apply(FormattingCommand command) => this.OnApply.InvokeAsync(command);

    private Task ToggleSecondRow() => this.OnToggleSecondRow.InvokeAsync();
}
