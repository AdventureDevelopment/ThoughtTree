using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedInline
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<InlineText> Parts { get; set; } = [];

    [CascadingParameter]
    public LinkLook LinkLook { get; set; }

    private IEnumerable<ComponentPiece> Pieces => this.Parts.Select(part => part.Accept(InlinePieces.For(this.LinkLook)));
}
