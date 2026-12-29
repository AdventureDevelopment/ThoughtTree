using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class LinkTextPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Link Link { get; set; } = default!;
}
