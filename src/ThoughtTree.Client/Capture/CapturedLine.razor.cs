using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Capture;

public sealed partial class CapturedLine
{
    [Parameter]
    [EditorRequired]
    public OutlineNode Node { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public int Level { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    private int ChildLevel => this.Level + 1;

    private string ChildListClass => int.IsEvenInteger(this.ChildLevel) ? "children at-even-level" : "children at-odd-level";

    private bool ShowsChildren => this.Node.Children.Count > 0;
}
