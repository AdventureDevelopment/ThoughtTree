using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed class FakeNoteEditor(OutlineScreen screen) : INoteEditor
{
    private readonly OutlineScreen screen = screen;
    private NoteFormatting? formatting;

    public TextRange Selection { get; private set; }

    public void ReportTo(NoteFormatting reported) => this.formatting = reported;

    public void Show(string text, TextRange selection)
    {
        this.Selection = selection;
        this.screen.WriteNote(new NoteText(text));
        this.formatting!.Report(new NoteText(text), selection);
    }

    public Task ChangeAsync(EditorChange change)
    {
        var text = this.screen.Focus!.Note.Text;
        this.Show(text[..change.From.Offset] + change.Inserted.Text + text[change.To.Offset..], change.Selection);
        return Task.CompletedTask;
    }

    public Task UndoTypingAsync() => Task.CompletedTask;

    public Task RedoTypingAsync() => Task.CompletedTask;
}
