using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public abstract record EditorFormats
{
    private protected EditorFormats()
    {
    }

    public static EditorFormats NotWriting { get; } = new NotWritingNote();

    public abstract SecondRow Row { get; }

    public abstract bool IsPressed(FormattingCommand command);

    public abstract bool IsAvailable(FormattingCommand command);

    internal abstract EditorFormats Reported(NoteText text, TextRange selection);

    internal abstract EditorFormats WithSecondRowToggled();

    internal abstract EditorChange? Change(FormattingCommand command, NoteText note);

    private sealed record NotWritingNote : EditorFormats
    {
        public override SecondRow Row => SecondRow.Closed;

        public override bool IsPressed(FormattingCommand command) => false;

        public override bool IsAvailable(FormattingCommand command) => false;

        internal override EditorFormats Reported(NoteText text, TextRange selection) => new InNote(text, selection, SecondRow.Closed);

        internal override EditorFormats WithSecondRowToggled() => this;

        internal override EditorChange? Change(FormattingCommand command, NoteText note) => null;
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

        public override bool IsPressed(FormattingCommand command) => this.active.Contains(command);

        public override bool IsAvailable(FormattingCommand command) => command switch
        {
            FormattingCommand.Indent or FormattingCommand.Outdent => this.IsPressed(FormattingCommand.BulletList) || this.IsPressed(FormattingCommand.NumberedList),
            FormattingCommand.Undo or FormattingCommand.Redo or FormattingCommand.Bold or FormattingCommand.Italic or FormattingCommand.Strikethrough
                or FormattingCommand.Code or FormattingCommand.Heading or FormattingCommand.BulletList or FormattingCommand.NumberedList
                or FormattingCommand.Quote or FormattingCommand.Table or FormattingCommand.WebLink or FormattingCommand.Divider => true,
        };

        internal override EditorFormats Reported(NoteText text, TextRange selection) => new InNote(text, selection, this.row);

        internal override EditorFormats WithSecondRowToggled() => new InNote(this.selection, this.row switch
        {
            SecondRow.Open => SecondRow.Closed,
            SecondRow.Closed => SecondRow.Open,
        }, this.active);

        internal override EditorChange? Change(FormattingCommand command, NoteText note) =>
            this.IsAvailable(command) ? MarkerInsertion.For(command, note.Text, this.selection) : null;
    }
}
