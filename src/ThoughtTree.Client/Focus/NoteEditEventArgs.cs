using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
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

    private NoteReport Report => this.Kind switch
    {
        NoteEditKind.Focused => new NoteReport.Focused(this.Note, this.Selection),
        NoteEditKind.Blurred => new NoteReport.Blurred(),
        NoteEditKind.Typed => new NoteReport.Typed(this.Note, this.Selection),
        NoteEditKind.Pasted => new NoteReport.Pasted(this.Note, this.Selection),
        NoteEditKind.Moved => new NoteReport.Moved(this.Note, this.Selection),
    };

    public void ApplyTo(OutlineScreen screen, NoteFormatting formatting, INoteEditorView editor)
    {
        switch (this.Kind)
        {
            case NoteEditKind.Typed or NoteEditKind.Pasted:
                editor.Typed(this.Note);
                break;
            case NoteEditKind.Moved or NoteEditKind.Focused or NoteEditKind.Blurred:
                break;
        }

        formatting.Report(screen, this.Report);
    }
}
