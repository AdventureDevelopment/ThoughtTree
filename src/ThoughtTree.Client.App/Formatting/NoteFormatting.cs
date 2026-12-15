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

    public Task ApplyAsync(FormattingCommand command, NoteText note) => command switch
    {
        FormattingCommand.Undo => this.editor.UndoTypingAsync(),
        FormattingCommand.Redo => this.editor.RedoTypingAsync(),
        FormattingCommand.Bold or FormattingCommand.Italic or FormattingCommand.Strikethrough or FormattingCommand.Code
            or FormattingCommand.Heading or FormattingCommand.BulletList or FormattingCommand.NumberedList or FormattingCommand.Quote
            or FormattingCommand.Outdent or FormattingCommand.Indent or FormattingCommand.Table or FormattingCommand.WebLink
            or FormattingCommand.Divider => this.Formats.Change(command, note) is { } change ? this.editor.ChangeAsync(change) : Task.CompletedTask,
    };
}
