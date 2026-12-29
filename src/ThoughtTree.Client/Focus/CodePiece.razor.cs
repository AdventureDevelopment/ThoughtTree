using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class CodePiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Code Code { get; set; } = default!;
}
