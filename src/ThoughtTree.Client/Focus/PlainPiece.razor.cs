using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class PlainPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Plain Plain { get; set; } = default!;
}
