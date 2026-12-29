using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Outline;

public abstract record ItemMenu
{
    private protected ItemMenu()
    {
    }

    public static ItemMenu Closed { get; } = new ClosedMenu();

    public abstract IReadOnlyList<ItemMenuEntry> Entries { get; }

    public abstract ItemMenuEntry? Highlighted { get; }

    public abstract bool IsOpen();

    internal static Open For(NoteText note, IReadOnlyList<IUserCommand> offered, ImportEntryState import)
    {
        IReadOnlyList<ItemMenuEntry> link = MarkdownReader.FirstLink(note) is { } target ? [ItemMenuEntry.OpenLink(target)] : [];
        IReadOnlyList<ItemMenuEntry> importEntry = import switch
        {
            ImportEntryState.Offered => [ItemMenuEntry.Import],
            ImportEntryState.HiddenWhileAdding => [],
        };
        return new(Highlight<ItemMenuEntry>.First([ItemMenuEntry.Focus, .. link, .. offered.Select(ItemMenuEntry.Offered), .. importEntry]));
    }

    internal sealed record Open(Highlight<ItemMenuEntry> Highlight) : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => this.Highlight.Entries;

        public override ItemMenuEntry? Highlighted => this.Highlight.Entry;

        public override bool IsOpen() => true;

        public Open HighlightNext() => new(this.Highlight.Next());

        public Open HighlightPrevious() => new(this.Highlight.Previous());
    }

    private sealed record ClosedMenu : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => [];

        public override ItemMenuEntry? Highlighted => null;

        public override bool IsOpen() => false;
    }
}
