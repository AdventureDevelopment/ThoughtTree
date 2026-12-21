using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed record LinkAnchor(string Href, string? Target, string? Rel)
{
    private const string NewTab = "_blank";
    private const string NoOpenerNoReferrer = "noopener noreferrer";

    public static LinkAnchor None { get; } = new("", null, null);

    public static LinkAnchor To(LinkTarget link, NavigationManager navigation) => link.Opening switch
    {
        LinkOpening.NewTab => new(link.Href(key => FocusAddress.Of(navigation, key)), NewTab, NoOpenerNoReferrer),
        LinkOpening.SameTab => new(link.Href(key => FocusAddress.Of(navigation, key)), null, null),
    };
}
