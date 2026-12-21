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

    internal static ItemMenu OpenWith(LinkTarget? link) =>
        new OpenMenu(link is { } target ? [ItemMenuEntry.Focus, ItemMenuEntry.OpenLink(target)] : [ItemMenuEntry.Focus], 0);

    internal abstract ItemMenu HighlightNext();

    internal abstract ItemMenu HighlightPrevious();

    private sealed record ClosedMenu : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => [];

        public override ItemMenuEntry? Highlighted => null;

        public override LinkTarget? LinkToOpen => null;

        public override bool IsOpen() => false;

        internal override ItemMenu HighlightNext() => this;

        internal override ItemMenu HighlightPrevious() => this;
    }

    private sealed record OpenMenu(IReadOnlyList<ItemMenuEntry> Shown, int HighlightedIndex) : ItemMenu
    {
        public override IReadOnlyList<ItemMenuEntry> Entries => this.Shown;

        public override ItemMenuEntry? Highlighted => this.Shown[this.HighlightedIndex];

        public override LinkTarget? LinkToOpen => this.Shown.Select(entry => entry.Link).OfType<LinkTarget>().FirstOrDefault();

        public override bool IsOpen() => true;

        internal override ItemMenu HighlightNext() => this.MovedBy(1);

        internal override ItemMenu HighlightPrevious() => this.MovedBy(-1);

        private OpenMenu MovedBy(int step) => this with { HighlightedIndex = (this.HighlightedIndex + step + this.Shown.Count) % this.Shown.Count };
    }
}
