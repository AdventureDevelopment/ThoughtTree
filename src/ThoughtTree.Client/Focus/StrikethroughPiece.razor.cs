using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class StrikethroughPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Strikethrough Strikethrough { get; set; } = default!;
}
