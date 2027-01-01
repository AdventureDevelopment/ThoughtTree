using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

internal static class PlacesInTheTree
{
    public static Place FirstChildOf(ItemId item) => OutlineCommands.FirstChildOf(item);

    public static Place EndOf(Tree tree, ItemId? parent) => OutlineCommands.EndOf(tree, parent);

    public static Place Below(Tree tree, ItemId item) => OutlineCommands.Below(tree, item);
}
