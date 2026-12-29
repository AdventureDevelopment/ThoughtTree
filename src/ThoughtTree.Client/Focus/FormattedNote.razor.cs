using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedNote
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<NoteBlock> Blocks { get; set; } = [];

    private IEnumerable<ComponentPiece> Pieces => this.Blocks.Select(block => block.Accept(BlockPieces.Instance));
}
