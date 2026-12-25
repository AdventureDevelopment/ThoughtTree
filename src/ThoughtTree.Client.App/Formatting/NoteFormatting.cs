using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed class NoteFormatting
{
    private readonly INoteEditor editor;
    private readonly ActionLog log;

    public NoteFormatting(INoteEditor editor, ActionLog log)
    {
        this.editor = editor;
        this.log = log;
    }

    public NoteToolbarState Toolbar { get; private set; } = NoteToolbarState.NotWriting;

    public void Report(OutlineScreen screen, NoteReport report) => report.ApplyTo(screen, this);

    public void StopWriting() => this.Toolbar = NoteToolbarState.NotWriting;

    public void ToggleSecondRow()
    {
        this.log.Did();
        this.Toolbar = this.Toolbar.WithSecondRowToggled();
    }

    public Task ApplyAsync(FormattingCommand command, NoteText note)
    {
        this.log.Did();
        return ToolUse.Of(command).ApplyAsync(this.editor, this.Toolbar, note);
    }

    internal void ReadFormats(NoteText text, TextRange selection) => this.Toolbar = this.Toolbar.Reported(text, selection);
}
