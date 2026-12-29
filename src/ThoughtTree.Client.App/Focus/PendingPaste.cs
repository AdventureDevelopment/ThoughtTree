using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal abstract record PendingPaste
{
    private protected PendingPaste()
    {
    }

    public static PendingPaste None { get; } = new NoPaste();

    public static PendingPaste Expected { get; } = new ExpectedPaste();

    public abstract PasteQuestion Question { get; }

    public abstract ItemCount Headings { get; }

    public static PendingPaste AskAbout(TextChange change) =>
        PastedHeadings.Of(change.Inserted) is { Items.Count: > 0 } headings ? new Asked(change, headings) : None;

    public abstract bool WaitsForAnswer();

    public abstract PendingPaste AfterWriting(NoteText draft, FocusTrail focus);

    public abstract PendingPaste Answer(Action<Asked> answer);

    public sealed record Asked(TextChange Change, PastedHeadings Pasted) : PendingPaste
    {
        public override PasteQuestion Question => PasteQuestion.Asked;

        public override ItemCount Headings => new(this.Pasted.Items.Count);

        public override bool WaitsForAnswer() => true;

        public override PendingPaste AfterWriting(NoteText draft, FocusTrail focus)
        {
            focus.WriteNote(draft);
            return this;
        }

        public override PendingPaste Answer(Action<Asked> answer)
        {
            answer(this);
            return None;
        }
    }

    private sealed record NoPaste : PendingPaste
    {
        public override PasteQuestion Question => PasteQuestion.NotAsked;

        public override ItemCount Headings => ItemCount.None;

        public override bool WaitsForAnswer() => false;

        public override PendingPaste AfterWriting(NoteText draft, FocusTrail focus)
        {
            focus.WriteNote(draft);
            return this;
        }

        public override PendingPaste Answer(Action<Asked> answer) => this;
    }

    private sealed record ExpectedPaste : PendingPaste
    {
        public override PasteQuestion Question => PasteQuestion.NotAsked;

        public override ItemCount Headings => ItemCount.None;

        public override bool WaitsForAnswer() => false;

        public override PendingPaste AfterWriting(NoteText draft, FocusTrail focus) => focus.Paste(draft) is { } change ? AskAbout(change) : this;

        public override PendingPaste Answer(Action<Asked> answer) => this;
    }
}
