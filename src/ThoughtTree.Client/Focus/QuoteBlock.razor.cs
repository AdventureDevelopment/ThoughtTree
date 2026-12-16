using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class QuoteBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Quote Quote { get; set; } = default!;
}
