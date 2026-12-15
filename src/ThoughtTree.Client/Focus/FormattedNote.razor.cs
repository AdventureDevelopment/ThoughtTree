using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedNote
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<NoteBlock> Blocks { get; set; } = [];
}
