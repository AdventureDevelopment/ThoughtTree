using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class EmphasisPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Emphasis Emphasis { get; set; } = default!;
}
