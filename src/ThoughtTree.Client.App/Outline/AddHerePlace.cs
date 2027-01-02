using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal static class AddHerePlace
{
    public static Place Of(Tree tree, ItemId? root, ItemId? selected, CollapsedItems collapsed) => selected switch
    {
        null => Place.EndOf(tree, root),
        { } item => collapsed.MarkOf(tree, item) switch
        {
            Mark.Expanded => Place.FirstChildOf(item),
            Mark.Dot or Mark.Collapsed => Place.Below(tree, item),
        },
    };
}
