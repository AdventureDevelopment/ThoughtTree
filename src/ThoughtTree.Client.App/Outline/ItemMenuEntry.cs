using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public abstract record ItemMenuEntry
{
    private protected ItemMenuEntry()
    {
    }

    public static ItemMenuEntry Focus { get; } = new FocusEntry();

    internal abstract LinkTarget? Link { get; }

    public abstract TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink);

    internal static ItemMenuEntry OpenLink(LinkTarget target) => new OpenLinkEntry(target);

    private sealed record FocusEntry : ItemMenuEntry
    {
        internal override LinkTarget? Link => null;

        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink) => focus();
    }

    private sealed record OpenLinkEntry(LinkTarget Target) : ItemMenuEntry
    {
        internal override LinkTarget? Link => this.Target;

        public override TResult Match<TResult>(Func<TResult> focus, Func<LinkTarget, TResult> openLink) => openLink(this.Target);
    }
}
