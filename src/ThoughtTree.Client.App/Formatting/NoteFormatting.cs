using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed class NoteFormatting
{
    private readonly INoteEditor editor;

    public NoteFormatting(INoteEditor editor) => this.editor = editor;

    public NoteToolbarState Toolbar { get; private set; } = NoteToolbarState.NotWriting;

    public void Report(NoteText text, TextRange selection) => this.Toolbar = this.Toolbar.Reported(text, selection);

    public void StopWriting() => this.Toolbar = NoteToolbarState.NotWriting;

    public void ToggleSecondRow() => this.Toolbar = this.Toolbar.WithSecondRowToggled();

    public Task ApplyAsync(FormattingCommand command, NoteText note) => ToolUse.Of(command).ApplyAsync(this.editor, this.Toolbar, note);
}
