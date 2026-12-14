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
    public EditorFormats Formats { get; set; } = EditorFormats.NotWriting;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string TestId => TestIds.NoteTool(this.Command);

    private string Label => this.Texts[OutlineTexts.KeyOf(this.Command)];

    private string? Pressed => this.Command switch
    {
        FormattingCommand.Bold or FormattingCommand.Italic or FormattingCommand.Strikethrough or FormattingCommand.Code
            or FormattingCommand.Heading or FormattingCommand.BulletList or FormattingCommand.NumberedList or FormattingCommand.Quote =>
            this.Formats.IsPressed(this.Command) ? Aria.True : Aria.False,
        FormattingCommand.Undo or FormattingCommand.Redo or FormattingCommand.Outdent or FormattingCommand.Indent
            or FormattingCommand.Table or FormattingCommand.WebLink or FormattingCommand.Divider => null,
    };

    private string? Unavailable => this.Formats.IsAvailable(this.Command) ? null : Aria.True;

    private Task Apply() => this.OnApply.InvokeAsync(this.Command);
}
