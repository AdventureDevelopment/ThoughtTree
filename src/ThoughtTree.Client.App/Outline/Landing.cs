using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record Landing(ItemId Row, LandingZone Zone, Place Place)
{
    public static Landing? On(ItemId row, LandingZone zone, ItemId lifted, ScreenContext context)
    {
        var tree = context.Tree.Tree;
        if (zone is LandingZone.Below && context.Navigator.MarkOf(row) is Mark.Expanded)
        {
            return On(tree.ChildrenOf(row)[0], LandingZone.Above, lifted, context);
        }

        return OutlineCommands.LandingPlace(tree, lifted, row, zone) is { } place ? new Landing(row, zone, place) : null;
    }

    public bool IsInside(ItemId row) => this.Row == row && this.Zone is LandingZone.Inside;

    public NodeState StateOf(ItemId item) => item != this.Row ? NodeState.Plain : this.Zone switch
    {
        LandingZone.Above => NodeState.LandingAbove,
        LandingZone.Inside => NodeState.LandingInside,
        LandingZone.Below => NodeState.LandingBelow,
    };
}
