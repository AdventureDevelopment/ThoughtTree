using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class ParagraphBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Paragraph Paragraph { get; set; } = default!;
}
