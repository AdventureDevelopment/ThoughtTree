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
    public EditorFormats Formats { get; set; } = EditorFormats.NotWriting;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string SecondRowMark => this.Formats.Row switch
    {
        SecondRow.Open => "open",
        SecondRow.Closed => "closed",
    };

    private string Expanded => this.Formats.Row switch
    {
        SecondRow.Open => Aria.True,
        SecondRow.Closed => Aria.False,
    };

    private string ExpandDrawing => this.Formats.Row switch
    {
        SecondRow.Open => Drawings.ExpandedMark,
        SecondRow.Closed => Drawings.CollapsedMark,
    };

    private Task Apply(FormattingCommand command) => this.OnApply.InvokeAsync(command);

    private Task ToggleSecondRow() => this.OnToggleSecondRow.InvokeAsync();
}
