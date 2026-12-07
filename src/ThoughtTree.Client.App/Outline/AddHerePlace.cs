using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal static class AddHerePlace
{
    public static Place Of(Tree tree, ItemId? selected, CollapsedItems collapsed) => selected switch
    {
        null => OutlineCommands.EndOf(tree, parent: null),
        { } item => collapsed.MarkOf(tree, item) switch
        {
            Mark.Expanded => OutlineCommands.FirstChildOf(item),
            Mark.Dot or Mark.Collapsed => OutlineCommands.Below(tree, item),
        },
    };
}
