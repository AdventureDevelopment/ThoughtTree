using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed partial class BarIcon
{
    [Parameter]
    [EditorRequired]
    public BarIconShape Shape { get; set; }

    private string Drawing => this.Shape switch
    {
        BarIconShape.Plus => "M12 5v14M5 12h14",
        BarIconShape.Outdent => "M5 5v14M19 12H9M13 8l-4 4 4 4",
        BarIconShape.Indent => "M19 5v14M5 12h10M11 8l4 4-4 4",
        BarIconShape.MoveUp => "M12 19V5M6 11l6-6 6 6",
        BarIconShape.MoveDown => "M12 5v14M6 13l6 6 6-6",
        BarIconShape.Done => "M5 12.5l4.5 4.5L19 7.5",
        BarIconShape.More => "M5 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0M11 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0M17 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0",
    };
}
