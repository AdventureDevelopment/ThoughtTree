using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

internal static class PlacesInTheTree
{
    public static Place FirstChildOf(ItemId item) => ItemCommands.FirstChildOf(item);

    public static Place EndOf(Tree tree, ItemId? parent) => ItemCommands.EndOf(tree, parent);

    public static Place Below(Tree tree, ItemId item) => ItemCommands.Below(tree, item);
}
