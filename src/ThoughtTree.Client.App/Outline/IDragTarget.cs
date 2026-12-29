using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

public interface IDragTarget
{
    public LiftOutcome Lift(NodeKey row);

    public void Hover(DragPosition position);

    public void Rest(NodeKey row);

    public void Drop();

    public void Cancel();
}
