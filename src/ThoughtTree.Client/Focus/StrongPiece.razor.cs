using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class StrongPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Strong Strong { get; set; } = default!;
}
