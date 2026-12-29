using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public abstract record NoteReport
{
    private protected NoteReport()
    {
    }

    internal abstract void ApplyTo(OutlineScreen screen, NoteFormatting formatting);

    public sealed record Focused(NoteText Note, TextRange Selection) : NoteReport
    {
        internal override void ApplyTo(OutlineScreen screen, NoteFormatting formatting)
        {
            screen.StartWriting(Writing.Note);
            formatting.ReadFormats(this.Note, this.Selection);
        }
    }

    public sealed record Blurred : NoteReport
    {
        internal override void ApplyTo(OutlineScreen screen, NoteFormatting formatting)
        {
            formatting.StopWriting();
            screen.LeaveWriting(Writing.Note);
        }
    }

    public sealed record Typed(NoteText Note, TextRange Selection) : NoteReport
    {
        internal override void ApplyTo(OutlineScreen screen, NoteFormatting formatting)
        {
            screen.WriteNote(this.Note);
            formatting.ReadFormats(this.Note, this.Selection);
        }
    }

    public sealed record Pasted(NoteText Note, TextRange Selection) : NoteReport
    {
        internal override void ApplyTo(OutlineScreen screen, NoteFormatting formatting)
        {
            screen.PasteIntoNote();
            screen.WriteNote(this.Note);
            formatting.ReadFormats(this.Note, this.Selection);
        }
    }

    public sealed record Moved(NoteText Note, TextRange Selection) : NoteReport
    {
        internal override void ApplyTo(OutlineScreen screen, NoteFormatting formatting) => formatting.ReadFormats(this.Note, this.Selection);
    }
}
