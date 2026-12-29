using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class HeadingBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Heading Heading { get; set; } = default!;
}
