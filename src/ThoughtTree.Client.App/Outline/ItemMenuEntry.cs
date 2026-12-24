using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public abstract record ItemMenuEntry
{
    private protected ItemMenuEntry()
    {
    }

    public static ItemMenuEntry Focus { get; } = new FocusEntry();

    public static ItemMenuEntry Export { get; } = new ExportEntry();

    public static ItemMenuEntry Import { get; } = new ImportEntry();

    public abstract TResult Accept<TResult>(IItemMenuEntryVisitor<TResult> visitor);

    internal static ItemMenuEntry OpenLink(LinkTarget target) => new OpenLinkEntry(target);

    private sealed record FocusEntry : ItemMenuEntry
    {
        public override TResult Accept<TResult>(IItemMenuEntryVisitor<TResult> visitor) => visitor.VisitFocus();
    }

    private sealed record OpenLinkEntry(LinkTarget Target) : ItemMenuEntry
    {
        public override TResult Accept<TResult>(IItemMenuEntryVisitor<TResult> visitor) => visitor.VisitOpenLink(this.Target);
    }

    private sealed record ExportEntry : ItemMenuEntry
    {
        public override TResult Accept<TResult>(IItemMenuEntryVisitor<TResult> visitor) => visitor.VisitExport();
    }

    private sealed record ImportEntry : ItemMenuEntry
    {
        public override TResult Accept<TResult>(IItemMenuEntryVisitor<TResult> visitor) => visitor.VisitImport();
    }
}
