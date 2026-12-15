using System.Collections.Immutable;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public abstract record EditorFormats
{
    private protected EditorFormats()
    {
    }

    public static EditorFormats NotWriting { get; } = new NotWritingNote();

    public abstract SecondRow Row { get; }

    public abstract ToolPress PressOf(FormattingCommand command);

    public abstract bool IsAvailable(FormattingCommand command);

    internal abstract EditorFormats Reported(NoteText text, TextRange selection);

    internal abstract EditorFormats WithSecondRowToggled();

    internal abstract EditorChange? Change(ToolUse use, MarkerCommand marker, NoteText note);

    private sealed record NotWritingNote : EditorFormats
    {
        public override SecondRow Row => SecondRow.Closed;

        public override ToolPress PressOf(FormattingCommand command) => ToolUse.Of(command).PressIn(ImmutableHashSet<FormattingCommand>.Empty);

        public override bool IsAvailable(FormattingCommand command) => false;

        internal override EditorFormats Reported(NoteText text, TextRange selection) => new InNote(text, selection, SecondRow.Closed);

        internal override EditorFormats WithSecondRowToggled() => this;

        internal override EditorChange? Change(ToolUse use, MarkerCommand marker, NoteText note) => null;
    }

    private sealed record InNote : EditorFormats
    {
        private readonly TextRange selection;
        private readonly SecondRow row;
        private readonly IReadOnlySet<FormattingCommand> active;

        public InNote(NoteText note, TextRange selection, SecondRow row)
            : this(selection, row, MarkdownReader.FormatsAt(note.Text, selection))
        {
        }

        private InNote(TextRange selection, SecondRow row, IReadOnlySet<FormattingCommand> active)
        {
            this.selection = selection;
            this.row = row;
            this.active = active;
        }

        public override SecondRow Row => this.row;

        public override ToolPress PressOf(FormattingCommand command) => ToolUse.Of(command).PressIn(this.active);

        public override bool IsAvailable(FormattingCommand command) => ToolUse.Of(command).IsAvailableIn(this.active);

        internal override EditorFormats Reported(NoteText text, TextRange selection) => new InNote(text, selection, this.row);

        internal override EditorFormats WithSecondRowToggled() => new InNote(this.selection, this.row switch
        {
            SecondRow.Open => SecondRow.Closed,
            SecondRow.Closed => SecondRow.Open,
        }, this.active);

        internal override EditorChange? Change(ToolUse use, MarkerCommand marker, NoteText note) =>
            use.IsAvailableIn(this.active) ? MarkerInsertion.For(marker, note.Text, this.selection) : null;
    }
}
