using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

internal static class PlacesInTheTree
{
    public static Place FirstChildOf(ItemId item) => Place.FirstChildOf(item);

    public static Place EndOf(Tree tree, ItemId? parent) => Place.EndOf(tree, parent);

    public static Place Below(Tree tree, ItemId item) => Place.Below(tree, item);
}
