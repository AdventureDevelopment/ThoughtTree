using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

internal abstract record ToolUse
{
    private protected ToolUse()
    {
    }

    public static ToolUse Of(FormattingCommand command) => command switch
    {
        FormattingCommand.Undo => new TypingHistory(editor => editor.UndoTypingAsync()),
        FormattingCommand.Redo => new TypingHistory(editor => editor.RedoTypingAsync()),
        FormattingCommand.Bold => new Toggle(command, MarkerCommand.Bold),
        FormattingCommand.Italic => new Toggle(command, MarkerCommand.Italic),
        FormattingCommand.Strikethrough => new Toggle(command, MarkerCommand.Strikethrough),
        FormattingCommand.Code => new Toggle(command, MarkerCommand.Code),
        FormattingCommand.Heading => new Toggle(command, MarkerCommand.Heading),
        FormattingCommand.BulletList => new Toggle(command, MarkerCommand.BulletList),
        FormattingCommand.NumberedList => new Toggle(command, MarkerCommand.NumberedList),
        FormattingCommand.Quote => new Toggle(command, MarkerCommand.Quote),
        FormattingCommand.Outdent => new ListLineAction(MarkerCommand.Outdent),
        FormattingCommand.Indent => new ListLineAction(MarkerCommand.Indent),
        FormattingCommand.Table => new Insertion(MarkerCommand.Table),
        FormattingCommand.WebLink => new Insertion(MarkerCommand.WebLink),
        FormattingCommand.Divider => new Insertion(MarkerCommand.Divider),
    };

    public abstract ToolPress PressIn(IReadOnlySet<FormattingCommand> active);

    public abstract bool IsAvailableIn(IReadOnlySet<FormattingCommand> active);

    public abstract Task ApplyAsync(INoteEditor editor, NoteToolbarState formats, NoteText note);

    private sealed record TypingHistory(Func<INoteEditor, Task> Step) : ToolUse
    {
        public override ToolPress PressIn(IReadOnlySet<FormattingCommand> active) => ToolPress.NotAToggle;

        public override bool IsAvailableIn(IReadOnlySet<FormattingCommand> active) => true;

        public override Task ApplyAsync(INoteEditor editor, NoteToolbarState formats, NoteText note) => this.Step(editor);
    }

    private abstract record Marking : ToolUse
    {
        private protected Marking(MarkerCommand marker)
        {
            this.Marker = marker;
        }

        public MarkerCommand Marker { get; }

        public override Task ApplyAsync(INoteEditor editor, NoteToolbarState formats, NoteText note) =>
            formats.Change(this, this.Marker, note) is { } change ? editor.ChangeAsync(change) : Task.CompletedTask;
    }

    private sealed record Toggle(FormattingCommand Command, MarkerCommand Marker) : Marking(Marker)
    {
        public override ToolPress PressIn(IReadOnlySet<FormattingCommand> active) =>
            active.Contains(this.Command) ? ToolPress.Pressed : ToolPress.NotPressed;

        public override bool IsAvailableIn(IReadOnlySet<FormattingCommand> active) => true;
    }

    private sealed record ListLineAction(MarkerCommand Marker) : Marking(Marker)
    {
        public override ToolPress PressIn(IReadOnlySet<FormattingCommand> active) => ToolPress.NotAToggle;

        public override bool IsAvailableIn(IReadOnlySet<FormattingCommand> active) =>
            active.Contains(FormattingCommand.BulletList) || active.Contains(FormattingCommand.NumberedList);
    }

    private sealed record Insertion(MarkerCommand Marker) : Marking(Marker)
    {
        public override ToolPress PressIn(IReadOnlySet<FormattingCommand> active) => ToolPress.NotAToggle;

        public override bool IsAvailableIn(IReadOnlySet<FormattingCommand> active) => true;
    }
}
