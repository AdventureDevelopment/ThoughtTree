using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class NumberedListBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.NumberedList List { get; set; } = default!;
}
