using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public abstract record ItemMenuEntry
{
    private protected ItemMenuEntry()
    {
    }

    public static ItemMenuEntry Focus { get; } = new FocusEntry();

    public abstract TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink);

    internal static ItemMenuEntry OpenLink(LinkTarget target) => new OpenLinkEntry(target);

    private sealed record FocusEntry : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink) => focus();
    }

    private sealed record OpenLinkEntry(LinkTarget Target) : ItemMenuEntry
    {
        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink) => openLink(this.Target);
    }
}
