using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class LineBreakPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.LineBreak LineBreak { get; set; } = default!;
}
