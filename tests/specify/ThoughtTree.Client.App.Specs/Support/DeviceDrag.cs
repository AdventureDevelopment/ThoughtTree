using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private static readonly NodeState[] LandingMarks = [NodeState.LandingAbove, NodeState.LandingInside, NodeState.LandingBelow];

    public string? Lifted => AllNodes(this.screen.Nodes).SingleOrDefault(node => node.State == NodeState.Lifted)?.Title.Text;

    public bool ShowsNoLandingPlace => !AllNodes(this.screen.Nodes).Any(node => LandingMarks.Contains(node.State));

    public LiftOutcome? LiftAnswer { get; private set; }

    public NodeState StateOf(string title) => this.NodeTitled(title).State;

    public Device Lift(string title)
    {
        this.LiftAnswer = this.screen.Lift(this.NodeTitled(title).Key);
        return this;
    }

    public Device DragOverTopOf(string title) => this.DragOver(DragPosition.OverTopOf(this.NodeTitled(title).Key));

    public Device DragOverMiddleOf(string title) => this.DragOver(DragPosition.OverMiddleOf(this.NodeTitled(title).Key));

    public Device DragOverBottomOf(string title) => this.DragOver(DragPosition.OverBottomOf(this.NodeTitled(title).Key));

    public Device DragOutside() => this.DragOver(DragPosition.Outside);

    public Device RestOn(string title)
    {
        this.screen.Rest(this.NodeTitled(title).Key);
        return this;
    }

    public Device Drop() => this.Do(this.screen.Drop);

    private Device DragOver(DragPosition position) => this.Do(() => this.screen.Hover(position));
}
