using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Outline;

public static class OutlineMoves
{
    public static Place.Move Indent => OutlineCommands.Indented;

    public static Place.Move Outdent => OutlineCommands.Outdented;

    public static Place.Move MoveUp => OutlineCommands.MovedUp;

    public static Place.Move MoveDown => OutlineCommands.MovedDown;

    public static Place? LandingPlace(Tree tree, ItemId movingItem, ItemId row, LandingZone zone) =>
        OutlineCommands.LandingPlace(tree, movingItem, row, zone);
}
