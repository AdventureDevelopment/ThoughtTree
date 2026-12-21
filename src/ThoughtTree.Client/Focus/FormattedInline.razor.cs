using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedInline
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<InlineText> Parts { get; set; } = [];

    [CascadingParameter]
    public IInlineVisitor<ComponentPiece>? InlineLook { get; set; }

    private IEnumerable<ComponentPiece> Pieces => this.Parts.Select(part => part.Accept(this.InlineLook ?? InlinePieces.Instance));
}
