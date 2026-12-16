using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class BulletListBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.BulletList List { get; set; } = default!;
}
