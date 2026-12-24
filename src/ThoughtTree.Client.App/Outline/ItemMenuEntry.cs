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

    public abstract TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink, Func<TResult> exportBranch, Func<TResult> importFile);

    internal static ItemMenuEntry OpenLink(LinkTarget target) => new OpenLinkEntry(target);

    private sealed record FocusEntry : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink, Func<TResult> exportBranch, Func<TResult> importFile) => focus();
    }

    private sealed record OpenLinkEntry(LinkTarget Target) : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink, Func<TResult> exportBranch, Func<TResult> importFile) => openLink(this.Target);
    }

    private sealed record ExportEntry : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink, Func<TResult> exportBranch, Func<TResult> importFile) => exportBranch();
    }

    private sealed record ImportEntry : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink, Func<TResult> exportBranch, Func<TResult> importFile) => importFile();
    }
}
