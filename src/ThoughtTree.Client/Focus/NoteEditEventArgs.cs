using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Focus;

public sealed class NoteEditEventArgs : EventArgs
{
    public NoteEditKind Kind { get; set; }

    public string Text { get; set; } = "";

    public int Anchor { get; set; }

    public int Head { get; set; }

    private NoteText Note => new(this.Text);

    private TextRange Selection => new(new TextPosition(this.Anchor), new TextPosition(this.Head));

    public void ApplyTo(OutlineScreen screen, NoteFormatting formatting, INoteEditorView editor)
    {
        switch (this.Kind)
        {
            case NoteEditKind.Focused:
                screen.StartWriting(Writing.Note);
                break;
            case NoteEditKind.Blurred:
                formatting.StopWriting();
                screen.LeaveWriting(Writing.Note);
                return;
            case NoteEditKind.Pasted:
                editor.Typed(this.Note);
                screen.PasteIntoNote();
                screen.WriteNote(this.Note);
                break;
            case NoteEditKind.Typed:
                editor.Typed(this.Note);
                screen.WriteNote(this.Note);
                break;
            case NoteEditKind.Moved:
                break;
        }

        formatting.Report(this.Note, this.Selection);
    }
}
