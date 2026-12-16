using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class LinkPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Link Link { get; set; } = default!;

    private const string NewTab = "_blank";
    private const string NoOpenerNoReferrer = "noopener noreferrer";

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Href => this.Link.Target.Href(key => FocusAddress.Of(this.Navigation, key));

    private string? Target => this.Link.Target.Opening switch
    {
        LinkOpening.NewTab => NewTab,
        LinkOpening.SameTab => null,
    };

    private string? Rel => this.Link.Target.Opening switch
    {
        LinkOpening.NewTab => NoOpenerNoReferrer,
        LinkOpening.SameTab => null,
    };
}
