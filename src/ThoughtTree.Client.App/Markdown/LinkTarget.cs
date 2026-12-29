using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Markdown;

public abstract record LinkTarget
{
    private const string ItemScheme = "item:";

    private static readonly string[] WebSchemes = [Uri.UriSchemeHttps, Uri.UriSchemeHttp, Uri.UriSchemeMailto];

    private protected LinkTarget()
    {
    }

    public abstract LinkOpening Opening { get; }

    internal virtual NodeKey? Item => null;

    internal ItemId? LinkedItem => this.Item?.ToItem();

    public abstract string Href(Func<NodeKey, string> focusAddress);

    internal static LinkTarget? Parse(string address)
    {
        if (address.StartsWith(ItemScheme, StringComparison.Ordinal) && address[ItemScheme.Length..] is { Length: > 0 } key && !key.Any(char.IsWhiteSpace))
        {
            return new ItemLink(new NodeKey(key));
        }

        return WebAddress(address) is { } web ? new WebLink(web) : null;
    }

    internal static bool IsWebAddress(string text) => WebAddress(text) is not null;

    private static Uri? WebAddress(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var web) && WebSchemes.Contains(web.Scheme, StringComparer.Ordinal) && web.OriginalString == address
            ? web
            : null;

    private sealed record WebLink(Uri Address) : LinkTarget
    {
        public override LinkOpening Opening => LinkOpening.NewTab;

        public override string Href(Func<NodeKey, string> focusAddress) => this.Address.OriginalString;
    }

    private sealed record ItemLink(NodeKey Key) : LinkTarget
    {
        public override LinkOpening Opening => LinkOpening.SameTab;

        internal override NodeKey? Item => this.Key;

        public override string Href(Func<NodeKey, string> focusAddress) => focusAddress(this.Key);
    }
}
