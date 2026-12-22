using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class HeadingBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Heading Heading { get; set; } = default!;
}
