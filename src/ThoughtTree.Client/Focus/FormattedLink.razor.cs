using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedLink
{
    [Parameter]
    [EditorRequired]
    public InlineText Link { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private LinkOpening Opening => this.Link.Target!.Opening;

    private string Href => this.Link.Target!.Href(key => FocusAddress.Of(this.Navigation, key));
}
