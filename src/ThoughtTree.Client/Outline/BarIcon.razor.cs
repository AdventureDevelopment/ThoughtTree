using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed partial class BarIcon
{
    [Parameter]
    [EditorRequired]
    public BarIconShape Shape { get; set; }

    private string Drawing => this.Shape switch
    {
        BarIconShape.Plus => Drawings.Plus,
        BarIconShape.Outdent => Drawings.Outdent,
        BarIconShape.Indent => Drawings.Indent,
        BarIconShape.MoveUp => Drawings.MoveUp,
        BarIconShape.MoveDown => Drawings.MoveDown,
        BarIconShape.Done => Drawings.Done,
        BarIconShape.More => Drawings.More,
        BarIconShape.Focus => Drawings.Focus,
        BarIconShape.OpenLink => Drawings.OpenLink,
        BarIconShape.Back => Drawings.Back,
        BarIconShape.Capture => Drawings.Capture,
        BarIconShape.Export => Drawings.Export,
        BarIconShape.Import => Drawings.Import,
        BarIconShape.Close => Drawings.Close,
    };
}
