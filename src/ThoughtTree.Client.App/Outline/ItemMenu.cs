using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public abstract record ItemMenu
{
    private protected ItemMenu()
    {
    }

    public static ItemMenu Closed { get; } = new ClosedMenu();

    public abstract IReadOnlyList<ItemMenuEntry> Entries { get; }

    public abstract ItemMenuEntry? Highlighted { get; }

    public abstract LinkTarget? LinkToOpen { get; }

    public abstract bool IsOpen();

    internal static Open For(NoteText note) =>
        new(Highlight<ItemMenuEntry>.First(MarkdownReader.FirstLink(note) is { } link ? [ItemMenuEntry.Focus, ItemMenuEntry.OpenLink(link)] : [ItemMenuEntry.Focus]));

    internal sealed record Open(Highlight<ItemMenuEntry> Highlight) : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => this.Highlight.Entries;

        public override ItemMenuEntry? Highlighted => this.Highlight.Entry;

        public override LinkTarget? LinkToOpen => this.Entries.Select(entry => entry.Match<LinkTarget?>(() => null, link => link)).OfType<LinkTarget>().FirstOrDefault();

        public override bool IsOpen() => true;

        public Open HighlightNext() => new(this.Highlight.Next());

        public Open HighlightPrevious() => new(this.Highlight.Previous());
    }

    private sealed record ClosedMenu : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => [];

        public override ItemMenuEntry? Highlighted => null;

        public override LinkTarget? LinkToOpen => null;

        public override bool IsOpen() => false;
    }
}
