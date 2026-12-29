using ThoughtTree.Client.General;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class MarkDrawing
{
    [Parameter]
    [EditorRequired]
    public Mark Mark { get; set; }

    private string DrawingClass => this.Mark switch
    {
        Mark.Dot => "mark dot-mark",
        Mark.Expanded => "mark expanded-mark",
        Mark.Collapsed => "mark collapsed-mark",
    };

    private string Drawing => this.Mark switch
    {
        Mark.Dot => Drawings.Dot,
        Mark.Expanded => Drawings.ExpandedMark,
        Mark.Collapsed => Drawings.CollapsedMark,
    };
}
