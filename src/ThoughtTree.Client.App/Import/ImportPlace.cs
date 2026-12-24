using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record ImportPlace(ItemId Into, Depth Depth, ImportPosition Position, Place Place)
{
    private const int LevelsKeptFree = 10;

    public static ImportPlace For(ItemId target, ScreenContext context)
    {
        var tree = context.Tree.Tree;
        List<ItemId> path = [.. PathTo(target, tree)];
        if (path.Count > Depth.Deepest.Levels)
        {
            var above = path[Depth.Deepest.Levels - LevelsKeptFree];
            return new(above, new Depth(Depth.Deepest.Levels - LevelsKeptFree), ImportPosition.LastAbove, OutlineCommands.EndOf(tree, above));
        }

        var depth = new Depth(path.Count - 1);
        return context.Navigator.MarkOf(target) switch
        {
            Mark.Collapsed => new(target, depth, ImportPosition.LastInCollapsed, OutlineCommands.EndOf(tree, target)),
            Mark.Dot or Mark.Expanded => new(target, depth, ImportPosition.First, OutlineCommands.FirstChildOf(target)),
        };
    }

    private static Stack<ItemId> PathTo(ItemId target, Tree tree)
    {
        var path = new Stack<ItemId>();
        for (ItemId? item = target; item is { } step; item = tree.ParentOf(step))
        {
            path.Push(step);
        }

        return path;
    }
}
