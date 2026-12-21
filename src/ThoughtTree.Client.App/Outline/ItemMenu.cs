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
        MarkdownReader.FirstLink(note) is { } link ? new Open([ItemMenuEntry.Focus, ItemMenuEntry.OpenLink(link)], 0) : new Open([ItemMenuEntry.Focus], 0);

    internal sealed record Open(IReadOnlyList<ItemMenuEntry> Shown, int HighlightedIndex) : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => this.Shown;

        public override ItemMenuEntry? Highlighted => this.Shown[this.HighlightedIndex];

        public override LinkTarget? LinkToOpen => this.Shown.Select(entry => entry.Match<LinkTarget?>(() => null, link => link)).OfType<LinkTarget>().FirstOrDefault();

        public override bool IsOpen() => true;

        public Open HighlightNext() => this.MovedBy(1);

        public Open HighlightPrevious() => this.MovedBy(-1);

        private Open MovedBy(int step) => this with { HighlightedIndex = (this.HighlightedIndex + step + this.Shown.Count) % this.Shown.Count };
    }

    private sealed record ClosedMenu : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => [];

        public override ItemMenuEntry? Highlighted => null;

        public override LinkTarget? LinkToOpen => null;

        public override bool IsOpen() => false;
    }
}
