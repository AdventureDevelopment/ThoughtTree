using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Outline;

public static class OutlineMoves
{
    public static Place.Move Indent => OutlinePlaces.Indented;

    public static Place.Move Outdent => OutlinePlaces.Outdented;

    public static Place.Move MoveUp => OutlinePlaces.MovedUp;

    public static Place.Move MoveDown => OutlinePlaces.MovedDown;

    public static Place? LandingPlace(Tree tree, ItemId movingItem, ItemId row, LandingZone zone) =>
        OutlinePlaces.LandingPlace(tree, movingItem, row, zone);
}
