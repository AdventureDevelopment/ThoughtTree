using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public abstract record DragPosition
{
    private protected DragPosition()
    {
    }

    public static DragPosition Outside { get; } = new OutsideTheList();

    public static DragPosition OverTopOf(NodeKey row) => new OverRow(row, LandingZone.Above);

    public static DragPosition OverMiddleOf(NodeKey row) => new OverRow(row, LandingZone.Inside);

    public static DragPosition OverBottomOf(NodeKey row) => new OverRow(row, LandingZone.Below);

    internal abstract Landing? LandingOf(ItemId lifted, ScreenContext context);

    private sealed record OverRow(NodeKey Row, LandingZone Zone) : DragPosition
    {
        internal override Landing? LandingOf(ItemId lifted, ScreenContext context) => Landing.On(this.Row.ToItem(), this.Zone, lifted, context);
    }

    private sealed record OutsideTheList : DragPosition
    {
        internal override Landing? LandingOf(ItemId lifted, ScreenContext context) => null;
    }
}
