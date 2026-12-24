using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private const char Caret = '‸';
    private const char SelectionStart = '«';
    private const char SelectionEnd = '»';

    public string? FormattedNote => this.screen.Focus is { } page ? NoteMarkup.Of(page.FormattedNote) : null;

    public string? NoteReadAsText => this.screen.Focus is { } page ? NoteMarkup.TextOf(page.FormattedNote) : null;

    public string NoteWithSelection => WithSelectionMarks(this.Note ?? "", this.editor.Selection);

    public SecondRow SecondToolbarRow => this.formatting.Toolbar.SecondRow;

    public Device WriteNoteWithSelection(string marked)
    {
        this.StartWritingNote();
        var (text, selection) = Unmarked(marked);
        this.editor.Show(text, selection);
        return this;
    }

    public Task TapFormatAsync(FormattingCommand command) => this.formatting.ApplyAsync(command, new NoteText(this.Note ?? ""));

    public bool ShowsFormatPressed(FormattingCommand command) => this.formatting.Toolbar.PressOf(command) is ToolPress.Pressed;

    public bool ShowsFormatAvailable(FormattingCommand command) => this.formatting.Toolbar.IsAvailable(command);

    public Device ToggleSecondToolbarRow() => this.Do(this.formatting.ToggleSecondRow);

    public Device LeaveNoteWriting() => this.LeaveNote();

    private static (string Text, TextRange Selection) Unmarked(string marked)
    {
        var caret = marked.IndexOf(Caret, StringComparison.Ordinal);
        var text = marked.Replace(Caret.ToString(), "", StringComparison.Ordinal).Replace(SelectionStart.ToString(), "", StringComparison.Ordinal).Replace(SelectionEnd.ToString(), "", StringComparison.Ordinal);
        var selection = caret >= 0
            ? TextRange.Cursor(new TextPosition(caret))
            : new TextRange(new TextPosition(marked.IndexOf(SelectionStart, StringComparison.Ordinal)), new TextPosition(marked.IndexOf(SelectionEnd, StringComparison.Ordinal) - 1));
        return (text, selection);
    }

    private static string WithSelectionMarks(string note, TextRange selection)
    {
        var from = Math.Min(selection.Anchor.Offset, selection.Head.Offset);
        var to = Math.Max(selection.Anchor.Offset, selection.Head.Offset);
        return from == to
            ? note.Insert(from, Caret.ToString())
            : note.Insert(to, SelectionEnd.ToString()).Insert(from, SelectionStart.ToString());
    }
}
