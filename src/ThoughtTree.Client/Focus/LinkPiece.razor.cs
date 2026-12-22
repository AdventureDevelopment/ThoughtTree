using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class LinkPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Link Link { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private LinkAnchor Anchor => LinkAnchor.To(this.Link.Target, this.Navigation);
}
