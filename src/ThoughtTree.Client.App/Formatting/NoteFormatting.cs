using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed class NoteFormatting
{
    private readonly INoteEditor editor;

    public NoteFormatting(INoteEditor editor) => this.editor = editor;

    public EditorFormats Formats { get; private set; } = EditorFormats.NotWriting;

    public void Report(NoteText text, TextRange selection) => this.Formats = this.Formats.Reported(text, selection);

    public void StopWriting() => this.Formats = EditorFormats.NotWriting;

    public void ToggleSecondRow() => this.Formats = this.Formats.WithSecondRowToggled();

    public Task ApplyAsync(FormattingCommand command, NoteText note) => ToolUse.Of(command).ApplyAsync(this.editor, this.Formats, note);
}
