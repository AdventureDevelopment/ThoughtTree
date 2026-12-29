using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed class NoteFormatting
{
    private readonly INoteEditor editor;
    private readonly FeatureLog log;

    public NoteFormatting(INoteEditor editor, FeatureLog log)
    {
        this.editor = editor;
        this.log = log;
    }

    public NoteToolbarState Toolbar { get; private set; } = NoteToolbarState.NotWriting;

    public void Report(OutlineScreen screen, NoteReport report) => report.ApplyTo(screen, this);

    public void StopWriting() => this.Toolbar = NoteToolbarState.NotWriting;

    public void ToggleSecondRow()
    {
        this.log.Did(FormattingLines.ToggleTools);
        this.Toolbar = this.Toolbar.WithSecondRowToggled();
    }

    public Task ApplyAsync(FormattingCommand command, NoteText note)
    {
        this.log.Did(FormattingLines.Of(command));
        return ToolUse.Of(command).ApplyAsync(this.editor, this.Toolbar, note);
    }

    internal void ReadFormats(NoteText text, TextRange selection) => this.Toolbar = this.Toolbar.Reported(text, selection);
}
