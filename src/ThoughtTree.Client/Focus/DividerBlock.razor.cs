using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class DividerBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Divider Divider { get; set; } = default!;
}
