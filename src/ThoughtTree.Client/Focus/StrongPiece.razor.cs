using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class StrongPiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Strong Strong { get; set; } = default!;
}
