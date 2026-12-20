using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class ParagraphBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Paragraph Paragraph { get; set; } = default!;
}
