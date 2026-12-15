using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using FieldWritten = ThoughtTree.Client.App.Focus.Writing;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private const char Caret = '‸';
    private const char SelectionStart = '«';
    private const char SelectionEnd = '»';

    public string? FormattedNote => this.screen.Focus is { } page ? NoteMarkup.Of(page.FormattedNote) : null;

    public string NoteWithSelection => Marked(this.Note ?? "", this.editor.Selection);

    public SecondRow SecondToolbarRow => this.formatting.Toolbar.SecondRow;

    public Device WriteNoteWithSelection(string marked)
    {
        this.screen.StartWriting(FieldWritten.Note);
        var caret = marked.IndexOf(Caret, StringComparison.Ordinal);
        var text = marked.Replace(Caret.ToString(), "", StringComparison.Ordinal).Replace(SelectionStart.ToString(), "", StringComparison.Ordinal).Replace(SelectionEnd.ToString(), "", StringComparison.Ordinal);
        var selection = caret >= 0
            ? TextRange.Cursor(new TextPosition(caret))
            : new TextRange(new TextPosition(marked.IndexOf(SelectionStart, StringComparison.Ordinal)), new TextPosition(marked.IndexOf(SelectionEnd, StringComparison.Ordinal) - 1));
        this.editor.Show(text, selection);
        return this;
    }

    public Task TapFormatAsync(FormattingCommand command) => this.formatting.ApplyAsync(command, new NoteText(this.Note ?? ""));

    public bool ShowsFormatPressed(FormattingCommand command) => this.formatting.Toolbar.PressOf(command) is ToolPress.Pressed;

    public bool ShowsFormatAvailable(FormattingCommand command) => this.formatting.Toolbar.IsAvailable(command);

    public Device ToggleSecondToolbarRow() => this.Do(this.formatting.ToggleSecondRow);

    private static string Marked(string note, TextRange selection)
    {
        var from = Math.Min(selection.Anchor.Offset, selection.Head.Offset);
        var to = Math.Max(selection.Anchor.Offset, selection.Head.Offset);
        return from == to
            ? note.Insert(from, Caret.ToString())
            : note.Insert(to, SelectionEnd.ToString()).Insert(from, SelectionStart.ToString());
    }

    public Device LeaveNoteWriting()
    {
        this.formatting.StopWriting();
        this.screen.LeaveWriting(FieldWritten.Note);
        return this;
    }
}
