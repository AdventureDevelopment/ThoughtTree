using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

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

    private bool IsEdited => this.Node.IsEdited();

    private int ChildLevel => ChildList.LevelBelow(this.Level);

    private string ChildListClass => ChildList.ClassBelow(this.Level);

    private bool ShowsChildren => this.Node.Children.Count > 0;
}
